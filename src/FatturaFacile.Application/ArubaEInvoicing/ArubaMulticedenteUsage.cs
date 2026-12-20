// <copyright file="ArubaMulticedenteUsage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The usage of the service by one company of the account.</summary>
/// <param name="ArubaId">The identifier of the company at Aruba.</param>
/// <param name="UsedSpaceKb">The space used, in kilobytes.</param>
/// <param name="InvoiceCount">The invoices Aruba keeps for the company.</param>
public sealed record ArubaMulticedenteUsage(string ArubaId, int? UsedSpaceKb, int InvoiceCount);
