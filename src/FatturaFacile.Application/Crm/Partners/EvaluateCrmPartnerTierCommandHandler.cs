// <copyright file="EvaluateCrmPartnerTierCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="EvaluateCrmPartnerTierCommand"/>.</summary>
/// <param name="partners">The partners.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="program">The programme.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EvaluateCrmPartnerTierCommandHandler(
    IRepository<CrmPartner> partners,
    IRepository<CrmPartnerTier> tiers,
    CrmPartnerProgram program,
    IUnitOfWork unitOfWork)
    : IRequestHandler<EvaluateCrmPartnerTierCommand, CrmPartnerDto>
{
    /// <inheritdoc/>
    public Task<CrmPartnerDto> Handle(EvaluateCrmPartnerTierCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmPartnerDto> HandleCoreAsync(EvaluateCrmPartnerTierCommand request, CancellationToken cancellationToken)
    {
        var partner = await partners.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmPartner), request.Id);
        _ = await program.EvaluateAsync(partner, cancellationToken).ConfigureAwait(false);
        partners.Update(partner);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var tier = partner.TierId is { } key ? await tiers.GetByIdAsync(key, cancellationToken).ConfigureAwait(false) : null;
        return CrmPartnerDto.From(partner, tier);
    }
}
