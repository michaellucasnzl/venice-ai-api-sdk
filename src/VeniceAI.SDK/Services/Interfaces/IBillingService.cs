using VeniceAI.SDK.Models.Billing;

namespace VeniceAI.SDK.Services.Interfaces;

/// <summary>
/// Interface for billing services.
/// </summary>
public interface IBillingService
{
    /// <summary>
    /// Gets billing usage information from the sunset billing endpoint.
    /// </summary>
    /// <param name="request">The billing usage request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing usage response.</returns>
    [Obsolete("GET /billing/usage is sunset. Use GetBillingUsageHistoryAsync instead.")]
    Task<BillingUsageResponse> GetBillingUsageAsync(BillingUsageRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets the current billing balance.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing balance response.</returns>
    Task<BillingBalanceResponse> GetBillingBalanceAsync(CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Billing balance is not supported by this implementation.");

    /// <summary>
    /// Gets a page of billing usage history.
    /// </summary>
    /// <param name="request">The usage history filters or continuation cursor.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing usage history response.</returns>
    Task<BillingUsageHistoryResponse> GetBillingUsageHistoryAsync(
        BillingUsageHistoryRequest request,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Billing usage history is not supported by this implementation.");

    /// <summary>
    /// Gets beta aggregated billing usage analytics.
    /// </summary>
    /// <param name="request">The usage analytics filters.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The billing usage analytics response.</returns>
    Task<BillingUsageAnalyticsResponse> GetBillingUsageAnalyticsAsync(
        BillingUsageAnalyticsRequest request,
        CancellationToken cancellationToken = default) =>
        throw new NotSupportedException("Billing usage analytics is not supported by this implementation.");
}
