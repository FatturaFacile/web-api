// <copyright file="RefreshOpenBankingPaymentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Reads a payment and records the status the provider gives now.</summary>
/// <param name="PaymentId">The payment.</param>
public sealed record RefreshOpenBankingPaymentCommand(Guid PaymentId) : ICommand<OpenBankingPaymentDto>, ITransactionalRequest;
