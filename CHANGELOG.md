# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.6.0] - 2026-12-16

### Added
- Refreshed the typed model catalog from the 2026-12-16 public live-model snapshot: 142 new IDs (42 text, 17 image, 56 video, 20 inpaint, 5 music/audio, and 2 decision). Examples include `TextModel.Gemini4Carbon`, `ImageModel.NanoBanana3`, `VideoModel.MinimaxH3ChiliReferenceToVideo`, `MusicModel.ElevenlabsMusicV2`, `DecisionModel.JevLatest`, and `DecisionModel.ClefApi`.
- Added `DecisionModel`, `DecisionModelJsonConverter`, parse/format helpers, and `ModelType.Decision` for `client.Models.GetModelsAsync(ModelType.Decision)` filtering. `DecisionRequest.Model` remains a string; use `DecisionModel.JevLatest.ToModelString()` when preferred.
- Added billing balance (`GetBillingBalanceAsync`), cursor-paginated JSON usage history (`GetBillingUsageHistoryAsync`), and beta usage analytics (`GetBillingUsageAnalyticsAsync`) with typed request/response models.
- Added `TransparentBackground` to native `GenerateImageRequest`, `EditImageRequest`, and `MultiEditImageRequest` payloads; `QueueAudioRequest.ReferenceAudioUrls` for base64 audio data URLs (HTTP(S) references are not supported); and optional `DecisionRequest.Images`/`Assets`.
- Added video `Hdr`, `ImageStrength`, `ImageReferences`, `VideoReferences`, `Draft`, and `DraftTaskId`, with draft metadata on queue/retrieve responses. Quote requests add `ImageUrl`, `InputDuration`, `Draft`, and `DraftTaskId`. `RetrieveVideoRequest` and `CompleteVideoRequest` now work with only `QueueId` while existing model-taking overloads remain available.
- Added `VeniceParameters.WebSearchProvider` with `brave` and `exa` support on chat completion and streaming requests.

### Changed
- Refreshed `openapi/latest-venice-ai-api.yaml` (`20261216.001322`) and `openapi/models-all.json` (463 models across 10 catalog types). `models-text.json`, `models-image.json`, and `models-video.json` are derived filters of that single response, preserving its envelope; they are not independent captures.
- Marked 37 previously existing, unavailable model members obsolete in place. No existing members were removed, and their numeric enum values are unchanged. OpenAPI-only IDs that were absent from the live catalog were not added as new typed values.
- Billing history uses typed JSON responses. A continuation request must pass the returned `NextCursor` without first-page filters; CSV history is not exposed by this release.

### Deprecated
- `GetBillingUsageAsync` and its `GET /billing/usage` behavior remain callable for compatibility, but are obsolete because that endpoint is sunset. Migrate to `GetBillingUsageHistoryAsync`.

### Scope
- This is a targeted SDK and snapshot refresh, not a claim of complete OpenAPI parity. Unrelated routes and pre-existing deferred gaps are unchanged.

## [2.5.0] - 2026-09-25

### Added

#### New Text Models
- `AionLabs3_5` (`aion-labs-aion-3-5`) — AionLabs 3.5 multi-model roleplaying and storytelling system
- `AionLabs3_5Mini` (`aion-labs-aion-3-5-mini`) — AionLabs 3.5 Mini
- `ClaudeFable5_1` (`claude-fable-5-1`) — Anthropic Claude Fable 5.1
- `ClaudeOpus5_5` (`claude-opus-5-5`) — Anthropic Claude Opus 5.5
- `DeepSeekV4_1Flash` (`deepseek-v4-1-flash`) — DeepSeek V4.1 Flash 552B MoE with 1M context
- `Gemini38Flash` (`gemini-3-8-flash`) — Google Gemini 3.8 Flash
- `Grok4_7` (`grok-4-7`) — xAI Grok 4.7 multimodal reasoning model
- `Mercury2_5` (`mercury-2-5`) — Inception Mercury 2.5 diffusion-based reasoning model
- `OpenAIGpt6Astra` / `OpenAIGpt6AstraPro` (`openai-gpt-6-astra`, `openai-gpt-6-astra-pro`) — OpenAI GPT-6 Astra
- `OpenAIGpt6Luna` (`openai-gpt-6-luna`) — OpenAI GPT-6 Luna efficient model
- `OpenAIGpt6Sol` (`openai-gpt-6-sol`) — OpenAI GPT-6 Sol coding/agent model
- `Qwen38Flash` (`qwen-3-8-flash`) — Alibaba Qwen 3.8 Flash multimodal model
- `ZAIGlm53Flash` (`z-ai-glm-5-3-flash`) — Z.AI GLM 5.3 Flash reasoning model
- `E2EEGlm53` / `E2EEGlm53Flash` (`e2ee-glm-5-3-p`, `e2ee-glm-5-3-flash`) — GLM 5.3 in TEE
- `E2EEKimiK2_6` (`e2ee-kimi-k2-6`) — Kimi K2.6 in TEE
- `E2EEKimiK3` (`e2ee-kimi-k3-p`) — Kimi K3 in TEE
- `E2EEQwen38_27B` (`e2ee-qwen3-8-27b`) — Qwen 3.8 27B in TEE

