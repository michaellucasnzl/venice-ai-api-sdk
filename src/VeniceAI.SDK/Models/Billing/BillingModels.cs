using System.Text.Json.Serialization;
using VeniceAI.SDK.Models.Common;

namespace VeniceAI.SDK.Models.Billing;

/// <summary>
/// Request for billing usage information.
/// </summary>
public class BillingUsageRequest
{
    /// <summary>
    /// Start date for filtering records (ISO 8601).
    /// </summary>
    [JsonPropertyName("startDate")]
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// End date for filtering records (ISO 8601).
    /// </summary>
    [JsonPropertyName("endDate")]
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// Filter by currency.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// Number of items per page.
    /// </summary>
    [JsonPropertyName("limit")]
    public int? Limit { get; set; }

    /// <summary>
    /// Page number for pagination.
    /// </summary>
    [JsonPropertyName("page")]
    public int? Page { get; set; }

    /// <summary>
    /// Sort order for createdAt field.
    /// </summary>
    [JsonPropertyName("sortOrder")]
    public string? SortOrder { get; set; }
}

/// <summary>
/// Response from billing usage API.
/// </summary>
public class BillingUsageResponse : BaseResponse
{
    /// <summary>
    /// List of billing usage entries.
    /// </summary>
    [JsonPropertyName("data")]
    public List<BillingUsageEntry> Data { get; set; } = new();

    /// <summary>
    /// Pagination information.
    /// </summary>
    [JsonPropertyName("pagination")]
    public PaginationInfo Pagination { get; set; } = new();
}

/// <summary>
/// Billing usage entry.
/// </summary>
public class BillingUsageEntry
{
    /// <summary>
    /// The total amount charged for the billing usage entry.
    /// </summary>
    [JsonPropertyName("amount")]
    public double Amount { get; set; }

    /// <summary>
    /// The currency charged for the billing usage entry.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// Details about the related inference request, if applicable.
    /// </summary>
    [JsonPropertyName("inferenceDetails")]
    public InferenceDetails? InferenceDetails { get; set; }

    /// <summary>
    /// Notes about the billing usage entry.
    /// </summary>
    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// The price per unit in USD.
    /// </summary>
    [JsonPropertyName("pricePerUnitUsd")]
    public double PricePerUnitUsd { get; set; }

    /// <summary>
    /// The product associated with the billing usage entry.
    /// </summary>
    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// The timestamp the billing usage entry was created.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// The number of units consumed.
    /// </summary>
    [JsonPropertyName("units")]
    public double Units { get; set; }
}

/// <summary>
/// Details about the related inference request.
/// </summary>
public class InferenceDetails
{
    /// <summary>
    /// Number of tokens used in the completion.
    /// </summary>
    [JsonPropertyName("completionTokens")]
    public int? CompletionTokens { get; set; }

    /// <summary>
    /// Time taken for inference execution in milliseconds.
    /// </summary>
    [JsonPropertyName("inferenceExecutionTime")]
    public double? InferenceExecutionTime { get; set; }

    /// <summary>
    /// Number of tokens requested in the prompt.
    /// </summary>
    [JsonPropertyName("promptTokens")]
    public int? PromptTokens { get; set; }

    /// <summary>
    /// Unique identifier for the inference request.
    /// </summary>
    [JsonPropertyName("requestId")]
    public string? RequestId { get; set; }
}

/// <summary>
/// Pagination information.
/// </summary>
public class PaginationInfo
{
    /// <summary>
    /// Number of items per page.
    /// </summary>
    [JsonPropertyName("limit")]
    public int Limit { get; set; }

    /// <summary>
    /// Current page number.
    /// </summary>
    [JsonPropertyName("page")]
    public int Page { get; set; }

    /// <summary>
    /// Total number of items.
    /// </summary>
    [JsonPropertyName("total")]
    public int Total { get; set; }

    /// <summary>
    /// Total number of pages.
    /// </summary>
    [JsonPropertyName("totalPages")]
    public int TotalPages { get; set; }
}

/// <summary>
/// Current balance information for the authenticated user.
/// </summary>
public class BillingBalanceResponse : BaseResponse
{
    /// <summary>
    /// Whether the user has sufficient balance to make API requests.
    /// </summary>
    [JsonPropertyName("canConsume")]
    public bool CanConsume { get; set; }

