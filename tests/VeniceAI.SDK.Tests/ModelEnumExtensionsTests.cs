using System.ComponentModel;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using VeniceAI.SDK.Extensions;
using VeniceAI.SDK.Models.Chat;
using VeniceAI.SDK.Models.Common;
using VeniceAI.SDK.Models.Images;
using Xunit;

namespace VeniceAI.SDK.Tests;

/// <summary>
/// Tests for ModelEnumExtensions covering ToModelString, Parse*, TryParse*, and JSON roundtrips.
/// Specifically targets regressions from the 2.1.0 update:
///  - Corrected model IDs (claude-opus-4-5, claude-sonnet-4-5)
///  - New text / image / video models
///  - Backward-compat of still-existing obsolete enum values
///  - Unknown model ID error handling
/// </summary>
public class ModelEnumExtensionsTests
{
    // -------------------------------------------------------------------------
    // ToModelString — spot-checks a representative spread
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(TextModel.ClaudeOpus4_5, "claude-opus-4-5")]
    [InlineData(TextModel.ClaudeOpus46, "claude-opus-4-6")]
    [InlineData(TextModel.ClaudeOpus46Fast, "claude-opus-4-6-fast")]
    [InlineData(TextModel.ClaudeSonnet4_5, "claude-sonnet-4-5")]
    [InlineData(TextModel.ClaudeSonnet46, "claude-sonnet-4-6")]
    [InlineData(TextModel.Grok4_20Beta, "grok-4-20-beta")]
    [InlineData(TextModel.Grok4_20MultiAgentBeta, "grok-4-20-multi-agent-beta")]
    [InlineData(TextModel.MistralSmall3_2_24B, "mistral-small-3-2-24b-instruct")]
    [InlineData(TextModel.MistralSmall2603, "mistral-small-2603")]
    [InlineData(TextModel.OpenAIGpt54, "openai-gpt-54")]
    [InlineData(TextModel.OpenAIGpt54Mini, "openai-gpt-54-mini")]
    [InlineData(TextModel.OpenAIGpt54Pro, "openai-gpt-54-pro")]
    [InlineData(TextModel.OpenAIGpt53Codex, "openai-gpt-53-codex")]
    [InlineData(TextModel.OpenAIGpt4o_Nov2024, "openai-gpt-4o-2024-11-20")]
    [InlineData(TextModel.OpenAIGpt4oMini_Jul2024, "openai-gpt-4o-mini-2024-07-18")]
    [InlineData(TextModel.Qwen3_6Plus, "qwen-3-6-plus")]
    [InlineData(TextModel.Qwen35_9B, "qwen3-5-9b")]
    [InlineData(TextModel.Qwen35_35B_A3B, "qwen3-5-35b-a3b")]
    [InlineData(TextModel.Qwen35_397B_A17B, "qwen3-5-397b-a17b")]
    [InlineData(TextModel.Qwen3Coder480BTurbo, "qwen3-coder-480b-a35b-instruct-turbo")]
    [InlineData(TextModel.VeniceUncensoredRolePlay, "venice-uncensored-role-play")]
    [InlineData(TextModel.AionLabs2_0, "aion-labs-aion-2-0")]
    [InlineData(TextModel.Glm51, "zai-org-glm-5-1")]
    [InlineData(TextModel.ZAIGlm5Turbo, "z-ai-glm-5-turbo")]
    [InlineData(TextModel.ZAIGlm5VTurbo, "z-ai-glm-5v-turbo")]
    [InlineData(TextModel.GoogleGemma4_26B_A4B, "google-gemma-4-26b-a4b-it")]
    [InlineData(TextModel.GoogleGemma4_31B, "google-gemma-4-31b-it")]
    [InlineData(TextModel.Mercury2, "mercury-2")]
    [InlineData(TextModel.MinimaxM27, "minimax-m27")]
    [InlineData(TextModel.NvidiaNemotron3Nano30B, "nvidia-nemotron-3-nano-30b-a3b")]
    [InlineData(TextModel.NvidiaNemotronCascade2_30B, "nvidia-nemotron-cascade-2-30b-a3b")]
    [InlineData(TextModel.E2EEVeniceUncensored24B, "e2ee-venice-uncensored-24b-p")]
    [InlineData(TextModel.E2EEGlm5, "e2ee-glm-5")]
    [InlineData(TextModel.E2EEGptOss120B, "e2ee-gpt-oss-120b-p")]
    [InlineData(TextModel.E2EEQwen35_122B_A10B, "e2ee-qwen3-5-122b-a10b")]
    public void TextModel_ToModelString_ReturnsExpectedId(TextModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(ImageModel.BriaBgRemover, "bria-bg-remover")]
    [InlineData(ImageModel.HunyuanImageV3, "hunyuan-image-v3")]
    [InlineData(ImageModel.NanoBanana2, "nano-banana-2")]
    [InlineData(ImageModel.LustifyV8, "lustify-v8")]
    [InlineData(ImageModel.SeedreamV5Lite, "seedream-v5-lite")]
    [InlineData(ImageModel.QwenImage2, "qwen-image-2")]
    [InlineData(ImageModel.QwenImage2Pro, "qwen-image-2-pro")]
    [InlineData(ImageModel.GrokImagineImage, "grok-imagine-image")]
    [InlineData(ImageModel.GrokImagineImagePro, "grok-imagine-image-pro")]
    [InlineData(ImageModel.Wan27TextToImage, "wan-2-7-text-to-image")]
    [InlineData(ImageModel.Wan27ProTextToImage, "wan-2-7-pro-text-to-image")]
    public void ImageModel_ToModelString_ReturnsExpectedId(ImageModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(VideoModel.KlingV3ProTextToVideo, "kling-v3-pro-text-to-video")]
    [InlineData(VideoModel.KlingV3ProImageToVideo, "kling-v3-pro-image-to-video")]
    [InlineData(VideoModel.KlingO3StandardTextToVideo, "kling-o3-standard-text-to-video")]
    [InlineData(VideoModel.KlingO3StandardReferenceToVideo, "kling-o3-standard-reference-to-video")]
    [InlineData(VideoModel.Ltx2V23FastTextToVideo, "ltx-2-v2-3-fast-text-to-video")]
    [InlineData(VideoModel.Ltx2V23FullImageToVideo, "ltx-2-v2-3-full-image-to-video")]
    [InlineData(VideoModel.Seedance15ProTextToVideo, "seedance-1-5-pro-text-to-video")]
    [InlineData(VideoModel.Seedance20ImageToVideo, "seedance-2-0-image-to-video")]
    [InlineData(VideoModel.Seedance20FastReferenceToVideo, "seedance-2-0-fast-reference-to-video")]
    [InlineData(VideoModel.GrokImagineTextToVideo, "grok-imagine-text-to-video")]
    [InlineData(VideoModel.GrokImagineReferenceToVideo, "grok-imagine-reference-to-video")]
    [InlineData(VideoModel.TopazVideoUpscale, "topaz-video-upscale")]
    [InlineData(VideoModel.Wan27ImageToVideo, "wan-2-7-image-to-video")]
    [InlineData(VideoModel.Wan27ReferenceToVideo, "wan-2-7-reference-to-video")]
    [InlineData(VideoModel.Seedance20EnhancedTextToVideo, "seedance-2-0-enhanced-text-to-video")]
    [InlineData(VideoModel.Seedance20EnhancedReferenceToVideo, "seedance-2-0-enhanced-reference-to-video")]
    [InlineData(VideoModel.Wan27UncensoredTextToVideo, "wan-2-7-uncensored-text-to-video")]
    public void VideoModel_ToModelString_ReturnsExpectedId(VideoModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(TextModel.ClaudeFable5, "claude-fable-5")]
    [InlineData(TextModel.KimiK27Code, "kimi-k2-7-code")]
    [InlineData(TextModel.MinimaxM3Preview, "minimax-m3-preview")]
    [InlineData(TextModel.NvidiaNemotron3Ultra550B, "nvidia-nemotron-3-ultra-550b-a55b")]
    [InlineData(TextModel.TencentHy3Preview, "tencent-hy3-preview")]
    [InlineData(TextModel.XiaomiMimoV25, "xiaomi-mimo-v2-5")]
    public void TextModel_New2_3_ReturnsExpectedId(TextModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    // -------------------------------------------------------------------------
    // Corrected IDs — the most important regression guard after the 2.1.0 fix
    // -------------------------------------------------------------------------

    [Fact]
    public void ClaudeOpus4_5_HasCorrectModelId()
    {
        // The old enum 'ClaudeOpus45' used 'claude-opus-45' (wrong).
        // The new 'ClaudeOpus4_5' must use the real API ID.
        Assert.Equal("claude-opus-4-5", TextModel.ClaudeOpus4_5.ToModelString());
    }

    [Fact]
    public void ClaudeSonnet4_5_HasCorrectModelId()
    {
        // The old enum 'ClaudeSonnet45' used 'claude-sonnet-45' (wrong).
        Assert.Equal("claude-sonnet-4-5", TextModel.ClaudeSonnet4_5.ToModelString());
    }

    [Fact]
    public void ClaudeOpus4_5_SerializesToCorrectJson()
    {
        var request = new ChatCompletionRequest { Model = TextModel.ClaudeOpus4_5 };
        var json = JsonSerializer.Serialize(request);
        Assert.Contains("\"model\":\"claude-opus-4-5\"", json);
        Assert.DoesNotContain("claude-opus-45", json);
    }

    [Fact]
    public void ClaudeSonnet4_5_SerializesToCorrectJson()
    {
        var request = new ChatCompletionRequest { Model = TextModel.ClaudeSonnet4_5 };
        var json = JsonSerializer.Serialize(request);
        Assert.Contains("\"model\":\"claude-sonnet-4-5\"", json);
        Assert.DoesNotContain("claude-sonnet-45", json);
    }

    // -------------------------------------------------------------------------
    // Parse roundtrips — API response → enum → API string
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData("claude-opus-4-5", TextModel.ClaudeOpus4_5)]
    [InlineData("claude-opus-4-6", TextModel.ClaudeOpus46)]
    [InlineData("claude-sonnet-4-5", TextModel.ClaudeSonnet4_5)]
    [InlineData("claude-sonnet-4-6", TextModel.ClaudeSonnet46)]
    [InlineData("grok-4-20-beta", TextModel.Grok4_20Beta)]
    [InlineData("openai-gpt-54", TextModel.OpenAIGpt54)]
    [InlineData("qwen-3-6-plus", TextModel.Qwen3_6Plus)]
    [InlineData("venice-uncensored-role-play", TextModel.VeniceUncensoredRolePlay)]
    [InlineData("aion-labs-aion-2-0", TextModel.AionLabs2_0)]
    [InlineData("zai-org-glm-5-1", TextModel.Glm51)]
    [InlineData("google-gemma-4-26b-a4b-it", TextModel.GoogleGemma4_26B_A4B)]
    [InlineData("e2ee-glm-5", TextModel.E2EEGlm5)]
    public void ParseTextModel_WithNewModelId_ReturnsCorrectEnum(string modelId, TextModel expected)
    {
        Assert.Equal(expected, ModelEnumExtensions.ParseTextModel(modelId));
    }

    [Theory]
    [InlineData("bria-bg-remover", ImageModel.BriaBgRemover)]
    [InlineData("hunyuan-image-v3", ImageModel.HunyuanImageV3)]
    [InlineData("qwen-image-2", ImageModel.QwenImage2)]
    [InlineData("grok-imagine-image", ImageModel.GrokImagineImage)]
    [InlineData("wan-2-7-text-to-image", ImageModel.Wan27TextToImage)]
    public void ParseImageModel_WithNewModelId_ReturnsCorrectEnum(string modelId, ImageModel expected)
    {
        Assert.Equal(expected, ModelEnumExtensions.ParseImageModel(modelId));
    }

    [Theory]
    [InlineData("kling-v3-pro-text-to-video", VideoModel.KlingV3ProTextToVideo)]
    [InlineData("seedance-2-0-text-to-video", VideoModel.Seedance20TextToVideo)]
    [InlineData("seedance-2-0-fast-reference-to-video", VideoModel.Seedance20FastReferenceToVideo)]
    [InlineData("grok-imagine-reference-to-video", VideoModel.GrokImagineReferenceToVideo)]
    [InlineData("topaz-video-upscale", VideoModel.TopazVideoUpscale)]
    [InlineData("wan-2-7-reference-to-video", VideoModel.Wan27ReferenceToVideo)]
    [InlineData("seedance-2-0-enhanced-text-to-video", VideoModel.Seedance20EnhancedTextToVideo)]
    [InlineData("seedance-2-0-enhanced-reference-to-video", VideoModel.Seedance20EnhancedReferenceToVideo)]
    [InlineData("wan-2-7-uncensored-text-to-video", VideoModel.Wan27UncensoredTextToVideo)]
    public void ParseVideoModel_WithNewModelId_ReturnsCorrectEnum(string modelId, VideoModel expected)
    {
        Assert.Equal(expected, ModelEnumExtensions.ParseVideoModel(modelId));
    }

    [Theory]
    [InlineData("claude-fable-5", TextModel.ClaudeFable5)]
    [InlineData("kimi-k2-7-code", TextModel.KimiK27Code)]
    [InlineData("minimax-m3-preview", TextModel.MinimaxM3Preview)]
    [InlineData("nvidia-nemotron-3-ultra-550b-a55b", TextModel.NvidiaNemotron3Ultra550B)]
    [InlineData("tencent-hy3-preview", TextModel.TencentHy3Preview)]
    [InlineData("xiaomi-mimo-v2-5", TextModel.XiaomiMimoV25)]
    public void ParseTextModel_New2_3_ReturnsCorrectEnum(string modelId, TextModel expected)
    {
        Assert.Equal(expected, ModelEnumExtensions.ParseTextModel(modelId));
    }

    // -------------------------------------------------------------------------
    // JSON deserialization from API responses (new model IDs)
    // -------------------------------------------------------------------------

    [Fact]
    public void ChatCompletionRequest_DeserializesClaudeOpus4_5Correctly()
    {
        var json = "{\"model\":\"claude-opus-4-5\",\"messages\":[]}";
        var request = JsonSerializer.Deserialize<ChatCompletionRequest>(json);
        Assert.NotNull(request);
        Assert.Equal(TextModel.ClaudeOpus4_5, request.Model);
    }

    [Fact]
    public void ChatCompletionRequest_DeserializesGpt54Correctly()
    {
        var json = "{\"model\":\"openai-gpt-54\",\"messages\":[]}";
        var request = JsonSerializer.Deserialize<ChatCompletionRequest>(json);
        Assert.NotNull(request);
        Assert.Equal(TextModel.OpenAIGpt54, request.Model);
    }

    [Fact]
    public void GenerateImageRequest_DeserializesBriaBgRemoverCorrectly()
    {
        var json = "{\"model\":\"bria-bg-remover\",\"prompt\":\"\"}";
        var request = JsonSerializer.Deserialize<GenerateImageRequest>(json);
        Assert.NotNull(request);
        Assert.Equal(ImageModel.BriaBgRemover, request.Model);
    }

    // -------------------------------------------------------------------------
    // Backward compatibility — obsolete enum values still serialise correctly
    // -------------------------------------------------------------------------

