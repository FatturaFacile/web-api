// <copyright file="ApprovalTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Buying.Requisitions;

/// <summary>
/// One tier of the approval chain of a requisition.
/// </summary>
/// <param name="Level">The tier level (1 first).</param>
/// <param name="ApproverType">"role" or "user".</param>
/// <param name="ApproverValue">The role or the user identifier.</param>
/// <param name="Label">The display label.</param>
/// <param name="ThresholdMin">The smallest amount that needs the tier (<see langword="null"/> for a tier of an approval matrix).</param>
public sealed record ApprovalTier(int Level, string ApproverType, string ApproverValue, string Label, decimal? ThresholdMin);
