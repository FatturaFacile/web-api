// <copyright file="ExportWorkingHoursQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.WorkingHours;

/// <summary>Handles <see cref="ExportWorkingHoursQuery"/>.</summary>
/// <param name="renderer">The tabular PDF renderer.</param>
/// <param name="texts">The translated labels.</param>
public sealed class ExportWorkingHoursQueryHandler(ITabularPdfRenderer renderer, ToolTexts texts)
    : IRequestHandler<ExportWorkingHoursQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportWorkingHoursQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var result = WorkingHoursCalculation.Calculate(request.Input);
        return result.TotalMinutes <= 0
            ? throw ToolErrors.NothingToExport()
            : WorkingHoursPdf.RenderAsync(renderer, texts, request.Input, result, cancellationToken);
    }
}
