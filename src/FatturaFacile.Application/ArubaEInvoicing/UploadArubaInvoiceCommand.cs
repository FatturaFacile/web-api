// <copyright file="UploadArubaInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Hands an invoice file to Aruba, which sends it to the SDI.</summary>
/// <param name="Kind">The kind, see <see cref="Domain.ArubaEInvoicing.ArubaUploadKinds"/>.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The file.</param>
/// <param name="DryRun">Whether the file is only checked.</param>
/// <param name="SkipExtraSchema">Whether the checks of the content of the invoice are skipped.</param>
/// <param name="SenderVat">The VAT number the sender must have.</param>
public sealed record UploadArubaInvoiceCommand(string Kind, string? FileName, ReadOnlyMemory<byte>? Content, bool DryRun, bool SkipExtraSchema, string? SenderVat)
    : ICommand<ArubaUploadResultDto>, ITransactionalRequest;
