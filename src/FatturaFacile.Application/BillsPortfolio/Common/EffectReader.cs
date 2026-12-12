// <copyright file="EffectReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Protests;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// Turns effects into their answers, with the names of the parties and, for a single effect, its allocations, events and renewals.
/// </summary>
/// <param name="effects">The effects.</param>
/// <param name="allocations">The allocations.</param>
/// <param name="events">The audit trail.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="attachments">The scans.</param>
/// <param name="dossiers">The protest cases.</param>
public sealed class EffectReader(
    IRepository<PortfolioEffect> effects,
    IRepository<EffectAllocation> allocations,
    IRepository<EffectLifecycleEvent> events,
    IRepository<Contact> contacts,
    IMapper mapper,
    IRepository<PortfolioEffectAttachment> attachments,
    IRepository<ProtestDossier> dossiers)
{
    /// <summary>Maps effects, naming their parties.</summary>
    /// <param name="rows">The effects.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers, in the same order.</returns>
    public Task<IReadOnlyList<EffectDto>> PresentAsync(IReadOnlyList<PortfolioEffect> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Reads one effect in full.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The effect in full.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The effect does not exist.</exception>
    public async Task<EffectDto> DetailAsync(Guid id, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        var shown = (await PresentAsync([effect], cancellationToken).ConfigureAwait(false))[0];
        var covered = await allocations.ListAsync(a => a.PortfolioEffectId == id, cancellationToken).ConfigureAwait(false);
        var trail = await events.ListAsync(e => e.PortfolioEffectId == id, cancellationToken).ConfigureAwait(false);
        var renewals = await effects.ListAsync(e => e.RenewedFromEffectId == id, cancellationToken).ConfigureAwait(false);
        var scans = await attachments.ListAsync(a => a.PortfolioEffectId == id, cancellationToken).ConfigureAwait(false);
        var cases = await dossiers.ListAsync(d => d.PortfolioEffectId == id, cancellationToken).ConfigureAwait(false);
        return shown with
        {
            Attachments = [.. scans.OrderBy(a => a.Side, StringComparer.Ordinal).Select(mapper.Map<AttachmentDto>)],
            Dossiers = [.. cases.OrderBy(d => d.CreatedAt).ThenBy(d => d.CaseNumber, StringComparer.Ordinal).Select(mapper.Map<DossierDto>)],
            Allocations = [.. covered.OrderBy(a => a.CreatedAt).ThenBy(a => a.Id).Select(mapper.Map<AllocationDto>)],
            Events = [.. trail.OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).Select(mapper.Map<EffectEventDto>)],
            Renewals = [.. renewals.OrderBy(e => e.DueDate).Select(mapper.Map<EffectRenewalDto>)],
        };
    }

    private async Task<IReadOnlyList<EffectDto>> PresentCoreAsync(IReadOnlyList<PortfolioEffect> rows, CancellationToken cancellationToken)
    {
        var ids = rows.SelectMany(e => new[] { e.CustomerId, e.SupplierId, e.EndorsedToSupplierId }).OfType<Guid>().Distinct().ToList();
        var names = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id, c => new ContactRefDto(c.Id, c.DisplayName));
        var effectIds = rows.Select(e => e.Id).ToList();
        var counts = (await attachments.ListAsync(a => effectIds.Contains(a.PortfolioEffectId), cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.PortfolioEffectId)
            .ToDictionary(g => g.Key, g => g.Count());
        ContactRefDto? Named(Guid? id) => id is { } key ? names.GetValueOrDefault(key) : null;
        return [.. rows.Select(e => mapper.Map<EffectDto>(e) with { Customer = Named(e.CustomerId), Supplier = Named(e.SupplierId), EndorsedTo = Named(e.EndorsedToSupplierId), AttachmentsCount = counts.GetValueOrDefault(e.Id) })];
    }
}
