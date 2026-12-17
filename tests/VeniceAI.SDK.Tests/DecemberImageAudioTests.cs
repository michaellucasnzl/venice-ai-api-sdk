using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using VeniceAI.SDK.Models.Audio;
using VeniceAI.SDK.Models.Common;
using VeniceAI.SDK.Models.Images;
using VeniceAI.SDK.Services;

namespace VeniceAI.SDK.Tests;

public class DecemberImageAudioTests
{
    [Theory]
    [InlineData("generate", true)]
    [InlineData("generate", false)]
    [InlineData("generate", null)]
    [InlineData("edit", true)]
    [InlineData("edit", false)]
    [InlineData("edit", null)]
    [InlineData("multi-edit", true)]
    [InlineData("multi-edit", false)]
    [InlineData("multi-edit", null)]
    public async Task ImageRoutes_SendTransparentBackgroundAsJsonWhenSet(
        string route,
        bool? transparentBackground)
    {
        var handler = new RecordingHandler(() => ImageResponse(route));
        using var client = CreateClient(handler);
        var service = new ImageService(client, "fictitious-test-token", NullLogger<ImageService>.Instance);

        await InvokeImageRouteAsync(service, route, transparentBackground);

        Assert.Equal(1, handler.Calls);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal($"/api/v1/image/{route}", handler.RequestUri!.AbsolutePath);
        Assert.Equal("application/json", handler.ContentType);
        using var body = JsonDocument.Parse(handler.Body!);

        if (transparentBackground.HasValue)
        {
            Assert.True(body.RootElement.TryGetProperty("transparent_background", out var value));
            Assert.Equal(transparentBackground.Value, value.GetBoolean());
        }
        else
        {
            Assert.False(body.RootElement.TryGetProperty("transparent_background", out _));
        }

        var formatName = route == "generate" ? "format" : "output_format";
        Assert.Equal("png", body.RootElement.GetProperty(formatName).GetString());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task AudioQueueRoute_SendsReferenceAudioUrlsOnlyWhenSet(bool includeReferences)
    {
        var referenceAudioUrls = new List<string>
        {
            "data:audio/mpeg;base64,QUFEPQ==",
            "data:audio/wav;base64,QUJDRA=="
        };
        var handler = new RecordingHandler(AudioResponse);
        using var client = CreateClient(handler);
        var service = new AudioService(client, "fictitious-test-token", NullLogger<AudioService>.Instance);
        var request = new QueueAudioRequest
        {
            Model = MusicModel.SeedAudio10,
            Prompt = "Fictional narration referencing @Audio1.",
            ReferenceAudioUrls = includeReferences ? referenceAudioUrls : null
        };

        await service.QueueAudioAsync(request);

        Assert.Equal(1, handler.Calls);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("/api/v1/audio/queue", handler.RequestUri!.AbsolutePath);
        Assert.Equal("application/json", handler.ContentType);
        using var body = JsonDocument.Parse(handler.Body!);
        Assert.Equal("seed-audio-1-0", body.RootElement.GetProperty("model").GetString());

        if (includeReferences)
        {
            var references = body.RootElement.GetProperty("reference_audio_urls");
            Assert.Equal(JsonValueKind.Array, references.ValueKind);
            Assert.Equal(referenceAudioUrls.Count, references.GetArrayLength());
            Assert.Equal(referenceAudioUrls[0], references[0].GetString());
            Assert.Equal(referenceAudioUrls[1], references[1].GetString());
        }
        else
        {
            Assert.False(body.RootElement.TryGetProperty("reference_audio_urls", out _));
        }
    }

    private static Task InvokeImageRouteAsync(
        ImageService service,
        string route,
        bool? transparentBackground) =>
        route switch
        {
            "generate" => service.GenerateImageAsync(new GenerateImageRequest
            {
                Model = ImageModel.SeedreamV5_5,
                Prompt = "Fictional generation prompt.",
                Format = "png",
                TransparentBackground = transparentBackground
            }),
            "edit" => service.EditImageAsync(new EditImageRequest
            {
                Prompt = "Fictional edit prompt.",
                Image = "https://images.example.invalid/source.png",
                OutputFormat = "png",
                TransparentBackground = transparentBackground
            }),
            "multi-edit" => service.MultiEditImageAsync(new MultiEditImageRequest
            {
                Prompt = "Fictional multi-edit prompt.",
                Images =
                [
                    "data:image/png;base64,AA==",
                    "https://images.example.invalid/layer.png"
                ],
                OutputFormat = "png",
                TransparentBackground = transparentBackground
            }),
            _ => throw new ArgumentOutOfRangeException(nameof(route), route, null)
        };

    private static HttpClient CreateClient(HttpMessageHandler handler) =>
        new(handler)
        {
            BaseAddress = new Uri("https://example.invalid/api/v1/")
        };

    private static HttpResponseMessage ImageResponse(string route)
    {
        if (route == "generate")
            return JsonResponse("""{"images":[]}""");

        var response = new HttpResponseMessage(HttpStatusCode.OK);
        response.Content = new ByteArrayContent([0x89, 0x50, 0x4e, 0x47]);
        response.Content.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        return response;
    }

    private static HttpResponseMessage AudioResponse() =>
        JsonResponse("""{"queue_id":"fictional-queue","model":"seed-audio-1-0","status":"queued"}""");

    private static HttpResponseMessage JsonResponse(string body) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpResponseMessage> _responseFactory;

        public RecordingHandler(Func<HttpResponseMessage> responseFactory)
        {
            _responseFactory = responseFactory;
        }

        public int Calls { get; private set; }
        public HttpMethod? Method { get; private set; }
        public Uri? RequestUri { get; private set; }
        public string? ContentType { get; private set; }
        public string? Body { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            Calls++;
            Method = request.Method;
            RequestUri = request.RequestUri;
            ContentType = request.Content?.Headers.ContentType?.ToString();
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return _responseFactory();
        }
    }
}
