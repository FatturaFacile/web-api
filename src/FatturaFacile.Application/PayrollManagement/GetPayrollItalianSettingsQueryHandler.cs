// <copyright file="GetPayrollItalianSettingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollItalianSettingsQuery"/>.</summary>
/// <param name="settings">The Italian payroll settings.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPayrollItalianSettingsQueryHandler(IRepository<PayrollItalianSettings> settings, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<GetPayrollItalianSettingsQuery, PayrollItalianSettingsDto>
{
    /// <inheritdoc/>
    public Task<PayrollItalianSettingsDto> Handle(GetPayrollItalianSettingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<PayrollItalianSettingsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId;
        var row = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return row is null ? mapper.Map<PayrollItalianSettingsDto>(new PayrollItalianSettings()) with { Id = null } : mapper.Map<PayrollItalianSettingsDto>(row);
    }
}
