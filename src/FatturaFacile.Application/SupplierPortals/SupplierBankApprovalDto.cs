// <copyright file="SupplierBankApprovalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The decision of one user.</summary>
/// <param name="UserId">The user.</param>
/// <param name="Decision">approved or rejected.</param>
/// <param name="Comment">The comment.</param>
/// <param name="DecidedAt">The time.</param>
public sealed record SupplierBankApprovalDto(Guid UserId, string Decision, string? Comment, DateTime DecidedAt);
