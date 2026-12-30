// <copyright file="GetAdrInstructionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.SafetySheets;
using FatturaFacile.Application.VatCompliance;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Prints the instructions.</summary>
/// <param name="service">The service dependency.</param>
/// <param name="texts">The texts dependency.</param>
/// <param name="renderer">The renderer dependency.</param>
public sealed class GetAdrInstructionsQueryHandler(
    DeliveryNoteAdrService service,
    DangerousGoodsTexts texts,
    ITabularPdfRenderer renderer)
    : IRequestHandler<GetAdrInstructionsQuery, SafetySheetFile>
{
    /// <inheritdoc/>
    public Task<SafetySheetFile> Handle(GetAdrInstructionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SafetySheetFile> HandleCoreAsync(GetAdrInstructionsQuery request, CancellationToken cancellationToken)
    {
        var note = await service.FindAsync(request.DeliveryNoteId, cancellationToken).ConfigureAwait(false);
        var result = await service.EvaluateAsync(note, summary: null, request.Language, cancellationToken).ConfigureAwait(false);
        if (!result.HasDangerousGoods)
        {
            throw DangerousGoodsErrors.Rule("dg_no_dangerous_goods");
        }

        Task<string> T(string key) => texts.TextAsync(result.Language, key, values: null, cancellationToken);
        IReadOnlyList<string> headers =
        [
            await T("ADR.PRINT.COL_DESCRIPTION").ConfigureAwait(false),
            await T("ADR.PRINT.COL_CATEGORY").ConfigureAwait(false),
            await T("ADR.PRINT.COL_QUANTITY").ConfigureAwait(false),
        ];
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            .. result.Lines.Select(l =>
                (IReadOnlyList<string>)[
                l.OfficialDescription,
                l.TransportCategory.ToString(CultureInfo.InvariantCulture),
                l.NetQuantity.ToString("0.###", CultureInfo.InvariantCulture) + " " + l.QuantityBasis,
            ]),
        ];
        var footer = new List<string>
        {
            await T("ADR.PRINT.TOTAL_POINTS").ConfigureAwait(false) + ": " + result.Points.TotalPoints.ToString("0.###", CultureInfo.InvariantCulture),
        };
        footer.AddRange(result.Statements);
        footer.AddRange(result.Requirements.Select(r => r.Text));
        footer.AddRange(result.Warnings.Select(w => w.Text));
        var title = await T("ADR.PRINT.SECTION_TITLE").ConfigureAwait(false);
        var pdf = await renderer.RenderAsync(new TabularPdfDocument(title, note.DdtNumber, headers, rows, footer), firstPage: 1, cancellationToken).ConfigureAwait(false);
        var name = "adr-instructions-" + SafetySheetFileStorage.Sanitize(note.DdtNumber.Replace('/', '_')) + ".pdf";
        return new SafetySheetFile(name, "application/pdf", pdf);
    }
}
