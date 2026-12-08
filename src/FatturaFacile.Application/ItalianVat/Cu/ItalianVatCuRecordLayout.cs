// <copyright file="ItalianVatCuRecordLayout.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianVat.Cu;

/// <summary>
/// The position tables of the CU supply: records of 1900 bytes (1897 data bytes, the end marker in position 1898 and
/// CR LF). The record families follow the official labelling, the offsets are those declared here: the file must be
/// checked with the control software of the Agenzia delle Entrate before it is transmitted.
/// </summary>
public static class ItalianVatCuRecordLayout
{
    /// <summary>The record length including CR LF.</summary>
    public const int RecordLength = 1900;

    /// <summary>The control character in the last data position.</summary>
    public const char EndMarker = 'A';

    /// <summary>The prefix of the supply code; the last two digits of the year follow.</summary>
    public const string SupplyCode = "CUR";

    /// <summary>The position of the supply code in the A record.</summary>
    public const int SupplyCodePosition = 16;

    /// <summary>The supplier type of a taxpayer sending its own certifications.</summary>
    public const string SupplierType = "01";

    /// <summary>Gets the head record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> A { get; } = Table(
        ("supplier_type", Number(21, 2)),
        ("tax_code", Text(23, 16)),
        ("year", Number(43, 4)),
        ("certifications", Number(47, 7)),
        ("creation_date", Day(54)));

    /// <summary>Gets the frontispiece record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> B { get; } = Table(
        ("substitute_tax_code", Text(2, 16)),
        ("progressive", Number(18, 7)),
        ("sender_kind", Number(25, 2)),
        ("sender_tax_code", Text(27, 16)),
        ("denomination", Text(43, 60)),
        ("street", Text(103, 40)),
        ("postal_code", Number(143, 5)),
        ("city", Text(148, 40)),
        ("province", Text(188, 2)),
        ("phone", Text(190, 20)),
        ("email", Text(210, 60)),
        ("creation_date", Day(270)),
        ("year", Number(278, 4)),
        ("certifications", Number(282, 7)));

    /// <summary>Gets the withholding agent record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> C { get; } = Table(
        ("substitute_tax_code", Text(2, 16)),
        ("progressive", Number(18, 7)),
        ("vat_number", Number(25, 11)),
        ("denomination", Text(37, 60)),
        ("year", Number(97, 4)));

    /// <summary>Gets the recipient record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> D { get; } = Table(
        ("substitute_tax_code", Text(2, 16)),
        ("progressive", Number(18, 7)),
        ("recipient_tax_code", Text(25, 16)),
        ("recipient_kind", Text(41, 1)),
        ("recipient_name", Text(42, 60)),
        ("reason", Text(102, 2)),
        ("year", Number(104, 4)),
        ("certificate_date", Day(108)),
        ("payments", Number(116, 5)));

    /// <summary>Gets the amounts record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> E { get; } = Table(
        ("substitute_tax_code", Text(2, 16)),
        ("progressive", Number(18, 7)),
        ("recipient_tax_code", Text(25, 16)),
        ("reason", Text(41, 2)),
        ("gross", Number(43, 15)),
        ("non_taxable", Number(58, 15)),
        ("taxable", Number(73, 15)),
        ("withheld", Number(88, 15)),
        ("contributions", Number(103, 15)),
        ("year", Number(118, 4)));

    /// <summary>Gets the summary record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> H { get; } = Table(
        ("substitute_tax_code", Text(2, 16)),
        ("progressive", Number(18, 7)),
        ("certifications", Number(25, 7)),
        ("gross", Number(32, 17)),
        ("non_taxable", Number(49, 17)),
        ("taxable", Number(66, 17)),
        ("withheld", Number(83, 17)),
        ("contributions", Number(100, 17)));

    /// <summary>Gets the tail record.</summary>
    public static IReadOnlyDictionary<string, ItalianVatCuField> Z { get; } = Table(
        ("a_records", Number(17, 7)),
        ("b_records", Number(24, 7)),
        ("c_records", Number(31, 7)),
        ("d_records", Number(38, 7)),
        ("e_records", Number(45, 7)),
        ("h_records", Number(52, 7)),
        ("total_records", Number(59, 9)),
        ("control_total", Number(68, 15)));

    private static ItalianVatCuField Number(int start, int length) => new(start, length, ItalianVatCuFieldKind.Numeric);

    private static ItalianVatCuField Text(int start, int length) => new(start, length, ItalianVatCuFieldKind.Alpha);

    private static ItalianVatCuField Day(int start) => new(start, 8, ItalianVatCuFieldKind.Date);

    private static Dictionary<string, ItalianVatCuField> Table(params (string Name, ItalianVatCuField Field)[] fields) =>
        fields.ToDictionary(f => f.Name, f => f.Field, StringComparer.Ordinal);
}
