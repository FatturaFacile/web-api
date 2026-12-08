// <copyright file="TestPecConnectionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sdi.Connection;

/// <summary>
/// Handles <see cref="TestPecConnectionQuery"/>.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="secrets">Decrypts the password.</param>
/// <param name="probe">Probes the servers.</param>
public sealed class TestPecConnectionQueryHandler(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    ISecretProtector secrets,
    IPecMailboxProbe probe)
    : IRequestHandler<TestPecConnectionQuery, PecConnectionDto>
{
    private const int DefaultSmtpPort = 465;
    private const int DefaultImapPort = 993;
    private const string NotConfigured = "The certified mailbox of this company is not fully configured.";
    private const string SmtpUnreachable = "The SMTP server could not be reached or refused the login.";
    private const string ImapUnreachable = "The IMAP server could not be reached or refused the login.";

    /// <inheritdoc />
    public Task<PecConnectionDto> Handle(TestPecConnectionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static PecEndpoint? Endpoint(string? host, int port, string? username, string password) =>
        string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(username) ? null : new PecEndpoint(host, port, username, password);

    private static async Task<PecServerCheckDto> CheckAsync(
        PecEndpoint? endpoint,
        Func<PecEndpoint, CancellationToken, Task<bool>> probeAsync,
        string failure,
        CancellationToken cancellationToken)
    {
        var error = failure;
        if (endpoint is null)
        {
            error = NotConfigured;
        }
        else if (await probeAsync(endpoint, cancellationToken).ConfigureAwait(false))
        {
            return new PecServerCheckDto(Ok: true, Error: null);
        }

        return new PecServerCheckDto(Ok: false, error);
    }

    private async Task<PecConnectionDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? Guid.Empty;
        var userId = currentUser.UserId ?? Guid.Empty;
        var own = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == userId, cancellationToken).ConfigureAwait(false);
        if (!own.Any(m => string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal)))
        {
            throw new ForbiddenAccessException();
        }

        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Tenant), tenantId);
        var password = Reveal(tenant.SdiPecPassword);

        var smtp = await CheckAsync(
            Endpoint(tenant.SdiPecSmtpHost, tenant.SdiPecSmtpPort ?? DefaultSmtpPort, tenant.SdiPecUsername, password),
            probe.CanSendAsync,
            SmtpUnreachable,
            cancellationToken).ConfigureAwait(false);
        var imap = await CheckAsync(
            Endpoint(tenant.SdiPecImapHost, tenant.SdiPecImapPort ?? DefaultImapPort, tenant.SdiPecUsername, password),
            probe.CanReceiveAsync,
            ImapUnreachable,
            cancellationToken).ConfigureAwait(false);
        return new PecConnectionDto(smtp, imap, smtp.Ok && imap.Ok);
    }

    private string Reveal(string? protectedPassword)
    {
        if (string.IsNullOrEmpty(protectedPassword))
        {
            return string.Empty;
        }

        try
        {
            return secrets.Unprotect(protectedPassword);
        }
        catch (CryptographicException)
        {
            // A password encrypted with a key that no longer exists cannot log in: the servers will refuse it.
            return string.Empty;
        }
    }
}
