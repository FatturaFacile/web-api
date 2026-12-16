// <copyright file="RetireComponentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Handles <see cref="RetireComponentCommand"/> (Laravel "AssetLifecycleService::retireComponent").</summary>
/// <param name="assets">The assets.</param>
/// <param name="components">The components.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RetireComponentCommandHandler(IRepository<ManagedAsset> assets, IRepository<AssetComponent> components, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<RetireComponentCommand, AssetComponentDto>
{
    /// <inheritdoc/>
    public Task<AssetComponentDto> Handle(RetireComponentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssetComponentDto> HandleCoreAsync(RetireComponentCommand request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var component = (await components.ListAsync(c => c.ParentAssetId == request.Id && c.Id == request.ComponentId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw AssetManagementErrors.ComponentNotFound();
        if (!string.Equals(component.Status, "active", StringComparison.Ordinal))
        {
            throw AssetManagementErrors.ComponentNotActive(component.ComponentCode, component.Status);
        }

        component.Status = request.Status.Value ?? "replaced";
        component.MetadataJson = AssetMetadata.Set(component.MetadataJson, "retired_on", DateOnly.FromDateTime(clock.UtcNow).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture));
        components.Update(component);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AssetComponentDto>(component);
    }
}
