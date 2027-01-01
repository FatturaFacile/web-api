// <copyright file="SupplierPortalVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The codes of the supplier portal.</summary>
public static class SupplierPortalVocabulary
{
    /// <summary>The module code.</summary>
    public const string Module = "supplier_portal";

    /// <summary>The token type of a supplier session.</summary>
    public const string SessionTokenType = "supplier_portal";

    /// <summary>The token type of a one-time login code challenge.</summary>
    public const string ChallengeTokenType = "supplier_portal_link";

    /// <summary>The session scope of a portal user.</summary>
    public const string UserScope = "supplier_portal_user";

    /// <summary>The session scope of a supplier without a portal user.</summary>
    public const string SupplierScope = "supplier_portal_supplier";

    /// <summary>Portal user invited and never signed in.</summary>
    public const string UserInvited = "INVITED";

    /// <summary>Portal user active.</summary>
    public const string UserActive = "ACTIVE";

    /// <summary>Portal user suspended.</summary>
    public const string UserSuspended = "SUSPENDED";

    /// <summary>The owner role.</summary>
    public const string OwnerRole = "OWNER";

    /// <summary>The role of a session without a portal user.</summary>
    public const string GuestRole = "GUEST";

    /// <summary>The sign-in link purpose.</summary>
    public const string LoginPurpose = "login";

    /// <summary>Onboarding invited.</summary>
    public const string Invited = "invited";

    /// <summary>Onboarding registration submitted.</summary>
    public const string RegistrationSubmitted = "registration_submitted";

    /// <summary>Onboarding waiting for documents.</summary>
    public const string DocumentsRequired = "documents_required";

    /// <summary>Onboarding under review.</summary>
    public const string UnderReview = "under_review";

    /// <summary>Onboarding approved.</summary>
    public const string Approved = "approved";

    /// <summary>Onboarding rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Onboarding blocked.</summary>
    public const string Blocked = "blocked";

    /// <summary>Submission or change waiting for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>A document waiting for review.</summary>
    public const string Submitted = "submitted";

    /// <summary>A document replaced by a newer accepted one.</summary>
    public const string Superseded = "superseded";

    /// <summary>A document stored by the buyer.</summary>
    public const string InternalChannel = "internal";

    /// <summary>Submission accepted.</summary>
    public const string Accepted = "accepted";

    /// <summary>A draft assessment.</summary>
    public const string Draft = "draft";

    /// <summary>A completed assessment.</summary>
    public const string Completed = "completed";

    /// <summary>The qualification outcome of band A.</summary>
    public const string Qualified = "qualified";

    /// <summary>The qualification outcome of band B.</summary>
    public const string Conditional = "conditional";

    /// <summary>The qualification outcome of band C.</summary>
    public const string NotQualified = "not_qualified";

    /// <summary>A failed check.</summary>
    public const string Failed = "failed";

    private static readonly Dictionary<string, string[]> Moves = new(StringComparer.Ordinal)
    {
        [Invited] = [RegistrationSubmitted, Rejected],
        [RegistrationSubmitted] = [DocumentsRequired, UnderReview, Rejected],
        [DocumentsRequired] = [UnderReview, Rejected],
        [UnderReview] = [DocumentsRequired, Approved, Rejected],
        [Approved] = [Blocked],
        [Rejected] = [UnderReview],
        [Blocked] = [UnderReview],
    };

    /// <summary>Gets the organization roles of portal users.</summary>
    public static IReadOnlyList<string> OrgRoles { get; } = [OwnerRole, "ADMIN", "ACCOUNTING", "LOGISTICS", "QUALITY"];

    /// <summary>Gets the purposes of access links.</summary>
    public static IReadOnlyList<string> LinkPurposes { get; } = [LoginPurpose, "rfq", "purchase_order"];

    /// <summary>Gets the countries with an onboarding.</summary>
    public static IReadOnlyList<string> Countries { get; } = ["IT", "CH"];

    /// <summary>Gets the criticalities of requirements.</summary>
    public static IReadOnlyList<string> Criticalities { get; } = ["low", "medium", "high", "critical"];

    /// <summary>Gets the kinds of supplier check.</summary>
    public static IReadOnlyList<string> CheckTypes { get; } = ["vies_vat", "vat_status", "antimafia", "sanctions", "business_register", "durc_online", "other"];

    /// <summary>Gets the results of a supplier check.</summary>
    public static IReadOnlyList<string> CheckResults { get; } = [Pending, "passed", Failed];

    /// <summary>Gets the risk levels, from none to critical.</summary>
    public static IReadOnlyList<string> RiskLevels { get; } = ["none", "low", "medium", "high", "critical"];

    /// <summary>Tells whether an onboarding may move from one status to another.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The target status.</param>
    /// <returns>Whether the move is allowed.</returns>
    public static bool CanMove(string from, string to) => Moves.TryGetValue(from, out var next) && IsOneOf(to, next);

    /// <summary>Tells whether a code is one of some codes.</summary>
    /// <param name="value">The code.</param>
    /// <param name="options">The codes.</param>
    /// <returns>Whether it is.</returns>
    public static bool IsOneOf(string? value, params string[] options) => options.Contains(value, StringComparer.Ordinal);

    /// <summary>The statuses an onboarding may move to.</summary>
    /// <param name="from">The current status.</param>
    /// <returns>The statuses.</returns>
    public static IReadOnlyList<string> Next(string from) => Moves.TryGetValue(from, out var next) ? next : [];

    /// <summary>Normalizes an address for lookups.</summary>
    /// <param name="email">The address.</param>
    /// <returns>The normalized address.</returns>
    public static string NormalizeEmail(string email)
    {
        ArgumentNullException.ThrowIfNull(email);
        return email.Trim().ToUpperInvariant();
    }
}
