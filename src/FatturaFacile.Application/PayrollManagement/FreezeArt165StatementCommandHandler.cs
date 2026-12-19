// <copyright file="FreezeArt165StatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="FreezeArt165StatementCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="statements">The statements.</param>
/// <param name="clock">The clock.</param>
public sealed class FreezeArt165StatementCommandHandler(PayrollEmployees employees, FrontierStatements statements, IDateTimeProvider clock)
    : IRequestHandler<FreezeArt165StatementCommand, FrontierStatementDto>
{
    /// <inheritdoc/>
    public Task<FrontierStatementDto> Handle(FreezeArt165StatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierStatementDto> HandleCoreAsync(FreezeArt165StatementCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var options = request.Options;
        return await statements.FreezeAsync(employee, options.Year ?? clock.UtcNow.Year, options, cancellationToken).ConfigureAwait(false);
    }
}
