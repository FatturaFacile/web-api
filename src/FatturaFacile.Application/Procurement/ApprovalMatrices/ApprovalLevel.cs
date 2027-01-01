// <copyright file="ApprovalLevel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// A level of approval planned for a document.
/// </summary>
/// <param name="TierLevel">The level.</param>
/// <param name="ApproverType">"role" or "user".</param>
/// <param name="ApproverValue">The role or the user.</param>
public sealed record ApprovalLevel(int TierLevel, string ApproverType, string ApproverValue);
