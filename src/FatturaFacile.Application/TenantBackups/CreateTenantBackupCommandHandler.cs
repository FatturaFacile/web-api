// <copyright file="CreateTenantBackupCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="CreateTenantBackupCommand"/>.
/// </summary>
/// <param name="service">The backup service.</param>
/// <param name="tenant">The current company.</param>
/// <param name="user">The signed-in user.</param>
public sealed class CreateTenantBackupCommandHandler(TenantBackupService service, ITenantProvider tenant, ICurrentUserService user)
    : IRequestHandler<CreateTenantBackupCommand, TenantBackupDto>
{
    /// <inheritdoc/>
    public Task<TenantBackupDto> Handle(CreateTenantBackupCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<TenantBackupDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw new UnauthenticatedException();
        var backup = await service.CreateAsync(tenantId, user.UserId, cancellationToken).ConfigureAwait(false);
        await service.GenerateAsync(backup, tenantId, cancellationToken).ConfigureAwait(false);
        return TenantBackupPresenter.Present(backup);
    }
}
