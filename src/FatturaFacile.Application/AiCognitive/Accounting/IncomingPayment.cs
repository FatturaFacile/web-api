// <copyright file="IncomingPayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Accounting;

/// <summary>
/// An unmatched incoming bank movement, as the reconciliation sees it.
/// </summary>
/// <param name="Id">The statement line.</param>
/// <param name="Amount">The amount received.</param>
/// <param name="Currency">The currency.</param>
/// <param name="BookingDate">The booking date.</param>
/// <param name="Description">The payment text.</param>
/// <param name="Reference">The payment reference.</param>
public sealed record IncomingPayment(Guid Id, decimal Amount, string Currency, DateOnly BookingDate, string Description, string? Reference);
