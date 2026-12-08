// <copyright file="ItalianVatLipeStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The states of a LIPE communication, its signature and its reconciliation with the ledger.
/// </summary>
public static class ItalianVatLipeStatuses
{
    /// <summary>The file has schema or identifier errors.</summary>
    public const string Draft = "draft";

    /// <summary>The file passed the checks and can be signed.</summary>
    public const string Validated = "validated";

    /// <summary>A signature of the current file was verified.</summary>
    public const string FileSigned = "signed";

    /// <summary>The file is ready for transmission.</summary>
    public const string Ready = "ready";

    /// <summary>The file was transmitted: it is never replaced.</summary>
    public const string Transmitted = "transmitted";

    /// <summary>The Agenzia delle Entrate rejected the file.</summary>
    public const string Rejected = "rejected";

    /// <summary>No signature was attached.</summary>
    public const string NotSigned = "unsigned";

    /// <summary>The last signature did not verify.</summary>
    public const string SignatureInvalid = "invalid";

    /// <summary>Every settlement matches the ledger.</summary>
    public const string Balanced = "balanced";

    /// <summary>At least one settlement does not match the ledger.</summary>
    public const string Unbalanced = "unbalanced";

    /// <summary>The amount of a settlement differs from the ledger.</summary>
    public const string Difference = "difference";

    /// <summary>A settlement has no entry on the Erario account to compare with.</summary>
    public const string MissingEntry = "missing_entry";

    /// <summary>A debt below the minimum was carried to the next period.</summary>
    public const string CarriedForward = "carried_forward";
}
