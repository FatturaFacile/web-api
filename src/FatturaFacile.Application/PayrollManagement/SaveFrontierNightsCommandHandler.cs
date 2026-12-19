// <copyright file="SaveFrontierNightsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveFrontierNightsCommand"/>.</summary>
/// <param name="years">The nights away of the years.</param>
/// <param name="employees">The employees.</param>
/// <param name="frontier">The frontier profiles.</param>
/// <param name="tenant">The tenant provider.</param>
public sealed class SaveFrontierNightsCommandHandler(IRepository<PayrollFrontierYear> years, PayrollEmployees employees, FrontierProfiles frontier, ITenantProvider tenant)
    : IRequestHandler<SaveFrontierNightsCommand, FrontierNightsDto>
{
    /// <inheritdoc/>
    public Task<FrontierNightsDto> Handle(SaveFrontierNightsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierNightsDto> HandleCoreAsync(SaveFrontierNightsCommand request, CancellationToken cancellationToken)
    {
        _ = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var year = request.Year.Value!.Value;
        var nights = request.NightsAway.Value!.Value;
        var existing = (await years.ListAsync(y => y.EmployeeId == request.EmployeeId && y.Year == year, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var row = existing ?? new PayrollFrontierYear { EmployeeId = request.EmployeeId, Year = year };
        row.NightsAway = nights;
        if (existing is null)
        {
            row.AssignTenant(tenant.TenantId);
            await years.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            years.Update(row);
        }

        var maximum = frontier.RulesOf(year).MaximumNightsAway;
        return new FrontierNightsDto { EmployeeId = request.EmployeeId, Year = year, NightsAway = nights, MaximumNightsAway = maximum, WithinLimit = nights <= maximum };
    }
}
