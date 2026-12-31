// <copyright file="GetOaiDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiDashboardQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="cashiers">The cashiers.</param>
/// <param name="callbacks">The callbacks.</param>
/// <param name="logs">The call log.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="queries">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetOaiDashboardQueryHandler(
    IRepository<OaiInvoice> invoices,
    IRepository<OaiReceipt> receipts,
    IRepository<OaiCompanyConfiguration> configurations,
    IRepository<OaiCashier> cashiers,
    IRepository<OaiWebhookEvent> callbacks,
    IRepository<OaiApiLog> logs,
    OaiStore store,
    IQueryExecutor queries,
    IDateTimeProvider clock) : IRequestHandler<GetOaiDashboardQuery, OaiDashboardDto>
{
    /// <inheritdoc/>
    public Task<OaiDashboardDto> Handle(GetOaiDashboardQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private static int Of(Dictionary<string, int> counts, params string[] keys) => keys.Sum(k => counts.GetValueOrDefault(k));

    private async Task<Dictionary<string, int>> ByAsync(IQueryable<OaiCount> query, CancellationToken cancellationToken) =>
        (await queries.ToListAsync(query, cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Key, c => c.Total, StringComparer.Ordinal);

    private async Task<OaiDashboardDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var since = clock.UtcNow.AddDays(-1);
        var owned = invoices.Query().Where(i => i.CompanyId == company);
        var byState = await ByAsync(owned.GroupBy(i => i.State).Select(g => new OaiCount(g.Key, g.Count())), cancellationToken).ConfigureAwait(false);
        var byCountry = await ByAsync(owned.GroupBy(i => i.Country).Select(g => new OaiCount(g.Key, g.Count())), cancellationToken).ConfigureAwait(false);
        var byStatus = await ByAsync(
            receipts.Query().Where(r => r.CompanyId == company).GroupBy(r => r.Status).Select(g => new OaiCount(g.Key, g.Count())),
            cancellationToken).ConfigureAwait(false);
        return new OaiDashboardDto
        {
            InvoicesByState = byState,
            InvoicesByCountry = byCountry,
            InvoicesFailed = Of(byState, OaiInvoiceStates.Failed, OaiInvoiceStates.Error),
            InvoicesInFlight = Of(byState, OaiInvoiceStates.Queued, OaiInvoiceStates.New, OaiInvoiceStates.Sent),
            ReceiptsByStatus = byStatus,
            Configurations = await configurations.CountAsync(c => c.CompanyId == company, cancellationToken).ConfigureAwait(false),
            Cashiers = await cashiers.CountAsync(c => c.CompanyId == company, cancellationToken).ConfigureAwait(false),
            WebhooksFailed = await callbacks.CountAsync(e => e.CompanyId == company && e.Status == OaiWebhookStatuses.Failed, cancellationToken).ConfigureAwait(false),
            WebhooksReceived = await callbacks.CountAsync(e => e.CompanyId == company, cancellationToken).ConfigureAwait(false),
            ApiCallsFailed24Hours = await logs.CountAsync(l => l.CompanyId == company && !l.Success && l.CreatedAt >= since, cancellationToken).ConfigureAwait(false),
            ApiCalls24Hours = await logs.CountAsync(l => l.CompanyId == company && l.CreatedAt >= since, cancellationToken).ConfigureAwait(false),
        };
    }
}
