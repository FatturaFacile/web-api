// <copyright file="PagoPaPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The formats of the identifiers of PagoPA.</summary>
public static partial class PagoPaPatterns
{
    /// <summary>Gets the fiscal code of a creditor: 11 digits.</summary>
    [GeneratedRegex(@"^\d{11}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex CreditorFiscalCode { get; }

    /// <summary>Gets a code of two digits.</summary>
    [GeneratedRegex(@"^\d{2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex TwoDigits { get; }

    /// <summary>Gets the CBILL code: letters and digits.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9]+$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex CbillCode { get; }

    /// <summary>Gets an IBAN of any country.</summary>
    [GeneratedRegex(@"^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex Iban { get; }

    /// <summary>Gets the fiscal code of a debtor: 11 to 16 letters and digits.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9]{11,16}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex DebtorFiscalCode { get; }

    /// <summary>Gets the fiscal code of a person, as the App IO needs it: 16 letters and digits.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9]{16}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex PersonFiscalCode { get; }
}
