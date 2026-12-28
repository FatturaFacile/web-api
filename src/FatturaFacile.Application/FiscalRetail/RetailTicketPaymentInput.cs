// <copyright file="RetailTicketPaymentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>One payment of a retail ticket.</summary>
/// <param name="Method">The method.</param>
/// <param name="Amount">The amount; for cash, what was handed over.</param>
/// <param name="Reference">The card code for gift cards, vouchers and store credit, otherwise a free reference.</param>
public sealed record RetailTicketPaymentInput(string? Method, decimal? Amount, string? Reference = null);
