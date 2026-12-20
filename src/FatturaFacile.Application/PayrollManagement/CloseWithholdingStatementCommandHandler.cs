// <copyright file="CloseWithholdingStatementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CloseWithholdingStatementCommand"/>.</summary>
/// <param name="statements">The withholding tax statements.</param>
/// <param name="rows">The closed statements.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class CloseWithholdingStatementCommandHandler(
    WithholdingStatements statements,
    IRepository<PayrollWithholdingStatement> rows,
    ITenantProvider tenant,
    IDateTimeProvider clock) : IRequestHandler<CloseWithholdingStatementCommand, WithholdingStatementDto>
{
    /// <inheritdoc/>
    public Task<WithholdingStatementDto> Handle(CloseWithholdingStatementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WithholdingStatementDto> HandleCoreAsync(CloseWithholdingStatementCommand request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var type = request.PeriodType!;
        var period = request.Period!.Value;
        var canton = request.Canton!;
        if (await statements.FindClosedAsync(year, type, period, canton, cancellationToken).ConfigureAwait(false) is not null)
        {
            throw PayrollErrors.WithholdingStatementClosed();
        }

        var built = await statements.BuildAsync(year, type, period, canton, cancellationToken).ConfigureAwait(false);
        var closed = new PayrollWithholdingStatement
        {
            Year = year,
            PeriodType = type,
            Period = period,
            Canton = canton,
            Status = PayrollWithholdingStatement.Closed,
            ClosedAt = clock.UtcNow,
            EmployeeCount = built.Employees.Count,
            TotalGrossSalary = PayrollFilings.Number(built.TotalGrossSalary),
            TotalWithholdingTaxBasis = PayrollFilings.Number(built.TotalWithholdingTaxBasis),
            TotalWithholdingTax = PayrollFilings.Number(built.TotalWithholdingTax),
        };
        closed.AssignTenant(tenant.TenantId);
        await rows.AddAsync(closed, cancellationToken).ConfigureAwait(false);
        return built with { Id = closed.Id, Status = closed.Status, ClosedAt = closed.ClosedAt };
    }
}
