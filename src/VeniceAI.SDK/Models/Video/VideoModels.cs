using System.Text.Json.Serialization;
using VeniceAI.SDK.Models.Common;

namespace VeniceAI.SDK.Models.Video;

/// <summary>
/// Request to queue a video generation job.
/// </summary>
public class QueueVideoRequest
{
    /// <summary>
    /// The model to use for video generation.
    /// </summary>
    [JsonPropertyName("model")]
    [JsonConverter(typeof(VideoModelJsonConverter))]
    public VideoModel Model { get; set; }

    /// <summary>
    /// The prompt to use for video generation. Maximum 2500 characters.
    /// </summary>
    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;

    /// <summary>
    /// The negative prompt to use for video generation. Maximum 2500 characters.
    /// </summary>
    [JsonPropertyName("negative_prompt")]
    public string? NegativePrompt { get; set; }

    /// <summary>
    /// The duration of the video to generate (e.g., "5s", "10s").
    /// </summary>
    [JsonPropertyName("duration")]
    public string Duration { get; set; } = "5s";

    /// <summary>
    /// The aspect ratio of the video to generate (e.g., "16:9", "9:16", "1:1").
    /// </summary>
    [JsonPropertyName("aspect_ratio")]
    public string? AspectRatio { get; set; }

    /// <summary>
    /// The resolution of the video to generate (e.g., "1080p", "720p", "480p").
    /// </summary>
    [JsonPropertyName("resolution")]
    public string? Resolution { get; set; }

    /// <summary>
    /// For models which support audio generation, indicates if audio should be generated. Defaults to true.
    /// </summary>
    [JsonPropertyName("audio")]
    public bool? Audio { get; set; }

    /// <summary>
    /// Whether to generate HDR. Defaults to false.
    /// </summary>
    [JsonPropertyName("hdr")]
    public bool? Hdr { get; set; }

    /// <summary>
    /// For image to video models, the reference image URL or data URL.
    /// Must start with "http://", "https://", or "data:".
    /// </summary>
    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// For models that support end images or transitions, the end frame image.
    /// Must be a URL or data URL.
    /// </summary>
    [JsonPropertyName("end_image_url")]
    public string? EndImageUrl { get; set; }

    /// <summary>
    /// How strongly the input image guides an image-to-video generation, from 0 to 1.
    /// </summary>
    [JsonPropertyName("image_strength")]
    public double? ImageStrength { get; set; }

    /// <summary>
    /// For models that support audio input, background music.
    /// Must be a URL or data URL. Supported: WAV, MP3. Max: 30s, 15MB.
    /// </summary>
    [JsonPropertyName("audio_url")]
    public string? AudioUrl { get; set; }

    /// <summary>
    /// For models that support video input (video-to-video, upscale). Must be a URL or data URL.
    /// Supported: MP4, MOV, WebM.
    /// </summary>
    [JsonPropertyName("video_url")]
    public string? VideoUrl { get; set; }

    /// <summary>
    /// For upscale models only. 1 = quality enhancement, 2 = double resolution (default), 4 = quadruple.
    /// </summary>
    [JsonPropertyName("upscale_factor")]
    public int? UpscaleFactor { get; set; }

    /// <summary>
    /// For models with reference image support, up to 9 images for character/style consistency.
    /// Each must be a URL or data URL.
    /// </summary>
    [JsonPropertyName("reference_image_urls")]
    public List<string>? ReferenceImageUrls { get; set; }

    /// <summary>
    /// Structured reference images with optional type, prompt name, and voice.
    /// </summary>
    [JsonPropertyName("image_references")]
    public List<ImageReference>? ImageReferences { get; set; }

    /// <summary>
    /// For models with reference video support, up to 3 reference video URLs.
    /// </summary>
    [JsonPropertyName("reference_video_urls")]
    public List<string>? ReferenceVideoUrls { get; set; }

    /// <summary>
    /// Structured reference videos with optional prompt names and voices.
    /// </summary>
    [JsonPropertyName("video_references")]
    public List<VideoReference>? VideoReferences { get; set; }

