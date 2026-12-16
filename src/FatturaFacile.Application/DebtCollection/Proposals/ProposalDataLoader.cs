// <copyright file="ProposalDataLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>
/// Loads what the proposal is built from: the open, partially paid and disputed items due within sixty days of the day (except the charge
/// items of earlier notices), their customers and dunning cases, the holds in force and the interest already posted.
/// </summary>
/// <param name="items">The open items.</param>
/// <param name="contacts">The customers.</param>
/// <param name="cases">The dunning cases.</param>
/// <param name="holds">The source of the holds.</param>
/// <param name="ledger">The interest already posted.</param>
/// <param name="jurisdictions">The jurisdiction resolver.</param>
/// <param name="executor">The query executor.</param>
public sealed class ProposalDataLoader(
    IRepository<ReceivableOpenItem> items,
    IRepository<Contact> contacts,
    IRepository<DunningCase> cases,
    IDunningHoldSource holds,
    NoticeInterestLedger ledger,
    DebtJurisdictionResolver jurisdictions,
    IQueryExecutor executor)
{
    /// <summary>The document type of the open item that carries the interest and fees of a notice.</summary>
    public const string ChargeDocumentType = "dunning_charge";

    private const int HorizonDays = 60;

    /// <summary>Loads the data of a proposal.</summary>
    /// <param name="filters">What narrows the proposal.</param>
    /// <param name="asOf">The day the proposal is built for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    public Task<ProposalData> LoadAsync(ProposalFilters filters, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return LoadCoreAsync(filters, asOf, cancellationToken);
    }

    private static IQueryable<ReceivableOpenItem> Narrow(IQueryable<ReceivableOpenItem> query, ProposalFilters filters)
    {
        if (filters.CustomerId is { } customer)
        {
            query = query.Where(i => i.CustomerId == customer);
        }

        if (!string.IsNullOrEmpty(filters.Currency))
        {
            var currency = filters.Currency;
            query = query.Where(i => i.Currency == currency);
        }

        if (filters.ItemIds is { } itemIds)
        {
            var ids = itemIds.ToList();
            query = query.Where(i => ids.Contains(i.Id));
        }

        return query;
    }

    private async Task<ProposalData> LoadCoreAsync(ProposalFilters filters, DateOnly asOf, CancellationToken cancellationToken)
    {
        var companyCountry = await jurisdictions.CompanyCountryAsync(cancellationToken).ConfigureAwait(false);
        var statuses = new[] { ReceivableStatus.Open, ReceivableStatus.PartiallyPaid, ReceivableStatus.Disputed }.Select(s => s.ToWire()).ToList();
        var horizon = asOf.AddDays(HorizonDays);
        var query = items.Query().Where(i => statuses.Contains(i.Status) && i.OpenAmount > 0m && i.DocumentType != ChargeDocumentType && i.DueDate <= horizon);
        var found = await executor.ToListAsync(Narrow(query, filters), cancellationToken).ConfigureAwait(false);
        var ordered = found.OrderBy(i => i.DueDate).ThenBy(i => i.DocumentNumber, StringComparer.Ordinal).ToList();
        if (ordered.Count == 0)
        {
            return new ProposalData(asOf, companyCountry, ordered, new Dictionary<Guid, Contact>(), new Dictionary<Guid, DunningCase>(), [], new Dictionary<Guid, decimal>());
        }

        var customerIds = ordered.Select(i => i.CustomerId).Distinct().ToList();
        var itemIds = ordered.ConvertAll(i => i.Id);
        var customers = await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var known = await cases.ListAsync(c => itemIds.Contains(c.ReceivableItemId), cancellationToken).ConfigureAwait(false);
        return new ProposalData(
            asOf,
            companyCountry,
            ordered,
            customers.ToDictionary(c => c.Id),
            known.ToDictionary(c => c.ReceivableItemId),
            await holds.ListAsync(cancellationToken).ConfigureAwait(false),
            await ledger.PostedAsync(itemIds, cancellationToken).ConfigureAwait(false));
    }
}
