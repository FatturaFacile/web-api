// <copyright file="ExportEmployerCostQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Handles <see cref="ExportEmployerCostQuery"/>.</summary>
/// <param name="rules">The effective-dated frontier rules.</param>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="texts">The translated labels.</param>
public sealed class ExportEmployerCostQueryHandler(IFrontierRulesProvider rules, ITabularPdfRenderer renderer, ToolTexts texts)
    : IRequestHandler<ExportEmployerCostQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportEmployerCostQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = EmployerCostCalculation.Calculate(request.Input, rules.ForYear(request.Input.Year.GetValueOrDefault()));
        return EmployerCostPdf.RenderAsync(renderer, texts, request.Input, result, cancellationToken);
    }
}
