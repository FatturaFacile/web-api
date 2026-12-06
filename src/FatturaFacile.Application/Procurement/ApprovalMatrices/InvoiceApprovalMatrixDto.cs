// <copyright file="InvoiceApprovalMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.ApprovalMatrices;

/// <summary>
/// A supplier invoice approval matrix as the API returns it (Laravel "InvoiceApprovalMatrixResource").
/// </summary>
/// <param name="Id">The matrix.</param>
/// <param name="Name">The name.</param>
/// <param name="IsActive">Whether the matrix is in force.</param>
/// <param name="CostCenterId">The cost center the matrix is restricted to.</param>
/// <param name="Tiers">The levels.</param>
public sealed record InvoiceApprovalMatrixDto(Guid Id, string Name, bool IsActive, Guid? CostCenterId, IReadOnlyList<InvoiceApprovalMatrixTierDto> Tiers);