#### New Image Models
- `GptImage25Flare` (`gpt-image-2-5-flare`) — OpenAI GPT Image 2.5 Flare
- `GptImage25Sunburst` (`gpt-image-2-5-sunburst`) — OpenAI GPT Image 2.5 Sunburst
- `MuseImage` (`muse-image`) — Muse Image generation model

#### New Video Models
- `GeminiOmniFlash11TextToVideo` / `GeminiOmniFlash11ImageToVideo` / `GeminiOmniFlash11ReferenceToVideo` / `GeminiOmniFlash11VideoToVideo` — Gemini Omni Flash 1.1
- `MinimaxH3MaxTextToVideo` / `MinimaxH3MaxImageToVideo` / `MinimaxH3MaxReferenceToVideo` / `MinimaxH3MaxMultiAngle` / `MinimaxH3MaxTurboTextToVideo` / `MinimaxH3MaxTurboImageToVideo` — MiniMax H3 Max
- `Wan30PrimeProTextToVideo` / `Wan30PrimeProImageToVideo` / `Wan30PrimeProReferenceToVideo` — Wan 3.0 Prime Pro
- `Wan30ProTextToVideo` / `Wan30ProImageToVideo` / `Wan30ProReferenceToVideo` — Wan 3.0 Pro

#### New Services & Endpoints
- **Voice Changer**: new `IVoiceChangerService`/`VoiceChangerService` (`client.VoiceChanger`) with queue (URL or file upload), retrieve, and complete for speech-to-speech conversion
- **Decisions API (Beta)**: new `IDecisionsService`/`DecisionsService` (`client.Decisions`) with `CreateDecisionAsync` and `CreateDecisionSystemOneAsync` for typed structured judgments (`noul`/`choice`/`score`)

#### New Request Parameters
- Chat, Responses, and image generation requests: `AnonUserId` (`anon_user_id`)
- Responses response: `IncompleteDetails` (why generation ended before completion)
- Video queue: `CameraTrajectory` (`camera_trajectory`) camera keyframes for camera-controlled models

### Changed
- Updated SDK to match the latest Venice AI OpenAPI spec and live `/models` data (2026-09-25)
- `IVeniceAIClient` now exposes `VoiceChanger` and `Decisions` services

### Deprecated
- `VideoService.TranscribeVideoAsync` — the `/api/v1/video/transcriptions` endpoint was removed; use `Audio.TranscribeAudioAsync` (`/api/v1/audio/transcriptions`) instead
- Removed text models marked `[Obsolete]`: `OpenAIGpt52Codex` → `OpenAIGpt53Codex`, `MistralSmall2603` → `MistralSmall3_2_24B`, `E2EEGemma3_27B`/`E2EEGemma4_31B` → `E2EEGemma4_26B_A4B_Uncensored`, `E2EEGptOss20B` → `E2EEGptOss120B`, `E2EEQwen36_35B_A3B_Uncensored` → `E2EEQwen36_35B_A3B`, `E2EEGlm51` → `E2EEGlm52`, `E2EEQwen36_27B` → `E2EEQwen38_27B`, `StealthOxAlpha`
- Removed video models marked `[Obsolete]`: `Sora2TextToVideo`/`Sora2ProTextToVideo` and `Sora2ImageToVideo`/`Sora2ProImageToVideo` (use Veo 3.1 models instead)

## [2.4.0] - 2026-08-26

### Added

