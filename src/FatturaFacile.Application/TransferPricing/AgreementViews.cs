// <copyright file="AgreementViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reads the agreements of the active tenant and adds the names of their entities.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="directory">The directory of the entities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class AgreementViews(IRepository<TransferPricingAgreement> agreements, ConsolidationTenantDirectory directory, IMapper mapper)
{
    /// <summary>Reads an agreement.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entity.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">When the tenant has no such agreement.</exception>
    public async Task<TransferPricingAgreement> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.AgreementNotFound();

    /// <summary>Builds the view of an agreement.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public async Task<AgreementDto> ViewAsync(TransferPricingAgreement agreement, CancellationToken cancellationToken)
    {
        var rows = await WithNamesAsync([mapper.Map<AgreementDto>(agreement)], cancellationToken).ConfigureAwait(false);
        return rows[0];
    }

    /// <summary>Adds the entity names to the views.</summary>
    /// <param name="views">The views.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views with the names.</returns>
    public Task<IReadOnlyList<AgreementDto>> WithNamesAsync(IReadOnlyList<AgreementDto> views, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(views);
        return NamedAsync(views, cancellationToken);
    }

    private async Task<IReadOnlyList<AgreementDto>> NamedAsync(IReadOnlyList<AgreementDto> views, CancellationToken cancellationToken)
    {
        Guid[] ids = [.. views.SelectMany(v => new[] { v.ProviderTenantId, v.RecipientTenantId }).Distinct()];
        var names = await directory.NamesAsync(ids, cancellationToken).ConfigureAwait(false);
        return
        [
            .. views.Select(v => v with
            {
                ProviderName = names.GetValueOrDefault(v.ProviderTenantId) ?? v.ProviderTenantId.ToString(),
                RecipientName = names.GetValueOrDefault(v.RecipientTenantId) ?? v.RecipientTenantId.ToString(),
            }),
        ];
    }
}
