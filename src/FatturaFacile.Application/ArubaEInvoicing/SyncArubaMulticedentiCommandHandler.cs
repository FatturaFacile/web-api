// <copyright file="SyncArubaMulticedentiCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="SyncArubaMulticedentiCommand"/>: owners and administrators only.</summary>
/// <param name="access">The access rules.</param>
/// <param name="store">The configuration store.</param>
/// <param name="vault">The vault of the secrets.</param>
/// <param name="synchronizer">Aligns the companies with Aruba.</param>
/// <param name="configurations">The configurations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SyncArubaMulticedentiCommandHandler(
    ArubaManagerAccess access,
    ArubaConfigurationStore store,
    ArubaCredentialVault vault,
    ArubaMulticedentiSynchronizer synchronizer,
    IRepository<ArubaConfiguration> configurations,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncArubaMulticedentiCommand, ArubaMulticedentiSyncDto>
{
    /// <inheritdoc/>
    public Task<ArubaMulticedentiSyncDto> Handle(SyncArubaMulticedentiCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ArubaMulticedentiSyncDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        _ = await access.RequireAsync(cancellationToken).ConfigureAwait(false);
        var configuration = await store.RequireAsync(cancellationToken).ConfigureAwait(false);
        var rows = await synchronizer.SyncAsync(vault.AccountOf(configuration), cancellationToken).ConfigureAwait(false);
        configuration.LastMulticedentiSyncAt = clock.UtcNow;
        configurations.Update(configuration);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ArubaMulticedentiSyncDto(rows.Count);
    }
}
