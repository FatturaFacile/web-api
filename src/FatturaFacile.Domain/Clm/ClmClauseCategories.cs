// <copyright file="ClmClauseCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The categories of a contract clause.
/// </summary>
public static class ClmClauseCategories
{
    /// <summary>The value "PaymentTerms".</summary>
    public const string PaymentTerms = "PaymentTerms";

    /// <summary>The value "AutoRenewal".</summary>
    public const string AutoRenewal = "AutoRenewal";

    /// <summary>The value "LiabilityCap".</summary>
    public const string LiabilityCap = "LiabilityCap";

    /// <summary>The value "Jurisdiction".</summary>
    public const string Jurisdiction = "Jurisdiction";

    /// <summary>The value "SLA".</summary>
    public const string Sla = "SLA";

    /// <summary>The value "Indexation".</summary>
    public const string Indexation = "Indexation";

    /// <summary>The value "Confidentiality".</summary>
    public const string Confidentiality = "Confidentiality";

    /// <summary>The value "Termination".</summary>
    public const string Termination = "Termination";

    /// <summary>The value "Other".</summary>
    public const string Other = "Other";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [PaymentTerms, AutoRenewal, LiabilityCap, Jurisdiction, Sla, Indexation, Confidentiality, Termination, Other];
}
