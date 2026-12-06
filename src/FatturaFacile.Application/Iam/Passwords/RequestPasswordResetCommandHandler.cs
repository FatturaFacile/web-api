// <copyright file="RequestPasswordResetCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Handles <see cref="RequestPasswordResetCommand"/>: issues a one-hour token for an active account and mails it. An
/// unknown or inactive address does nothing, so that the endpoint cannot be used to enumerate accounts.
/// </summary>
/// <param name="accounts">The account gateway.</param>
/// <param name="tokens">The reset token repository.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="client">The client of the request.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestPasswordResetCommandHandler(
    IAccountGateway accounts,
    IRepository<PasswordResetToken> tokens,
    IAuthMailer mailer,
    ISecurityAuditWriter audit,
    IClientInfo client,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RequestPasswordResetCommand, bool>
{
    /// <summary>
    /// The lifetime of a reset token.
    /// </summary>
    public static readonly TimeSpan TokenLifetime = TimeSpan.FromHours(1);

    /// <inheritdoc/>
    public Task<bool> Handle(RequestPasswordResetCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Email, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(string email, CancellationToken cancellationToken)
    {
        var account = await accounts.FindByEmailAsync(email.Trim(), cancellationToken).ConfigureAwait(false);
        if (account is not { IsActive: true })
        {
            return true;
        }

        var now = clock.UtcNow;
        var pending = await tokens.ListAsync(t => t.UserId == account.Id && t.UsedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var previous in pending)
        {
            previous.MarkUsed(now);
            tokens.Update(previous);
        }

        var token = OpaqueToken.Generate();
        var entity = new PasswordResetToken(account.Id, OpaqueToken.Hash(token), now.Add(TokenLifetime));
        entity.RecordOrigin(client.IpAddress, client.UserAgent);
        await tokens.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
            new SecurityAuditRecord { EventType = SecurityAuditEvents.PasswordResetRequested, SubjectUserId = account.Id, TenantId = account.PreferredTenantId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await mailer.SendAsync(new AuthMail(AuthMailKind.PasswordReset, account.Email, account.Name, account.Locale, token, entity.ExpiresAt), cancellationToken).ConfigureAwait(false);
        return true;
    }
}