#### New Text Models
- `Gemini36Flash` (`gemini-3-6-flash`) — Google Gemini 3.6 Flash, high speed high value thinking model with 1M context
- `Gemini37Flash` (`gemini-3-7-flash`) — Google Gemini 3.7 Flash, most capable Flash model for complex coding
- `Gemini35FlashLite` (`gemini-3-5-flash-lite`) — Fastest, most cost-efficient Gemini 3.5 model
- `ClaudeOpus5` (`claude-opus-5`) — Anthropic Claude Opus 5, most capable Opus model with 1M context
- `ClaudeOpus5Fast` (`claude-opus-5-fast`) — Speed-optimized Claude Opus 5 variant
- `ClaudeSonnet5` (`claude-sonnet-5`) — Anthropic Claude Sonnet 5 with near-Opus quality
- `Grok4_5` (`grok-4-5`) — xAI Grok 4.5 intelligent coding model
- `Grok4_6` (`grok-4-6`) — xAI Grok 4.6 multimodal chat and reasoning model
- `KimiK3` (`kimi-k3`) — Moonshot AI Kimi K3 ultra-large multimodal reasoning model
- `KimiK3FastApi` (`kimi-k3-fast-api`) — Fast API variant of Kimi K3
- `OpenAIGpt56Luna` (`openai-gpt-56-luna`) — OpenAI GPT-5.6 Luna, fast cost-efficient model
- `OpenAIGpt56LunaPro` (`openai-gpt-56-luna-pro`) — GPT-5.6 Luna Pro with pro reasoning
- `OpenAIGpt56Sol` (`openai-gpt-56-sol`) — OpenAI GPT-5.6 Sol flagship model
- `OpenAIGpt56SolPro` (`openai-gpt-56-sol-pro`) — GPT-5.6 Sol Pro with pro reasoning
- `OpenAIGpt56Terra` (`openai-gpt-56-terra`) — OpenAI GPT-5.6 Terra balanced model
- `OpenAIGpt56TerraPro` (`openai-gpt-56-terra-pro`) — GPT-5.6 Terra Pro with pro reasoning
- `Qwen38Max` (`qwen-3-8-max`) — Alibaba Qwen 3.8 Max, 2.4T-parameter flagship MoE
- `Qwen38_27B` (`qwen-3-8-27b`) — Alibaba Qwen 3.8 27B vision-language model
- `Qwen38_2_4T_A95B` (`qwen-3-8-2-4t-a95b`) — Qwen 3.8 2.4T text-only MoE model
- `Qwen36_35B_A3B` (`qwen3-6-35b-a3b`) — Fast Qwen 3.6 35B A3B MoE model
- `Glm52` (`zai-org-glm-5-2`) — Z.AI GLM-5.2 next-generation model
- `ZAIGlm53` (`z-ai-glm-5-3`) — Z.AI GLM-5.3 large-scale reasoning model
- `DeepSeekV4Flash0731` (`deepseek-v4-flash-0731`) — DeepSeek V4 Flash 284B MoE
- `DeepSeekV4Flash0731Fast` (`deepseek-v4-flash-0731-fast`) — Fast DeepSeek V4 Flash variant
- `DeepSeekV4Pro0813` (`deepseek-v4-pro-0813`) — DeepSeek V4 Pro 1.6T MoE model
- `E2EEDeepSeekV4Flash` (`e2ee-deepseek-v4-flash`) — DeepSeek V4 Flash in TEE
- `E2EEGlm52` (`e2ee-glm-5-2-p`) — GLM 5.2 in TEE
- `E2EEQwen36_27B` (`e2ee-qwen3-6-27b`) — Qwen 3.6 27B FP8 in TEE
- `AionLabs3_0` (`aion-labs-aion-3-0`) — AionLabs 3.0 multi-model roleplaying system
- `AionLabs3_0Mini` (`aion-labs-aion-3-0-mini`) — AionLabs 3.0 Mini
- `Inkling` (`inkling`) — Thinking Machines Lab multimodal model
- `Seed21Turbo` (`seed-2-1-turbo`) — ByteDance Seed 2.1 Turbo multimodal model
- `StealthOxAlpha` (`stealth-ox-alpha`) — Ox Alpha reasoning model

#### New Image Models
- `GrokImagineImage2_0` (`grok-imagine-image-2-0`) — xAI Grok Imagine 2.0
- `Krea2Turbo` (`krea-2-turbo`) — Krea 2 Turbo image generation
- `LumaUni1` (`luma-uni-1`) — Luma Uni-1 image generation
- `LumaUni1Max` (`luma-uni-1-max`) — Luma Uni-1 Max image generation
- `NanoBanana2Lite` (`nano-banana-2-lite`) — Nano Banana 2 Lite
- `QwenImage3` (`qwen-image-3`) — Alibaba Qwen Image 3
- `QwenImage3Pro` (`qwen-image-3-pro`) — Qwen Image 3 Pro
- `SeedreamV5Pro` (`seedream-v5-pro`) — Seedream V5 Pro

#### New Video Models
- `Flux3TextToVideo` / `Flux3ImageToVideo` / `Flux3FirstLastFrameToVideo` — Flux 3 video models
- `GeminiOmniFlashTextToVideo` / `GeminiOmniFlashImageToVideo` / `GeminiOmniFlashReferenceToVideo` — Gemini Omni Flash video models
- `KlingV3TurboProTextToVideo` / `KlingV3TurboProImageToVideo` — Kling V3 Turbo Pro
- `KlingV3TurboStandardTextToVideo` / `KlingV3TurboStandardImageToVideo` — Kling V3 Turbo Standard
- `Ltx2_5FastTextToVideo` / `Ltx2_5FastImageToVideo` / `Ltx2_5ProTextToVideo` / `Ltx2_5ProImageToVideo` — LTX Video 2.5 models
- `MinimaxH3TextToVideo` / `MinimaxH3ImageToVideo` / `MinimaxH3ReferenceToVideo` / `MinimaxH3EnhancedTextToVideo` / `MinimaxH3EnhancedReferenceToVideo` — MiniMax H3 video models
- `Seedance15ProTextToVideoBasic` / `Seedance15ProImageToVideoBasic` — Seedance 1.5 Pro basic
- `Seedance20*Basic` — Seedance 2.0 basic text/image/reference/fast/mini variants
- `Seedance25TextToVideoBasic` / `Seedance25ImageToVideoBasic` / `Seedance25ReferenceToVideoBasic` — Seedance 2.5 basic
- `Wan22EnhancedImageToVideo` — Wan 2.2 Enhanced
- `Wan27EnhancedTextToVideo` / `Wan27EnhancedImageToVideo` — Wan 2.7 Enhanced
- `Wan30TextToVideo` / `Wan30ImageToVideo` / `Wan30ReferenceToVideo` — Wan 3.0
- `Wan30PrimeTextToVideo` / `Wan30PrimeImageToVideo` / `Wan30PrimeReferenceToVideo` — Wan 3.0 Prime
- `HappyHorse11TextToVideo` / `HappyHorse11ImageToVideo` / `HappyHorse11ReferenceToVideo` — HappyHorse 1.1
- `GrokImagine15TextToVideoPrivate` / `GrokImagine15ReferenceToVideoPrivate` — Grok Imagine 1.5 private

