// <copyright file="BootstrapSupportUserCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Domain.Exceptions;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.SupportBootstrap;

/// <summary>
/// Handles <see cref="BootstrapSupportUserCommand"/>: without the configured secret the answer is a 403; an account that exists is
/// left alone; a new one gets a random password that is mailed and shown nowhere else. When the mail cannot be handed over the
/// request fails and the account is not kept.
/// </summary>
/// <param name="accounts">The account lookup.</param>
/// <param name="provisioner">The account creation gateway.</param>
/// <param name="mailer">The mail transport.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The settings.</param>
public sealed class BootstrapSupportUserCommandHandler(
    IAccountGateway accounts,
    IInvitationAccountGateway provisioner,
    IAuthMailer mailer,
    IDateTimeProvider clock,
    IOptions<SupportBootstrapOptions> options) : IRequestHandler<BootstrapSupportUserCommand, SupportBootstrapResult>
{
    /// <summary>The e-mail address of the support account.</summary>
    public const string SupportEmail = "support@fatturafacile.eu";

    /// <summary>The display name of the support account.</summary>
    public const string SupportName = "Support FatturaFacile";

    /// <summary>The code of the refusal of a caller without the secret.</summary>
    public const string SecretRequiredCode = "bootstrap_secret_required";

    /// <inheritdoc/>
    public Task<SupportBootstrapResult> Handle(BootstrapSupportUserCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool SecretMatches(string? configured, string? provided)
    {
        if (string.IsNullOrEmpty(configured) || string.IsNullOrEmpty(provided))
        {
            return false;
        }

        var expected = SHA256.HashData(Encoding.UTF8.GetBytes(configured));
        var actual = SHA256.HashData(Encoding.UTF8.GetBytes(provided));
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private async Task<SupportBootstrapResult> HandleCoreAsync(BootstrapSupportUserCommand request, CancellationToken cancellationToken)
    {
        if (!SecretMatches(options.Value.Secret, request.ProvidedSecret))
        {
            throw new ForbiddenAccessException(SecretRequiredCode, "Support bootstrap requires the X-Bootstrap-Secret header.");
        }

        var existing = await accounts.FindByEmailAsync(SupportEmail, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return new SupportBootstrapResult(Created: false, existing.Email, EmailDispatched: false, new SupportUserDto(existing.Id, existing.Name, existing.Email, existing.IsActive), "Support user is already present.");
        }

        var password = SupportPasswordGenerator.Generate();
        var created = await provisioner.CreateAsync(new NewAccountRequest(SupportEmail, SupportName, FirstName: null, LastName: null, password, Guid.Empty, EmailConfirmed: true), cancellationToken).ConfigureAwait(false);
        var userId = created.UserId ?? throw new InvalidOperationException("The support account could not be created: " + string.Join(' ', created.Errors));
        await mailer.SendAsync(new AuthMail(AuthMailKind.SupportBootstrapped, SupportEmail, SupportName, "it", password, clock.UtcNow), cancellationToken).ConfigureAwait(false);
        return new SupportBootstrapResult(Created: true, SupportEmail, EmailDispatched: true, new SupportUserDto(userId, SupportName, SupportEmail, IsActive: true), "Support user successfully created and credentials email dispatched.");
    }
}
