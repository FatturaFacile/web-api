// <copyright file="OptOutOmniConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="OptOutOmniConsentCommand"/>.</summary>
/// <param name="consents">The consents.</param>
/// <param name="register">The consent register.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OptOutOmniConsentCommandHandler(IRepository<OmniContactConsent> consents, OmniConsents register, IUnitOfWork unitOfWork)
    : IRequestHandler<OptOutOmniConsentCommand, OmniConsentDto>
{
    /// <inheritdoc/>
    public Task<OmniConsentDto> Handle(OptOutOmniConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OmniConsentDto> HandleCoreAsync(OptOutOmniConsentCommand request, CancellationToken cancellationToken)
    {
        var consent = await consents.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (consent is not { IsDeleted: false })
        {
            throw OmniErrors.ConsentNotFound();
        }

        register.OptOut(consent, request.Reason);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return register.Present(consent);
    }
}
