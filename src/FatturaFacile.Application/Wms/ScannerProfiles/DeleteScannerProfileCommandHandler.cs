// <copyright file="DeleteScannerProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Handles <see cref="DeleteScannerProfileCommand"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="devices">The devices.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteScannerProfileCommandHandler(IRepository<ScannerProfile> profiles, IRepository<ScannerDevice> devices, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteScannerProfileCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeleteScannerProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteScannerProfileCommand command, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(command.ScannerProfileId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerProfileNotFound();
        var id = profile.Id;
        if (await devices.AnyAsync(d => d.ProfileId == id, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.ScannerProfileInUse();
        }

        profiles.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
