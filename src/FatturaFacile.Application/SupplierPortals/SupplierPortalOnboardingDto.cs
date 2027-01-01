// <copyright file="SupplierPortalOnboardingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A portal onboarding.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="Status">The status.</param>
/// <param name="Country">The country.</param>
/// <param name="InvitationEmail">The invitation address.</param>
/// <param name="InvitedAt">Invitation time.</param>
/// <param name="ReviewStartedAt">Review start.</param>
/// <param name="DecidedAt">Decision time.</param>
/// <param name="DecisionNotes">Decision notes.</param>
/// <param name="StatusReason">Reason of the status.</param>
/// <param name="MissingRequirements">Codes of mandatory documents still missing.</param>
public sealed record SupplierPortalOnboardingDto(Guid Id, Guid SupplierId, string SupplierName, string Status, string Country, string? InvitationEmail, DateTime? InvitedAt, DateTime? ReviewStartedAt, DateTime? DecidedAt, string? DecisionNotes, string? StatusReason, IReadOnlyList<string> MissingRequirements)
{
    /// <summary>Gets the VAT number of the supplier.</summary>
    public string? SupplierVatNumber { get; init; }

    /// <summary>Gets the qualification status of the supplier.</summary>
    public string? QualificationStatus { get; init; }

    /// <summary>Gets the statuses it may move to.</summary>
    public IReadOnlyList<string> AllowedTransitions { get; init; } = [];

    /// <summary>Gets the company data the supplier registered, by field.</summary>
    public IReadOnlyDictionary<string, string?>? Registration { get; init; }

    /// <summary>Gets when the supplier registered its data.</summary>
    public DateTime? RegistrationSubmittedAt { get; init; }

    /// <summary>Gets when the supplier sent its documents.</summary>
    public DateTime? DocumentsSubmittedAt { get; init; }
}
