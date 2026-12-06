// <copyright file="ApprovalMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// A procurement approval matrix as the API returns it (Laravel "ProcurementConfigurationController::presentMatrix").
/// </summary>
/// <param name="Id">The matrix.</param>
/// <param name="Name">The name.</param>
/// <param name="Target">The governed document, "purchase_order" or "purchase_requisition".</param>
/// <param name="IsActive">Whether the matrix is in force.</param>
/// <param name="CostCenterId">The cost center the matrix is restricted to.</param>
/// <param name="Tiers">The levels.</param>
public sealed record ApprovalMatrixDto(Guid Id, string Name, string? Target, bool IsActive, Guid? CostCenterId, IReadOnlyList<ApprovalMatrixTierDto> Tiers);
