// <copyright file="DssDrillDownBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Pages the ledger records behind an indicator, newest first.</summary>
/// <param name="ledger">The ledger reader.</param>
/// <param name="master">The master data.</param>
public sealed class DssDrillDownBuilder(DssLedgerReader ledger, DssMasterData master)
{
    private const string JournalRoute = "/api/v1/general-ledger/journals/";
    private const string DashboardsRoute = "/api/v1/business-intelligence/dashboards";
    private const string ExplorerRoute = "/api/v1/business-intelligence/explorer/run";

    /// <summary>Builds the page.</summary>
    /// <param name="filter">The filter.</param>
    /// <param name="request">The metric, entity and page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    internal async Task<DssDrillDownDto> BuildAsync(DssFilter filter, GetDssDrillDownQuery request, CancellationToken cancellationToken)
    {
        var workspace = await ledger.LoadAsync(filter, cancellationToken).ConfigureAwait(false);
        var category = Enum.Parse<DssCategory>(request.Metric!, ignoreCase: true);
        var sign = DssLedgerMath.Sign(category);
        var entity = Guid.TryParse(request.EntityId, out var parsed) ? parsed : (Guid?)null;
        var records = workspace.Facts
            .Where(f => IsListed(f, filter, category) && (entity is not { } id || Matches(f, request.EntityType, id)))
            .OrderByDescending(f => f.Date)
            .ThenBy(f => f.Id)
            .ToList();
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? 50;
        var items = records.Skip((int)Math.Min((long)(page - 1) * perPage, records.Count)).Take(perPage).ToList();
        var names = await master.ContactNamesAsync([.. items.Where(f => f.CounterpartyId != null).Select(f => f.CounterpartyId!.Value)], cancellationToken).ConfigureAwait(false);

        return new DssDrillDownDto
        {
            Metric = request.Metric!,
            Currency = filter.Currency,
            Data = [.. items.Select(f => Record(f, sign, names))],
            Pagination = new DssPaginationDto(page, perPage, records.Count, Math.Max((records.Count + perPage - 1) / perPage, 1)),
            TotalAmount = Math.Round(records.Sum(f => f.Amount ?? 0m) * sign, 4, MidpointRounding.AwayFromZero),
            Links = new DssDrillLinksDto(DashboardsRoute, ExplorerRoute),
        };
    }

    private static bool IsListed(DssFact fact, DssFilter filter, DssCategory category) =>
        fact.Category == category && fact.Date >= filter.From && fact.Date <= filter.To && DssLedgerMath.Counts(fact);

    private static bool Matches(DssFact fact, string? entityType, Guid id) => entityType switch
    {
        DssVocabulary.Customer => fact.CounterpartyId == id,
        DssVocabulary.CostCenter => fact.CostCenterId == id,
        _ => fact.LegalEntityId == id,
    };

    private static DssDrillRecordDto Record(DssFact fact, int sign, IReadOnlyDictionary<Guid, string> names) => new()
    {
        Id = fact.Id,
        PostingDate = fact.Date,
        AccountCode = fact.AccountCode,
#pragma warning disable CA1308 // The wire contract of the categories is lower case.
        Category = fact.Category.ToString().ToLowerInvariant(),
#pragma warning restore CA1308
        Counterparty = fact.CounterpartyId is { } id ? new DssCounterpartyDto(id, names.GetValueOrDefault(id)) : null,
        CostCenterId = fact.CostCenterId,
        LegalEntityId = fact.LegalEntityId,
        TransactionCurrency = fact.TransactionCurrency,
        AmountTransaction = fact.AmountTransaction * sign,
        AmountReporting = fact.Amount * sign,
        Source = new DssSourceDto("journal_entry", fact.JournalEntryId),
        Links = new DssRecordLinksDto(JournalRoute + fact.JournalEntryId.ToString(), ExplorerRoute),
    };
}
