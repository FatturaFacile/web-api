// <copyright file="DisposalBlocks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The reasons why a closed package cannot be disposed of yet.</summary>
public static class DisposalBlocks
{
    /// <summary>The package is not closed or has no retention date.</summary>
    public const string NotClosed = "not_closed";

    /// <summary>A legal hold is in force.</summary>
    public const string LegalHold = "legal_hold";

    /// <summary>A disposal of the package is already proposed or approved.</summary>
    public const string ProposalOpen = "proposal_open";

    /// <summary>The retention is still running.</summary>
    public const string RetentionRunning = "retention_running";
}
