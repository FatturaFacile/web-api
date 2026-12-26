// <copyright file="PaymentConfirmation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Payments;

/// <summary>The outcome of a payment as the provider confirmed it.</summary>
/// <param name="EventId">The identifier of the event.</param>
/// <param name="Reference">The reference of the page at the provider.</param>
/// <param name="Amount">The amount the provider says was paid.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Paid">False for a payment reported as failed.</param>
public sealed record PaymentConfirmation(string EventId, string Reference, decimal Amount, string Currency, bool Paid);
