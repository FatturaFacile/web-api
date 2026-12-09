// <copyright file="GetStatementPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Exports;
using MediatR;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Handles <see cref="GetStatementPdfQuery"/>: the statement is rendered in the language of the request.
/// </summary>
/// <param name="reader">The statement reader.</param>
/// <param name="renderer">The PDF renderer.</param>
public sealed class GetStatementPdfQueryHandler(StatementReader reader, StatementPdfRenderer renderer)
    : IRequestHandler<GetStatementPdfQuery, AgentExportFile>
{
    /// <inheritdoc/>
    public Task<AgentExportFile> Handle(GetStatementPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<AgentExportFile> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var statement = await reader.ShowAsync(id, cancellationToken).ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(statement, locale: null, cancellationToken).ConfigureAwait(false);
        return new AgentExportFile(pdf, AgentExportFile.PdfContentType, StatementPdfRenderer.FileNameOf(statement.Number));
    }
}
