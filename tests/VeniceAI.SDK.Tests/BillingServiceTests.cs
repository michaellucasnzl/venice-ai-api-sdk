using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using VeniceAI.SDK.Models.Billing;
using VeniceAI.SDK.Services;
using VeniceAI.SDK.Services.Base;
using VeniceAI.SDK.Services.Interfaces;

namespace VeniceAI.SDK.Tests;

public class BillingServiceTests
{
    [Fact]
    public async Task GetBillingBalanceAsync_UsesJsonGetAndDecodesNullableFields()
    {
        const string json = """
            {
              "canConsume": true,
              "consumptionCurrency": null,
              "balances": {
                "diem": null,
                "usd": 12.5,
                "bundledCredits": null,
                "earnedCredits": 3.25
              },
              "diemEpochAllocation": 100
            }
            """;
        var handler = new RecordingHandler(_ => JsonResponse(json));
        using var client = CreateClient(handler);
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/csv"));
        var service = CreateService(client);

        var response = await service.GetBillingBalanceAsync();

        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal("/api/v1/billing/balance", handler.RequestUri!.AbsolutePath);
        Assert.Empty(handler.RequestUri.Query);
        Assert.Equal(new[] { "application/json" }, handler.Accept);
        Assert.Equal("Bearer test-key", handler.Authorization);
        Assert.Equal("text/csv", Assert.Single(client.DefaultRequestHeaders.Accept).MediaType);
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.True(response.CanConsume);
        Assert.Null(response.ConsumptionCurrency);
        Assert.Null(response.Balances.Diem);
        Assert.Equal(12.5, response.Balances.Usd);
        Assert.Null(response.Balances.BundledCredits);
        Assert.Equal(3.25, response.Balances.EarnedCredits);
    }

    [Fact]
    public async Task GetBillingUsageHistoryAsync_SerializesExactFiltersAndDecodesNullability()
    {
        const string json = """
            {
              "data": [
                {
                  "amount": -0.1,
                  "apiKeyId": null,
                  "currency": "USD",
                  "inferenceDetails": {
                    "completionTokens": null,
                    "inferenceExecutionTime": 125,
                    "promptTokens": null,
                    "requestId": "request-1"
                  },
                  "notes": "API Inference",
                  "pricePerUnitUsd": 0.1,
                  "sku": "test-sku",
                  "timestamp": "2026-06-15T19:05:10.504Z",
                  "units": 1
                }
              ],
              "nextCursor": null
            }
            """;
        var handler = new RecordingHandler(_ => JsonResponse(json));
        using var client = CreateClient(handler);
        var service = CreateService(client);
        var request = new BillingUsageHistoryRequest
        {
            Currency = Currency.USD,
            StartTimestamp = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc),
            EndTimestamp = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            PageSize = 250
        };

