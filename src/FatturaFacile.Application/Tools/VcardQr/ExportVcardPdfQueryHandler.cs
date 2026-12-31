// <copyright file="ExportVcardPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Handles <see cref="ExportVcardPdfQuery"/>.</summary>
/// <param name="encoder">Encodes the QR code.</param>
public sealed class ExportVcardPdfQueryHandler(IQrCodeEncoder encoder) : IRequestHandler<ExportVcardPdfQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportVcardPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var input = request.Input;
        var card = VcardBuilder.Build(input.Card!);
        if (card.Vcard is null)
        {
            throw ToolErrors.Incomplete();
        }

        if (!card.Printable)
        {
            throw ToolErrors.UnprintableCharacters();
        }

        _ = VcardLogo.TryParse(input.Logo, out var logo);
        var modules = input.IncludeQr == false ? null : encoder.Encode(card.Vcard);
        var pdf = VcardCardPdf.Write(input.Card!, input.Format ?? VcardCardFormats.Sheet, modules, logo);
        return Task.FromResult(new LedgerExportFile(pdf, "application/pdf", card.FileName + ".pdf"));
    }
}