    /// <summary>
    /// The currency that will be consumed, or null when none is selected.
    /// </summary>
    [JsonPropertyName("consumptionCurrency")]
    public string? ConsumptionCurrency { get; set; }

    /// <summary>
    /// The available balances for the supported consumption currencies.
    /// </summary>
    [JsonPropertyName("balances")]
    public BillingBalances Balances { get; set; } = new();

    /// <summary>
    /// The total DIEM allocation for the current staking epoch.
    /// </summary>
    [JsonPropertyName("diemEpochAllocation")]
    public double DiemEpochAllocation { get; set; }
}

/// <summary>
/// Currency balances associated with a billing balance response.
/// </summary>
public class BillingBalances
{
    /// <summary>
    /// The remaining DIEM balance for the current epoch, or null when not staking.
    /// </summary>
    [JsonPropertyName("diem")]
    public double? Diem { get; set; }

    /// <summary>
    /// The USD balance net of pending holds, or null when it is zero.
    /// </summary>
    [JsonPropertyName("usd")]
    public double? Usd { get; set; }

    /// <summary>
    /// The remaining bundled credits balance, or null when unavailable.
    /// </summary>
    [JsonPropertyName("bundledCredits")]
    public double? BundledCredits { get; set; }

    /// <summary>
    /// The remaining earned credits balance, or null when unavailable.
    /// </summary>
    [JsonPropertyName("earnedCredits")]
    public double? EarnedCredits { get; set; }
}

/// <summary>
/// Filters for a cursor-paginated billing usage history request.
/// </summary>
public class BillingUsageHistoryRequest
{
    /// <summary>
    /// The consumable currency to filter by: USD, DIEM, BUNDLED_CREDITS, or EARNED_CREDITS.
    /// </summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; set; }

    /// <summary>
    /// The continuation cursor from a previous response. It must be sent without any other filter.
    /// </summary>
    [JsonPropertyName("cursor")]
    public string? Cursor { get; set; }

    /// <summary>
    /// The exclusive ISO 8601 UTC upper timestamp bound. It must be later than the start timestamp.
    /// </summary>
    [JsonPropertyName("endTimestamp")]
    public DateTime? EndTimestamp { get; set; }

    /// <summary>
    /// The number of entries per page, from 10 through 1000. The server default is 1000.
    /// </summary>
    [JsonPropertyName("pageSize")]
    public int? PageSize { get; set; }

    /// <summary>
    /// The inclusive ISO 8601 UTC lower timestamp bound for entries on the first page.
    /// </summary>
    [JsonPropertyName("startTimestamp")]
    public DateTime? StartTimestamp { get; set; }
}

/// <summary>
/// A billing usage entry returned by the usage history endpoint.
/// </summary>
public class BillingUsageHistoryEntry
{
    /// <summary>
    /// The total amount charged for the billing usage entry.
    /// </summary>
    [JsonPropertyName("amount")]
    public double Amount { get; set; }

    /// <summary>
    /// The API key identifier charged for this entry, or null for web-app and non-usage entries.
    /// </summary>
    [JsonPropertyName("apiKeyId")]
    public string? ApiKeyId { get; set; }

    /// <summary>
    /// The currency charged for the billing usage entry.
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = string.Empty;

    /// <summary>
    /// Details about the related inference request, if applicable.
    /// </summary>
    [JsonPropertyName("inferenceDetails")]
    public BillingUsageHistoryInferenceDetails? InferenceDetails { get; set; }

    /// <summary>
    /// Notes about the billing usage entry.
    /// </summary>
    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// The price per unit in USD.
    /// </summary>
    [JsonPropertyName("pricePerUnitUsd")]
    public double PricePerUnitUsd { get; set; }

    /// <summary>
    /// The product associated with the billing usage entry.
    /// </summary>
    [JsonPropertyName("sku")]
    public string Sku { get; set; } = string.Empty;

    /// <summary>
    /// The timestamp the billing usage entry was created.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// The number of units consumed.
    /// </summary>
    [JsonPropertyName("units")]
    public double Units { get; set; }
}

