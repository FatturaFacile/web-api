// <copyright file="ExportCamtCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>Handles <see cref="ExportCamtCsvQuery"/>.</summary>
/// <param name="texts">The translated labels.</param>
public sealed class ExportCamtCsvQueryHandler(ToolTexts texts) : IRequestHandler<ExportCamtCsvQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportCamtCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var view = CamtViewReader.Read(request.Files);
        var chosen = request.Rows?.ToHashSet();
        var movements = view.Movements.Where(m => chosen?.Contains(m.Row) != false).ToList();
        return movements.Count == 0
            ? throw ToolErrors.NothingToExport()
            : CamtCsv.WriteAsync(texts, view.Statements, movements, LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default, cancellationToken);
    }
}
