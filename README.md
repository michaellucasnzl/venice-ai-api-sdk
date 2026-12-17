# Venice AI .NET SDK

![Built in Venice](https://camo.githubusercontent.com/0b92f651701f98ff0df46106545c0fb03a4c5ed77ef2a0348ea3b1691f702c5e/68747470733a2f2f692e6962622e636f2f56635768663232502f626c6f622e706e67)

[![NuGet](https://img.shields.io/nuget/v/VeniceAI.SDK.svg)](https://www.nuget.org/packages/VeniceAI.SDK/)
[![Build and Publish](https://github.com/michaellucasnzl/venice-ai-api-sdk/actions/workflows/nuget-publish.yml/badge.svg)](https://github.com/michaellucasnzl/venice-ai-api-sdk/actions/workflows/nuget-publish.yml)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Context7](https://img.shields.io/badge/Context7-Docs-blue)](https://context7.com/michaellucasnzl/venice-ai-api-sdk)

A .NET SDK for the [Venice AI API](https://venice.ai), providing typed access to chat completions, image generation, video generation, text-to-speech, embeddings, and more.

> **If you find this SDK useful, please give it a star!** It helps improve visibility and lets other developers discover the project.

## Status

This SDK is community-maintained and **not yet officially affiliated with Venice AI**. It has been developed with the intent to be offered to Venice AI as an official .NET SDK package. Contributions and feedback are welcome.

**Requirements:** .NET 10.0 or later

## Features

- **Chat Completions** — Text generation with streaming, vision, function calling, and reasoning
- **Responses API (Alpha)** — Create responses using the OpenAI-compatible `/api/v1/responses` endpoint
- **Image Generation** — Create, upscale, edit, multi-edit, and background-remove images with multiple models and styles
- **Video Generation** — Queue-based workflow with 100+ models (Wan, LTX, Kling, Veo, Sora, Seedance, Flux) and camera trajectory control
- **Audio Generation** — Queue-based music/audio generation, text-to-speech with streaming, transcription, voice cloning, and voice changer (speech-to-speech)
- **Decisions API (Beta)** — Typed structured judgments (`noul`/`choice`/`score`) over a state via `/api/v1/decisions`
- **Text-to-Speech** — Multiple voices with streaming audio support
- **Embeddings** — Generate text embeddings for semantic search
- **Web Search & Scraping** — Privacy-preserving web search, page scraping, and document text parsing
- **Model Management** — List, filter, and inspect available models
- **Billing** — Current balance, typed JSON usage history, and beta analytics
- **Characters** — Access Venice AI character definitions
- **Venice Parameters** — Web search, citations, scraping, thinking control
- **Dependency Injection** — Built-in DI with complete HttpClient isolation
- **Full Async/Await** — Async throughout the entire SDK

## Installation

```bash
dotnet add package VeniceAI.SDK
```

## API Key Setup

Get your API key from [Venice AI](https://venice.ai) and configure it using one of these methods:

**User Secrets (recommended for development):**
```bash
dotnet user-secrets set "VeniceAI:ApiKey" "your-api-key-here"
```

**Environment Variable:**
```bash
# Windows
set VeniceAI__ApiKey=your-api-key-here

# Linux/Mac
export VeniceAI__ApiKey=your-api-key-here
```

**Configuration File (appsettings.json):**
```json
{
  "VeniceAI": {
    "ApiKey": "your-api-key-here"
  }
}
```

> **Never commit your API key to source control.**

## Quick Start

```csharp
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VeniceAI.SDK;
using VeniceAI.SDK.Extensions;
using VeniceAI.SDK.Models.Chat;
using VeniceAI.SDK.Models.Common;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddVeniceAI(context.Configuration);
    })
    .Build();

var client = host.Services.GetRequiredService<IVeniceAIClient>();

var request = new ChatCompletionRequest
{
    Model = TextModel.Llama33_70B,
    Messages = new List<ChatMessage>
    {
        new UserMessage("Hello! How are you?")
    },
    MaxTokens = 100
};

var response = await client.Chat.CreateChatCompletionAsync(request);
Console.WriteLine(response.Choices[0].Message.Content);
```

You can also register the client with just an API key string:

```csharp
services.AddVeniceAI("your-api-key");
```

## Usage Examples

### Chat Completions

```csharp
var request = new ChatCompletionRequest
{
    Model = TextModel.Llama33_70B,
    Messages = new List<ChatMessage>
    {
        new SystemMessage("You are a helpful assistant."),
        new UserMessage("What is the capital of France?")
    },
    MaxTokens = 150,
    Temperature = 0.7
};

var response = await client.Chat.CreateChatCompletionAsync(request);
Console.WriteLine(response.Choices[0].Message.Content);
```

### Streaming

```csharp
await foreach (var chunk in client.Chat.CreateChatCompletionStreamAsync(request))
{
    if (chunk.IsSuccess && chunk.Choices?.Any() == true)
    {
        Console.Write(chunk.Choices[0].Message.Content);
    }
}
```

### Vision (Image Understanding)

```csharp
var request = new ChatCompletionRequest
{
    Model = TextModel.MistralSmall3_2_24B,
    Messages = new List<ChatMessage>
    {
        new UserMessage(new List<MessageContent>
        {
            new MessageContent { Type = "text", Text = "Describe this image." },
            new MessageContent
            {
                Type = "image_url",
                ImageUrl = new ImageUrl { Url = "https://example.com/image.jpg" }
            }
        })
    },
    MaxTokens = 200
};

var response = await client.Chat.CreateChatCompletionAsync(request);
```

### Image Generation

```csharp
var request = new GenerateImageRequest
{
    Model = ImageModel.SeedreamV5_5,
    Prompt = "A product icon on a clear background",
    Width = 1024,
    Height = 1024,
    Format = "png",
    TransparentBackground = true
};

var response = await client.Images.GenerateImageAsync(request);
var imageBytes = Convert.FromBase64String(response.Images[0]);
await File.WriteAllBytesAsync("output.png", imageBytes);
```

`TransparentBackground` is also available on the native `EditImageRequest` and
`MultiEditImageRequest` types. It is omitted when unset; supported models require
PNG or WebP output.

### Text-to-Speech

```csharp
var request = new CreateSpeechRequest
{
    Model = TextToSpeechModel.TtsKokoro,
    Input = "Hello, this is Venice AI speaking!",
    Voice = VoiceOptions.Female.Sky,
    ResponseFormat = AudioFormat.Mp3
};

var response = await client.Audio.CreateSpeechAsync(request);
await File.WriteAllBytesAsync("output.mp3", response.AudioContent);
```

### Audio Generation (Queue-based)

```csharp
var referenceBytes = await File.ReadAllBytesAsync("reference.wav");
var referenceAudioDataUri = $"data:audio/wav;base64,{Convert.ToBase64String(referenceBytes)}";
var audioModel = MusicModel.SeedAudio10;
var queueRequest = new QueueAudioRequest
{
    Model = audioModel,
    Prompt = "Create a warm ambient track for a product launch inspired by @Audio1",
    DurationSeconds = 60,
    ReferenceAudioUrls = [referenceAudioDataUri]
};

var queued = await client.Audio.QueueAudioAsync(queueRequest);

// Poll for the result
var result = await client.Audio.RetrieveAudioAsync(new RetrieveAudioRequest
{
    Model = audioModel.ToModelString(),
    QueueId = queued.QueueId
});

if (result.Status == "completed" && result.AudioUrl != null)
{
    Console.WriteLine($"Audio ready: {result.AudioUrl}");
}
```

Despite its `ReferenceAudioUrls` property name, audio queue references are base64
data URLs. HTTP(S) reference URLs are not supported, and each model has its own
reference-count limit. Reference clips are addressed in prompt order as `@Audio1`,
`@Audio2`, and so on. They cannot be combined with a preset `QueueAudioRequest.Voice`;
omit `Voice` when supplying reference clips, or set it to `"Describe in prompt"`.

### Audio Transcription

```csharp
var request = new CreateTranscriptionRequest
{
    Model = AsrModel.WhisperLargeV3,
    File = await File.ReadAllBytesAsync("meeting.mp3"),
    Filename = "meeting.mp3"
};

var response = await client.Audio.TranscribeAudioAsync(request);
Console.WriteLine(response.Text);
```

### Voice Changer (Speech-to-Speech)

```csharp
// Queue a conversion from a public URL
var queued = await client.VoiceChanger.QueueVoiceChangerAsync(new QueueVoiceChangerRequest
{
    Model = "elevenlabs-voice-changer",
    AudioUrl = "https://example.com/source-recording.mp3",
    Voice = "Aria"
});

// Or upload a local file
var queuedFromFile = await client.VoiceChanger.QueueVoiceChangerWithFileAsync(new QueueVoiceChangerRequest
{
    Model = "elevenlabs-voice-changer",
    File = await File.ReadAllBytesAsync("source.mp3"),
    Filename = "source.mp3"
});

// Poll until converted audio is returned
var conversion = await client.VoiceChanger.RetrieveVoiceChangerAsync(new RetrieveVoiceChangerRequest
{
    Model = "elevenlabs-voice-changer",
    QueueId = queued.QueueId
});

if (conversion.AudioContent is { Length: > 0 } audio)
{
    await File.WriteAllBytesAsync("converted.mp3", audio);
}

await client.VoiceChanger.CompleteVoiceChangerAsync(new CompleteVoiceChangerRequest
{
    Model = "elevenlabs-voice-changer",
    QueueId = queued.QueueId
});
```

### Decisions (Beta)

```csharp
var previewBytes = await File.ReadAllBytesAsync("preview.png");
var previewBase64 = Convert.ToBase64String(previewBytes);
var decision = await client.Decisions.CreateDecisionAsync(new DecisionRequest
{
    Model = DecisionModel.JevLatest.ToModelString(),
    State = "Review the attached preview and route the fictitious request.",
    Questions = new Dictionary<string, DecisionQuestion>
    {
        ["is_urgent"] = DecisionQuestion.Noul("Does this request convey urgency?"),
        ["team"] = DecisionQuestion.Choice(
            "Which team should handle this?",
            new() { ["billing"] = "Payments, invoicing, refunds", ["technical"] = "Bugs, outages" }),
        ["frustration"] = DecisionQuestion.Score(
            "How frustrated is the customer?",
            new() { "Calm", "Frustrated", "Very angry" })
    },
    Images =
    [
        new DecisionImage { DataUri = $"data:image/png;base64,{previewBase64}" }
    ],
    Assets = new Dictionary<string, DecisionAsset>
    {
        ["preview"] = new DecisionAsset
        {
            DataBase64 = previewBase64,
            Format = "png",
            Type = "image"
        }
    }
});

Console.WriteLine(decision.Answers["is_urgent"].Noul);
```

`Images` accepts 1-4 PNG/JPEG data URIs or structured base64 values; remote URLs
are not fetched. `Assets` is keyed Jev image data referenced by the request and
is rejected by other decision models. `DecisionRequest.Model` remains a string
for compatibility, so use `ToModelString()` with `DecisionModel` when desired.

### Video Generation (Queue-based)

```csharp
var queued = await client.Video.QueueVideoAsync(new QueueVideoRequest
{
    Model = VideoModel.Wan30TextToVideo,
    Prompt = "A cat walking on the beach at sunset",
    Duration = "5s"
});

// A retrieve immediately after queueing can return Status == "PROCESSING".
var result = await client.Video.RetrieveVideoAsync(new RetrieveVideoRequest
{
    QueueId = queued.QueueId
});
```

Repeat the retrieve while `result.Status` is `PROCESSING`. Once completed media is
available, use your application's media download path and successfully save the
MP4 before cleanup. This example does not introduce a binary-retrieval SDK API.

```csharp
// Separate cleanup step: run only after the completed video was saved successfully.
await client.Video.CompleteVideoAsync(new CompleteVideoRequest
{
    QueueId = queued.QueueId
});
```

Calling `CompleteVideoAsync` while the job is still `PROCESSING` returns HTTP 409.

On supported models, `QueueVideoRequest.Draft = true` requests a draft.
`QueueVideoResponse` and `RetrieveVideoResponse` expose `IsDraft`,
`DraftTaskId`, `DraftExpiresAt`, and `CanUpgradeToHd`; pass `DraftTaskId` to a
follow-up queue or quote request for an HD upgrade. Retrieve and complete accept
queue-ID-only request objects; the existing `(model, queueId)` overloads remain.
Queue requests also expose `Hdr`, `ImageStrength`, `ImageReferences`, and
`VideoReferences`; quote requests expose `ImageUrl`, `InputDuration`,
`ReferenceVideoTotalDuration`, `Draft`, and `DraftTaskId`.

### Video Transcription (Deprecated)

The `/api/v1/video/transcriptions` endpoint has been removed from the Venice AI API.
`client.Video.TranscribeVideoAsync` is obsolete; use `client.Audio.TranscribeAudioAsync`
(posting to `/api/v1/audio/transcriptions`) instead.

```csharp
var response = await client.Audio.TranscribeAudioAsync(new CreateTranscriptionRequest
{
    File = await File.ReadAllBytesAsync("video-audio.mp3"),
    Filename = "video-audio.mp3"
});
Console.WriteLine(response.Text);
```

### Image Editing & Background Removal

```csharp
// Edit an image
var editResponse = await client.Images.EditImageAsync(new EditImageRequest
{
    Image = "https://example.com/image.jpg",
    Prompt = "Change the sky to a sunrise"
});

// Multi-image editing
var multiEditResponse = await client.Images.MultiEditImageAsync(new MultiEditImageRequest
{
    Images = new List<string> { baseImageBase64, layerBase64 },
    Prompt = "Add the object from the second image to the first"
});

// Remove background
var bgResponse = await client.Images.RemoveBackgroundAsync(new BackgroundRemoveImageRequest
{
    ImageUrl = "https://example.com/photo.jpg"
});
```

### Web Search & Scraping

```csharp
var search = await client.Augment.SearchWebAsync(new WebSearchRequest
{
    Query = "latest AI news",
    Limit = 10
});

foreach (var result in search.Results)
{
    Console.WriteLine($"{result.Title} - {result.Url}");
}

var scraped = await client.Augment.ScrapeWebAsync(new WebScrapeRequest
{
    Url = "https://example.com"
});
Console.WriteLine(scraped.Content);

var parsed = await client.Augment.ParseTextAsync(new TextParserRequest
{
    File = await File.ReadAllBytesAsync("document.pdf"),
    Filename = "document.pdf"
});
Console.WriteLine(parsed.Text);
```

### Responses API (Alpha)

```csharp
var request = new ResponsesRequest
{
    Model = TextModel.Glm51,
    Input = "Hello! What can you do?"
};

var response = await client.Responses.CreateResponseAsync(request);

foreach (var item in response.Output.Where(o => o.Type == "message"))
{
    var text = item.Content?.FirstOrDefault(c => c.Type == "output_text")?.Text;
    Console.WriteLine(text);
}
```

### Embeddings

```csharp
var request = new CreateEmbeddingRequest
{
    Model = EmbeddingModel.TextEmbeddingBGEM3,
    Input = "The quick brown fox jumps over the lazy dog",
    EncodingFormat = "float"
};

var response = await client.Embeddings.CreateEmbeddingAsync(request);
Console.WriteLine($"Dimensions: {response.Data[0].Embedding.Count}");
```

### Function Calling

```csharp
var request = new ChatCompletionRequest
{
    Model = TextModel.Llama33_70B,
    Messages = new List<ChatMessage>
    {
        new UserMessage("What's the weather like in New York?")
    },
    Tools = new List<Tool>
    {
        new Tool
        {
            Function = new FunctionDefinition
            {
                Name = "get_weather",
                Description = "Get current weather for a location",
                Parameters = new Dictionary<string, object>
                {
                    ["type"] = "object",
                    ["properties"] = new Dictionary<string, object>
                    {
                        ["location"] = new Dictionary<string, object>
                        {
                            ["type"] = "string",
                            ["description"] = "The city and state"
                        }
                    },
                    ["required"] = new[] { "location" }
                }
            }
        }
    },
    ToolChoice = "auto"
};

var response = await client.Chat.CreateChatCompletionAsync(request);
```

### Venice Parameters (Web Search, Thinking)

```csharp
var request = new ChatCompletionRequest
{
    Model = TextModel.Llama33_70B,
    Messages = new List<ChatMessage>
    {
        new UserMessage("What are the latest developments in AI?")
    },
    VeniceParameters = new VeniceParameters
    {
        EnableWebSearch = "on",
        WebSearchProvider = "exa",
        EnableWebCitations = true,
        IncludeVeniceSystemPrompt = true
    }
};

var response = await client.Chat.CreateChatCompletionAsync(request);

if (response.VeniceParameters?.WebSearchCitations?.Any() == true)
{
    foreach (var citation in response.VeniceParameters.WebSearchCitations)
    {
        Console.WriteLine($"Source: {citation.Title} - {citation.Url}");
    }
}
```

Set `WebSearchProvider` to `"brave"` or `"exa"`; leave it unset to let Venice
select a provider. The same option is forwarded for streaming chat requests.

### Model Information

```csharp
// List all models
var models = await client.Models.GetModelsAsync();

// Filter by type
var textModels = await client.Models.GetModelsAsync(ModelType.Text);
var imageModels = await client.Models.GetModelsAsync(ModelType.Image);
var decisionModels = await client.Models.GetModelsAsync(ModelType.Decision);

// Get a specific model
var model = await client.Models.GetModelAsync("llama-3.3-70b");
Console.WriteLine($"Context: {model.ModelSpec.AvailableContextTokens}");
```

### Billing

`GET /billing/usage` is sunset. `GetBillingUsageAsync` remains available for
compatibility but is obsolete and still calls that original route; migrate to
the supported history method.

```csharp
var balance = await client.Billing.GetBillingBalanceAsync();
Console.WriteLine($"Can consume: {balance.CanConsume}; USD: {balance.Balances.Usd}");

var history = await client.Billing.GetBillingUsageHistoryAsync(
    new BillingUsageHistoryRequest
    {
        Currency = Currency.USD,
        StartTimestamp = DateTime.UtcNow.AddDays(-7),
        PageSize = 100
    });

foreach (var entry in history.Data)
{
    Console.WriteLine($"{entry.Timestamp}: {entry.Sku} - {entry.Amount} {entry.Currency}");
}

if (history.NextCursor is { } cursor)
{
    var nextPage = await client.Billing.GetBillingUsageHistoryAsync(
        new BillingUsageHistoryRequest { Cursor = cursor });
    Console.WriteLine($"Next page: {nextPage.Data.Count} entries");
}

// Beta: aggregated by date, model, and API key.
var analytics = await client.Billing.GetBillingUsageAnalyticsAsync(
    new BillingUsageAnalyticsRequest { Lookback = "30d" });
foreach (var day in analytics.ByDate)
{
    Console.WriteLine($"{day.Date}: ${day.Usd} / {day.Diem} DIEM");
}
```

Usage history is exposed as typed JSON. A cursor is a continuation token and
cannot be combined with first-page filters. CSV history is not supported by the
SDK in this release.

### Error Handling

```csharp
try
{
    var response = await client.Chat.CreateChatCompletionAsync(request);

    if (response.IsSuccess)
    {
        Console.WriteLine(response.Choices[0].Message.Content);
    }
    else
    {
        Console.WriteLine($"Error: {response.Error?.Error} (Status: {response.StatusCode})");
    }
}
catch (VeniceAIException ex)
{
    Console.WriteLine($"Venice AI Error: {ex.Message} (Status: {ex.StatusCode})");
}
```

## Available Models

The 2.6 model refresh adds 142 live IDs to the SDK's typed catalog: 42 text, 17
image, 56 video, 20 inpaint, 5 music/audio, and 2 decision IDs. Existing enum
members remain in place; 37 members confirmed absent from the live catalog now
have `[Obsolete]` markers, and all previously existing ordinal values are
preserved.

| Category | New examples | Enum |
|----------|--------------|------|
| **Text** | `gemini-4-carbon`, `qwen-4-max`, `hy4` | `TextModel` |
| **Image** | `nano-banana-3`, `seedream-v5-5`, `krea-3` | `ImageModel` |
| **Video** | `minimax-h3-chili-reference-to-video`, `kling-v4-text-to-video`, `pixverse-v7-reference-to-video` | `VideoModel` |
| **Music/Audio** | `elevenlabs-music-v2`, `elevenlabs-music-v2-5`, `elevenlabs-voice-changer` | `MusicModel` |
| **Image Edit** | `nano-banana-3-edit`, `krea-3-edit`, `mai-image-2-7-edit` | `InpaintModel` |
| **Decision** | `jev-latest`, `clef-api` | `DecisionModel` |
| **Other typed categories** | Embedding, TTS, ASR, and upscale models | Existing enums |

Use `client.Models.GetModelsAsync()` for the server's current list, or pass a
`ModelType` filter. Decision models are available through
`ModelType.Decision`; `DecisionModel` values can be parsed/formatted with the same
helpers as the other model enums.

### Snapshot provenance and scope

The checked-in OpenAPI snapshot is `20261216.001322`, and `models-all.json` is the
public `type=all` response with 463 models across ten catalog types. The text
(141), image (54), and video (182) files are derived filters of that one response
with the original list envelope preserved; they are not three separate HTTP
captures. IDs present only in OpenAPI, but not in the live catalog, were not
newly typed. This targeted refresh is not a claim of complete API parity.

## Running the Quickstart Sample

```bash
cd samples/VeniceAI.SDK.Quickstart
dotnet user-secrets set "VeniceAI:ApiKey" "your-api-key-here"
dotnet run
```

## Testing

### Unit Tests

```bash
dotnet test tests/VeniceAI.SDK.Tests
```

### Integration Tests

Integration tests require a valid API key:

```bash
dotnet user-secrets set "VeniceAI:ApiKey" "your-api-key" --project tests/VeniceAI.SDK.IntegrationTests
dotnet test tests/VeniceAI.SDK.IntegrationTests
```

## Contributing

This repository does not accept direct pushes. To contribute:

1. Fork the repository
2. Create a feature branch
3. Submit a Pull Request

All PRs will be reviewed and merged by the maintainer. See [CONTRIBUTING.md](.github/CONTRIBUTING.md) for details.

## Venice AI

Venice is a privacy-first AI platform providing unrestricted access to the world's leading AI models across text, image, video, code, and audio generation. Learn more at [venice.ai](https://venice.ai).

- [Venice AI](https://venice.ai) — The Venice AI platform
- [Venice AI API Docs](https://docs.venice.ai) — Official API documentation
- [Venice AI Discord](https://discord.gg/askvenice) — Community support

## AI Coding Assistant Docs (Context7)

This SDK is indexed on [Context7](https://context7.com/michaellucasnzl/venice-ai-api-sdk), which provides up-to-date documentation and code examples directly to AI coding assistants such as GitHub Copilot, Cursor, and Claude Code.

To use it, add `use context7` to your prompt or reference the library ID explicitly:

```
How do I stream a chat completion with the Venice AI .NET SDK? use library /michaellucasnzl/venice-ai-api-sdk
```

## Support

For SDK-specific issues, please [open an issue](https://github.com/michaellucasnzl/venice-ai-api-sdk/issues) on GitHub.

## License

This project is licensed under the MIT License — see the [LICENSE](LICENSE) file for details.
