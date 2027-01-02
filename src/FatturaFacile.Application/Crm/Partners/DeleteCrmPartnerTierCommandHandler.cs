// <copyright file="DeleteCrmPartnerTierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="DeleteCrmPartnerTierCommand"/>.</summary>
/// <param name="tiers">The tiers.</param>
/// <param name="partners">The partners.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCrmPartnerTierCommandHandler(IRepository<CrmPartnerTier> tiers, IRepository<CrmPartner> partners, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCrmPartnerTierCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCrmPartnerTierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCrmPartnerTierCommand request, CancellationToken cancellationToken)
    {
        var tier = await tiers.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPartnerTier), request.Id);
        var tierId = tier.Id;
        foreach (var partner in await partners.ListAsync(p => p.TierId == tierId, cancellationToken).ConfigureAwait(false))
        {
            partner.TierId = null;
            partners.Update(partner);
        }

        tiers.Remove(tier);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