#pragma warning disable CS0618 // Testing that obsolete values still serialize (backward compat)

    [Fact]
    public void ObsoleteClaudeOpus45_StillSerializesToOldId()
    {
        // Consumers who haven't migrated yet must not silently get a wrong model.
        Assert.Equal("claude-opus-45", TextModel.ClaudeOpus45.ToModelString());
    }

    [Fact]
    public void ObsoleteClaudeSonnet45_StillSerializesToOldId()
    {
        Assert.Equal("claude-sonnet-45", TextModel.ClaudeSonnet45.ToModelString());
    }

    [Fact]
    public void ObsoleteVeniceUncensored_StillSerializesToOldId()
    {
        Assert.Equal("venice-uncensored", TextModel.VeniceUncensored.ToModelString());
    }

    [Fact]
    public void ObsoleteBgRemover_StillSerializesToOldId()
    {
        Assert.Equal("bg-remover", ImageModel.BgRemover.ToModelString());
    }

#pragma warning restore CS0618

    // -------------------------------------------------------------------------
    // Unknown model ID — must throw, not silently return a default
    // -------------------------------------------------------------------------

    [Fact]
    public void ParseTextModel_WithUnknownId_ThrowsVeniceAIException()
    {
        var ex = Assert.Throws<VeniceAIException>(
            () => ModelEnumExtensions.ParseTextModel("does-not-exist-model"));
        Assert.Contains("does-not-exist-model", ex.Message);
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ParseImageModel_WithUnknownId_ThrowsVeniceAIException()
    {
        var ex = Assert.Throws<VeniceAIException>(
            () => ModelEnumExtensions.ParseImageModel("does-not-exist-model"));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ParseVideoModel_WithUnknownId_ThrowsVeniceAIException()
    {
        var ex = Assert.Throws<VeniceAIException>(
            () => ModelEnumExtensions.ParseVideoModel("does-not-exist-model"));
        Assert.Equal(400, ex.StatusCode);
    }

    [Fact]
    public void ParseTextModel_WithEmptyString_ThrowsVeniceAIException()
    {
        var ex = Assert.Throws<VeniceAIException>(
            () => ModelEnumExtensions.ParseTextModel(string.Empty));
        Assert.Equal(400, ex.StatusCode);
    }

    // -------------------------------------------------------------------------
    // TryParse — returns false for unknown, true + correct value for known
    // -------------------------------------------------------------------------

    [Fact]
    public void TryParseTextModel_WithNewModelId_ReturnsTrueAndCorrectEnum()
    {
        var success = ModelEnumExtensions.TryParseTextModel("claude-opus-4-5", out var model);
        Assert.True(success);
        Assert.Equal(TextModel.ClaudeOpus4_5, model);
    }

    [Fact]
    public void TryParseTextModel_WithUnknownId_ReturnsFalse()
    {
        var success = ModelEnumExtensions.TryParseTextModel("totally-unknown-model", out _);
        Assert.False(success);
    }

    [Fact]
    public void TryParseVideoModel_WithNewModelId_ReturnsTrueAndCorrectEnum()
    {
        var success = ModelEnumExtensions.TryParseVideoModel("seedance-2-0-text-to-video", out var model);
        Assert.True(success);
        Assert.Equal(VideoModel.Seedance20TextToVideo, model);
    }

    // -------------------------------------------------------------------------
    // New models added in this update (text / image / video / music / asr)
    // -------------------------------------------------------------------------

    [Theory]
    [InlineData(TextModel.Gemini36Flash, "gemini-3-6-flash")]
    [InlineData(TextModel.Gemini37Flash, "gemini-3-7-flash")]
    [InlineData(TextModel.Gemini35FlashLite, "gemini-3-5-flash-lite")]
    [InlineData(TextModel.ClaudeOpus5, "claude-opus-5")]
    [InlineData(TextModel.ClaudeOpus5Fast, "claude-opus-5-fast")]
    [InlineData(TextModel.ClaudeSonnet5, "claude-sonnet-5")]
    [InlineData(TextModel.Grok4_5, "grok-4-5")]
    [InlineData(TextModel.Grok4_6, "grok-4-6")]
    [InlineData(TextModel.KimiK3, "kimi-k3")]
    [InlineData(TextModel.KimiK3FastApi, "kimi-k3-fast-api")]
    [InlineData(TextModel.OpenAIGpt56Luna, "openai-gpt-56-luna")]
    [InlineData(TextModel.OpenAIGpt56Sol, "openai-gpt-56-sol")]
    [InlineData(TextModel.OpenAIGpt56Terra, "openai-gpt-56-terra")]
    [InlineData(TextModel.Qwen38Max, "qwen-3-8-max")]
    [InlineData(TextModel.Qwen38_27B, "qwen-3-8-27b")]
    [InlineData(TextModel.Qwen36_35B_A3B, "qwen3-6-35b-a3b")]
    [InlineData(TextModel.Glm52, "zai-org-glm-5-2")]
    [InlineData(TextModel.ZAIGlm53, "z-ai-glm-5-3")]
    [InlineData(TextModel.DeepSeekV4Flash0731, "deepseek-v4-flash-0731")]
    [InlineData(TextModel.DeepSeekV4Pro0813, "deepseek-v4-pro-0813")]
    [InlineData(TextModel.E2EEDeepSeekV4Flash, "e2ee-deepseek-v4-flash")]
    [InlineData(TextModel.E2EEGlm52, "e2ee-glm-5-2-p")]
    [InlineData(TextModel.AionLabs3_0, "aion-labs-aion-3-0")]
    [InlineData(TextModel.Inkling, "inkling")]
    [InlineData(TextModel.Seed21Turbo, "seed-2-1-turbo")]
    [InlineData(TextModel.StealthOxAlpha, "stealth-ox-alpha")]
    public void TextModel_NewModels_ToModelString_ReturnsExpectedId(TextModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(ImageModel.GrokImagineImage2_0, "grok-imagine-image-2-0")]
    [InlineData(ImageModel.Krea2Turbo, "krea-2-turbo")]
    [InlineData(ImageModel.LumaUni1, "luma-uni-1")]
    [InlineData(ImageModel.LumaUni1Max, "luma-uni-1-max")]
    [InlineData(ImageModel.NanoBanana2Lite, "nano-banana-2-lite")]
    [InlineData(ImageModel.QwenImage3, "qwen-image-3")]
    [InlineData(ImageModel.QwenImage3Pro, "qwen-image-3-pro")]
    [InlineData(ImageModel.SeedreamV5Pro, "seedream-v5-pro")]
    public void ImageModel_NewModels_ToModelString_ReturnsExpectedId(ImageModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(VideoModel.Flux3TextToVideo, "flux-3-text-to-video")]
    [InlineData(VideoModel.GeminiOmniFlashTextToVideo, "gemini-omni-flash-text-to-video")]
    [InlineData(VideoModel.KlingV3TurboProTextToVideo, "kling-v3-turbo-pro-text-to-video")]
    [InlineData(VideoModel.Wan30TextToVideo, "wan-3-0-text-to-video")]
    [InlineData(VideoModel.Wan30PrimeTextToVideo, "wan-3-0-prime-text-to-video")]
    [InlineData(VideoModel.Ltx2_5FastTextToVideo, "ltx-2-5-fast-text-to-video")]
    [InlineData(VideoModel.MinimaxH3TextToVideo, "minimax-h3-text-to-video")]
    [InlineData(VideoModel.Seedance20TextToVideoBasic, "seedance-2-0-text-to-video-basic")]
    [InlineData(VideoModel.Seedance25TextToVideoBasic, "seedance-2-5-text-to-video-basic")]
    [InlineData(VideoModel.HappyHorse11TextToVideo, "happyhorse-1-1-text-to-video")]
    [InlineData(VideoModel.Wan22EnhancedImageToVideo, "wan-2-2-enhanced-image-to-video")]
    public void VideoModel_NewModels_ToModelString_ReturnsExpectedId(VideoModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(MusicModel.ElevenlabsMusic, "elevenlabs-music")]
    [InlineData(MusicModel.MinimaxMusicV26, "minimax-music-v26")]
    [InlineData(MusicModel.AceStep15, "ace-step-15")]
    [InlineData(MusicModel.Lyria3Pro, "lyria-3-pro")]
    [InlineData(MusicModel.SoniloV11Music, "sonilo-v1-1-music")]
    public void MusicModel_ToModelString_ReturnsExpectedId(MusicModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Theory]
    [InlineData(AsrModel.WhisperLargeV3, "openai/whisper-large-v3")]
    [InlineData(AsrModel.ParakeetTdt06bV3, "nvidia/parakeet-tdt-0.6b-v3")]
    [InlineData(AsrModel.ScribeV2, "elevenlabs/scribe-v2")]
    [InlineData(AsrModel.SttXaiV1, "stt-xai-v1")]
    public void AsrModel_ToModelString_ReturnsExpectedId(AsrModel model, string expectedId)
    {
        Assert.Equal(expectedId, model.ToModelString());
    }

    [Fact]
    public void LiveCatalog_NewIds_RoundTripThroughTypedParsers()
    {
        AssertModelRoundTrip("gemini-4-carbon", TextModel.Gemini4Carbon,
            ModelEnumExtensions.ParseTextModel, value => value.ToModelString());
        AssertModelRoundTrip("nano-banana-3", ImageModel.NanoBanana3,
            ModelEnumExtensions.ParseImageModel, value => value.ToModelString());
        AssertModelRoundTrip("minimax-h3-chili-reference-to-video", VideoModel.MinimaxH3ChiliReferenceToVideo,
            ModelEnumExtensions.ParseVideoModel, value => value.ToModelString());
        AssertModelRoundTrip("nano-banana-3-edit", InpaintModel.NanoBanana3Edit,
            ModelEnumExtensions.ParseInpaintModel, value => value.ToModelString());
        AssertModelRoundTrip("elevenlabs-music-v2", MusicModel.ElevenlabsMusicV2,
            ModelEnumExtensions.ParseMusicModel, value => value.ToModelString());
        Assert.Equal("decision", ModelType.Decision.ToModelString());
    }

    [Fact]
    public void LiveCatalog_AllExistingTypedCategories_MapAndRoundTripExactly()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(FindModelCatalogPath()));
        var catalog = document.RootElement.GetProperty("data");
        var typeCounts = catalog.EnumerateArray()
            .GroupBy(model => model.GetProperty("type").GetString()!)
            .ToDictionary(group => group.Key, group => group.Count());

        Assert.Equal(463, catalog.GetArrayLength());
        Assert.Equal(2, typeCounts["decision"]);
        Assert.Equal(461, catalog.GetArrayLength() - typeCounts["decision"]);

        AssertCatalogCategory(catalog, "text", 141,
            ModelEnumExtensions.ParseTextModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "image", 54,
            ModelEnumExtensions.ParseImageModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "video", 182,
            ModelEnumExtensions.ParseVideoModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "embedding", 9,
            ModelEnumExtensions.ParseEmbeddingModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "tts", 11,
            ModelEnumExtensions.ParseTextToSpeechModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "upscale", 1,
            ModelEnumExtensions.ParseUpscaleModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "inpaint", 39,
            ModelEnumExtensions.ParseInpaintModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "music", 19,
            ModelEnumExtensions.ParseMusicModel, value => value.ToModelString());
        AssertCatalogCategory(catalog, "asr", 5,
            ModelEnumExtensions.ParseAsrModel, value => value.ToModelString());
    }

    [Fact]
    public void ExistingIdsAbsentFromLiveCatalog_AreObsoleteExceptDocumentedAlias()
    {
        using var document = JsonDocument.Parse(File.ReadAllText(FindModelCatalogPath()));
        var catalog = document.RootElement.GetProperty("data");

        AssertRetirementPolicy<TextModel>(catalog, "text", 68, "zai-org-glm-5-1");
        AssertRetirementPolicy<ImageModel>(catalog, "image", 11);
        AssertRetirementPolicy<VideoModel>(catalog, "video", 37);
        AssertRetirementPolicy<EmbeddingModel>(catalog, "embedding", 0);
        AssertRetirementPolicy<TextToSpeechModel>(catalog, "tts", 0);
        AssertRetirementPolicy<UpscaleModel>(catalog, "upscale", 0);
        AssertRetirementPolicy<InpaintModel>(catalog, "inpaint", 3);
        AssertRetirementPolicy<MusicModel>(catalog, "music", 0);
        AssertRetirementPolicy<AsrModel>(catalog, "asr", 0);

        Assert.Null(GetEnumField(TextModel.Glm51).GetCustomAttribute<ObsoleteAttribute>());
        Assert.Equal("zai-org-glm-5-1", TextModel.Glm51.ToModelString());
    }

    [Fact]
    public void OriginalModelEnumOrdinals_ArePreserved()
    {
        AssertOrdinalFingerprint<ModelType>(12, "AFB8ED3FB20B23E02FD9772E66D03301D63C3EBE8EDECCE8F082F0CBBAD12140");
        AssertOrdinalFingerprint<TextModel>(167, "6B87318C262D955BEB1D259B39BD39DE369CDBC0EFD2A90401863B90EC1C5964");
        AssertOrdinalFingerprint<ImageModel>(48, "E67ED036998EE235F40CC652A10E4F7CE8EE01B0E92CE5F07884D0460E360AFC");
        AssertOrdinalFingerprint<VideoModel>(163, "C1F600AC5E3E7494FF4893B55B942E43FAE09BB7F4CF226E261DA9C542ADA75E");
        AssertOrdinalFingerprint<EmbeddingModel>(9, "236BB9E93042825121ADE778A1FFADF963ADA84D42253B728E94ADFEE6E66B69");
        AssertOrdinalFingerprint<TextToSpeechModel>(11, "BFDBDE3D14C9FEFE8C43161137070A406D184C24DD7B72607ABC9EFCD080E432");
        AssertOrdinalFingerprint<UpscaleModel>(1, "99B2C228AC1B46DA8145D4D4CE4C466DE2FB08D6D354B87D3FE245969CC6AEAD");
        AssertOrdinalFingerprint<InpaintModel>(22, "FEEB26711EF2D3695E66E7C80306CF76701F1654A476A6BC01DC7DFAB6FDA6B9");
        AssertOrdinalFingerprint<MusicModel>(14, "2E001BDBCCA4EFD56437E90FA8D015D336D51F17A10AEA828B7CDFE82701E2BD");
        AssertOrdinalFingerprint<AsrModel>(5, "E6ADC246F9096EB7CA983FE1759C7EF783F2DBCB31E54E95BF6F5C41027E7387");

        Assert.Equal(12, (int)ModelType.Decision);
        Assert.Equal(167, (int)TextModel.Gemini4Carbon);
        Assert.Equal(48, (int)ImageModel.SeedreamV5_5);
        Assert.Equal(163, (int)VideoModel.Seedance25EditVideoBasic);
        Assert.Equal(22, (int)InpaintModel.SeedreamV5_5Edit);
        Assert.Equal(14, (int)MusicModel.ElevenlabsMusicV2);

#pragma warning disable CS0618
        Assert.Equal(166, (int)TextModel.DeepSeekR1_671B);
        Assert.Equal(47, (int)ImageModel.StableDiffusion35);
        Assert.Equal(162, (int)VideoModel.Wan27UncensoredTextToVideo);
        Assert.Equal(21, (int)InpaintModel.EditImage);
        Assert.Equal(13, (int)MusicModel.SeedAudio10);
#pragma warning restore CS0618
    }

    private static void AssertModelRoundTrip<T>(
        string modelId,
        T expected,
        Func<string, T> parse,
        Func<T, string> format)
        where T : struct, Enum
    {
        var parsed = parse(modelId);
        Assert.Equal(expected, parsed);
        Assert.Equal(modelId, format(parsed));
    }

    private static void AssertCatalogCategory<T>(
        JsonElement catalog,
        string modelType,
        int expectedCount,
        Func<string, T> parse,
        Func<T, string> format)
        where T : struct, Enum
    {
        var catalogIds = CatalogIds(catalog, modelType);
        Assert.Equal(expectedCount, catalogIds.Length);
        Assert.Equal(catalogIds.Length, catalogIds.Distinct(StringComparer.Ordinal).Count());

        var enumValuesById = Enum.GetValues<T>()
            .ToDictionary(GetEnumDescription, StringComparer.Ordinal);

        foreach (var modelId in catalogIds)
        {
            Assert.True(enumValuesById.TryGetValue(modelId, out var expected),
                $"{typeof(T).Name} does not contain live catalog ID '{modelId}'.");
            var parsed = parse(modelId);
            Assert.Equal(expected, parsed);
            Assert.Equal(modelId, format(parsed));
        }
    }

    private static void AssertRetirementPolicy<T>(
        JsonElement catalog,
        string modelType,
        int expectedOmittedCount,
        params string[] supportedAliases)
        where T : struct, Enum
    {
        var liveIds = CatalogIds(catalog, modelType).ToHashSet(StringComparer.Ordinal);
        var aliasSet = supportedAliases.ToHashSet(StringComparer.Ordinal);
        var omitted = Enum.GetValues<T>()
            .Select(value => (Id: GetEnumDescription(value), Field: GetEnumField(value)))
            .Where(model => !liveIds.Contains(model.Id))
            .ToArray();

        Assert.Equal(expectedOmittedCount, omitted.Length);
        var unmarked = omitted
            .Where(model => model.Field.GetCustomAttribute<ObsoleteAttribute>() is null)
            .Select(model => model.Id)
            .Order(StringComparer.Ordinal)
            .ToArray();
        Assert.Equal(supportedAliases.Order(StringComparer.Ordinal), unmarked);

        foreach (var model in omitted.Where(model => !aliasSet.Contains(model.Id)))
        {
            Assert.NotNull(model.Field.GetCustomAttribute<ObsoleteAttribute>());
        }
    }

    private static string[] CatalogIds(JsonElement catalog, string modelType)
    {
        return catalog.EnumerateArray()
            .Where(model => model.GetProperty("type").GetString() == modelType)
            .Select(model => model.GetProperty("id").GetString()!)
            .ToArray();
    }

    private static string GetEnumDescription<T>(T value)
        where T : struct, Enum
    {
        return GetEnumField(value).GetCustomAttribute<DescriptionAttribute>()?.Description
            ?? throw new InvalidOperationException($"{typeof(T).Name}.{value} has no DescriptionAttribute.");
    }

    private static FieldInfo GetEnumField<T>(T value)
        where T : struct, Enum
    {
        return typeof(T).GetField(value.ToString(), BindingFlags.Public | BindingFlags.Static)
            ?? throw new InvalidOperationException($"{typeof(T).Name}.{value} is not a declared enum field.");
    }

    private static void AssertOrdinalFingerprint<T>(int originalCount, string expectedFingerprint)
        where T : struct, Enum
    {
        var originalValues = Enum.GetValues<T>().Take(originalCount);
        var payload = string.Join('\n', originalValues.Select(value => $"{value}={Convert.ToInt32(value)}"));
        var fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
        Assert.Equal(expectedFingerprint, fingerprint);
    }

    private static string FindModelCatalogPath()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "openapi", "models-all.json");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new FileNotFoundException("Could not locate openapi/models-all.json from the test output directory.");
    }
}
