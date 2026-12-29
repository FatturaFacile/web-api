// <copyright file="WithdrawConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Handles <see cref="WithdrawConsentCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="consents">The consents.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="protector">The field protection.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class WithdrawConsentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationConsent> consents,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ISecretProtector protector,
    TimeProvider timeProvider)
    : IRequestHandler<WithdrawConsentCommand, ConsentDto>
{
    /// <inheritdoc/>
    public Task<ConsentDto> Handle(WithdrawConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConsentDto> HandleCoreAsync(WithdrawConsentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequirePrivacyAsync(cancellationToken).ConfigureAwait(false);
        var consent = await consents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Consent not found.");
        if (consent.WithdrawnAt is not null)
        {
            throw AssociationErrors.Conflict("association_privacy.consent_withdrawn", "The consent has already been withdrawn.");
        }

        consent.WithdrawnAt = timeProvider.GetUtcNow().UtcDateTime;
        consents.Update(consent);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ConsentDto>(consent) with { Proof = protector.Reveal(consent.ProofProtected) };
    }
}