#### New Music & ASR Model Enums
- New `MusicModel` enum with 14 music/audio generation models (`ElevenlabsMusic`, `MinimaxMusicV2`/`V25`/`V26`, `AceStep15`, `Lyria3Pro`, `SoniloV11Music`, and more)
- New `AsrModel` enum with 5 speech-to-text models (`WhisperLargeV3`, `ParakeetTdt06bV3`, `ScribeV2`, `Wizper`, `SttXaiV1`)
- Expanded `EmbeddingModel` enum with 9 embedding models
- Expanded `TextToSpeechModel` enum with 11 TTS models
- Expanded `InpaintModel` enum with 21 image editing models
- Added `ModelType.Music`

#### New Services & Endpoints
- **Augment API**: new `IAugmentService`/`AugmentService` (`client.Augment`) with `SearchWebAsync`, `ScrapeWebAsync`, `ParseTextAsync`
- **Responses API (Alpha)**: new `IResponsesService`/`ResponsesService` (`client.Responses`) with `CreateResponseAsync`
- **Audio**: queue/retrieve/complete/quote for audio generation, audio transcription, and voice cloning
- **Video**: `TranscribeVideoAsync` for YouTube video transcription
- **Images**: `MultiEditImageAsync` and `RemoveBackgroundAsync`

#### New Request Parameters
- Chat: `Fallbacks`, `Include`, `Store`, `Text` (verbosity)
- Image generation: `Quality`, `DisablePromptOptimizationThinking`, `EnhancePrompt`, `StyleReferences`
- Model spec: new fields (`MaxCompletionTokens`, `Privacy`, `Deprecation`, `SupportsE2EE`, `SupportsReasoningEffort`, etc.)

### Changed
- Updated SDK to match OpenAPI spec version `20260824.012517`
- `IVeniceAIClient` now exposes `Augment` and `Responses` services

### Deprecated
- Various removed models marked `[Obsolete]` with replacement suggestions:
  - `AionLabs2_0` → `AionLabs3_0`
  - `ClaudeOpus4_6Fast`/`ClaudeOpus4_7Fast` → `ClaudeOpus5Fast`
  - `MinimaxM3` → `MinimaxM3Preview`
  - `NvidiaNemotronCascade2_30B` → `NvidiaNemotron3Ultra550B`
  - `Qwen3Coder480B` → `Qwen3Coder480BTurbo`
  - Obsolete LTX/Seedance video models → new basic/enhanced variants
  - `Wan27Uncensored*` video models → `Wan27Enhanced*`

## [2.3.0] - 2026-06-16

### Added

#### New Text Models
- `ClaudeFable5` (`claude-fable-5`) — Anthropic Claude Fable 5 with 1M token context and always-on adaptive thinking
- `KimiK27Code` (`kimi-k2-7-code`) — Moonshot AI Kimi K2.7 Code, coding-focused agentic model with 1T parameters
- `MinimaxM3Preview` (`minimax-m3-preview`) — MiniMax M3 preview, 1.4T-parameter frontier model
- `NvidiaNemotron3Ultra550B` (`nvidia-nemotron-3-ultra-550b-a55b`) — NVIDIA Nemotron 3 Ultra for frontier reasoning
- `TencentHy3Preview` (`tencent-hy3-preview`) — Tencent Hy Team 295B MoE preview
- `XiaomiMimoV25` (`xiaomi-mimo-v2-5`) — Xiaomi MiMo V2.5 omnimodal model

#### New Video Models
- `Seedance20EnhancedTextToVideo` (`seedance-2-0-enhanced-text-to-video`) — Seedance 2.0 Enhanced text-to-video
- `Seedance20EnhancedReferenceToVideo` (`seedance-2-0-enhanced-reference-to-video`) — Seedance 2.0 Enhanced reference-to-video
- `Wan27UncensoredTextToVideo` (`wan-2-7-uncensored-text-to-video`) — Wan 2.7 Uncensored text-to-video

## [2.2.0] - 2026-07-19

### Added

