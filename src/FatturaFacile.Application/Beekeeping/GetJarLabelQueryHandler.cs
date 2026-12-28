// <copyright file="GetJarLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetJarLabelQuery"/>.
/// </summary>
/// <param name="runs">The jarring runs.</param>
/// <param name="batches">The batches.</param>
/// <param name="kit">The document support.</param>
/// <param name="encoder">The QR code encoder.</param>
public sealed class GetJarLabelQueryHandler(
    IRepository<JarringRun> runs,
    IRepository<ExtractionBatch> batches,
    BeekeepingDocumentKit kit,
    IQrCodeEncoder encoder)
    : IRequestHandler<GetJarLabelQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(GetJarLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(GetJarLabelQuery request, CancellationToken cancellationToken)
    {
        const int gramsPerKilogram = 1000;
        var run = await runs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.JarLotNotFound();
        var batch = await batches.GetByIdAsync(run.ExtractionBatchId, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.BatchNotFound();
        var (company, address) = await kit.CompanyAsync(cancellationToken).ConfigureAwait(false);
        var texts = await kit
            .TextsAsync(
                cancellationToken,
                "honey",
                "origin_" + batch.BotanicalOrigin,
                "net_weight",
                "lot",
                "best_before",
                "origin_country",
                string.Equals(run.OriginCountry, "CH", StringComparison.Ordinal) ? "country_ch" : "country_it")
            .ConfigureAwait(false);
        var weight = run.JarFormatG >= gramsPerKilogram
            ? string.Create(CultureInfo.InvariantCulture, $"{(decimal)run.JarFormatG / gramsPerKilogram:0.00} kg")
            : string.Create(CultureInfo.InvariantCulture, $"{run.JarFormatG} g");
        string[] lines =
        [
            company,
            texts[0] + " - " + texts[1],
            texts[2] + ": " + weight,
            texts[3] + ": " + run.JarLotCode,
            texts[4] + ": " + BeekeepingDocumentKit.Date(run.BestBefore),
            texts[5] + ": " + texts[6],
            address,
        ];
        var content = BeekeepingLabelPdf.JarLabel(lines, encoder.Encode(run.JarLotCode));
        return new BeekeepingFile(content, BeekeepingFile.Pdf, "jar-label-" + run.JarLotCode + ".pdf");
    }
}
