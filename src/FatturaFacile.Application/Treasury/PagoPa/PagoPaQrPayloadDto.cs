// <copyright file="PagoPaQrPayloadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// The string encoded in the QR code of a pagoPA notice.
/// </summary>
/// <param name="Payload">The payload.</param>
public sealed record PagoPaQrPayloadDto(string Payload);
