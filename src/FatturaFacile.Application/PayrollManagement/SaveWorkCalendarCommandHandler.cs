// <copyright file="SaveWorkCalendarCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveWorkCalendarCommand"/>.</summary>
/// <param name="calendar">The planned months.</param>
/// <param name="tenant">The current company.</param>
public sealed class SaveWorkCalendarCommandHandler(IRepository<PayrollWorkCalendarMonth> calendar, ITenantProvider tenant) : IRequestHandler<SaveWorkCalendarCommand, WorkCalendarSavedDto>
{
    /// <inheritdoc/>
    public Task<WorkCalendarSavedDto> Handle(SaveWorkCalendarCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkCalendarSavedDto> HandleCoreAsync(SaveWorkCalendarCommand request, CancellationToken cancellationToken)
    {
        var code = request.AgreementCode.Value!;
        var months = request.Months.Value!;
        var existing = await calendar.ListAsync(m => m.AgreementCode == code, cancellationToken).ConfigureAwait(false);
        foreach (var input in months)
        {
            var year = input.Year.Value!.Value;
            var month = input.Month.Value!.Value;
            var row = existing.FirstOrDefault(m => m.Year == year && m.Month == month);
            if (row is null)
            {
                row = new PayrollWorkCalendarMonth { AgreementCode = code, Year = year, Month = month, PlannedHours = input.PlannedHours.Value!.Value };
                row.AssignTenant(tenant.TenantId);
                await calendar.AddAsync(row, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                row.PlannedHours = input.PlannedHours.Value!.Value;
                calendar.Update(row);
            }
        }

        return new WorkCalendarSavedDto(months.Count);
    }
}
