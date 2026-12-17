using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using VeniceAI.SDK.Models.Common;
using VeniceAI.SDK.Models.Video;
using VeniceAI.SDK.Services;

namespace VeniceAI.SDK.Tests;

public class DecemberVideoTests
{
    [Fact]
    public async Task QueueVideoAsync_SendsWanStructuredReferencesWithPerReferenceAudio()
    {
        const string expectedJson = """{"model":"wan-2-7-reference-to-video","prompt":"Keep the fictitious character consistent.","duration":"5s","image_references":[{"image_url":"https://images.example.invalid/hero.png","audio_url":"https://media.example.invalid/hero.mp3"},{"image_url":"data:image/png;base64,RUZHSA=="}],"video_references":[{"video_url":"https://media.example.invalid/clip.mp4","ref_name":"Clip_1","audio_url":"https://media.example.invalid/voice.wav"},{"video_url":"data:video/mp4;base64,QUJDRA=="}]}""";
        var handler = new RecordingHandler(
            """{"model":"wan-2-7-reference-to-video","queue_id":"reference-job"}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.QueueVideoAsync(new QueueVideoRequest
        {
            Model = VideoModel.Wan27ReferenceToVideo,
            Prompt = "Keep the fictitious character consistent.",
            ImageReferences =
            [
                new ImageReference
                {
                    ImageUrl = "https://images.example.invalid/hero.png",
                    AudioUrl = "https://media.example.invalid/hero.mp3"
                },
                new ImageReference { ImageUrl = "data:image/png;base64,RUZHSA==" }
            ],
            VideoReferences =
            [
                new VideoReference
                {
                    VideoUrl = "https://media.example.invalid/clip.mp4",
                    RefName = "Clip_1",
                    AudioUrl = "https://media.example.invalid/voice.wav"
                },
                new VideoReference { VideoUrl = "data:video/mp4;base64,QUJDRA==" }
            ]
        });

        AssertPost(handler, "/api/v1/video/queue", expectedJson);
        Assert.True(response.IsSuccess);
        Assert.Null(response.IsDraft);
    }

    [Fact]
    public async Task QueueVideoAsync_SendsPixVerseStructuredImageKinds()
    {
        const string expectedJson = """{"model":"pixverse-c1-reference-to-video","prompt":"Keep the fictitious subject and background consistent.","duration":"5s","image_references":[{"image_url":"https://images.example.invalid/hero.png","type":"subject","ref_name":"Hero_1"},{"image_url":"https://images.example.invalid/background.png","type":"background","ref_name":"Set_1"}]}""";
        var handler = new RecordingHandler(
            """{"model":"pixverse-c1-reference-to-video","queue_id":"reference-job"}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.QueueVideoAsync(new QueueVideoRequest
        {
            Model = VideoModel.PixVerseC1ReferenceToVideo,
            Prompt = "Keep the fictitious subject and background consistent.",
            ImageReferences =
            [
                new ImageReference
                {
                    ImageUrl = "https://images.example.invalid/hero.png",
                    Type = "subject",
                    RefName = "Hero_1"
                },
                new ImageReference
                {
                    ImageUrl = "https://images.example.invalid/background.png",
                    Type = "background",
                    RefName = "Set_1"
                }
            ]
        });

        AssertPost(handler, "/api/v1/video/queue", expectedJson);
    }

    [Fact]
    public async Task QueueVideoAsync_SendsHdrForSupportedKlingModel()
    {
        const string expectedJson = """{"model":"kling-v4-image-to-video","prompt":"Animate the fictitious image.","duration":"5s","resolution":"1080p","hdr":true,"image_url":"https://images.example.invalid/start.png"}""";
        var handler = new RecordingHandler(
            """{"model":"kling-v4-image-to-video","queue_id":"hdr-job"}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.QueueVideoAsync(new QueueVideoRequest
        {
            Model = VideoModel.KlingV4ImageToVideo,
            Prompt = "Animate the fictitious image.",
            Resolution = "1080p",
            Hdr = true,
            ImageUrl = "https://images.example.invalid/start.png"
        });

        AssertPost(handler, "/api/v1/video/queue", expectedJson);
    }

    [Fact]
    public async Task QueueVideoAsync_CreatesSeedanceDraftAndDecodesDraftMetadata()
    {
        const string expectedJson = """{"model":"seedance-2-5-text-to-video-basic","prompt":"Create a fast fictitious draft.","duration":"5s","draft":true}""";
        const string responseJson = """{"model":"seedance-2-5-text-to-video-basic","queue_id":"draft-job","is_draft":true,"draft_task_id":"123e4567-e89b-12d3-a456-426614174000","draft_expires_at":"2026-10-20T08:00:00.000Z","can_upgrade_to_hd":false}""";
        var handler = new RecordingHandler(responseJson);
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.QueueVideoAsync(new QueueVideoRequest
        {
            Model = VideoModel.Seedance25TextToVideoBasic,
            Prompt = "Create a fast fictitious draft.",
            Draft = true
        });

        AssertPost(handler, "/api/v1/video/queue", expectedJson);
        Assert.True(response.IsSuccess);
        Assert.True(response.IsDraft);
        Assert.Equal("123e4567-e89b-12d3-a456-426614174000", response.DraftTaskId);
        Assert.Equal("2026-10-20T08:00:00.000Z", response.DraftExpiresAt);
        Assert.False(response.CanUpgradeToHd);
    }

    [Fact]
    public async Task QueueVideoAsync_OmitsUnsetFieldsAndPreservesDurationDefault()
    {
        const string expectedJson = """{"model":"wan-2-7-text-to-video","prompt":"A fictitious default request.","duration":"5s"}""";
        var handler = new RecordingHandler("""{"model":"wan-2-7-text-to-video","queue_id":"plain-job"}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.QueueVideoAsync(new QueueVideoRequest
        {
            Model = VideoModel.Wan27TextToVideo,
            Prompt = "A fictitious default request."
        });

        AssertPost(handler, "/api/v1/video/queue", expectedJson);
        Assert.Null(response.IsDraft);
        Assert.Null(response.DraftTaskId);
        Assert.Null(response.DraftExpiresAt);
        Assert.Null(response.CanUpgradeToHd);
    }

    [Fact]
    public async Task QueueVideoAsync_SendsDraftTaskIdWithoutMaterializingDraft()
    {
        const string expectedJson = """{"model":"seedance-2-5-reference-to-video-basic","prompt":"Upgrade this fictitious draft.","duration":"5s","draft_task_id":"123e4567-e89b-12d3-a456-426614174000"}""";
        var handler = new RecordingHandler("""{"model":"seedance-2-5-reference-to-video-basic","queue_id":"upgrade-job"}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.QueueVideoAsync(new QueueVideoRequest
        {
            Model = VideoModel.Seedance25ReferenceToVideoBasic,
            Prompt = "Upgrade this fictitious draft.",
            DraftTaskId = "123e4567-e89b-12d3-a456-426614174000"
        });

        AssertPost(handler, "/api/v1/video/queue", expectedJson);
    }

    [Fact]
    public async Task QuoteVideoAsync_SendsSeedancePricingAndDraftInputsIncludingExplicitFalse()
    {
        const string expectedJson = """{"model":"seedance-2-5-reference-to-video-basic","duration":"5s","audio":false,"image_url":"https://images.example.invalid/start.png","input_duration":5,"reference_video_total_duration":10,"draft":false}""";
        var handler = new RecordingHandler("""{"quote":1.25}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.QuoteVideoAsync(new QuoteVideoRequest
        {
            Model = VideoModel.Seedance25ReferenceToVideoBasic,
            Duration = "5s",
            Audio = false,
            ImageUrl = "https://images.example.invalid/start.png",
            InputDuration = 5,
            ReferenceVideoTotalDuration = 10,
            Draft = false
        });

        AssertPost(handler, "/api/v1/video/quote", expectedJson);
    }

    [Fact]
    public async Task QuoteVideoAsync_SendsExplicitHdrFalseForSupportedKlingResolution()
    {
        const string expectedJson = """{"model":"kling-v4-image-to-video","duration":"5s","resolution":"1080p","hdr":false,"image_url":"https://images.example.invalid/start.png"}""";
        var handler = new RecordingHandler("""{"quote":1.25}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.QuoteVideoAsync(new QuoteVideoRequest
        {
            Model = VideoModel.KlingV4ImageToVideo,
            Duration = "5s",
            Resolution = "1080p",
            Hdr = false,
            ImageUrl = "https://images.example.invalid/start.png"
        });

        AssertPost(handler, "/api/v1/video/quote", expectedJson);
    }

    [Fact]
    public async Task QuoteVideoAsync_SendsDraftTaskIdWithoutMaterializingDraft()
    {
        const string expectedJson = """{"model":"seedance-2-5-reference-to-video-basic","duration":"10s","resolution":"1080p","draft_task_id":"123e4567-e89b-12d3-a456-426614174000"}""";
        var handler = new RecordingHandler("""{"quote":2.5}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.QuoteVideoAsync(new QuoteVideoRequest
        {
            Model = VideoModel.Seedance25ReferenceToVideoBasic,
            Duration = "10s",
            Resolution = "1080p",
            DraftTaskId = "123e4567-e89b-12d3-a456-426614174000"
        });

        AssertPost(handler, "/api/v1/video/quote", expectedJson);
    }

    [Fact]
    public async Task RetrieveVideoAsync_AcceptsQueueOnlyAndDecodesDraftMetadata()
    {
        const string responseJson = """{"status":"PROCESSING","average_execution_time":145000,"execution_duration":53200,"is_draft":true,"draft_task_id":"123e4567-e89b-12d3-a456-426614174000","draft_expires_at":"2026-10-20T08:00:00.000Z","can_upgrade_to_hd":false}""";
        var handler = new RecordingHandler(responseJson);
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.RetrieveVideoAsync(new RetrieveVideoRequest
        {
            QueueId = "draft-job",
            DeleteMediaOnCompletion = true
        });

        AssertPost(
            handler,
            "/api/v1/video/retrieve",
            """{"queue_id":"draft-job","delete_media_on_completion":true}""");
        Assert.Equal("PROCESSING", response.Status);
        Assert.True(response.IsDraft);
        Assert.Equal("123e4567-e89b-12d3-a456-426614174000", response.DraftTaskId);
        Assert.Equal("2026-10-20T08:00:00.000Z", response.DraftExpiresAt);
        Assert.False(response.CanUpgradeToHd);
    }

    [Fact]
    public async Task RetrieveVideoAsync_ModelOverloadPreservesLegacyModelAndDefaults()
    {
        var handler = new RecordingHandler("""{"status":"PROCESSING","average_execution_time":1,"execution_duration":0}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.RetrieveVideoAsync("seedance-1-5-pro-image-to-video", "legacy-job");

        AssertPost(
            handler,
            "/api/v1/video/retrieve",
            """{"model":"seedance-1-5-pro-image-to-video","queue_id":"legacy-job","delete_media_on_completion":false}""");
    }

    [Fact]
    public async Task CompleteVideoAsync_AcceptsQueueOnlyRequest()
    {
        var handler = new RecordingHandler("""{"success":true}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.CompleteVideoAsync(new CompleteVideoRequest
        {
            QueueId = "completed-job"
        });

        AssertPost(handler, "/api/v1/video/complete", """{"queue_id":"completed-job"}""");
        Assert.True(response.Success);
    }

    [Fact]
    public async Task CompleteVideoAsync_ModelOverloadPreservesLegacyModel()
    {
        var handler = new RecordingHandler("""{"success":true}""");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.CompleteVideoAsync("seedance-1-5-pro-image-to-video", "legacy-job");

        AssertPost(
            handler,
            "/api/v1/video/complete",
            """{"model":"seedance-1-5-pro-image-to-video","queue_id":"legacy-job"}""");
    }

    [Fact]
    public async Task RetrieveAndCompleteVideoAsync_StillRequireQueueIdAndRejectEmptyLegacyModel()
    {
        var handler = new RecordingHandler("{}");
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.RetrieveVideoAsync(new RetrieveVideoRequest()));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompleteVideoAsync(new CompleteVideoRequest()));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.RetrieveVideoAsync(new RetrieveVideoRequest { Model = "", QueueId = "job" }));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CompleteVideoAsync(new CompleteVideoRequest { Model = "", QueueId = "job" }));

        Assert.Equal(0, handler.Calls);
    }

    private static VideoService CreateService(HttpClient client) =>
        new(client, "fictitious-test-token", NullLogger<VideoService>.Instance);

    private static HttpClient CreateClient(HttpMessageHandler handler) =>
        new(handler)
        {
            BaseAddress = new Uri("https://example.invalid/api/v1/")
        };

    private static void AssertPost(RecordingHandler handler, string path, string expectedJson)
    {
        Assert.Equal(1, handler.Calls);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal(path, handler.RequestUri!.AbsolutePath);
        Assert.Equal("application/json", handler.ContentType);
        Assert.Equal(expectedJson, handler.Body);
    }

    private static HttpResponseMessage JsonResponse(string body) =>
        new(HttpStatusCode.OK)
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json")
        };

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly string _responseBody;

        public RecordingHandler(string responseBody)
        {
            _responseBody = responseBody;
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
            ContentType = request.Content?.Headers.ContentType?.MediaType;
            Body = request.Content is null
                ? null
                : await request.Content.ReadAsStringAsync(cancellationToken);
            return JsonResponse(_responseBody);
        }
    }
}
