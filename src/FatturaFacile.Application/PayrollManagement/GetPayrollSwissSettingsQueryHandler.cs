// <copyright file="GetPayrollSwissSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollSwissSettingsQuery"/>.</summary>
/// <param name="settings">The Swiss payroll settings.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPayrollSwissSettingsQueryHandler(IRepository<PayrollSwissSettings> settings, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<GetPayrollSwissSettingsQuery, PayrollSwissSettingsDto>
{
    /// <inheritdoc/>
    public Task<PayrollSwissSettingsDto> Handle(GetPayrollSwissSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PayrollSwissSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var row = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return row is null ? mapper.Map<PayrollSwissSettingsDto>(new PayrollSwissSettings()) with { Id = null } : mapper.Map<PayrollSwissSettingsDto>(row);
    }
}