    /// <summary>
    /// For models with reference audio support, up to 3 reference audio URLs.
    /// </summary>
    [JsonPropertyName("reference_audio_urls")]
    public List<string>? ReferenceAudioUrls { get; set; }

    /// <summary>
    /// For models with advanced element support. Up to 4 scene reference images.
    /// Reference in prompt as @Image1, @Image2, etc.
    /// </summary>
    [JsonPropertyName("scene_image_urls")]
    public List<string>? SceneImageUrls { get; set; }

    /// <summary>
    /// Camera trajectory keyframes for camera-controlled video models (e.g. Wan).
    /// At least 2 keyframes are required. The time values must be normalised between 0 and 1.
    /// </summary>
    [JsonPropertyName("camera_trajectory")]
    public List<CameraTrajectoryPoint>? CameraTrajectory { get; set; }

    /// <summary>
    /// Whether to generate a 480p draft on supported models.
    /// </summary>
    [JsonPropertyName("draft")]
    public bool? Draft { get; set; }

    /// <summary>
    /// The queue ID of a draft to upgrade to HD.
    /// </summary>
    [JsonPropertyName("draft_task_id")]
    public string? DraftTaskId { get; set; }
}

/// <summary>
/// A single camera trajectory keyframe for camera-controlled video generation.
/// </summary>
public class CameraTrajectoryPoint
{
    /// <summary>
    /// Normalised time of this keyframe along the video (0 to 1).
    /// </summary>
    [JsonPropertyName("time")]
    public double Time { get; set; }

    /// <summary>
    /// Horizontal rotation of the camera in degrees.
    /// </summary>
    [JsonPropertyName("azimuth")]
    public double Azimuth { get; set; }

    /// <summary>
    /// Vertical angle of the camera in degrees (-90 to 90).
    /// </summary>
    [JsonPropertyName("elevation")]
    public double Elevation { get; set; }

    /// <summary>
    /// Distance of the camera from the subject (must be greater than 0).
    /// </summary>
    [JsonPropertyName("distance")]
    public double Distance { get; set; }
}

/// <summary>
/// A structured reference image for reference-to-video generation.
/// </summary>
public class ImageReference
{
    /// <summary>
    /// The reference image URL or data URL.
    /// </summary>
    [JsonPropertyName("image_url")]
    public string ImageUrl { get; set; } = string.Empty;

    /// <summary>
    /// Whether the image shows a subject or a background.
    /// </summary>
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    /// <summary>
    /// The name used to refer to this image in the prompt.
    /// </summary>
    [JsonPropertyName("ref_name")]
    public string? RefName { get; set; }

    /// <summary>
    /// The voice associated with the image's subject, as a URL or data URL.
    /// </summary>
    [JsonPropertyName("audio_url")]
    public string? AudioUrl { get; set; }
}

/// <summary>
/// A structured reference video for reference-to-video generation.
/// </summary>
public class VideoReference
{
    /// <summary>
    /// The reference video URL or data URL.
    /// </summary>
    [JsonPropertyName("video_url")]
    public string VideoUrl { get; set; } = string.Empty;

    /// <summary>
    /// The name used to refer to this video in the prompt.
    /// </summary>
    [JsonPropertyName("ref_name")]
    public string? RefName { get; set; }

    /// <summary>
    /// The voice associated with the video's subject, as a URL or data URL.
    /// </summary>
    [JsonPropertyName("audio_url")]
    public string? AudioUrl { get; set; }
}

/// <summary>
/// Response from queuing a video generation job.
/// </summary>
public class QueueVideoResponse : BaseResponse
{
    /// <summary>
    /// The unique identifier for the queued video generation request.
    /// </summary>
    [JsonPropertyName("queue_id")]
    public string QueueId { get; set; } = string.Empty;

    /// <summary>
    /// The model used for video generation.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// The status of the video generation request.
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// Estimated wait time in seconds.
    /// </summary>
    [JsonPropertyName("estimated_wait_seconds")]
    public int? EstimatedWaitSeconds { get; set; }

