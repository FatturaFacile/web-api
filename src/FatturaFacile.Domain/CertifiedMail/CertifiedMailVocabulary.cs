// <copyright file="CertifiedMailVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// Codes used by the certified mail gateway.
/// </summary>
public static class CertifiedMailVocabulary
{
    /// <summary>Italian PEC or European REM mailbox.</summary>
    public const string PecIt = "pec_it";

    /// <summary>Swiss IncaMail platform.</summary>
    public const string IncaMailCh = "incamail_ch";

    /// <summary>Swiss PrivaSphere platform.</summary>
    public const string PrivaSphereCh = "privasphere_ch";

    /// <summary>Italian jurisdiction.</summary>
    public const string Italy = "IT";

    /// <summary>Swiss jurisdiction.</summary>
    public const string Switzerland = "CH";

    /// <summary>A mailbox never read.</summary>
    public const string ConnectionNever = "never";

    /// <summary>The last connection worked.</summary>
    public const string ConnectionOk = "ok";

    /// <summary>The last connection failed.</summary>
    public const string ConnectionFailed = "failed";

    /// <summary>A received message.</summary>
    public const string Inbound = "inbound";

    /// <summary>A sent message.</summary>
    public const string Outbound = "outbound";

    /// <summary>Nobody is in charge.</summary>
    public const string Unassigned = "unassigned";

    /// <summary>Assigned to a person or a role.</summary>
    public const string Assigned = "assigned";

    /// <summary>Somebody took charge.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Answered.</summary>
    public const string Replied = "replied";

    /// <summary>Archived.</summary>
    public const string Archived = "archived";

    /// <summary>Not a relevant act.</summary>
    public const string FalsePositive = "false_positive";

    /// <summary>The signature is valid and trusted.</summary>
    public const string SignatureValid = "valid";

    /// <summary>The signature does not match the content.</summary>
    public const string SignatureInvalid = "invalid";

    /// <summary>The signer certificate was not valid at the date of the message.</summary>
    public const string SignatureExpiredCert = "expired_cert";

    /// <summary>The signer does not chain to a trusted authority.</summary>
    public const string SignatureUntrustedCa = "untrusted_ca";

    /// <summary>The message is not signed.</summary>
    public const string SignatureMissing = "missing_signature";

    /// <summary>No preservation requested.</summary>
    public const string PreservationNone = "none";

    /// <summary>Waiting for the next preservation batch.</summary>
    public const string PreservationPending = "pending";

    /// <summary>Handed over to the conservator.</summary>
    public const string PreservationPreserved = "preserved";

    /// <summary>The bundle is in a preservation batch not yet dispatched.</summary>
    public const string PreservationBatched = "batched";

    /// <summary>Tax assessment.</summary>
    public const string TaxAssessment = "tax_assessment_cartella";

    /// <summary>Debt enforcement order.</summary>
    public const string DebtEnforcement = "debt_enforcement_precetto";

    /// <summary>Third party garnishment.</summary>
    public const string Garnishment = "third_party_garnishment";

    /// <summary>Court summons or decree.</summary>
    public const string CourtSummons = "court_summons_decree";

    /// <summary>Formal notice.</summary>
    public const string FormalNotice = "formal_notice_diffida";

    /// <summary>Contract termination.</summary>
    public const string ContractTermination = "contract_termination";

    /// <summary>Data request of an authority.</summary>
    public const string AuthorityRequest = "authority_data_request";

    /// <summary>Public tender.</summary>
    public const string PublicTender = "public_tender_bando";

    /// <summary>Ordinary certified communication.</summary>
    public const string OrdinaryCommunication = "ordinary_certified_comm";

    /// <summary>A normal attachment.</summary>
    public const string AttachmentFile = "attachment";

    /// <summary>An inline part.</summary>
    public const string AttachmentInline = "inline";

    /// <summary>A term counted in days.</summary>
    public const string Days = "days";

    /// <summary>A term counted in months.</summary>
    public const string Months = "months";

    /// <summary>An open deadline.</summary>
    public const string DeadlineOpen = "open";

    /// <summary>A resolved deadline.</summary>
    public const string DeadlineResolved = "resolved";

    /// <summary>A customer link.</summary>
    public const string Customer = "customer";

    /// <summary>A supplier link.</summary>
    public const string Supplier = "supplier";

    /// <summary>An employee link.</summary>
    public const string Employee = "employee";

    /// <summary>A legal case link.</summary>
    public const string LegalCase = "legal_case";

    /// <summary>A project link.</summary>
    public const string Project = "project";

    /// <summary>Gets the provider types.</summary>
    public static IReadOnlyList<string> ProviderTypes { get; } = [PecIt, IncaMailCh, PrivaSphereCh];

    /// <summary>Gets the linkable record types, in the order links are shown.</summary>
    public static IReadOnlyList<string> EntityTypes { get; } = [Customer, Supplier, Employee, LegalCase, Project];

    /// <summary>Gets the triage states that still wait for an answer.</summary>
    public static IReadOnlyList<string> OpenTriage { get; } = [Unassigned, Assigned, InProgress];

    /// <summary>Gets every triage status.</summary>
    public static IReadOnlyList<string> TriageStatuses { get; } = [Unassigned, Assigned, InProgress, Replied, Archived, FalsePositive];

    /// <summary>Gets every act category.</summary>
    public static IReadOnlyList<string> ActCategories { get; } =
    [
        TaxAssessment, DebtEnforcement, Garnishment, CourtSummons, FormalNotice, ContractTermination, AuthorityRequest,
        PublicTender, OrdinaryCommunication,
    ];

    /// <summary>The jurisdiction of a provider type.</summary>
    /// <param name="providerType">The provider type.</param>
    /// <returns>Italy for PEC, Switzerland otherwise.</returns>
    public static string JurisdictionOf(string providerType) => IsSwissPlatform(providerType) ? Switzerland : Italy;

    /// <summary>Whether the provider is a Swiss recognized platform.</summary>
    /// <param name="providerType">The provider type.</param>
    /// <returns>True for IncaMail and PrivaSphere.</returns>
    public static bool IsSwissPlatform(string providerType) =>
        string.Equals(providerType, IncaMailCh, StringComparison.Ordinal) || string.Equals(providerType, PrivaSphereCh, StringComparison.Ordinal);
}
