// <copyright file="SaveCrmPartnerCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Handles <see cref="SaveCrmPartnerCommand"/>.</summary>
/// <param name="partners">The partners.</param>
/// <param name="tiers">The tiers.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmPartnerCommandHandler(
    IRepository<CrmPartner> partners,
    IRepository<CrmPartnerTier> tiers,
    CrmReferences references,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmPartnerCommand, CrmPartnerDto>
{
    /// <inheritdoc/>
    public Task<CrmPartnerDto> Handle(SaveCrmPartnerCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmPartnerDto> HandleCoreAsync(SaveCrmPartnerCommand request, CancellationToken cancellationToken)
    {
        var partner = request.Id is { } id
            ? await partners.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmPartner), id)
            : new CrmPartner();
        await references.EnsureAccountAsync(request.AccountId.Value, "account_id", cancellationToken).ConfigureAwait(false);
        partner.Name = request.Name ?? partner.Name;
        partner.AccountId = request.AccountId.HasValue ? request.AccountId.Value : partner.AccountId;
        partner.PartnerType = request.PartnerType ?? partner.PartnerType;
        partner.Status = request.Status ?? partner.Status;
        partner.ContactEmail = request.ContactEmail.HasValue ? request.ContactEmail.Value : partner.ContactEmail;
        partner.JoinedOn = request.JoinedOn.HasValue ? request.JoinedOn.Value : partner.JoinedOn;
        if (request.Id is null)
        {
            await partners.AddAsync(partner, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            partners.Update(partner);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var tier = partner.TierId is { } key ? await tiers.GetByIdAsync(key, cancellationToken).ConfigureAwait(false) : null;
        return CrmPartnerDto.From(partner, tier);
    }
}
