// <copyright file="MigrationFieldType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DataMigration;

/// <summary>How a value is checked.</summary>
public enum MigrationFieldType
{
    /// <summary>Free text.</summary>
    Text = 0,

    /// <summary>One of the accepted values.</summary>
    Choice = 1,

    /// <summary>A two letter country.</summary>
    Country = 2,

    /// <summary>A currency code.</summary>
    Currency = 3,

    /// <summary>A non-negative amount.</summary>
    Amount = 4,

    /// <summary>A percentage.</summary>
    Rate = 5,

    /// <summary>A whole number of days.</summary>
    Days = 6,

    /// <summary>A date.</summary>
    Date = 7,

    /// <summary>A mail address.</summary>
    Email = 8,

    /// <summary>An Italian VAT number.</summary>
    ItalianVat = 9,

    /// <summary>An Italian tax code.</summary>
    ItalianFiscalCode = 10,

    /// <summary>A Swiss UID.</summary>
    SwissUid = 11,

    /// <summary>An IBAN.</summary>
    Iban = 12,

    /// <summary>A Swiss QR-IBAN.</summary>
    QrIban = 13,
}
