// <copyright file="CreateOpenBankingConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Handles <see cref="CreateOpenBankingConsentCommand"/> (Laravel "OpenBankingService::createConsent").</summary>
/// <param name="gateway">The provider.</param>
/// <param name="consents">The consents.</param>
/// <param name="protector">The secret protector.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateOpenBankingConsentCommandHandler(
    IOpenBankingGateway gateway,
    IRepository<OpenBankingConsent> consents,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateOpenBankingConsentCommand, OpenBankingConsentDto>
{
    /// <inheritdoc/>
    public Task<OpenBankingConsentDto> Handle(CreateOpenBankingConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenBankingConsentDto> HandleCoreAsync(CreateOpenBankingConsentCommand command, CancellationToken cancellationToken)
    {
        var iban = IbanChecks.Normalize(command.Iban.Value);
        var grant = await gateway.RequestConsentAsync(iban, cancellationToken).ConfigureAwait(false);
        var consent = new OpenBankingConsent(gateway.Name, iban, grant.ExternalConsentId, protector.Protect(grant.AccessToken), grant.Status, grant.ExpiresAt);
        await consents.AddAsync(consent, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OpenBankingPresenter.Present(consent);
    }
}
