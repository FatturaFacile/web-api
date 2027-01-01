// <copyright file="BulkApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The bulk approval dto.</summary>
/// <param name="Approved">The approved.</param>
/// <param name="Failed">The failed.</param>
public sealed record BulkApprovalDto(int Approved, IReadOnlyList<TransferFailureDto> Failed);
