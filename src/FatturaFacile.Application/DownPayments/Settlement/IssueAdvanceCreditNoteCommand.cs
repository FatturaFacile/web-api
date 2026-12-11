// <copyright file="IssueAdvanceCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Issues a credit note against an advance invoice and reopens the residual of the order.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="LinkId">The link of the advance invoice.</param>
/// <param name="Credit">The credit note as sent.</param>
public sealed record IssueAdvanceCreditNoteCommand(Guid ChainId, Guid LinkId, CreditNoteSpec Credit) : ICommand<CreditNoteResultDto>, ITransactionalRequest;
