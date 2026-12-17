using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using VeniceAI.SDK.Models.Chat;
using VeniceAI.SDK.Models.Common;
using VeniceAI.SDK.Services;

namespace VeniceAI.SDK.Tests;

public class DecemberChatTests
{
    [Theory]
    [InlineData("brave")]
    [InlineData(null)]
    public async Task CreateChatCompletionAsync_ForwardsProviderWithoutChangingLegacyProjection(string? provider)
    {
        const string responseJson = """{"id":"chatcmpl-sync","object":"chat.completion","created":1,"model":"llama-3.3-70b","choices":[{"index":0,"message":{"role":"assistant","content":"ok"},"finish_reason":"stop"}]}""";
        var handler = new RecordingHandler(responseJson, "application/json");
        using var client = CreateClient(handler);
        var service = CreateService(client);
        var request = new ChatCompletionRequest
        {
            Model = TextModel.Llama33_70B,
            Messages = [new UserMessage("Fictitious sync request.")],
            MaxTokens = 64,
            Temperature = 0.25,
            TopP = 0.9,
            FrequencyPenalty = 0.4,
            PresencePenalty = -0.1,
            Stop = "END",
            Tools =
            [
                new Tool
                {
                    Function = new FunctionDefinition
                    {
                        Name = "lookup",
                        Description = "Existing tool.",
                        Parameters = new Dictionary<string, object> { ["type"] = "object" }
                    }
                }
            ],
            ToolChoice = "auto",
            ResponseFormat = new ResponseFormat
            {
                Type = "json_schema",
                JsonSchema = new Dictionary<string, object> { ["name"] = "reply" }
            },
            VeniceParameters = new VeniceParameters
            {
                CharacterSlug = "legacy-character",
                IncludeVeniceSystemPrompt = false,
                StripThinkingResponse = true,
                EnableWebSearch = "auto",
                WebSearchProvider = provider,
                EnableWebCitations = true
            }
        };
        var providerJson = provider is null
            ? string.Empty
            : $",\"web_search_provider\":\"{provider}\"";
        var expectedJson = "{\"model\":\"llama-3.3-70b\",\"messages\":[{\"role\":\"user\",\"content\":\"Fictitious sync request.\"}],\"stream\":false,\"max_tokens\":64,\"temperature\":0.25,\"top_p\":0.9,\"frequency_penalty\":0.4,\"presence_penalty\":-0.1,\"stop\":\"END\",\"tools\":[{\"type\":\"function\",\"function\":{\"name\":\"lookup\",\"description\":\"Existing tool.\",\"parameters\":{\"type\":\"object\"}}}],\"tool_choice\":\"auto\",\"response_format\":{\"type\":\"json_schema\",\"json_schema\":{\"name\":\"reply\"}},\"venice_parameters\":{\"character_slug\":\"legacy-character\",\"include_venice_system_prompt\":false,\"strip_thinking_response\":true,\"enable_web_search\":\"auto\"" + providerJson + ",\"enable_web_citations\":true}}";

        var response = await service.CreateChatCompletionAsync(request);

        AssertPost(handler, expectedJson);
        Assert.True(response.IsSuccess);
        Assert.Equal("ok", Assert.Single(response.Choices).Message.Content);
    }

    [Theory]
    [InlineData("exa")]
    [InlineData(null)]
    public async Task CreateChatCompletionStreamAsync_ForwardsProviderAndParsesSse(string? provider)
    {
        const string sse = "data: {\"id\":\"chatcmpl-stream\",\"object\":\"chat.completion.chunk\",\"created\":2,\"model\":\"llama-3.3-70b\",\"choices\":[{\"index\":0,\"delta\":{\"role\":\"assistant\",\"content\":\"streamed\"},\"finish_reason\":null}]}\n\ndata: [DONE]\n\n";
        var handler = new RecordingHandler(sse, "text/event-stream");
        using var client = CreateClient(handler);
        var service = CreateService(client);
        var request = new ChatCompletionRequest
        {
            Model = TextModel.Llama33_70B,
            Messages = [new UserMessage("Fictitious stream request.")],
            MaxTokens = 32,
            Temperature = 0.5,
            VeniceParameters = new VeniceParameters
            {
                StripThinkingResponse = true,
                EnableWebSearch = "on",
                WebSearchProvider = provider
            }
        };
        var providerJson = provider is null
            ? string.Empty
            : $",\"web_search_provider\":\"{provider}\"";
        var expectedJson = "{\"messages\":[{\"role\":\"user\",\"content\":\"Fictitious stream request.\"}],\"model\":\"llama-3.3-70b\",\"max_tokens\":32,\"temperature\":0.5,\"stream\":true,\"venice_parameters\":{\"strip_thinking_response\":true,\"enable_web_search\":\"on\"" + providerJson + "}}";
        var chunks = new List<ChatCompletionResponse>();

        await foreach (var chunk in service.CreateChatCompletionStreamAsync(request))
        {
            chunks.Add(chunk);
        }

        AssertPost(handler, expectedJson);
        Assert.True(request.Stream);
        var response = Assert.Single(chunks);
        Assert.Equal("chatcmpl-stream", response.Id);
        Assert.Equal("streamed", Assert.Single(response.Choices).Message.Content);
    }

    private static ChatService CreateService(HttpClient client) =>
        new(client, "fictitious-test-token", NullLogger<ChatService>.Instance);

    private static HttpClient CreateClient(HttpMessageHandler handler) =>
        new(handler)
        {
            BaseAddress = new Uri("https://example.invalid/api/v1/")
        };

    private static void AssertPost(RecordingHandler handler, string expectedJson)
    {
        Assert.Equal(1, handler.Calls);
        Assert.Equal(HttpMethod.Post, handler.Method);
        Assert.Equal("/api/v1/chat/completions", handler.RequestUri!.AbsolutePath);
        Assert.Equal("application/json", handler.ContentType);
        Assert.Equal(expectedJson, handler.Body);
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly string _responseBody;
        private readonly string _responseMediaType;

        public RecordingHandler(string responseBody, string responseMediaType)
        {
            _responseBody = responseBody;
            _responseMediaType = responseMediaType;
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

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(_responseBody, Encoding.UTF8, _responseMediaType)
            };
        }
    }
}
