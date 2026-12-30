// <copyright file="PostRecipientPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Posts the payment of a compensation and schedules the F24.</summary>
/// <param name="Payment">The payment.</param>
public sealed record PostRecipientPaymentCommand(RecipientPaymentInput Payment) : ICommand<RecipientSettlementDto>, ITransactionalRequest;
