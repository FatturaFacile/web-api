// <copyright file="StatutoryArtifactKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.StatutoryFinancials;

/// <summary>The kinds of the documents of a dossier.</summary>
public static class StatutoryArtifactKinds
{
    /// <summary>The XBRL instance.</summary>
    public const string XbrlInstance = "xbrl_instance";

    /// <summary>The management report.</summary>
    public const string ManagementReport = "management_report";

    /// <summary>The minutes of the board.</summary>
    public const string BoardMinutes = "board_minutes";

    /// <summary>The minutes of the shareholders.</summary>
    public const string ShareholdersMinutes = "shareholders_minutes";

    /// <summary>The whole financial statement dossier.</summary>
    public const string Dossier = "dossier";

    /// <summary>The prefix of the artifact kind of a document; the name is the one the frontend expects.</summary>
    public const string DocumentPrefix = "pdfa_";

    /// <summary>Gets the documents that can be requested.</summary>
    public static IReadOnlyList<string> Documents { get; } = [ManagementReport, BoardMinutes, ShareholdersMinutes, Dossier];
}