        var response = await service.GetBillingUsageHistoryAsync(request);

        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal("/api/v1/billing/usage-history", handler.RequestUri!.AbsolutePath);
        Assert.Equal(
            "?currency=USD&endTimestamp=2026-07-01T00%3A00%3A00.0000000Z&pageSize=250&startTimestamp=2026-06-01T00%3A00%3A00.0000000Z",
            handler.RequestUri.Query);
        Assert.Equal(new[] { "application/json" }, handler.Accept);
        Assert.True(response.IsSuccess);
        Assert.Equal(200, response.StatusCode);
        Assert.Null(response.NextCursor);
        var entry = Assert.Single(response.Data);
        Assert.Null(entry.ApiKeyId);
        Assert.NotNull(entry.InferenceDetails);
        Assert.Null(entry.InferenceDetails.CompletionTokens);
        Assert.Equal(125, entry.InferenceDetails.InferenceExecutionTime);
        Assert.Null(entry.InferenceDetails.PromptTokens);
        Assert.Equal("request-1", entry.InferenceDetails.RequestId);
        Assert.Equal(DateTimeKind.Utc, entry.Timestamp.Kind);
    }

    [Fact]
    public async Task GetBillingUsageHistoryAsync_PropagatesCallerCancellationWhileHandlerIsWaiting()
    {
        var handler = new CancellationHandler();
        using var client = CreateClient(handler);
        var service = CreateService(client);
        using var callerCancellation = new CancellationTokenSource();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));

        var request = service.GetBillingUsageHistoryAsync(
            new BillingUsageHistoryRequest(),
            callerCancellation.Token);

        await handler.RequestStarted.WaitAsync(timeout.Token);
        callerCancellation.Cancel();
        await handler.CancellationObserved.WaitAsync(timeout.Token);
        var exception = await Assert.ThrowsAsync<VeniceAIException>(
            () => request.WaitAsync(timeout.Token));

        Assert.IsAssignableFrom<OperationCanceledException>(exception.InnerException);
    }

    [Fact]
    public async Task GetBillingUsageHistoryAsync_PreservesValidBase64UrlCursor()
    {
        const string cursor = "AZq3fK9tXhIVDm2j4vN8cQwYt1sB6uEoLxRgPzKaJdHfM5nC7yW0K3w";
        var json = JsonSerializer.Serialize(new { data = Array.Empty<object>(), nextCursor = cursor });
        var handler = new RecordingHandler(_ => JsonResponse(json));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest { Cursor = cursor });

        Assert.Equal("/api/v1/billing/usage-history", handler.RequestUri!.AbsolutePath);
        Assert.Equal($"?cursor={cursor}", handler.RequestUri.Query);
        Assert.Equal(cursor, response.NextCursor);
    }

    [Fact]
    public async Task GetBillingUsageHistoryAsync_EscapesInvalidCursorBeforeServerRejection()
    {
        var cursor = "opaque%2Fsegment+part/_?&= value-" + new string('A', 480);
        Assert.Equal(513, cursor.Length);
        var handler = new RecordingHandler(_ => JsonResponse("{\"error\":\"invalid cursor\"}", HttpStatusCode.BadRequest));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var exception = await Assert.ThrowsAsync<VeniceAIException>(
            () => service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest { Cursor = cursor }));

        Assert.Contains("invalid cursor", exception.Message);
        var expectedQuery = "?cursor=opaque%252Fsegment%2Bpart%2F_%3F%26%3D%20value-" + new string('A', 480);
        Assert.Equal(expectedQuery, handler.RequestUri!.Query);
    }

    [Fact]
    public async Task GetBillingUsageHistoryAsync_RejectsCursorWithAnyFirstPageFilter()
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);
        Action<BillingUsageHistoryRequest>[] filters =
        [
            request => request.Currency = Currency.USD,
            request => request.EndTimestamp = new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc),
            request => request.PageSize = 100,
            request => request.StartTimestamp = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc)
        ];

        foreach (var addFilter in filters)
        {
            var request = new BillingUsageHistoryRequest { Cursor = "opaque" };
            addFilter(request);

            await Assert.ThrowsAsync<ArgumentException>(
                () => service.GetBillingUsageHistoryAsync(request));
        }

        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData(9)]
    [InlineData(1001)]
    public async Task GetBillingUsageHistoryAsync_RejectsPageSizeOutsideContractRange(int pageSize)
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest { PageSize = pageSize }));

        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData("usd")]
    [InlineData("VCU")]
    [InlineData("")]
    public async Task GetBillingUsageHistoryAsync_RejectsUnsupportedCurrency(string currency)
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest { Currency = currency }));

        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task GetBillingUsageHistoryAsync_RejectsNonIncreasingTimestampRange()
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);
        var timestamp = new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest
            {
                StartTimestamp = timestamp,
                EndTimestamp = timestamp
            }));
        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task GetBillingUsageAnalyticsAsync_SerializesExactDateQueryAndDecodesCaseSensitiveFields()
    {
        const string json = """
            {
              "lookback": "2026-01-01:2026-01-31",
              "byDate": [ { "date": "2026-01-15", "USD": 0.5, "DIEM": 10.25 } ],
              "byModel": [
                {
                  "modelName": "Test Model",
                  "unitType": "tokens",
                  "modelType": null,
                  "totalUsd": 0.4,
                  "totalDiem": 12.5,
                  "totalUnits": 50000
                }
              ],
              "byModelDaily": [ { "date": 1768435200000, "Test Model": 5.5 } ],
              "topModels": [ "Test Model" ],
              "byKey": [
                {
                  "apiKeyId": null,
                  "description": "Web App",
                  "totalUsd": 0,
                  "totalDiem": 4,
                  "totalUnits": 25000
                }
              ],
              "byKeyDaily": [ { "date": 1768435200000, "Web App": 2 } ],
              "topKeyNames": [ "Web App" ]
            }
            """;
        var handler = new RecordingHandler(_ => JsonResponse(json));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        var response = await service.GetBillingUsageAnalyticsAsync(new BillingUsageAnalyticsRequest
        {
            StartDate = "2026-01-01",
            EndDate = "2026-01-31"
        });

        Assert.Equal(HttpMethod.Get, handler.Method);
        Assert.Equal("/api/v1/billing/usage-analytics", handler.RequestUri!.AbsolutePath);
        Assert.Equal("?startDate=2026-01-01&endDate=2026-01-31", handler.RequestUri.Query);
        Assert.Equal(new[] { "application/json" }, handler.Accept);
        var byDate = Assert.Single(response.ByDate);
        Assert.Equal(0.5, byDate.Usd);
        Assert.Equal(10.25, byDate.Diem);
        var byModel = Assert.Single(response.ByModel);
        Assert.Null(byModel.ModelType);
        Assert.Null(byModel.Breakdown);
        Assert.Null(Assert.Single(response.ByKey).ApiKeyId);
    }

    [Fact]
    public async Task GetBillingUsageAnalyticsAsync_SerializesLookbackQuery()
    {
        var handler = new RecordingHandler(_ => JsonResponse(EmptyAnalyticsJson()));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await service.GetBillingUsageAnalyticsAsync(new BillingUsageAnalyticsRequest { Lookback = "90d" });

        Assert.Equal("?lookback=90d", handler.RequestUri!.Query);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0d")]
    [InlineData("01d")]
    [InlineData("91d")]
    [InlineData("7D")]
    [InlineData("7")]
    public async Task GetBillingUsageAnalyticsAsync_RejectsInvalidLookback(string lookback)
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetBillingUsageAnalyticsAsync(new BillingUsageAnalyticsRequest { Lookback = lookback }));

        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData(null, "2026-01-31")]
    [InlineData("2026-01-01", null)]
    [InlineData("2026-02-30", "2026-03-01")]
    [InlineData("2026-1-01", "2026-01-31")]
    [InlineData("2026-03-02", "2026-03-01")]
    public async Task GetBillingUsageAnalyticsAsync_RejectsInvalidDateRange(string? startDate, string? endDate)
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.GetBillingUsageAnalyticsAsync(new BillingUsageAnalyticsRequest
            {
                StartDate = startDate,
                EndDate = endDate
            }));

        Assert.Equal(0, handler.Calls);
    }

    [Fact]
    public async Task BillingRequestMethods_RejectNullRequests()
    {
        var handler = new RecordingHandler(_ => JsonResponse("{}"));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.GetBillingUsageHistoryAsync(null!));
        await Assert.ThrowsAsync<ArgumentNullException>(
            () => service.GetBillingUsageAnalyticsAsync(null!));
        Assert.Equal(0, handler.Calls);
    }

    [Theory]
    [InlineData("balance")]
    [InlineData("history")]
    [InlineData("analytics")]
    public async Task NewBillingMethods_PreserveNonSuccessResponseBehavior(string endpoint)
    {
        var handler = new RecordingHandler(_ => JsonResponse("{\"error\":\"billing failed\"}", HttpStatusCode.BadRequest));
        using var client = CreateClient(handler);
        var service = CreateService(client);

        async Task InvokeAsync()
        {
            if (endpoint == "balance")
                await service.GetBillingBalanceAsync();
            else if (endpoint == "history")
                await service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest());
            else
                await service.GetBillingUsageAnalyticsAsync(new BillingUsageAnalyticsRequest());
        }

        var exception = await Assert.ThrowsAsync<VeniceAIException>(InvokeAsync);

        Assert.Contains("API Error (Status: 400)", exception.Message);
        Assert.Contains("billing failed", exception.Message);
        Assert.Equal(1, handler.Calls);
    }

    [Fact]
    public async Task LegacyBillingMethod_PreservesFractionalExecutionTimeAndNullableRequestId()
    {
        const string json = """
            {
              "data": [
                {
                  "amount": -0.1,
                  "currency": "USD",
                  "inferenceDetails": {
                    "completionTokens": 1,
                    "inferenceExecutionTime": 125.5,
                    "promptTokens": 2,
                    "requestId": null
                  },
                  "notes": "API Inference",
                  "pricePerUnitUsd": 0.1,
                  "sku": "test-sku",
                  "timestamp": "2026-06-15T19:05:10.504Z",
                  "units": 1
                }
              ],
              "pagination": {
                "limit": 10,
                "page": 1,
                "total": 1,
                "totalPages": 1
              }
            }
            """;
        var handler = new RecordingHandler(_ => JsonResponse(json));
        using var client = CreateClient(handler);
        var service = CreateService(client);

#pragma warning disable CS0618
        var response = await service.GetBillingUsageAsync(new BillingUsageRequest());
#pragma warning restore CS0618

        var details = Assert.Single(response.Data).InferenceDetails;
        Assert.NotNull(details);
        Assert.Equal(125.5, details.InferenceExecutionTime);
        Assert.Null(details.RequestId);
    }

    [Fact]
    public async Task LegacyBillingMethod_RemainsObsoleteAndUsesOriginalRoute()
    {
        const string json = "{\"data\":[],\"pagination\":{\"limit\":10,\"page\":1,\"total\":0,\"totalPages\":0}}";
        var handler = new RecordingHandler(_ => JsonResponse(json));
        using var client = CreateClient(handler);
        var service = CreateService(client);

#pragma warning disable CS0618
        var response = await service.GetBillingUsageAsync(new BillingUsageRequest());
#pragma warning restore CS0618

        Assert.Equal("/api/v1/billing/usage", handler.RequestUri!.AbsolutePath);
        Assert.Empty(handler.RequestUri.Query);
        Assert.False(response.IsSuccess);
        Assert.Equal(0, response.StatusCode);
        Assert.NotNull(typeof(IBillingService)
            .GetMethod(nameof(IBillingService.GetBillingUsageAsync))!
            .GetCustomAttribute<ObsoleteAttribute>());
        Assert.NotNull(typeof(BillingService)
            .GetMethod(nameof(BillingService.GetBillingUsageAsync))!
            .GetCustomAttribute<ObsoleteAttribute>());
    }

    [Fact]
    public async Task NewInterfaceDefaults_PreserveLegacyImplementers()
    {
        IBillingService service = new LegacyBillingService();

        await Assert.ThrowsAsync<NotSupportedException>(
            async () => await service.GetBillingBalanceAsync());
        await Assert.ThrowsAsync<NotSupportedException>(
            async () => await service.GetBillingUsageHistoryAsync(new BillingUsageHistoryRequest()));
        await Assert.ThrowsAsync<NotSupportedException>(
            async () => await service.GetBillingUsageAnalyticsAsync(new BillingUsageAnalyticsRequest()));
    }

    private static BillingService CreateService(HttpClient client) =>
        new(client, "test-key", NullLogger<BaseHttpService>.Instance);

    private static HttpClient CreateClient(HttpMessageHandler handler) =>
        new(handler)
        {
            BaseAddress = new Uri("https://example.invalid/api/v1/")
        };

    private static HttpResponseMessage JsonResponse(string content, HttpStatusCode statusCode = HttpStatusCode.OK) =>
        new(statusCode)
        {
            Content = new StringContent(content, Encoding.UTF8, "application/json")
        };

    private static string EmptyAnalyticsJson() => """
        {
          "lookback": "7d",
          "byDate": [],
          "byModel": [],
          "byModelDaily": [],
          "topModels": [],
          "byKey": [],
          "byKeyDaily": [],
          "topKeyNames": []
        }
        """;

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responseFactory;

        public RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> responseFactory)
        {
            _responseFactory = responseFactory;
        }

        public int Calls { get; private set; }

        public HttpMethod? Method { get; private set; }

        public Uri? RequestUri { get; private set; }

        public string[] Accept { get; private set; } = [];

        public string? Authorization { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Calls++;
            Method = request.Method;
            RequestUri = request.RequestUri;
            Accept = request.Headers.Accept.Select(value => value.MediaType).OfType<string>().ToArray();
            Authorization = request.Headers.Authorization?.ToString();
            return Task.FromResult(_responseFactory(request));
        }
    }

    private sealed class CancellationHandler : HttpMessageHandler
    {
        private readonly TaskCompletionSource<bool> _requestStarted = new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly TaskCompletionSource<bool> _cancellationObserved = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public Task RequestStarted => _requestStarted.Task;

        public Task CancellationObserved => _cancellationObserved.Task;

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            _requestStarted.TrySetResult(true);

            try
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _cancellationObserved.TrySetResult(true);
                throw;
            }

            throw new InvalidOperationException("The request completed without cancellation.");
        }
    }

    private sealed class LegacyBillingService : IBillingService
    {
        [Obsolete("Legacy implementation of the sunset endpoint.")]
        public Task<BillingUsageResponse> GetBillingUsageAsync(
            BillingUsageRequest request,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new BillingUsageResponse());
    }
}
