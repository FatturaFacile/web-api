// <copyright file="TaxF24Store.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TaxPayments;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Finds the delegations of the company and checks and presents them.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="lines">The lines.</param>
/// <param name="codes">The catalogue.</param>
/// <param name="profiles">The fiscal profile.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TaxF24Store(
    IRepository<TaxF24Delegation> delegations,
    IRepository<TaxF24Line> lines,
    IRepository<TaxPaymentCode> codes,
    TaxpayerProfiles profiles,
    IMapper mapper)
{
    /// <summary>Gets a delegation of the company.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked delegation.</returns>
    public Task<TaxF24Delegation> RequireAsync(Guid id, CancellationToken cancellationToken) => RequireCoreAsync(id, cancellationToken);

    /// <summary>Gets a delegation of the company that can still change.</summary>
    /// <param name="id">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked delegation.</returns>
    public Task<TaxF24Delegation> RequireEditableAsync(Guid id, CancellationToken cancellationToken) => RequireEditableCoreAsync(id, cancellationToken);

    /// <summary>Lists the lines of a delegation in their order.</summary>
    /// <param name="delegationId">The delegation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<TaxF24Line>> LinesOfAsync(Guid delegationId, CancellationToken cancellationToken) => LinesCoreAsync(delegationId, cancellationToken);

    /// <summary>Gets the active catalogue by code; a code of the company wins over a shared one.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalogue.</returns>
    public Task<IReadOnlyDictionary<string, TaxPaymentCode>> CatalogAsync(CancellationToken cancellationToken) => CatalogCoreAsync(cancellationToken);

    /// <summary>Runs every check of a delegation.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The failed checks.</returns>
    public Task<IReadOnlyList<TaxF24IssueDto>> CheckAsync(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows, CancellationToken cancellationToken) =>
        CheckCoreAsync(delegation, rows, cancellationToken);

    /// <summary>Presents a delegation with its lines.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="rows">The lines.</param>
    /// <returns>The DTO.</returns>
    public TaxF24Dto Present(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows) =>
        mapper.Map<TaxF24Dto>(delegation) with { Lines = [.. rows.Select(mapper.Map<TaxF24LineDto>)] };

    private async Task<TaxF24Delegation> RequireCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var delegation = await delegations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return delegation is { IsDeleted: false } ? delegation : throw TaxPaymentErrors.F24NotFound();
    }

    private async Task<TaxF24Delegation> RequireEditableCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var delegation = await RequireCoreAsync(id, cancellationToken).ConfigureAwait(false);
        return TaxF24Statuses.IsEditable(delegation.Status) ? delegation : throw TaxPaymentErrors.F24NotEditable(delegation.Status);
    }

    private async Task<IReadOnlyList<TaxF24Line>> LinesCoreAsync(Guid delegationId, CancellationToken cancellationToken)
    {
        var rows = await lines.ListAsync(l => l.DelegationId == delegationId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(l => l.Position).ThenBy(l => l.Id)];
    }

    private async Task<IReadOnlyDictionary<string, TaxPaymentCode>> CatalogCoreAsync(CancellationToken cancellationToken)
    {
        var active = await codes.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        return active.GroupBy(c => c.Code, StringComparer.Ordinal)
            .ToDictionary(g => g.Key, g => g.OrderBy(c => c.TenantId is null).First(), StringComparer.Ordinal);
    }

    private async Task<IReadOnlyList<TaxF24IssueDto>> CheckCoreAsync(TaxF24Delegation delegation, IReadOnlyList<TaxF24Line> rows, CancellationToken cancellationToken)
    {
        var catalog = await CatalogCoreAsync(cancellationToken).ConfigureAwait(false);
        var profile = await profiles.CurrentAsync(cancellationToken).ConfigureAwait(false);
        return TaxF24Rules.Check(delegation, rows, catalog, profile.OverdueTaxRollsAmount);
    }
}
