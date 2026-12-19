// <copyright file="SavePayrollAnnualParametersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SavePayrollAnnualParametersCommand"/>.</summary>
/// <param name="parameters">The annual parameters.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePayrollAnnualParametersCommandHandler(IRepository<PayrollAnnualParameter> parameters, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SavePayrollAnnualParametersCommand, PayrollAnnualParameterDto>
{
    /// <inheritdoc/>
    public Task<PayrollAnnualParameterDto> Handle(SavePayrollAnnualParametersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollAnnualParameterDto> HandleCoreAsync(SavePayrollAnnualParametersCommand request, CancellationToken cancellationToken)
    {
        var country = request.Country.ToUpperInvariant();
        var year = request.Year;
        var tenantId = tenant.TenantId;
        var existing = (await parameters.ListAsync(p => p.Country == country && p.Year == year && p.TenantId != null && p.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollAnnualParameter { Country = country, Year = year };
        row.Parameters = PayrollAnnualParameterJson.Write(request.Parameters.Value!);
        if (request.LegalReference.HasValue)
        {
            row.LegalReference = request.LegalReference.Value;
        }

        if (existing is null)
        {
            row.AssignTenant(tenantId);
            await parameters.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            parameters.Update(row);
        }

        return mapper.Map<PayrollAnnualParameterDto>(row);
    }
}
