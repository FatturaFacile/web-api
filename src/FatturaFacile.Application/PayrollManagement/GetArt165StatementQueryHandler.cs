// <copyright file="GetArt165StatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetArt165StatementQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="statements">The statements.</param>
/// <param name="clock">The clock.</param>
public sealed class GetArt165StatementQueryHandler(PayrollEmployees employees, FrontierStatements statements, IDateTimeProvider clock)
    : IRequestHandler<GetArt165StatementQuery, FrontierStatementDto>
{
    /// <inheritdoc/>
    public Task<FrontierStatementDto> Handle(GetArt165StatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierStatementDto> HandleCoreAsync(GetArt165StatementQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var options = request.Options;
        return await statements.StatementAsync(employee, options.Year ?? clock.UtcNow.Year, options, cancellationToken).ConfigureAwait(false);
    }
}
