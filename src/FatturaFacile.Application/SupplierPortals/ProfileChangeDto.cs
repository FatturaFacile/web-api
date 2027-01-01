// <copyright file="ProfileChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A requested master data change.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CompanyName">The company name.</param>
/// <param name="Email">The email.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Pec">The certified email.</param>
/// <param name="SdiCode">The SDI code.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Status">The status.</param>
/// <param name="DecidedAt">Decision time.</param>
/// <param name="RejectionReason">Rejection reason.</param>
/// <param name="CreatedAt">Creation time.</param>
public sealed record ProfileChangeDto(Guid Id, Guid SupplierId, string? CompanyName, string? Email, string? Phone, string? Pec, string? SdiCode, string? Reason, string Status, DateTime? DecidedAt, string? RejectionReason, DateTime? CreatedAt);
