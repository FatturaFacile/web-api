// <copyright file="RetrySdiQuarantineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Handles <see cref="RetrySdiQuarantineCommand"/>. Only certified mail can read a stored message again and that reader is
/// not ported, so an existing quarantined message is refused and left as it is.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="logs">The inbound logs.</param>
public sealed class RetrySdiQuarantineCommandHandler(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IRepository<SdiInboundLog> logs)
    : IRequestHandler<RetrySdiQuarantineCommand, SdiInboundLogDto>
{
    /// <summary>The message of a log that cannot be read again.</summary>
    public const string NotRetryableMessage = "This inbound message is not in quarantine or its channel cannot read it again.";

    /// <inheritdoc />
    public Task<SdiInboundLogDto> Handle(RetrySdiQuarantineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SdiInboundLogDto> HandleCoreAsync(RetrySdiQuarantineCommand request, CancellationToken cancellationToken)
    {
        var tenant = await SdiChannelManagers.RequireTenantAsync(tenants, memberships, tenantProvider, currentUser, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.Id;
        var id = request.Id;
        var quarantined = await logs
            .AnyAsync(l => l.Id == id && l.TenantId == tenantId && l.Status == SdiInboundStatuses.Quarantined, cancellationToken)
            .ConfigureAwait(false);
        throw quarantined
            ? RequestValidationException.ForField("log", NotRetryableMessage)
            : EntityNotFoundException.For(nameof(SdiInboundLog), id);
    }
}
