// <copyright file="EmailVerificationIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Issues the e-mail verification link of an account: supersedes the pending links, stores the hash of a new token and
/// mails the token.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class EmailVerificationIssuer(
    IRepository<EmailVerificationToken> tokens,
    IAuthMailer mailer,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// The lifetime of a verification token.
    /// </summary>
    public static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(24);

    /// <summary>
    /// Issues and mails a verification token.
    /// </summary>
    /// <param name="account">The account to verify.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the message was handed to the transport.</returns>
    public Task IssueAsync(AccountInfo account, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        return IssueCoreAsync(account, cancellationToken);
    }

    private async Task IssueCoreAsync(AccountInfo account, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var pending = await tokens.ListAsync(t => t.UserId == account.Id && t.UsedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var previous in pending)
        {
            previous.MarkUsed(now);
            tokens.Update(previous);
        }

        var token = OpaqueToken.Generate();
        var entity = new EmailVerificationToken(account.Id, OpaqueToken.Hash(token), now.Add(TokenLifetime));
        await tokens.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await mailer.SendAsync(new AuthMail(AuthMailKind.EmailVerification, account.Email, account.Name, account.Locale, token, entity.ExpiresAt), cancellationToken).ConfigureAwait(false);
    }
}
