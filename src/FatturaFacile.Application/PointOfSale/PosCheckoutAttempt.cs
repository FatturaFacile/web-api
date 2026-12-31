// <copyright file="PosCheckoutAttempt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>One transaction of a checkout: the stored order, or why the invoice of an offline sale could not be issued.</summary>
/// <param name="Result">The outcome when committed.</param>
/// <param name="InvoiceProblem">The refusal of the invoice; nothing was committed.</param>
public sealed record PosCheckoutAttempt(PosOrderResult? Result, DomainException? InvoiceProblem);
