// <copyright file="PreflightArubaUploadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Checks an invoice file as the upload would, without handing it to Aruba.</summary>
/// <param name="Kind">The kind, see <see cref="Domain.ArubaEInvoicing.ArubaUploadKinds"/>.</param>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The file.</param>
/// <param name="SkipExtraSchema">Whether the checks of the content of the invoice are skipped.</param>
/// <param name="SenderVat">The VAT number the sender must have.</param>
public sealed record PreflightArubaUploadQuery(string Kind, string? FileName, ReadOnlyMemory<byte>? Content, bool SkipExtraSchema, string? SenderVat)
    : IRequest<ArubaPreflightDto>;
