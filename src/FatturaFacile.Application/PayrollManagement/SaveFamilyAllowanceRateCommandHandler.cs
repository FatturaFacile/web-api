// <copyright file="SaveFamilyAllowanceRateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveFamilyAllowanceRateCommand"/>.</summary>
/// <param name="rates">The family allowance rates.</param>
/// <param name="tenant">The current company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveFamilyAllowanceRateCommandHandler(IRepository<PayrollFamilyAllowanceRate> rates, ITenantProvider tenant, IMapper mapper)
    : IRequestHandler<SaveFamilyAllowanceRateCommand, PayrollFamilyAllowanceRateDto>
{
    /// <inheritdoc/>
    public Task<PayrollFamilyAllowanceRateDto> Handle(SaveFamilyAllowanceRateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollFamilyAllowanceRateDto> HandleCoreAsync(SaveFamilyAllowanceRateCommand request, CancellationToken cancellationToken)
    {
        PayrollFamilyAllowanceRate? existing = null;
        if (request.Id is { } id)
        {
            existing = await rates.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.FamilyAllowanceRateNotFound();
            if (existing.TenantId is null)
            {
                throw PayrollErrors.SharedRowReadOnly();
            }
        }

        var row = existing ?? new PayrollFamilyAllowanceRate();
        row.Canton = request.Canton.Value!;
        row.ValidFrom = request.ValidFrom.Value!.Value;
        row.ChildAllowance = request.ChildAllowance.Value!.Value;
        row.EducationAllowance = request.EducationAllowance.Value!.Value;
        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await rates.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            rates.Update(row);
        }

        return mapper.Map<PayrollFamilyAllowanceRateDto>(row);
    }
}
