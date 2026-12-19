// <copyright file="SaveConstructionParametersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveConstructionParametersCommand"/>.</summary>
/// <param name="parameters">The construction parameters.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveConstructionParametersCommandHandler(IRepository<PayrollConstructionParameter> parameters, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SaveConstructionParametersCommand, PayrollConstructionParameterDto>
{
    /// <inheritdoc/>
    public Task<PayrollConstructionParameterDto> Handle(SaveConstructionParametersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollConstructionParameterDto> HandleCoreAsync(SaveConstructionParametersCommand request, CancellationToken cancellationToken)
    {
        var code = request.AgreementCode.Value!;
        var validFrom = request.ValidFrom.Value!.Value;
        var tenantId = tenant.TenantId;
        var existing = (await parameters.ListAsync(p => p.AgreementCode == code && p.ValidFrom == validFrom && p.TenantId != null && p.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollConstructionParameter { AgreementCode = code, ValidFrom = validFrom };
        row.AnnualHours = request.AnnualHours.Value!.Value;
        row.AccountingYearStartMonth = request.AccountingYearStartMonth.Value!.Value;
        row.MinimumWages = ConstructionMinimumWages.Write(request.MinimumWages.Value!);
        row.Source = request.Source.Value;
        if (existing is null)
        {
            row.AssignTenant(tenantId);
            await parameters.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            parameters.Update(row);
        }

        return mapper.Map<PayrollConstructionParameterDto>(row);
    }
}
