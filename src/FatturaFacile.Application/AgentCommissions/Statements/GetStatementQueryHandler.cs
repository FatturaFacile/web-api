// <copyright file="GetStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="GetStatementQuery"/> (Laravel "GetStatementHandler").
/// </summary>
/// <param name="reader">The statement reader.</param>
public sealed class GetStatementQueryHandler(StatementReader reader) : IRequestHandler<GetStatementQuery, StatementDto>
{
    /// <inheritdoc/>
    public Task<StatementDto> Handle(GetStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.ShowAsync(request.Id, cancellationToken);
    }
}