    /// <summary>
    /// Whether this request is a draft.
    /// </summary>
    [JsonPropertyName("is_draft")]
    public bool? IsDraft { get; set; }

    /// <summary>
    /// The draft task ID to use when requesting an HD upgrade.
    /// </summary>
    [JsonPropertyName("draft_task_id")]
    public string? DraftTaskId { get; set; }

    /// <summary>
    /// The ISO timestamp after which the draft cannot be upgraded.
    /// </summary>
    [JsonPropertyName("draft_expires_at")]
    public string? DraftExpiresAt { get; set; }

    /// <summary>
    /// Whether the draft can currently be upgraded to HD.
    /// </summary>
    [JsonPropertyName("can_upgrade_to_hd")]
    public bool? CanUpgradeToHd { get; set; }
}

/// <summary>
/// Request to retrieve a video generation result.
/// </summary>
public class RetrieveVideoRequest
{
    /// <summary>
    /// The optional, deprecated model ID used for video generation.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>
    /// The ID of the video generation request.
    /// </summary>
    [JsonPropertyName("queue_id")]
    public string QueueId { get; set; } = string.Empty;

    /// <summary>
    /// If true, the video media will be deleted from storage after the request is completed.
    /// </summary>
    [JsonPropertyName("delete_media_on_completion")]
    public bool? DeleteMediaOnCompletion { get; set; }
}

/// <summary>
/// Response from retrieving a video generation result.
/// </summary>
public class RetrieveVideoResponse : BaseResponse
{
    /// <summary>
    /// The status of the video generation (e.g., "processing", "completed", "failed").
    /// </summary>
    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    /// <summary>
    /// The queue ID of the video generation request.
    /// </summary>
    [JsonPropertyName("queue_id")]
    public string QueueId { get; set; } = string.Empty;

    /// <summary>
    /// The model used for video generation.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// The URL to download the generated video (when completed).
    /// </summary>
    [JsonPropertyName("video_url")]
    public string? VideoUrl { get; set; }

    /// <summary>
    /// The base64-encoded video data (when completed, if requested).
    /// </summary>
    [JsonPropertyName("video_base64")]
    public string? VideoBase64 { get; set; }

    /// <summary>
    /// Progress percentage (0-100) when processing.
    /// </summary>
    [JsonPropertyName("progress")]
    public int? Progress { get; set; }

    /// <summary>
    /// Estimated remaining time in seconds.
    /// </summary>
    [JsonPropertyName("estimated_remaining_seconds")]
    public int? EstimatedRemainingSeconds { get; set; }

    /// <summary>
    /// Error message if the generation failed.
    /// </summary>
    [JsonPropertyName("error_message")]
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Whether this request is a draft.
    /// </summary>
    [JsonPropertyName("is_draft")]
    public bool? IsDraft { get; set; }

    /// <summary>
    /// The draft task ID to use when requesting an HD upgrade.
    /// </summary>
    [JsonPropertyName("draft_task_id")]
    public string? DraftTaskId { get; set; }

    /// <summary>
    /// The ISO timestamp after which the draft cannot be upgraded.
    /// </summary>
    [JsonPropertyName("draft_expires_at")]
    public string? DraftExpiresAt { get; set; }

    /// <summary>
    /// Whether the draft can currently be upgraded to HD.
    /// </summary>
    [JsonPropertyName("can_upgrade_to_hd")]
    public bool? CanUpgradeToHd { get; set; }
}

/// <summary>
/// Request to mark a video generation as complete and delete media from storage.
/// </summary>
public class CompleteVideoRequest
{
    /// <summary>
    /// The optional, deprecated model ID used for video generation.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>
    /// The ID of the video generation request.
    /// </summary>
    [JsonPropertyName("queue_id")]
    public string QueueId { get; set; } = string.Empty;
}