#### New Text Models
- `VeniceUncensored12` (`venice-uncensored-1-2`) — Updated Venice uncensored model for unrestricted content generation
- `Qwen3_7Max` (`qwen-3-7-max`) — Alibaba Qwen 3.7 Max, premium flagship model optimized for maximum quality reasoning
- `Qwen3_7Plus` (`qwen-3-7-plus`) — Alibaba Qwen 3.7 Plus with strong reasoning and coding capabilities
- `Qwen36_27B` (`qwen3-6-27b`) — Alibaba Qwen3.6 27B dense model
- `Gemma4Uncensored` (`gemma-4-uncensored`) — Uncensored variant of Google's Gemma 4 model
- `Grok4_3` (`grok-4-3`) — xAI Grok 4.3 fast reasoning model
- `Grok4_20` (`grok-4-20`) — xAI Grok 4.20 multimodal reasoning model with 2M-token context window
- `Grok4_20MultiAgent` (`grok-4-20-multi-agent`) — xAI Grok 4.20 Multi-Agent for collaborative workflows
- `GrokBuild0_1` (`grok-build-0-1`) — xAI Grok Build 0.1 experimental model
- `Gemini35Flash` (`gemini-3-5-flash`) — Google Gemini 3.5 Flash high-speed model
- `ClaudeOpus4_7` (`claude-opus-4-7`) — Anthropic Claude Opus 4.7 advanced reasoning model
- `ClaudeOpus4_7Fast` (`claude-opus-4-7-fast`) — Speed-optimized Claude Opus 4.7
- `ClaudeOpus4_8` (`claude-opus-4-8`) — Anthropic Claude Opus 4.8 latest frontier reasoning model
- `ClaudeOpus4_8Fast` (`claude-opus-4-8-fast`) — Speed-optimized Claude Opus 4.8
- `KimiK26` (`kimi-k2-6`) — Moonshot AI Kimi K2.6 advanced open reasoning model
- `DeepSeekV4Pro` (`deepseek-v4-pro`) — DeepSeek V4 Pro premium flagship model
- `DeepSeekV4Flash` (`deepseek-v4-flash`) — DeepSeek V4 Flash fast inference model
- `OpenAIGpt55` (`openai-gpt-55`) — OpenAI GPT-5.5 next-generation frontier model
- `OpenAIGpt55Pro` (`openai-gpt-55-pro`) — OpenAI GPT-5.5 Pro premium next-generation model
- `MinimaxM3` (`minimax-m3`) — MiniMax M3 latest model
- `E2EEGemma4_26B_A4B_Uncensored` (`e2ee-gemma-4-26b-a4b-uncensored-p`) — Uncensored Gemma 4 26B in E2EE TEE
- `E2EEQwen36_35B_A3B_Uncensored` (`e2ee-qwen3-6-35b-a3b-uncensored-p`) — Uncensored Qwen3.6 in E2EE TEE
- `E2EEGlm51` (`e2ee-glm-5-1`) — GLM 5.1 in E2EE TEE
- `E2EEQwen36_35B_A3B` (`e2ee-qwen3-6-35b-a3b`) — Qwen3.6 35B A3B in E2EE TEE
- `E2EEGemma4_31B` (`e2ee-gemma-4-31b`) — Google Gemma 4 31B in E2EE TEE

#### New Image Models
- `GrokImagineImageQuality` (`grok-imagine-image-quality`) — xAI high-quality image generation model
- `GptImage2` (`gpt-image-2`) — OpenAI GPT Image 2 latest image generation model
- `IdeogramV4` (`ideogram-v4`) — Ideogram V4 advanced image generation
- `KreaV2Large` (`krea-v2-large`) — Krea V2 Large image generation model
- `KreaV2Medium` (`krea-v2-medium`) — Krea V2 Medium image generation model

#### New Video Models
- `Wan27VideoToVideo` (`wan-2-7-video-to-video`) — Wan 2.7 video-to-video generation
- `Wan27UncensoredImageToVideo` (`wan-2-7-uncensored-image-to-video`) — Wan 2.7 uncensored image-to-video
- `HappyHorse10TextToVideo` (`happyhorse-1-0-text-to-video`) — HappyHorse 1.0 text-to-video
- `HappyHorse10ImageToVideo` (`happyhorse-1-0-image-to-video`) — HappyHorse 1.0 image-to-video
- `HappyHorse10ReferenceToVideo` (`happyhorse-1-0-reference-to-video`) — HappyHorse 1.0 reference-to-video
- `HappyHorse10VideoToVideo` (`happyhorse-1-0-video-to-video`) — HappyHorse 1.0 video-to-video
- `GrokImagineTextToVideoPrivate` (`grok-imagine-text-to-video-private`) — Grok Imagine private text-to-video
- `GrokImagineImageToVideoPrivate` (`grok-imagine-image-to-video-private`) — Grok Imagine private image-to-video
- `GrokImagineReferenceToVideoPrivate` (`grok-imagine-reference-to-video-private`) — Grok Imagine private reference-to-video
- `GrokImagineVideoToVideoPrivate` (`grok-imagine-video-to-video-private`) — Grok Imagine private video-to-video
- `GrokImagine15ImageToVideoPrivate` (`grok-imagine-1-5-image-to-video-private`) — Grok Imagine 1.5 private image-to-video
- `KlingV3_4KTextToVideo` (`kling-v3-4k-text-to-video`) — Kling V3 4K text-to-video
- `KlingV3_4KReferenceToVideo` (`kling-v3-4k-reference-to-video`) — Kling V3 4K reference-to-video
- `KlingO3_4KTextToVideo` (`kling-o3-4k-text-to-video`) — Kling O3 4K text-to-video
- `KlingO3_4KImageToVideo` (`kling-o3-4k-image-to-video`) — Kling O3 4K image-to-video
- `KlingO3_4KReferenceToVideo` (`kling-o3-4k-reference-to-video`) — Kling O3 4K reference-to-video
- `KlingO3StandardMotionControl` (`kling-o3-standard-motion-control`) — Kling O3 Standard motion control
- `KlingV3ProMotionControl` (`kling-v3-pro-motion-control`) — Kling V3 Pro motion control
- `KlingV3StandardMotionControl` (`kling-v3-standard-motion-control`) — Kling V3 Standard motion control
- `PixVerseC1TextToVideo` (`pixverse-c1-text-to-video`) — PixVerse C1 text-to-video
- `PixVerseC1ImageToVideo` (`pixverse-c1-image-to-video`) — PixVerse C1 image-to-video
- `PixVerseC1ReferenceToVideo` (`pixverse-c1-reference-to-video`) — PixVerse C1 reference-to-video
- `PixVerseC1Transition` (`pixverse-c1-transition`) — PixVerse C1 transition effects
- `RunwayGen45` (`runway-gen4-5`) — Runway Gen4.5 image-to-video
- `RunwayGen45Text` (`runway-gen4-5-text`) — Runway Gen4.5 Text text-to-video
- `RunwayGen4Turbo` (`runway-gen4-turbo`) — Runway Gen4 Turbo fast video generation
- `RunwayGen4Aleph` (`runway-gen4-aleph`) — Runway Gen4 Aleph advanced video generation

