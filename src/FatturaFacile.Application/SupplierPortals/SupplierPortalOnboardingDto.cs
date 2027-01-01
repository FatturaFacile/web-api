// <copyright file="SupplierPortalOnboardingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A portal onboarding.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="CompanyName">The supplier name.</param>
/// <param name="Status">The status.</param>
/// <param name="Country">The country.</param>
/// <param name="InvitationEmail">The invitation address.</param>
/// <param name="InvitedAt">Invitation time.</param>
/// <param name="ReviewStartedAt">Review start.</param>
/// <param name="DecidedAt">Decision time.</param>
/// <param name="DecisionNotes">Decision notes.</param>
/// <param name="StatusReason">Reason of the status.</param>
/// <param name="MissingRequirements">Codes of mandatory documents still missing.</param>
public sealed record SupplierPortalOnboardingDto(Guid Id, Guid SupplierId, string CompanyName, string Status, string Country, string? InvitationEmail, DateTime? InvitedAt, DateTime? ReviewStartedAt, DateTime? DecidedAt, string? DecisionNotes, string? StatusReason, IReadOnlyList<string> MissingRequirements);
