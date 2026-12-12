// <copyright file="CreateScannerProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Handles <see cref="CreateScannerProfileCommand"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="defaults">The default flag keeper.</param>
/// <param name="reader">The presenter.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateScannerProfileCommandHandler(IRepository<ScannerProfile> profiles, ScannerProfileDefaults defaults, ScannerProfileReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateScannerProfileCommand, ScannerProfileDto>
{
    /// <inheritdoc />
    public Task<ScannerProfileDto> Handle(CreateScannerProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScannerProfileDto> HandleCoreAsync(CreateScannerProfileCommand command, CancellationToken cancellationToken)
    {
        var profile = new ScannerProfile(ScannerProfileTermsReader.ForCreate(command));
        profile.AssignTenant(tenants.TenantId);
        await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        await defaults.KeepSingleAsync(profile, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([profile], cancellationToken).ConfigureAwait(false))[0];
    }
}
