// <copyright file="BulkFieldType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The value type of a bulk field.</summary>
public enum BulkFieldType
{
    /// <summary>Text.</summary>
    Text = 0,

    /// <summary>Whole number.</summary>
    WholeNumber = 1,

    /// <summary>Decimal number.</summary>
    Number = 2,

    /// <summary>Yes or no.</summary>
    Flag = 3,

    /// <summary>Calendar date.</summary>
    Date = 4,

    /// <summary>One of a closed list.</summary>
    Choice = 5,

    /// <summary>Email address.</summary>
    Email = 6,

    /// <summary>IBAN.</summary>
    Iban = 7,

    /// <summary>VAT or UID number.</summary>
    Vat = 8,

    /// <summary>Italian fiscal code.</summary>
    FiscalCode = 9,

    /// <summary>Phone number.</summary>
    Phone = 10,

    /// <summary>Postal code.</summary>
    PostalCode = 11,

    /// <summary>Readable reference to another record.</summary>
    Lookup = 12,
}