#### New Request Parameters
- `VeniceParameters.EnableE2ee` — Enable E2EE for E2EE-capable models (when combined with E2EE headers)
- `VeniceParameters.EnableXSearch` — Enable xAI native web + X/Twitter search for supported models (e.g. `grok-4-20`)
- `ChatCompletionRequest.PromptCacheRetention` — Control prompt cache retention duration (`"extended"`, `"24h"`)
- `ChatCompletionRequest.Verbosity` — Control text response verbosity (`"low"`, `"medium"`, `"high"`, `"auto"`)
- `ChatCompletionRequest.Metadata` — Request tracking metadata dictionary
- `QueueVideoRequest.EndImageUrl` — End frame image for transition models
- `QueueVideoRequest.AudioUrl` — Background music input (WAV/MP3, max 30s, 15MB)
- `QueueVideoRequest.VideoUrl` — Video input for video-to-video and upscale models
- `QueueVideoRequest.UpscaleFactor` — Upscale factor: 1 (quality), 2 (2× res), 4 (4× res)
- `QueueVideoRequest.ReferenceImageUrls` — Up to 9 reference images for character/style consistency
- `QueueVideoRequest.ReferenceVideoUrls` — Up to 3 reference video URLs
- `QueueVideoRequest.ReferenceAudioUrls` — Up to 3 reference audio URLs
- `QueueVideoRequest.SceneImageUrls` — Up to 4 scene reference images (referenced as @Image1…@Image4 in prompt)
- `EditImageRequest.Model` — Explicit model selection for image editing
- `EditImageRequest.AspectRatio` — Output aspect ratio (e.g. `"16:9"`)
- `EditImageRequest.Resolution` — Output resolution (e.g. `"1024x1024"`)
- `EditImageRequest.OutputFormat` — Output format (`"png"`, `"jpeg"`, `"webp"`)
- `EditImageRequest.SafeMode` — Safe mode filtering for edited images

#### New Classes
- `QuoteVideoRequest` — Dedicated request type for `QuoteVideoAsync` (separate from `QueueVideoRequest`)

### Changed
- `IVideoService.QuoteVideoAsync` now accepts `QuoteVideoRequest` instead of `QueueVideoRequest`
- `VideoService.QuoteVideoAsync` now accepts `QuoteVideoRequest` instead of `QueueVideoRequest`

### Fixed
- `GoogleGemma4_26B_A4B`: corrected model ID from `google.gemma-4-26b-a4b-it` → `google-gemma-4-26b-a4b-it`
- `GoogleGemma4_31B`: corrected model ID from `google.gemma-4-31b-it` → `google-gemma-4-31b-it`
- `AionLabs2_0`: corrected model ID from `aion-labs.aion-2-0` → `aion-labs-aion-2-0`

### Deprecated
- `TextModel.Grok41Fast` — Use `Grok4_3` instead
- `TextModel.Grok4_20Beta` — Use `Grok4_20` instead
- `TextModel.Grok4_20MultiAgentBeta` — Use `Grok4_20MultiAgent` instead
- `TextModel.MinimaxM21` — Use `MinimaxM3` instead
- `TextModel.E2EEQwen35_122B_A10B` — No longer available in the API
- `TextModel.E2EEGlm5` — Use `E2EEGlm51` instead
- `ImageModel.HiDream` — No longer available in the API; use `VeniceSD35` or another model
- `ImageModel.GrokImagineImagePro` — No longer available in the API; use `GrokImagineImageQuality` instead



### Added

