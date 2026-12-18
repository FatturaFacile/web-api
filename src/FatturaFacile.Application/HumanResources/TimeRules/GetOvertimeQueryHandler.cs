// <copyright file="GetOvertimeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;
using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Handles <see cref="GetOvertimeQuery"/>: employees reach their own overtime, the managers anybody's.</summary>
/// <param name="actors">The actors.</param>
/// <param name="calculator">The overtime calculator.</param>
public sealed class GetOvertimeQueryHandler(TimeActors actors, OvertimeCalculator calculator) : IRequestHandler<GetOvertimeQuery, OvertimeDto>
{
    /// <inheritdoc/>
    public Task<OvertimeDto> Handle(GetOvertimeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OvertimeDto> HandleCoreAsync(GetOvertimeQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId ?? actors.RequireUserId();
        await actors.EnsureCanReachAsync(employeeId, cancellationToken).ConfigureAwait(false);
        await actors.EnsureMemberAsync(employeeId, cancellationToken).ConfigureAwait(false);
        return await calculator.CalculateAsync(employeeId, request.From!.Value, request.To!.Value, cancellationToken).ConfigureAwait(false);
    }
}
