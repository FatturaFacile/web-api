// <copyright file="PoEligibilityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>Whether a supplier passes one stage of purchasing or payment.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Stage">The stage.</param>
/// <param name="Mode">off, warn or block.</param>
/// <param name="Eligible">Whether the operation may proceed.</param>
/// <param name="Issues">The reasons (empty when the mode is off).</param>
/// <param name="Override">The active override.</param>
/// <param name="Rating">The rating.</param>
public sealed record PoEligibilityDto(
    Guid SupplierId,
    string Stage,
    string Mode,
    bool Eligible,
    IReadOnlyList<ComplianceIssue> Issues,
    EligibilityOverride? Override,
    EligibilityRating Rating);
