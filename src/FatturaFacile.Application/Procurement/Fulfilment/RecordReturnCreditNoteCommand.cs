// <copyright file="RecordReturnCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Links the credit note of the supplier to a return that waits for credit; the return becomes credited.
/// </summary>
/// <param name="Id">The return.</param>
/// <param name="Input">The credit note document and reference.</param>
public sealed record RecordReturnCreditNoteCommand(Guid Id, CreditNoteInput Input) : ICommand<PurchaseReturnDto>, ITransactionalRequest;
