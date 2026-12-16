// <copyright file="CancelNoticeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Cancels a notice that was not sent and takes its items back to the level they had.</summary>
/// <param name="Id">The notice.</param>
public sealed record CancelNoticeCommand(Guid Id) : ICommand<NoticeDto>, ITransactionalRequest;