/// <summary>
/// Response from completing a video generation request.
/// </summary>
public class CompleteVideoResponse : BaseResponse
{
    /// <summary>
    /// Whether the completion was successful.
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// Message describing the result.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}

/// <summary>
/// Request to get a price quote for a video generation.
/// </summary>
public class QuoteVideoRequest
{
    /// <summary>
    /// The model to use for video generation.
    /// </summary>
    [JsonPropertyName("model")]
    [JsonConverter(typeof(VideoModelJsonConverter))]
    public VideoModel Model { get; set; }

    /// <summary>
    /// The duration of the video (e.g., "5s", "10s").
    /// </summary>
    [JsonPropertyName("duration")]
    public string? Duration { get; set; }

    /// <summary>
    /// The aspect ratio of the video (e.g., "16:9", "9:16", "1:1").
    /// </summary>
    [JsonPropertyName("aspect_ratio")]
    public string? AspectRatio { get; set; }

    /// <summary>
    /// The resolution of the video (e.g., "1080p", "720p").
    /// </summary>
    [JsonPropertyName("resolution")]
    public string? Resolution { get; set; }

    /// <summary>
    /// For upscale models only. 1 = quality enhancement, 2 = double resolution (default), 4 = quadruple.
    /// </summary>
    [JsonPropertyName("upscale_factor")]
    public int? UpscaleFactor { get; set; }

    /// <summary>
    /// Whether audio generation is enabled.
    /// </summary>
    [JsonPropertyName("audio")]
    public bool? Audio { get; set; }

    /// <summary>
    /// Whether to quote HDR generation. Defaults to false.
    /// </summary>
    [JsonPropertyName("hdr")]
    public bool? Hdr { get; set; }

    /// <summary>
    /// For video-to-video or upscale models, the source video URL or data URL.
    /// </summary>
    [JsonPropertyName("video_url")]
    public string? VideoUrl { get; set; }

    /// <summary>
    /// For image-to-video models, the reference image URL or data URL.
    /// </summary>
    [JsonPropertyName("image_url")]
    public string? ImageUrl { get; set; }

    /// <summary>
    /// The source clip duration in seconds used for quote pricing.
    /// </summary>
    [JsonPropertyName("input_duration")]
    public double? InputDuration { get; set; }

    /// <summary>
    /// For reference-based models, the total duration of reference videos in seconds.
    /// </summary>
    [JsonPropertyName("reference_video_total_duration")]
    public double? ReferenceVideoTotalDuration { get; set; }

    /// <summary>
    /// Whether to quote a 480p draft on supported models.
    /// </summary>
    [JsonPropertyName("draft")]
    public bool? Draft { get; set; }

    /// <summary>
    /// The queue ID of a draft to quote for an HD upgrade.
    /// </summary>
    [JsonPropertyName("draft_task_id")]
    public string? DraftTaskId { get; set; }
}

/// <summary>
/// Response from quoting a video generation request.
/// </summary>
public class QuoteVideoResponse : BaseResponse
{
    /// <summary>
    /// The estimated price in USD for the video generation.
    /// </summary>
    [JsonPropertyName("price_usd")]
    public decimal PriceUsd { get; set; }

    /// <summary>
    /// The estimated price in DIEM for the video generation.
    /// </summary>
    [JsonPropertyName("price_diem")]
    public decimal? PriceDiem { get; set; }

    /// <summary>
    /// The model that would be used.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = string.Empty;

    /// <summary>
    /// The duration of the video.
    /// </summary>
    [JsonPropertyName("duration")]
    public string Duration { get; set; } = string.Empty;

    /// <summary>
    /// The resolution of the video.
    /// </summary>
    [JsonPropertyName("resolution")]
    public string? Resolution { get; set; }
}

/// <summary>
/// Request to transcribe a YouTube video URL to text.
/// </summary>
public class VideoTranscriptionRequest
{
    /// <summary>
    /// YouTube video URL to transcribe.
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// The format of the transcript output (json, text).
    /// </summary>
    [JsonPropertyName("response_format")]
    public string? ResponseFormat { get; set; }
}

/// <summary>
/// Response from transcribing a video to text.
/// </summary>
public class VideoTranscriptionResponse : BaseResponse
{
    /// <summary>
    /// The transcribed text.
    /// </summary>
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}
