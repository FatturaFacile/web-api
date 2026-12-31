// <copyright file="MigrationRecordKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>The kinds of records a commit creates.</summary>
public static class MigrationRecordKinds
{
    /// <summary>A ledger account.</summary>
    public const string Account = "account";

    /// <summary>A customer or supplier.</summary>
    public const string Contact = "contact";

    /// <summary>A contact address.</summary>
    public const string Address = "contact_address";

    /// <summary>A product.</summary>
    public const string Product = "product";

    /// <summary>An employee.</summary>
    public const string Employee = "employee";

    /// <summary>A draft journal.</summary>
    public const string Journal = "journal_entry";

    /// <summary>A journal line.</summary>
    public const string JournalLine = "journal_line";

    /// <summary>A receivable.</summary>
    public const string Receivable = "receivable_item";

    /// <summary>A payable.</summary>
    public const string Payable = "payable_item";

    /// <summary>A draft sales invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A sales invoice line.</summary>
    public const string InvoiceLine = "invoice_item";

    /// <summary>A purchase invoice.</summary>
    public const string PassiveInvoice = "passive_invoice";

    /// <summary>A purchase invoice line.</summary>
    public const string PassiveLine = "passive_invoice_line";
}
