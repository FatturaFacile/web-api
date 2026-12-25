// <copyright file="IntercompanySourceDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// An issued document and the currency its entity accounts in.
/// </summary>
/// <param name="Invoice">The document.</param>
/// <param name="AccountingCurrency">The accounting currency of the issuing entity.</param>
public sealed record IntercompanySourceDocument(Invoice Invoice, string AccountingCurrency);
