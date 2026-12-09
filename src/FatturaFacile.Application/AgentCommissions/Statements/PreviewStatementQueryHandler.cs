// <copyright file="PreviewStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="PreviewStatementQuery"/> (Laravel "PreviewStatementHandler"): the lines and the fiscal figures a statement of
/// the period would have, starting from a blank yearly balance, with nothing saved.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="computer">The statement computer.</param>
public sealed class PreviewStatementQueryHandler(StatementReader reader, StatementComputer computer)
    : IRequestHandler<PreviewStatementQuery, StatementPreviewDto>
{
    /// <inheritdoc/>
    public Task<StatementPreviewDto> Handle(PreviewStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementPreviewDto> HandleCoreAsync(PreviewStatementQuery query, CancellationToken cancellationToken)
    {
        var profile = await reader.RequireAgentAsync(query.AgentProfileId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var computed = await computer
            .ComputeAsync(profile, query.PeriodStart.Value!.Value, query.PeriodEnd.Value!.Value, balance: null, cancellationToken)
            .ConfigureAwait(false);
        return StatementPreviewDto.From(computed.Summary);
    }
}
