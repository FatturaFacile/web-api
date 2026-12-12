// <copyright file="GetPagoPaQrPayloadQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Shows the string encoded in the QR code of a pagoPA notice.
/// </summary>
/// <param name="NoticeId">The notice.</param>
public sealed record GetPagoPaQrPayloadQuery(Guid NoticeId) : IQuery<PagoPaQrPayloadDto>;