/// <summary>
/// Details about an inference request in a billing usage history entry.
/// </summary>
public class BillingUsageHistoryInferenceDetails
{
    /// <summary>
    /// Number of tokens used in the completion.
    /// </summary>
    [JsonPropertyName("completionTokens")]
    public int? CompletionTokens { get; set; }

    /// <summary>
    /// Time taken for inference execution in milliseconds.
    /// </summary>
    [JsonPropertyName("inferenceExecutionTime")]
    public int? InferenceExecutionTime { get; set; }

    /// <summary>
    /// Number of tokens requested in the prompt.
    /// </summary>
    [JsonPropertyName("promptTokens")]
    public int? PromptTokens { get; set; }

    /// <summary>
    /// Unique identifier for the inference request.
    /// </summary>
    [JsonPropertyName("requestId")]
    public string RequestId { get; set; } = string.Empty;
}

/// <summary>
/// A JSON page of billing usage history in ascending timestamp order.
/// </summary>
public class BillingUsageHistoryResponse : BaseResponse
{
    /// <summary>
    /// The usage entries in this page.
    /// </summary>
    [JsonPropertyName("data")]
    public List<BillingUsageHistoryEntry> Data { get; set; } = new();

    /// <summary>
    /// The continuation cursor for the next page, or null on the last page.
    /// </summary>
    [JsonPropertyName("nextCursor")]
    public string? NextCursor { get; set; }
}

/// <summary>
/// Filters for a beta billing usage analytics request.
/// </summary>
public class BillingUsageAnalyticsRequest
{
    /// <summary>
    /// The lookback period in days using the Nd format, from 1d through 90d. The server default is 7d.
    /// </summary>
    [JsonPropertyName("lookback")]
    public string? Lookback { get; set; }

    /// <summary>
    /// The start date in YYYY-MM-DD format. The end date must also be provided.
    /// </summary>
    [JsonPropertyName("startDate")]
    public string? StartDate { get; set; }

    /// <summary>
    /// The end date in YYYY-MM-DD format. The start date must also be provided.
    /// </summary>
    [JsonPropertyName("endDate")]
    public string? EndDate { get; set; }
}

/// <summary>
/// Beta aggregated billing usage analytics grouped by date, model, and API key.
/// </summary>
public class BillingUsageAnalyticsResponse : BaseResponse
{
    /// <summary>
    /// The lookback period used for the query.
    /// </summary>
    [JsonPropertyName("lookback")]
    public string Lookback { get; set; } = string.Empty;

    /// <summary>
    /// Daily USD and DIEM usage totals.
    /// </summary>
    [JsonPropertyName("byDate")]
    public List<BillingUsageAnalyticsByDate> ByDate { get; set; } = new();

    /// <summary>
    /// Usage totals and optional token-type breakdowns by model.
    /// </summary>
    [JsonPropertyName("byModel")]
    public List<BillingUsageAnalyticsByModel> ByModel { get; set; } = new();

    /// <summary>
    /// Daily chart values keyed by date and model name.
    /// </summary>
    [JsonPropertyName("byModelDaily")]
    public List<Dictionary<string, double>> ByModelDaily { get; set; } = new();

    /// <summary>
    /// The names of the models with the highest usage.
    /// </summary>
    [JsonPropertyName("topModels")]
    public List<string> TopModels { get; set; } = new();

    /// <summary>
    /// Usage totals grouped by API key.
    /// </summary>
    [JsonPropertyName("byKey")]
    public List<BillingUsageAnalyticsByKey> ByKey { get; set; } = new();

    /// <summary>
    /// Daily chart values keyed by date and API key description.
    /// </summary>
    [JsonPropertyName("byKeyDaily")]
    public List<Dictionary<string, double>> ByKeyDaily { get; set; } = new();

    /// <summary>
    /// The descriptions of the API keys with the highest usage.
    /// </summary>
    [JsonPropertyName("topKeyNames")]
    public List<string> TopKeyNames { get; set; } = new();
}

/// <summary>
/// USD and DIEM billing usage totals for one calendar date.
/// </summary>
public class BillingUsageAnalyticsByDate
{
    /// <summary>
    /// The calendar date in YYYY-MM-DD format.
    /// </summary>
    [JsonPropertyName("date")]
    public string Date { get; set; } = string.Empty;

