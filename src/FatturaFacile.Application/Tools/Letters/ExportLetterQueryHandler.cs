// <copyright file="ExportLetterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Handles <see cref="ExportLetterQuery"/>.</summary>
/// <param name="texts">The translated labels.</param>
public sealed class ExportLetterQueryHandler(ToolTexts texts) : IRequestHandler<ExportLetterQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportLetterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(LetterInput input, CancellationToken cancellationToken)
    {
        var labels = await LetterLabels.LoadAsync(texts, input.Language, cancellationToken).ConfigureAwait(false);
        var (letter, print) = LetterBuilder.Build(input, labels.Title);
        return letter.Issues.Count > 0
            ? throw ToolErrors.Incomplete()
            : new LedgerExportFile(ToolLetterPdf.Write(input, print, labels), "application/pdf", letter.FileName);
    }
}
