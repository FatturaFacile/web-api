// <copyright file="SaveFrontierMunicipalityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveFrontierMunicipalityCommand"/>.</summary>
/// <param name="municipalities">The municipalities.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveFrontierMunicipalityCommandHandler(IRepository<PayrollFrontierMunicipality> municipalities, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SaveFrontierMunicipalityCommand, FrontierMunicipalityDto>
{
    private const string CompanySource = "company";

    /// <inheritdoc/>
    public Task<FrontierMunicipalityDto> Handle(SaveFrontierMunicipalityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierMunicipalityDto> HandleCoreAsync(SaveFrontierMunicipalityCommand request, CancellationToken cancellationToken)
    {
        var code = request.IstatCode!;
        var tenantId = tenant.TenantId;
        var existing = (await municipalities.ListAsync(m => m.IstatCode == code && m.TenantId != null && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollFrontierMunicipality { IstatCode = code };
        row.Name = request.Name!;
        row.Province = request.Province.Value;
        row.DistanceKm = request.DistanceKm.Value is { } km ? decimal.Round(km, 1, MidpointRounding.AwayFromZero) : null;
        row.InBorderZone = request.InBorderZone.Value ?? true;
        row.Verified = false;
        row.Source = CompanySource;
        if (existing is null)
        {
            row.AssignTenant(tenantId);
            await municipalities.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            municipalities.Update(row);
        }

        return mapper.Map<FrontierMunicipalityDto>(row);
    }
}
