// <copyright file="CreditedVatGroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// What a credit note takes back at one VAT rate.
/// </summary>
/// <param name="Rate">The rate, in percent.</param>
/// <param name="Net">The net amount.</param>
/// <param name="Tax">The VAT.</param>
public sealed record CreditedVatGroup(decimal Rate, decimal Net, decimal Tax);
