// <copyright file="SaveCrmPartnerTierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="SaveCrmPartnerTierCommand"/>.</summary>
/// <param name="tiers">The tiers.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmPartnerTierCommandHandler(IRepository<CrmPartnerTier> tiers, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmPartnerTierCommand, CrmPartnerTierDto>
{
    /// <inheritdoc/>
    public Task<CrmPartnerTierDto> Handle(SaveCrmPartnerTierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmPartnerTierDto> HandleCoreAsync(SaveCrmPartnerTierCommand request, CancellationToken cancellationToken)
    {
        var tier = request.Id is { } id
            ? await tiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmPartnerTier), id)
            : new CrmPartnerTier();
        if (request.Code is { } code && !string.Equals(code, tier.Code, StringComparison.Ordinal))
        {
            if (await tiers.AnyAsync(t => t.Code == code, cancellationToken).ConfigureAwait(false))
            {
                throw new FieldRuleViolationException("crm_code_taken", "code", "The code is already in use.");
            }

            tier.Code = code;
        }

        tier.Name = request.Name ?? tier.Name;
        tier.Rank = request.Rank ?? tier.Rank;
        tier.MinAnnualRevenue = request.MinAnnualRevenue ?? tier.MinAnnualRevenue;
        tier.DiscountPercent = request.DiscountPercent ?? tier.DiscountPercent;
        tier.MdfPercent = request.MdfPercent ?? tier.MdfPercent;
        if (request.Id is null)
        {
            await tiers.AddAsync(tier, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            tiers.Update(tier);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmPartnerTierDto.From(tier);
    }
}
