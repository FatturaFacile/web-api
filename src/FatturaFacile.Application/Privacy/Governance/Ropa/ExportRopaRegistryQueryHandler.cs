// <copyright file="ExportRopaRegistryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Privacy;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Handles <see cref="ExportRopaRegistryQuery"/> (Laravel "GetRopaRegistryExportHandler").
/// </summary>
/// <param name="records">The activity repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="exporter">The register renderer.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ExportRopaRegistryQueryHandler(IRepository<RopaRecord> records, IRepository<Tenant> tenants, ITenantProvider tenantProvider, IRopaRegistryExporter exporter, IMapper mapper)
    : IRequestHandler<ExportRopaRegistryQuery, RopaExportFile>
{
    /// <inheritdoc/>
    public Task<RopaExportFile> Handle(ExportRopaRegistryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RopaExportFile> HandleCoreAsync(ExportRopaRegistryQuery request, CancellationToken cancellationToken)
    {
        var rows = await records.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var dtos = rows.OrderBy(r => r.ActivityCode, StringComparer.Ordinal).Select(mapper.Map<RopaRecordDto>).ToList();
        return await exporter.ExportAsync(string.IsNullOrWhiteSpace(request.Format) ? ExportRopaRegistryQueryValidator.DefaultFormat : request.Format, dtos, tenant?.LegalName ?? string.Empty, cancellationToken).ConfigureAwait(false);
    }
}
