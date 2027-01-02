// <copyright file="EvaluateCrmPartnerTiersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="EvaluateCrmPartnerTiersCommand"/>.</summary>
/// <param name="partners">The partners.</param>
/// <param name="program">The programme.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EvaluateCrmPartnerTiersCommandHandler(IRepository<CrmPartner> partners, CrmPartnerProgram program, IUnitOfWork unitOfWork)
    : IRequestHandler<EvaluateCrmPartnerTiersCommand, CrmTiersChangedDto>
{
    /// <inheritdoc/>
    public async Task<CrmTiersChangedDto> Handle(EvaluateCrmPartnerTiersCommand request, CancellationToken cancellationToken)
    {
        var changed = 0;
        foreach (var partner in await partners.ListAsync(p => p.Status == CrmPartnerStatuses.Active, cancellationToken).ConfigureAwait(false))
        {
            changed += await program.EvaluateAsync(partner, cancellationToken).ConfigureAwait(false) ? 1 : 0;
            partners.Update(partner);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CrmTiersChangedDto(changed);
    }
}
