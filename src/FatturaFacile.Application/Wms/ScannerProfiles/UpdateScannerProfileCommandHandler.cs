// <copyright file="UpdateScannerProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Handles <see cref="UpdateScannerProfileCommand"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="defaults">The default flag keeper.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateScannerProfileCommandHandler(IRepository<ScannerProfile> profiles, ScannerProfileDefaults defaults, ScannerProfileReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateScannerProfileCommand, ScannerProfileDto>
{
    /// <inheritdoc />
    public Task<ScannerProfileDto> Handle(UpdateScannerProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerProfileDto> HandleCoreAsync(UpdateScannerProfileCommand command, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(command.ScannerProfileId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.ScannerProfileNotFound();
        profile.Change(ScannerProfileTermsReader.ForUpdate(profile, command));
        profiles.Update(profile);
        await defaults.KeepSingleAsync(profile, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([profile], cancellationToken).ConfigureAwait(false))[0];
    }
}
