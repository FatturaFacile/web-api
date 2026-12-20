// <copyright file="GetWithholdingStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetWithholdingStatementQuery"/>.</summary>
/// <param name="statements">The withholding tax statements.</param>
public sealed class GetWithholdingStatementQueryHandler(WithholdingStatements statements) : IRequestHandler<GetWithholdingStatementQuery, WithholdingStatementDto>
{
    /// <inheritdoc/>
    public Task<WithholdingStatementDto> Handle(GetWithholdingStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return statements.BuildAsync(request.Year!.Value, request.PeriodType!, request.Period!.Value, request.Canton, cancellationToken);
    }
}