#### New Text Models
- `ZAIGlm51` (`zai-org-glm-5-1`) — GLM 5.1 from Zhiyuan AI with enhanced reasoning and 200K context
- `ZAIGlm5Turbo` (`z-ai-glm-5-turbo`) — GLM 5 Turbo, fast inference model tuned for agent-driven coding
- `ZAIGlm5VTurbo` (`z-ai-glm-5v-turbo`) — GLM 5V Turbo, multimodal agent model supporting vision
- `GoogleGemma4_26B_A4B` (`google.gemma-4-26b-a4b-it`) — Google Gemma 4 26B MoE with vision and video input
- `GoogleGemma4_31B` (`google.gemma-4-31b-it`) — Google Gemma 4 31B dense model with frontier-level reasoning
- `ArceeTrinityLargeThinking` (`arcee-trinity-large-thinking`) — 398B sparse MoE reasoning model
- `Grok4_20Beta` (`grok-4-20-beta`) — xAI Grok 4.20 Beta with 2M-token context window
- `Grok4_20MultiAgentBeta` (`grok-4-20-multi-agent-beta`) — Grok 4.20 variant for collaborative multi-agent workflows
- `ClaudeOpus4_5` (`claude-opus-4-5`) — Anthropic Claude Opus 4.5 (corrected model ID)
- `ClaudeOpus46Fast` (`claude-opus-4-6-fast`) — Speed-optimized Claude Opus 4.6 with lower latency
- `ClaudeSonnet4_5` (`claude-sonnet-4-5`) — Anthropic Claude Sonnet 4.5 (corrected model ID)
- `Mercury2` (`mercury-2`) — Inception diffusion-based LLM delivering 1,000+ tokens/second
- `MistralSmall3_2_24B` (`mistral-small-3-2-24b-instruct`) — Mistral Small 3.2 24B
- `MistralSmall2603` (`mistral-small-2603`) — Mistral Small 4, 119B MoE with reasoning and vision
- `NvidiaNemotron3Nano30B` (`nvidia-nemotron-3-nano-30b-a3b`) — NVIDIA Nemotron 3 Nano 30B
- `NvidiaNemotronCascade2_30B` (`nvidia-nemotron-cascade-2-30b-a3b`) — NVIDIA Nemotron Cascade 2 30B
- `OpenAIGpt53Codex` (`openai-gpt-53-codex`) — GPT-5.3 Codex specialized coding model
- `OpenAIGpt54` (`openai-gpt-54`) — GPT-5.4 with 1M+ context window and adaptive reasoning
- `OpenAIGpt54Mini` (`openai-gpt-54-mini`) — GPT-5.4 Mini, efficient high-throughput variant
- `OpenAIGpt54Pro` (`openai-gpt-54-pro`) — GPT-5.4 Pro with enhanced reasoning
- `OpenAIGpt4o_Nov2024` (`openai-gpt-4o-2024-11-20`) — GPT-4o (2024-11-20)
- `OpenAIGpt4oMini_Jul2024` (`openai-gpt-4o-mini-2024-07-18`) — GPT-4o Mini (2024-07-18)
- `MinimaxM27` (`minimax-m27`) — MiniMax M2.7 with advanced multi-agent collaboration
- `Qwen35_9B` (`qwen3-5-9b`) — Qwen 3.5 9B dense model with 256K context
- `Qwen35_35B_A3B` (`qwen3-5-35b-a3b`) — Qwen 3.5 35B MoE, 3B active parameters
- `Qwen35_397B_A17B` (`qwen3-5-397b-a17b`) — Qwen 3.5 397B flagship MoE model
- `Qwen3_6Plus` (`qwen-3-6-plus`) — Qwen 3.6 Plus Uncensored, 1M context with multimodal support
- `Qwen3Coder480BTurbo` (`qwen3-coder-480b-a35b-instruct-turbo`) — Qwen 3 Coder 480B Turbo
- `VeniceUncensoredRolePlay` (`venice-uncensored-role-play`) — Venice Role Play Uncensored model
- `AionLabs2_0` (`aion-labs.aion-2-0`) — Aion 2.0, fine-tuned for immersive roleplaying
- E2EE TEE models (Trusted Execution Environment variants): `E2EEVeniceUncensored24B`, `E2EEGemma3_27B`, `E2EEGlm47`, `E2EEGlm47Flash`, `E2EEGlm5`, `E2EEGptOss20B`, `E2EEGptOss120B`, `E2EEQwen25_7B`, `E2EEQwen3_30B_A3B`, `E2EEQwen3VL_30B_A3B`, `E2EEQwen35_122B_A10B`

#### New Image Models
- `BriaBgRemover` (`bria-bg-remover`) — Bria Background Remover (replaces `bg-remover`)
- `HunyuanImageV3` (`hunyuan-image-v3`) — Hunyuan Image V3 from Tencent
- `NanoBanana2` (`nano-banana-2`) — Nano Banana 2 image generation
- `LustifyV8` (`lustify-v8`) — Updated Lustify model
- `SeedreamV5Lite` (`seedream-v5-lite`) — SeedreamV5 Lite image generation
- `QwenImage2` (`qwen-image-2`) — Qwen Image 2 from Alibaba
- `QwenImage2Pro` (`qwen-image-2-pro`) — Qwen Image 2 Pro premium variant
- `GrokImagineImage` (`grok-imagine-image`) — xAI Grok Imagine image generation
- `GrokImagineImagePro` (`grok-imagine-image-pro`) — xAI Grok Imagine Pro
- `Wan27TextToImage` (`wan-2-7-text-to-image`) — Wan 2.7 text-to-image
- `Wan27ProTextToImage` (`wan-2-7-pro-text-to-image`) — Wan 2.7 Pro text-to-image

