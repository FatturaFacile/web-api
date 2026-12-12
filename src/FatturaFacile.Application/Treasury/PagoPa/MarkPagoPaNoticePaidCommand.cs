// <copyright file="MarkPagoPaNoticePaidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// Records the payment of a pending pagoPA notice.
/// </summary>
/// <param name="NoticeId">The notice.</param>
public sealed record MarkPagoPaNoticePaidCommand(Guid NoticeId) : ICommand<PagoPaNoticeDto>, ITransactionalRequest;
