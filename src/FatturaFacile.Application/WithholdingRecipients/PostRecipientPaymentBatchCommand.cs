// <copyright file="PostRecipientPaymentBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Posts several payments in one transaction, in order.</summary>
/// <param name="Items">The payments.</param>
public sealed record PostRecipientPaymentBatchCommand(IReadOnlyList<RecipientPaymentInput>? Items)
    : ICommand<IReadOnlyList<RecipientSettlementDto>>, ITransactionalRequest;
