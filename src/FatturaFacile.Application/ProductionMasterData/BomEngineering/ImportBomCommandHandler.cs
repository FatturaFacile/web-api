// <copyright file="ImportBomCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Boms;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>Reports on the rows and, on a committed import with valid rows, creates the draft.</summary>
/// <param name="analyzer">The row analysis.</param>
/// <param name="creator">The draft creator.</param>
/// <param name="reader">The revision reader.</param>
public sealed class ImportBomCommandHandler(BomImportAnalyzer analyzer, BomCreator creator, BomReader reader) : IRequestHandler<ImportBomCommand, BomImportResultDto>
{
    /// <inheritdoc/>
    public Task<BomImportResultDto> Handle(ImportBomCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BomImportResultDto> HandleCoreAsync(ImportBomCommand request, CancellationToken cancellationToken)
    {
        var (report, lines) = await analyzer.AnalyzeAsync(request.ProductCode.Value!, request.Rows.Value!, cancellationToken).ConfigureAwait(false);
        if (request.DryRun.Value != false || !report.Valid)
        {
            return new(report, Bom: null);
        }

        var header = new CreateBomCommand
        {
            MfgItemId = new(report.ProductItemId),
            Name = request.Name,
            Components = new Messaging.Optional<IReadOnlyList<BomComponentInput>?>(lines),
        };
        var bom = await creator.CreateAsync(header, cancellationToken).ConfigureAwait(false);
        return new(report, await reader.DescribeAsync(bom, cancellationToken).ConfigureAwait(false));
    }
}
