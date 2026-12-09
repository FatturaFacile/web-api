// <copyright file="LedgerReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Reads ledger entries with the name of their agent, their invoice and, when asked, their movements.
/// </summary>
/// <param name="entries">The entries.</param>
/// <param name="movements">The movements.</param>
/// <param name="profiles">The agent profiles.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="invoices">The invoices.</param>
public sealed class LedgerReader(
    IRepository<CommissionEntry> entries,
    IRepository<EntryMovement> movements,
    IRepository<AgentProfile> profiles,
    IRepository<SalesRepresentative> representatives,
    IRepository<Invoice> invoices)
{
    /// <summary>Gets an entry of the active tenant with its movements.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry as the client sees it.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such entry.</exception>
    public async Task<CommissionEntryDto> ShowAsync(Guid id, CancellationToken cancellationToken)
    {
        var entry = (await entries.ListAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false)).SingleOrDefault()
            ?? throw AgentCommissionsErrors.Entry();
        return (await AssembleAsync([entry], withMovements: true, cancellationToken).ConfigureAwait(false)).Single();
    }

    /// <summary>Builds the answers for entries.</summary>
    /// <param name="rows">The entries.</param>
    /// <param name="withMovements">Whether to load the movements of each entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers in the same order.</returns>
    public Task<IReadOnlyList<CommissionEntryDto>> AssembleAsync(IReadOnlyList<CommissionEntry> rows, bool withMovements, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return AssembleCoreAsync(rows, withMovements, cancellationToken);
    }

    private async Task<IReadOnlyList<CommissionEntryDto>> AssembleCoreAsync(IReadOnlyList<CommissionEntry> rows, bool withMovements, CancellationToken cancellationToken)
    {
        var profileIds = rows.Select(r => r.AgentProfileId).Distinct().ToList();
        var invoiceIds = rows.Select(r => r.InvoiceId).Distinct().ToList();
        var entryIds = rows.Select(r => r.Id).ToList();
        var agentProfiles = profileIds.Count == 0 ? [] : await profiles.ListAsync(p => profileIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var representativeIds = agentProfiles.Select(p => p.SalesRepresentativeId).Distinct().ToList();
        var people = representativeIds.Count == 0
            ? []
            : await representatives.ListAsync(r => representativeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var invoiceRows = invoiceIds.Count == 0 ? [] : await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var moves = withMovements && entryIds.Count > 0
            ? await movements.ListAsync(m => entryIds.Contains(m.EntryId), cancellationToken).ConfigureAwait(false)
            : [];

        var nameOfAgent = agentProfiles.ToDictionary(p => p.Id, p => people.FirstOrDefault(r => r.Id == p.SalesRepresentativeId)?.Name);
        var invoiceById = invoiceRows.ToDictionary(i => i.Id);
        var movesByEntry = moves
            .OrderBy(m => m.OccurredOn)
            .ThenBy(m => m.Id.ToString(), StringComparer.Ordinal)
            .ToLookup(m => m.EntryId);
        return
        [
            .. rows.Select(entry =>
            {
                _ = invoiceById.TryGetValue(entry.InvoiceId, out var invoice);
                return CommissionEntryDto.From(
                    entry,
                    nameOfAgent.GetValueOrDefault(entry.AgentProfileId),
                    invoice?.InvoiceNumber,
                    invoice?.Date,
                    withMovements ? [.. movesByEntry[entry.Id].Select(EntryMovementDto.From)] : null);
            }),
        ];
    }
}