#### New Video Models
- `KlingV3ProTextToVideo`, `KlingV3ProImageToVideo` — Kling V3 Pro
- `KlingV3StandardTextToVideo`, `KlingV3StandardImageToVideo` — Kling V3 Standard
- `KlingO3StandardTextToVideo`, `KlingO3StandardImageToVideo`, `KlingO3StandardReferenceToVideo` — Kling O3 Standard
- `KlingO3ProReferenceToVideo` — Kling O3 Pro reference-to-video
- `Ltx2V23FastImageToVideo`, `Ltx2V23FastTextToVideo`, `Ltx2V23FullImageToVideo`, `Ltx2V23FullTextToVideo` — LTX Video 2.0 V2.3
- `Seedance15ProImageToVideo`, `Seedance15ProTextToVideo` — Seedance 1.5 Pro
- `Seedance20ImageToVideo`, `Seedance20TextToVideo`, `Seedance20ReferenceToVideo` — Seedance 2.0
- `Seedance20FastImageToVideo`, `Seedance20FastTextToVideo`, `Seedance20FastReferenceToVideo` — Seedance 2.0 Fast
- `GrokImagineImageToVideo`, `GrokImagineTextToVideo`, `GrokImagineReferenceToVideo` — Grok Imagine video
- `TopazVideoUpscale` (`topaz-video-upscale`) — Topaz Video Upscale tool
- `Wan27ImageToVideo`, `Wan27TextToVideo`, `Wan27ReferenceToVideo` — Wan 2.7 video generation

### Deprecated
- `VeniceUncensored` (`venice-uncensored`) — Being removed by Venice AI on 2026-04-15. Use `VeniceUncensoredRolePlay` instead.
- `KimiK2Thinking` (`kimi-k2-thinking`) — Being removed by Venice AI on 2026-05-06. Use `KimiK25` instead.
- `ClaudeOpus45` (`claude-opus-45`) — Incorrect model ID. Use `ClaudeOpus4_5` (`claude-opus-4-5`) instead.
- `ClaudeSonnet45` (`claude-sonnet-45`) — Incorrect model ID. Use `ClaudeSonnet4_5` (`claude-sonnet-4-5`) instead.
- `VeniceSmall` (`qwen3-4b`) — Model no longer available. Use `Llama32_3B` or similar instead.
- `VeniceMedium` (`mistral-31-24b`) — Model no longer available. Use `MistralSmall3_2_24B` or `GoogleGemma3_27B` instead.
- `Gemini3ProPreview` (`gemini-3-pro-preview`) — Model no longer available. Use `Gemini31ProPreview` instead.
- `GrokCodeFast1` (`grok-code-fast-1`) — Model no longer available. Use `Grok41Fast` instead.
- `BgRemover` (`bg-remover`) — Replaced by `BriaBgRemover` (`bria-bg-remover`).

---

## [2.0.0] - 2026-02-26

### Initial Public Release

The Venice AI .NET SDK — a comprehensive .NET client library for the [Venice AI API](https://docs.venice.ai).

#### Features
- **Chat Completions** — Text generation with streaming support, vision (image understanding), function calling, and reasoning configuration
- **Image Generation** — Create, upscale, and edit images with multiple models and style options
- **Video Generation** — Queue-based video generation workflow with 30+ models (Wan, LTX, Kling, Veo, Sora families)
- **Text-to-Speech** — Convert text to natural-sounding speech with multiple voices and streaming audio
- **Embeddings** — Generate text embeddings for semantic search and analysis
- **Model Management** — List models with type filtering, get traits, and compatibility mappings
- **Billing** — Track API usage and costs
- **Characters** — Access Venice AI character definitions
- **Venice Parameters** — Web search, web citations, web scraping, thinking control, and prompt caching

#### SDK Capabilities
- Full async/await support throughout
- Real-time streaming for chat, audio, and other responses
- Strongly-typed enums for all models (text, image, video, TTS, embedding)
- Built-in dependency injection support with complete HttpClient isolation
- Comprehensive error handling with `VeniceAIException`
- .NET 10.0 target framework
- NuGet package with source link and symbol packages
- **Venice Parameters**: Access to Venice-specific features

### Technical Details
- .NET 8.0 target framework
- Full async/await support
- Comprehensive error handling
- Built-in retry logic with exponential backoff
- Structured logging with Microsoft.Extensions.Logging
- Dependency injection with Microsoft.Extensions.DependencyInjection
- JSON serialization with System.Text.Json
- HTTP client factory integration
- Configuration binding with IOptions pattern
- Comprehensive test coverage with xUnit, FluentAssertions, and Moq

### Models and Endpoints
- `/chat/completions` - Chat completions with streaming
- `/image/generate` - Image generation
- `/images/generations` - OpenAI-compatible image generation
- `/image/upscale` - Image upscaling and enhancement
- `/image/edit` - Image editing
- `/image/styles` - Available image styles
- `/embeddings` - Text embeddings
- `/audio/speech` - Text-to-speech conversion
- `/models` - Model listing and information
- `/models/traits` - Model traits mapping
- `/models/compatibility_mapping` - Model compatibility
- `/billing/usage` - Billing usage tracking

### Supported Models
- **Text Models**: llama-3.3-70b, llama-3.2-11b-vision, and more
- **Image Models**: hidream, stable-diffusion-3.5, flux-dev, and more
- **Embedding Models**: text-embedding-bge-m3
- **Audio Models**: tts-kokoro with 50+ voices
- **Vision Models**: Support for image understanding

### Documentation
- Comprehensive README with usage examples
- API reference documentation
- Sample applications
- Integration test examples
- Configuration guide
- Error handling best practices
