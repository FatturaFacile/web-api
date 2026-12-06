// <copyright file="ResendVerificationEmailCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using MediatR;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Handles <see cref="ResendVerificationEmailCommand"/>: mails a new link to an active account whose address is not
/// verified yet; anything else is silently ignored.
/// </summary>
/// <param name="accounts">The account gateway.</param>
/// <param name="issuer">The verification issuer.</param>
public sealed class ResendVerificationEmailCommandHandler(IAccountGateway accounts, EmailVerificationIssuer issuer)
    : IRequestHandler<ResendVerificationEmailCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ResendVerificationEmailCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Email!, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(string email, CancellationToken cancellationToken)
    {
        var account = await accounts.FindByEmailAsync(email.Trim(), cancellationToken).ConfigureAwait(false);
        if (account is { IsActive: true, EmailConfirmed: false })
        {
            await issuer.IssueAsync(account, cancellationToken).ConfigureAwait(false);
        }

        return true;
    }
}
