using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using VeniceAI.SDK.Models.Decisions;
using VeniceAI.SDK.Services;

namespace VeniceAI.SDK.Tests;

public class DecemberDecisionTests
{
    [Fact]
    public void DecisionImage_DeserializesDocumentedStringAndStructuredForms()
    {
        var dataUriImage = JsonSerializer.Deserialize<DecisionImage>(
            "\"data:image/png;base64,QUJDRA==\"");
        var structuredImage = JsonSerializer.Deserialize<DecisionImage>(
            """{"content_type":"image/jpeg","base64":"REVG"}""");

        Assert.NotNull(dataUriImage);
        Assert.Equal("data:image/png;base64,QUJDRA==", dataUriImage.DataUri);
        Assert.NotNull(structuredImage);
        Assert.Null(structuredImage.DataUri);
        Assert.Equal("image/jpeg", structuredImage.ContentType);
        Assert.Equal("REVG", structuredImage.Base64);
    }

    [Theory]
    [InlineData("""{"base64":"REVG"}""")]
    [InlineData("""{"content_type":null,"base64":"REVG"}""")]
    [InlineData("""{"content_type":17,"base64":"REVG"}""")]
    [InlineData("""{"content_type":"image/png"}""")]
    [InlineData("""{"content_type":"image/png","base64":null}""")]
    [InlineData("""{"content_type":"image/png","base64":17}""")]
    public void DecisionImage_RejectsMalformedRequiredStructuredFields(string json)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DecisionImage>(json));
    }

    [Fact]
    public async Task CreateDecisionAsync_ForwardsImagesAndAssetsAsSchemaPayload()
    {
        const string expectedJson = """{"state":"Use the fictitious receipt and preview.","model":"jev-latest","questions":{"priority":{"type":"noul","instructions":"Is the fictitious request urgent?"}},"images":["data:image/png;base64,QUJDRA==",{"content_type":"image/jpeg","base64":"REVG"}],"assets":{"receipt":{"data_base64":"R0hJ","format":"png","type":"image"},"preview":{"data_base64":"SktM","format":"jpg"}}}""";
        var handler = new RecordingHandler();
        using var client = CreateClient(handler);
        var service = CreateService(client);
        var request = new DecisionRequest
        {
            State = "Use the fictitious receipt and preview.",
            Model = "jev-latest",
            Questions = new Dictionary<string, DecisionQuestion>
            {
                ["priority"] = DecisionQuestion.Noul("Is the fictitious request urgent?")
            },
            Images =
            [
                new DecisionImage { DataUri = "data:image/png;base64,QUJDRA==" },
                new DecisionImage
                {
                    ContentType = "image/jpeg",
                    Base64 = "REVG"
                }
            ],
            Assets = new Dictionary<string, DecisionAsset>
            {
                ["receipt"] = new DecisionAsset
                {
                    DataBase64 = "R0hJ",
                    Format = "png",
                    Type = "image"
                },
                ["preview"] = new DecisionAsset
                {
                    DataBase64 = "SktM",
                    Format = "jpg"
                }
            }
        };

        var response = await service.CreateDecisionAsync(request);

        Assert.True(response.IsSuccess);
        Assert.Equal(1, handler.Calls);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("/api/v1/decisions", handler.RequestUri!.AbsolutePath);
        Assert.Equal("application/json", handler.ContentType);
        Assert.Equal(expectedJson, handler.Body);
    }

    [Fact]
    public async Task CreateDecisionAsync_WithoutOptionalFieldsPreservesExistingPayload()
    {
        const string expectedJson = """{"state":"A fictitious decision request.","model":"jev-latest","questions":{"priority":{"type":"noul","instructions":"Is this fictitious request urgent?"}}}""";
        var handler = new RecordingHandler();
        using var client = CreateClient(handler);
        var service = CreateService(client);
        var request = new DecisionRequest
        {
            State = "A fictitious decision request.",
            Model = "jev-latest",
            Questions = new Dictionary<string, DecisionQuestion>
            {
                ["priority"] = DecisionQuestion.Noul("Is this fictitious request urgent?")
            },
            Images = null,
            Assets = null
        };

        await service.CreateDecisionAsync(request);

        Assert.Equal(1, handler.Calls);
        Assert.Equal(expectedJson, handler.Body);
    }

    private static DecisionsService CreateService(HttpClient client) =>
        new(client, "fictitious-test-token", NullLogger<DecisionsService>.Instance);

    private static HttpClient CreateClient(HttpMessageHandler handler) =>
        new(handler)
        {
            BaseAddress = new Uri("https://example.invalid/api/v1/")
        };

    private sealed class RecordingHandler : HttpMessageHandler
    {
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

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"model":"jev-latest","answers":{}}""",
                    Encoding.UTF8,
                    "application/json")
            };
        }
    }
}
