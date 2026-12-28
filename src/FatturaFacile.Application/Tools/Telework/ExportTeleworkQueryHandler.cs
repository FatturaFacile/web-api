// <copyright file="ExportTeleworkQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Handles <see cref="ExportTeleworkQuery"/>.</summary>
/// <param name="rules">The effective-dated frontier rules.</param>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="texts">The translated labels.</param>
public sealed class ExportTeleworkQueryHandler(IFrontierRulesProvider rules, ITabularPdfRenderer renderer, ToolTexts texts)
    : IRequestHandler<ExportTeleworkQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportTeleworkQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = TeleworkCalculation.Calculate(request.Input, rules.ForYear(request.Input.Year.GetValueOrDefault()));
        return result.Totals.WorkDays == 0
            ? throw ToolErrors.NothingToExport()
            : TeleworkPdf.RenderAsync(renderer, texts, request.Input, result, cancellationToken);
    }
}
