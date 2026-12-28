// <copyright file="RunCost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A cost of the provider that can be recharged.</summary>
/// <param name="SourceId">The controlling ledger entry.</param>
/// <param name="SourceType">The origin of the entry.</param>
/// <param name="CostCenterId">The shared cost center.</param>
/// <param name="AccountCode">The ledger account.</param>
/// <param name="NatureType">The cost nature.</param>
/// <param name="Description">The description.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="Amount">The amount in the accounting currency.</param>
public sealed record RunCost(
    string SourceId,
    string SourceType,
    Guid? CostCenterId,
    string? AccountCode,
    string NatureType,
    string? Description,
    DateOnly PostingDate,
    decimal Amount);
