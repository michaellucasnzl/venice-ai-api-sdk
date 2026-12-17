using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging;
using VeniceAI.SDK.Models.Billing;
using VeniceAI.SDK.Models.Common;
using VeniceAI.SDK.Services.Base;
using VeniceAI.SDK.Services.Interfaces;

namespace VeniceAI.SDK.Services;

/// <summary>
/// Service for billing operations using the Venice AI API.
/// </summary>
public class BillingService : BaseHttpService, IBillingService
{
    private static readonly JsonSerializerOptions BillingJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        WriteIndented = false
    };

    private readonly HttpClient _httpClient;

    /// <summary>
    /// Initializes a new instance of the BillingService class.
    /// </summary>
    /// <param name="httpClient">The HTTP client.</param>
    /// <param name="apiKey">The API key.</param>
    /// <param name="logger">The logger.</param>
    public BillingService(HttpClient httpClient, string apiKey, ILogger<BaseHttpService> logger) : base(httpClient, apiKey, logger)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Gets billing usage information from the sunset billing endpoint.
    /// </summary>
    /// <param name="request">The billing usage request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing usage response.</returns>
    [Obsolete("GET /billing/usage is sunset. Use GetBillingUsageHistoryAsync instead.")]
    public async Task<BillingUsageResponse> GetBillingUsageAsync(BillingUsageRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        try
        {
            return await GetAsync<BillingUsageResponse>("billing/usage", cancellationToken);
        }
        catch (VeniceAIException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new VeniceAIException($"Error getting billing usage: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets the current billing balance.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing balance response.</returns>
    public async Task<BillingBalanceResponse> GetBillingBalanceAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await GetJsonAsync<BillingBalanceResponse>("billing/balance", cancellationToken);
        }
        catch (VeniceAIException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new VeniceAIException($"Error getting billing balance: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets a page of billing usage history.
    /// </summary>
    /// <param name="request">The usage history filters or continuation cursor.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing usage history response.</returns>
    public async Task<BillingUsageHistoryResponse> GetBillingUsageHistoryAsync(
        BillingUsageHistoryRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateUsageHistoryRequest(request);

        try
        {
            var endpoint = BuildUsageHistoryEndpoint(request);
            return await GetJsonAsync<BillingUsageHistoryResponse>(endpoint, cancellationToken);
        }
        catch (VeniceAIException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new VeniceAIException($"Error getting billing usage history: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Gets beta aggregated billing usage analytics.
    /// </summary>
    /// <param name="request">The usage analytics filters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing usage analytics response.</returns>
    public async Task<BillingUsageAnalyticsResponse> GetBillingUsageAnalyticsAsync(
        BillingUsageAnalyticsRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateUsageAnalyticsRequest(request);

        try
        {
            var endpoint = BuildUsageAnalyticsEndpoint(request);
            return await GetJsonAsync<BillingUsageAnalyticsResponse>(endpoint, cancellationToken);
        }
        catch (VeniceAIException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new VeniceAIException($"Error getting billing usage analytics: {ex.Message}", ex);
        }
    }

    private async Task<TResponse> GetJsonAsync<TResponse>(string endpoint, CancellationToken cancellationToken)
        where TResponse : BaseResponse
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        var responseContent = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new VeniceAIException($"API Error (Status: {(int)response.StatusCode}): {responseContent}");
        }

        var result = JsonSerializer.Deserialize<TResponse>(responseContent, BillingJsonOptions)!;
        result.IsSuccess = true;
        result.StatusCode = (int)response.StatusCode;
        return result;
    }

    private static void ValidateUsageHistoryRequest(BillingUsageHistoryRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Cursor is not null &&
            (request.Currency is not null || request.EndTimestamp.HasValue || request.PageSize.HasValue || request.StartTimestamp.HasValue))
        {
            throw new ArgumentException("Cursor cannot be combined with other usage history filters.", nameof(request));
        }

        if (request.Currency is not null &&
            request.Currency != Currency.USD &&
            request.Currency != Currency.DIEM &&
            request.Currency != Currency.BUNDLED_CREDITS &&
            request.Currency != Currency.EARNED_CREDITS)
        {
            throw new ArgumentException("Currency must be USD, DIEM, BUNDLED_CREDITS, or EARNED_CREDITS.", nameof(request));
        }

        if (request.Cursor is { Length: 0 })
            throw new ArgumentException("Cursor cannot be empty.", nameof(request));

        if (request.PageSize is < 10 or > 1000)
            throw new ArgumentOutOfRangeException(nameof(request.PageSize), "Page size must be from 10 through 1000.");

        if (request.StartTimestamp.HasValue && request.EndTimestamp.HasValue &&
            ToUtc(request.EndTimestamp.Value) <= ToUtc(request.StartTimestamp.Value))
        {
            throw new ArgumentException("End timestamp must be later than start timestamp.", nameof(request));
        }
    }

    private static void ValidateUsageAnalyticsRequest(BillingUsageAnalyticsRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.Lookback is not null)
        {
            var value = request.Lookback;
            if (value.Length < 2 || value[^1] != 'd' || value[0] == '0' ||
                !int.TryParse(value[..^1], NumberStyles.None, CultureInfo.InvariantCulture, out var days) ||
                days is < 1 or > 90)
            {
                throw new ArgumentException("Lookback must be from 1d through 90d.", nameof(request));
            }
        }

        if ((request.StartDate is null) != (request.EndDate is null))
            throw new ArgumentException("Start date and end date must be provided together.", nameof(request));

        if (request.StartDate is null)
            return;

        if (!DateTime.TryParseExact(request.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var startDate) ||
            !DateTime.TryParseExact(request.EndDate!, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var endDate))
        {
            throw new ArgumentException("Start date and end date must use YYYY-MM-DD format.", nameof(request));
        }

        if (endDate < startDate)
            throw new ArgumentException("End date cannot be earlier than start date.", nameof(request));
    }

    private static string BuildUsageHistoryEndpoint(BillingUsageHistoryRequest request)
    {
        var query = new List<(string Name, string Value)>();
        if (request.Currency is not null)
            query.Add(("currency", request.Currency));
        if (request.Cursor is not null)
            query.Add(("cursor", request.Cursor));
        if (request.EndTimestamp.HasValue)
            query.Add(("endTimestamp", FormatTimestamp(request.EndTimestamp.Value)));
        if (request.PageSize.HasValue)
            query.Add(("pageSize", request.PageSize.Value.ToString(CultureInfo.InvariantCulture)));
        if (request.StartTimestamp.HasValue)
            query.Add(("startTimestamp", FormatTimestamp(request.StartTimestamp.Value)));

        return BuildEndpoint("billing/usage-history", query);
    }

    private static string BuildUsageAnalyticsEndpoint(BillingUsageAnalyticsRequest request)
    {
        var query = new List<(string Name, string Value)>();
        if (request.Lookback is not null)
            query.Add(("lookback", request.Lookback));
        if (request.StartDate is not null)
            query.Add(("startDate", request.StartDate));
        if (request.EndDate is not null)
            query.Add(("endDate", request.EndDate));

        return BuildEndpoint("billing/usage-analytics", query);
    }

    private static string BuildEndpoint(string path, IEnumerable<(string Name, string Value)> query)
    {
        var values = query.Select(parameter => $"{parameter.Name}={Uri.EscapeDataString(parameter.Value)}");
        var queryString = string.Join("&", values);
        return queryString.Length == 0 ? path : $"{path}?{queryString}";
    }

    private static string FormatTimestamp(DateTime value) =>
        ToUtc(value).ToString("O", CultureInfo.InvariantCulture);

    private static DateTime ToUtc(DateTime value) =>
        value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
}
