// <copyright file="GetProcurementSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Reads the settings, saving the default row when the tenant has none (Laravel "ProcurementSettingsService::forTenant").
/// </summary>
/// <param name="service">The settings service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetProcurementSettingsQueryHandler(ProcurementSettingsService service, IUnitOfWork unitOfWork)
    : IRequestHandler<GetProcurementSettingsQuery, ProcurementSettingsDto>
{
    /// <inheritdoc />
    public Task<ProcurementSettingsDto> Handle(GetProcurementSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ProcurementSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var settings = await service.ForTenantAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ProcurementSettingsPresenter.Map(settings);
    }
}
