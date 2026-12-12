// <copyright file="GetPagoPaNoticeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Shows one pagoPA notice.
/// </summary>
/// <param name="NoticeId">The notice.</param>
public sealed record GetPagoPaNoticeQuery(Guid NoticeId) : IQuery<PagoPaNoticeDto>;
