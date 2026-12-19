// <copyright file="GetConstructionHoursQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetConstructionHoursQuery"/>.</summary>
/// <param name="hours">The construction hours.</param>
/// <param name="employees">The employees.</param>
public sealed class GetConstructionHoursQueryHandler(ConstructionHours hours, PayrollEmployees employees) : IRequestHandler<GetConstructionHoursQuery, ConstructionHoursDto>
{
    /// <inheritdoc/>
    public Task<ConstructionHoursDto> Handle(GetConstructionHoursQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConstructionHoursDto> HandleCoreAsync(GetConstructionHoursQuery request, CancellationToken cancellationToken)
    {
        var fields = request.Fields;
        await EnsureKnownAsync(fields.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await hours.BalanceAsync(fields.EmployeeId, fields.AgreementCode!, fields.AccountingYear!.Value, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureKnownAsync(Guid? employeeId, CancellationToken cancellationToken)
    {
        if (employeeId is not { } id)
        {
            return;
        }

        var known = await employees.ByIdAsync([id], cancellationToken).ConfigureAwait(false);
        if (!known.ContainsKey(id))
        {
            throw PayrollErrors.EmployeeReferenceInvalid();
        }
    }
}
