// <copyright file="ApprovalMatrixView.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// An approval matrix with the cost center of its rule and its tiers.
/// </summary>
/// <param name="Matrix">The matrix.</param>
/// <param name="CostCenterId">The cost center the matrix is restricted to, or <see langword="null"/>.</param>
/// <param name="Tiers">The tiers, by level.</param>
public sealed record ApprovalMatrixView(ApprovalMatrix Matrix, Guid? CostCenterId, IReadOnlyList<ApprovalMatrixTier> Tiers);
