// <copyright file="IntrastatPatterns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Intrastat;

/// <summary>The formats of the INTRASTAT fields.</summary>
public static partial class IntrastatPatterns
{
    /// <summary>Gets the format of an Italian VAT number: eleven digits.</summary>
    [GeneratedRegex(@"^\d{11}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex ItalianVatNumber { get; }

    /// <summary>Gets the format of a country or province code: two capital letters.</summary>
    [GeneratedRegex(@"^[A-Z]{2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex TwoLetters { get; }

    /// <summary>Gets the format of the VAT number of a partner.</summary>
    [GeneratedRegex(@"^[A-Z0-9]{1,12}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex PartnerVatNumber { get; }

    /// <summary>Gets the format of one digit.</summary>
    [GeneratedRegex(@"^\d$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex OneDigit { get; }

    /// <summary>Gets the format of a CN8 code: eight digits.</summary>
    [GeneratedRegex(@"^\d{8}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex Cn8 { get; }

    /// <summary>Gets the format of a CPA code of a service: six digits.</summary>
    [GeneratedRegex(@"^\d{6}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex ServiceCode { get; }

    /// <summary>Gets the format of the customs section and of the protocol number of a corrected line: one to six digits.</summary>
    [GeneratedRegex(@"^\d{1,6}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex UpToSixDigits { get; }

    /// <summary>Gets the format of the number of an invoice: printable ASCII.</summary>
    [GeneratedRegex(@"^[\x20-\x7E]+$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex InvoiceNumber { get; }

    /// <summary>Gets the format of the user code at the customs office: four letters or digits.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9]{4}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex FourAlphanumeric { get; }

    /// <summary>Gets the format of the sequence of a file: two letters or digits.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9]{2}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex TwoAlphanumeric { get; }

    /// <summary>Gets the format of the code of a sender: letters and digits.</summary>
    [GeneratedRegex(@"^[A-Za-z0-9]+$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    public static partial Regex Alphanumeric { get; }
}
