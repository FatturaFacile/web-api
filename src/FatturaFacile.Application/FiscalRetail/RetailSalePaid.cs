// <copyright file="RetailSalePaid.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>What was paid on a sale with money, on account and with loyalty points. Gift cards are counted apart.</summary>
/// <param name="Cash">Paid in cash.</param>
/// <param name="Electronic">Paid by card or mobile payment.</param>
/// <param name="Account">Left on the customer account.</param>
/// <param name="Loyalty">Paid with loyalty points.</param>
public sealed record RetailSalePaid(decimal Cash, decimal Electronic, decimal Account, decimal Loyalty);
