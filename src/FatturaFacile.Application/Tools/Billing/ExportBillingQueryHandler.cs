// <copyright file="ExportBillingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Handles <see cref="ExportBillingQuery"/>.</summary>
/// <param name="texts">The translated labels.</param>
/// <param name="encoder">Encodes the QR code.</param>
public sealed class ExportBillingQueryHandler(ToolTexts texts, IQrCodeEncoder encoder) : IRequestHandler<ExportBillingQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(ExportBillingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(ExportBillingQuery request, CancellationToken cancellationToken)
    {
        var (tool, input) = request;
        var labels = await BillingLabels.LoadAsync(texts, tool, input.Language, cancellationToken).ConfigureAwait(false);
        var build = BillingBuilder.Build(tool, input, labels.Title);
        if (build.Result.Issues.Count > 0)
        {
            throw ToolErrors.Incomplete();
        }

        var modules = build.Result.Payload is null ? null : encoder.Encode(build.Result.Payload);
        var pdf = BillingPdf.Write(input, build, labels, modules);
        return new LedgerExportFile(pdf, "application/pdf", build.Result.FileName);
    }
}