    /// <summary>
    /// The total USD usage for the date.
    /// </summary>
    [JsonPropertyName("USD")]
    public double Usd { get; set; }

    /// <summary>
    /// The total DIEM usage for the date.
    /// </summary>
    [JsonPropertyName("DIEM")]
    public double Diem { get; set; }
}

/// <summary>
/// Aggregated billing usage for one model.
/// </summary>
public class BillingUsageAnalyticsByModel
{
    /// <summary>
    /// The display name of the model.
    /// </summary>
    [JsonPropertyName("modelName")]
    public string ModelName { get; set; } = string.Empty;

    /// <summary>
    /// The type of billed unit, such as tokens, images, characters, minutes, or seconds.
    /// </summary>
    [JsonPropertyName("unitType")]
    public string UnitType { get; set; } = string.Empty;

    /// <summary>
    /// The model category, or null when it is unavailable.
    /// </summary>
    [JsonPropertyName("modelType")]
    public string? ModelType { get; set; }

    /// <summary>
    /// The total USD usage for the model.
    /// </summary>
    [JsonPropertyName("totalUsd")]
    public double TotalUsd { get; set; }

    /// <summary>
    /// The total DIEM usage for the model.
    /// </summary>
    [JsonPropertyName("totalDiem")]
    public double TotalDiem { get; set; }

    /// <summary>
    /// The total number of units consumed for the model.
    /// </summary>
    [JsonPropertyName("totalUnits")]
    public double TotalUnits { get; set; }

    /// <summary>
    /// The optional breakdown by billed token or usage type.
    /// </summary>
    [JsonPropertyName("breakdown")]
    public List<BillingUsageAnalyticsBreakdown>? Breakdown { get; set; }
}

/// <summary>
/// A billed-unit breakdown within a model analytics entry.
/// </summary>
public class BillingUsageAnalyticsBreakdown
{
    /// <summary>
    /// The billed token or usage type.
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// The USD amount for this breakdown.
    /// </summary>
    [JsonPropertyName("usd")]
    public double Usd { get; set; }

    /// <summary>
    /// The DIEM amount for this breakdown.
    /// </summary>
    [JsonPropertyName("diem")]
    public double Diem { get; set; }

    /// <summary>
    /// The number of units for this breakdown.
    /// </summary>
    [JsonPropertyName("units")]
    public double Units { get; set; }
}

/// <summary>
/// Aggregated billing usage for one API key.
/// </summary>
public class BillingUsageAnalyticsByKey
{
    /// <summary>
    /// The API key identifier, or null when the usage came from the web app.
    /// </summary>
    [JsonPropertyName("apiKeyId")]
    public string? ApiKeyId { get; set; }

    /// <summary>
    /// The API key description, or Web App for web application usage.
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// The total USD usage for the API key.
    /// </summary>
    [JsonPropertyName("totalUsd")]
    public double TotalUsd { get; set; }

    /// <summary>
    /// The total DIEM usage for the API key.
    /// </summary>
    [JsonPropertyName("totalDiem")]
    public double TotalDiem { get; set; }

    /// <summary>
    /// The total number of units consumed for the API key.
    /// </summary>
    [JsonPropertyName("totalUnits")]
    public double TotalUnits { get; set; }
}

/// <summary>
/// Currency options for billing.
/// </summary>
public static class Currency
{
    /// <summary>
    /// United States dollars.
    /// </summary>
    public const string USD = "USD";

    /// <summary>
    /// Venice credits.
    /// </summary>
    public const string VCU = "VCU";

    /// <summary>
    /// DIEM credits.
    /// </summary>
    public const string DIEM = "DIEM";

    /// <summary>
    /// Bundled credits.
    /// </summary>
    public const string BUNDLED_CREDITS = "BUNDLED_CREDITS";

    /// <summary>
    /// Earned credits.
    /// </summary>
    public const string EARNED_CREDITS = "EARNED_CREDITS";
}

/// <summary>
/// Sort order options.
/// </summary>
public static class SortOrder
{
    /// <summary>
    /// Sort in ascending order.
    /// </summary>
    public const string Ascending = "asc";

    /// <summary>
    /// Sort in descending order.
    /// </summary>
    public const string Descending = "desc";
}
