// <copyright file="GetStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="GetStatementsQuery"/>.</summary>
/// <param name="statistics">The statistics.</param>
public sealed class GetStatementsQueryHandler(IStatementStatistics statistics) : IRequestHandler<GetStatementsQuery, StatementReportDto>
{
    /// <inheritdoc/>
    public Task<StatementReportDto> Handle(GetStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private Task<StatementReportDto> HandleCoreAsync(CancellationToken cancellationToken) => statistics.TopAsync(20, cancellationToken);
}
