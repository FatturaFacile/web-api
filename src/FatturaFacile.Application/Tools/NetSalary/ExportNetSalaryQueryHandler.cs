// <copyright file="ExportNetSalaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.PayrollManagement;
using MediatR;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Handles <see cref="ExportNetSalaryQuery"/>.</summary>
/// <param name="rules">The effective-dated frontier rules.</param>
/// <param name="tariffs">The imported tariffs.</param>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="texts">The translated labels.</param>
public sealed class ExportNetSalaryQueryHandler(
    IFrontierRulesProvider rules,
    NetSalaryTariffReader tariffs,
    ITabularPdfRenderer renderer,
    ToolTexts texts)
    : IRequestHandler<ExportNetSalaryQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportNetSalaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Input, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(NetSalaryInput input, CancellationToken cancellationToken)
    {
        var ofYear = rules.ForYear(input.Year.GetValueOrDefault());
        var tariff = await tariffs.ReadAsync(input, ofYear, cancellationToken).ConfigureAwait(false);
        var result = NetSalaryCalculation.Calculate(input, ofYear, tariff);
        return await NetSalaryPdf.RenderAsync(renderer, texts, input, result, cancellationToken).ConfigureAwait(false);
    }
}
