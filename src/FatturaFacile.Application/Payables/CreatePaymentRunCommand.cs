// <copyright file="CreatePaymentRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Prepares a draft payment run and reserves its open items ("POST .../payment-runs").
/// </summary>
/// <param name="Criteria">The body of the request.</param>
public sealed record CreatePaymentRunCommand(PaymentRunCriteriaInput Criteria) : ICommand<PaymentRunDto>, ITransactionalRequest;
