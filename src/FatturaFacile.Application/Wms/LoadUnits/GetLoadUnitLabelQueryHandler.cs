// <copyright file="GetLoadUnitLabelQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Handles <see cref="GetLoadUnitLabelQuery"/>: the captions come from the translation store.
/// </summary>
/// <param name="units">The units.</param>
/// <param name="builder">The tree builder, which gives content and figures.</param>
/// <param name="translator">The translations.</param>
public sealed class GetLoadUnitLabelQueryHandler(IRepository<LoadUnit> units, LoadUnitTreeBuilder builder, ITranslator translator)
    : IRequestHandler<GetLoadUnitLabelQuery, LoadUnitLabelDto>
{
    /// <summary>The content lines printed on a label.</summary>
    public const int PrintedLines = 6;

    /// <inheritdoc/>
    public Task<LoadUnitLabelDto> Handle(GetLoadUnitLabelQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Line(LoadUnitContentDto content)
    {
        var text = content.Sku + " x " + content.Quantity.ToString("0.####", CultureInfo.InvariantCulture);
        return content.LotNumber is { } lot ? text + " (" + lot + ")" : text;
    }

    private async Task<string> CaptionAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync("wms.label." + key, cancellationToken: cancellationToken).ConfigureAwait(false) ?? fallback;

    private async Task<LoadUnitLabelDto> HandleCoreAsync(GetLoadUnitLabelQuery request, CancellationToken cancellationToken)
    {
        var unit = await units.GetByIdAsync(request.LoadUnitId, cancellationToken).ConfigureAwait(false) ?? throw WmsErrors.LoadUnitNotFound();
        var tree = await builder.BuildAsync(unit, cancellationToken).ConfigureAwait(false);
        var payload = new LoadUnitLabelPayload(
            tree.Sscc ?? string.Empty,
            tree.Lpn,
            tree.ContainerType,
            tree.Bin?.Code ?? "-",
            tree.Metrics.GrossWeightKg,
            tree.Metrics.NetWeightKg,
            tree.Items.Take(PrintedLines).Select(Line).ToList(),
            unit.SealNumber ?? string.Empty);
        var texts = new LoadUnitLabelTexts(
            await CaptionAsync("container", "Container", cancellationToken).ConfigureAwait(false),
            await CaptionAsync("location", "Location", cancellationToken).ConfigureAwait(false),
            await CaptionAsync("gross_weight", "Gross weight", cancellationToken).ConfigureAwait(false),
            await CaptionAsync("seal", "Seal", cancellationToken).ConfigureAwait(false));
        var format = string.IsNullOrEmpty(request.Format) ? LoadUnitLabelFormats.Zpl : request.Format;
        // Without the cast the branches are typed as byte[], and its null converts to an empty memory: every label would go out as an empty PDF
        var pdf = string.Equals(format, LoadUnitLabelFormats.Pdf, StringComparison.Ordinal) ? (ReadOnlyMemory<byte>?)LoadUnitLabelPdfWriter.Write(payload, texts) : null;
        return new LoadUnitLabelDto(format, payload, LoadUnitLabelRenderer.Zpl(payload, texts), LoadUnitLabelRenderer.Html(payload, texts), pdf);
    }
}
