// <copyright file="TestDerivationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>Shows the dimensions the derivation rules would give to a posting line, without writing anything.</summary>
/// <param name="Date">The posting date; today when it is not sent.</param>
/// <param name="AccountingCauseId">The accounting cause.</param>
/// <param name="JournalType">The journal type (up to 40 characters).</param>
/// <param name="ProductId">The product.</param>
/// <param name="ProductCategoryId">The product category.</param>
/// <param name="AccountId">The account.</param>
/// <param name="CounterpartyType">The counterparty type (up to 20 characters).</param>
/// <param name="CounterpartyId">The counterparty.</param>
/// <param name="Chosen">The dimensions the user chose, which always win.</param>
public sealed record TestDerivationQuery(
    DateOnly? Date,
    Guid? AccountingCauseId,
    string? JournalType,
    Guid? ProductId,
    Guid? ProductCategoryId,
    Guid? AccountId,
    string? CounterpartyType,
    Guid? CounterpartyId,
    DerivationDimensions Chosen) : IQuery<DerivationResultDto>;
