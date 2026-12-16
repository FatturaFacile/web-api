// <copyright file="DerivationContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>The match criteria of a posting line and its date: what the derivation rules are compared with.</summary>
/// <param name="Date">The posting date; the rules valid on it are tried.</param>
/// <param name="AccountingCauseId">The accounting cause.</param>
/// <param name="JournalType">The journal type.</param>
/// <param name="ProductId">The product.</param>
/// <param name="ProductCategoryId">The product category.</param>
/// <param name="AccountId">The account.</param>
/// <param name="CounterpartyType">The counterparty type: customer, supplier or employee.</param>
/// <param name="CounterpartyId">The counterparty.</param>
public sealed record DerivationContext(
    DateOnly Date,
    Guid? AccountingCauseId = null,
    string? JournalType = null,
    Guid? ProductId = null,
    Guid? ProductCategoryId = null,
    Guid? AccountId = null,
    string? CounterpartyType = null,
    Guid? CounterpartyId = null);
