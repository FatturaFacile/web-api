// <copyright file="CancelPagoPaNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Cancels a pending pagoPA notice.
/// </summary>
/// <param name="NoticeId">The notice.</param>
public sealed record CancelPagoPaNoticeCommand(Guid NoticeId) : ICommand<PagoPaNoticeDto>, ITransactionalRequest;
