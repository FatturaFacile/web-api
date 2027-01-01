// <copyright file="SupplierRfqInvitationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>An invited supplier.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The name.</param>
/// <param name="QualificationStatus">The qualification.</param>
/// <param name="RiskLevel">The risk flag.</param>
/// <param name="Status">invited, responded or declined.</param>
/// <param name="InvitedAt">When invited.</param>
/// <param name="RespondedAt">When answered.</param>
public sealed record SupplierRfqInvitationDto(Guid SupplierId, string? SupplierName, string? QualificationStatus, string RiskLevel, string Status, DateTime? InvitedAt, DateTime? RespondedAt);
