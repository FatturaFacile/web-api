// <copyright file="ValidateTeleworkRequestQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ValidateTeleworkRequestQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="planner">The teleworking planner.</param>
public sealed class ValidateTeleworkRequestQueryHandler(PayrollEmployees employees, FrontierTeleworkPlanner planner)
    : IRequestHandler<ValidateTeleworkRequestQuery, FrontierTeleworkRequestCheckDto>
{
    /// <inheritdoc/>
    public Task<FrontierTeleworkRequestCheckDto> Handle(ValidateTeleworkRequestQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierTeleworkRequestCheckDto> HandleCoreAsync(ValidateTeleworkRequestQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await planner.CheckAsync(employee, request.StartDate.Value!.Value, request.EndDate.Value!.Value, request.IncludeWeekends.Value ?? false, cancellationToken).ConfigureAwait(false);
    }
}
