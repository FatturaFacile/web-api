// <copyright file="GenerateQrBillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Interfaces;
using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Handles <see cref="GenerateQrBillCommand"/>.
/// </summary>
/// <param name="encoder">Encodes the QR code.</param>
public sealed class GenerateQrBillCommandHandler(IQrCodeEncoder encoder) : IRequestHandler<GenerateQrBillCommand, QrBillDocument>
{
    private const string JsonFormat = "json";

    /// <inheritdoc />
    public Task<QrBillDocument> Handle(GenerateQrBillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var slip = QrBillRules.Build(request);
        var payload = QrBillRules.Payload(slip, request.BillInformation);
        var modules = encoder.Encode(payload);
        var document = new QrBillDocument(payload, QrBillSvg.Render(modules), slip.ReferenceType)
        {
            FileName = $"qr-bill-{(slip.Reference.Length == 0 ? "open" : slip.Reference)}.pdf",
        };
        return Task.FromResult(string.Equals(request.Format, JsonFormat, StringComparison.Ordinal)
            ? document
            : document with { Pdf = QrBillSlipPdf.Write(slip, request.BillInformation, modules, request.Language) });
    }
}
