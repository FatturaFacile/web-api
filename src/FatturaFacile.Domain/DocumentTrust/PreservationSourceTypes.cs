// <copyright file="PreservationSourceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The kinds of record a preserved document comes from.</summary>
public static class PreservationSourceTypes
{
    /// <summary>A document of the document manager.</summary>
    public const string Document = "dms_document";

    /// <summary>The journal book of a fiscal year.</summary>
    public const string JournalBook = "journal_book";

    /// <summary>A payslip.</summary>
    public const string Payslip = "payroll_payslip";

    /// <summary>A file of the envelope of a certified message.</summary>
    public const string CertifiedMessage = "certified_message";
}
