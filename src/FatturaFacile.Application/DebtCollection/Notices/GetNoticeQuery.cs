// <copyright file="GetNoticeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Gets a notice with its lines and PEC receipts.</summary>
/// <param name="Id">The notice.</param>
public sealed record GetNoticeQuery(Guid Id) : IQuery<NoticeDto>;
