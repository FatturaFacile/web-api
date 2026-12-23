// <copyright file="IntrastatRecordLayouts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// The record layouts of the telematic file: Allegato XII of the ADM determination 493869/RU (frontespizio and sections 1 to 4)
/// and the record di testa of the customs telematic service.
/// </summary>
public static class IntrastatRecordLayouts
{
    /// <summary>Gets the record di testa.</summary>
    public static IReadOnlyList<IntrastatRecordField> Header { get; } =
    [
        new(1, 4, 'X', "user_code"),
        new(5, 12, 'X', "reserved"),
        new(17, 12, 'X', "file_name"),
        new(29, 12, 'X', "reserved"),
        new(41, 6, '9', "customs_section_code"),
        new(47, 4, 'X', "reserved"),
        new(51, 16, 'X', "sender_code"),
        new(67, 3, '9', "site_progressive"),
        new(70, 1, 'X', "reserved"),
        new(71, 5, '9', "record_count"),
    ];

    /// <summary>Gets the fixed part, positions 1 to 28 of every record of a list.</summary>
    public static IReadOnlyList<IntrastatRecordField> FixedPart { get; } =
    [
        new(1, 5, 'X', "fixed_code"),
        new(6, 11, '9', "presenter_vat_number"),
        new(17, 6, '9', "reference_number"),
        new(23, 1, '9', "record_type"),
        new(24, 5, '9', "line_number"),
    ];

    /// <summary>Gets the frontespizio of INTRA-1; INTRA-2 stops before the last field.</summary>
    public static IReadOnlyList<IntrastatRecordField> Frontespizio { get; } =
    [
        new(29, 1, 'X', "summary_type"),
        new(30, 2, '9', "year"),
        new(32, 1, 'X', "periodicity"),
        new(33, 2, '9', "period"),
        new(35, 11, '9', "obligated_vat_number"),
        new(46, 1, '9', "content_code"),
        new(47, 1, '9', "special_case_code"),
        new(48, 11, '9', "delegate_vat_number"),
        new(59, 5, '9', "section_1_count"),
        new(64, 13, '9', "section_1_total"),
        new(77, 5, '9', "section_2_count"),
        new(82, 13, 'S', "section_2_total"),
        new(95, 5, '9', "section_3_count"),
        new(100, 13, '9', "section_3_total"),
        new(113, 5, '9', "section_4_count"),
        new(118, 13, '9', "section_4_total"),
        new(131, 5, '9', "section_5_count"),
    ];

    /// <summary>Gets the detail layouts, keyed by "flow.section" plus the periodicity for the goods sections.</summary>
    public static IReadOnlyDictionary<string, IReadOnlyList<IntrastatRecordField>> Details { get; } =
        new Dictionary<string, IReadOnlyList<IntrastatRecordField>>(StringComparer.Ordinal)
        {
            ["sales.1.M"] =
            [
                new(29, 2, 'X', "partner_country_code"),
                new(31, 12, 'X', "partner_vat_number"),
                new(43, 13, '9', "amount_eur"),
                new(56, 1, 'X', "transaction_nature_a"),
                new(57, 8, '9', "cn8_code"),
                new(65, 10, '9', "net_mass_kg"),
                new(75, 10, '9', "supplementary_units"),
                new(85, 13, '9', "statistical_value_eur"),
                new(98, 1, 'X', "delivery_terms"),
                new(99, 1, '9', "transport_mode"),
                new(100, 2, 'X', "goods_country_code"),
                new(102, 2, 'X', "province_code"),
                new(104, 1, 'X', "transaction_nature_b"),
                new(105, 2, 'X', "origin_country_code"),
            ],
            ["sales.1.T"] =
            [
                new(29, 2, 'X', "partner_country_code"),
                new(31, 12, 'X', "partner_vat_number"),
                new(43, 13, '9', "amount_eur"),
                new(56, 1, 'X', "transaction_nature_a"),
                new(57, 8, '9', "cn8_code"),
            ],
            ["sales.2.M"] =
            [
                new(29, 2, '9', "corrected_month"),
                new(31, 1, '9', "corrected_quarter"),
                new(32, 2, '9', "corrected_year"),
                new(34, 2, 'X', "partner_country_code"),
                new(36, 12, 'X', "partner_vat_number"),
                new(48, 1, 'X', "sign"),
                new(49, 13, '9', "amount_eur"),
                new(62, 1, 'X', "transaction_nature_a"),
                new(63, 8, '9', "cn8_code"),
                new(71, 13, '9', "statistical_value_eur"),
            ],
            ["sales.2.T"] =
            [
                new(29, 2, '9', "corrected_month"),
                new(31, 1, '9', "corrected_quarter"),
                new(32, 2, '9', "corrected_year"),
                new(34, 2, 'X', "partner_country_code"),
                new(36, 12, 'X', "partner_vat_number"),
                new(48, 1, 'X', "sign"),
                new(49, 13, '9', "amount_eur"),
                new(62, 1, 'X', "transaction_nature_a"),
                new(63, 8, '9', "cn8_code"),
            ],
            ["sales.3"] =
            [
                new(29, 2, 'X', "partner_country_code"),
                new(31, 12, 'X', "partner_vat_number"),
                new(43, 13, '9', "amount_eur"),
                new(56, 15, 'X', "invoice_number"),
                new(71, 6, 'X', "invoice_date"),
                new(77, 6, '9', "service_code"),
                new(83, 1, 'X', "supply_mode"),
                new(84, 1, 'X', "payment_method"),
                new(85, 2, 'X', "payment_country_code"),
            ],
            ["sales.4"] =
            [
                new(29, 6, '9', "corrected_customs_section"),
                new(35, 2, '9', "corrected_protocol_year"),
                new(37, 6, '9', "corrected_protocol_number"),
                new(43, 5, '9', "corrected_line_number"),
                new(48, 2, 'X', "partner_country_code"),
                new(50, 12, 'X', "partner_vat_number"),
                new(62, 13, '9', "amount_eur"),
                new(75, 15, 'X', "invoice_number"),
                new(90, 6, 'X', "invoice_date"),
                new(96, 6, '9', "service_code"),
                new(102, 1, 'X', "supply_mode"),
                new(103, 1, 'X', "payment_method"),
                new(104, 2, 'X', "payment_country_code"),
            ],
            ["purchases.1.M"] =
            [
                new(29, 2, 'X', "partner_country_code"),
                new(31, 12, 'X', "partner_vat_number"),
                new(43, 13, '9', "amount_eur"),
                new(56, 13, '9', "amount_currency"),
                new(69, 1, 'X', "transaction_nature_a"),
                new(70, 8, '9', "cn8_code"),
                new(78, 10, '9', "net_mass_kg"),
                new(88, 10, '9', "supplementary_units"),
                new(98, 13, '9', "statistical_value_eur"),
                new(111, 1, 'X', "delivery_terms"),
                new(112, 1, '9', "transport_mode"),
                new(113, 2, 'X', "goods_country_code"),
                new(115, 2, 'X', "origin_country_code"),
                new(117, 2, 'X', "province_code"),
                new(119, 1, 'X', "transaction_nature_b"),
            ],
            ["purchases.2.M"] =
            [
                new(29, 2, '9', "corrected_month"),
                new(31, 1, '9', "corrected_quarter"),
                new(32, 2, '9', "corrected_year"),
                new(34, 2, 'X', "partner_country_code"),
                new(36, 12, 'X', "partner_vat_number"),
                new(48, 1, 'X', "sign"),
                new(49, 13, '9', "amount_eur"),
                new(62, 13, '9', "amount_currency"),
                new(75, 1, 'X', "transaction_nature_a"),
                new(76, 8, '9', "cn8_code"),
                new(84, 13, '9', "statistical_value_eur"),
            ],
            ["purchases.3"] =
            [
                new(29, 2, 'X', "partner_country_code"),
                new(31, 12, 'X', "partner_vat_number"),
                new(43, 13, '9', "amount_eur"),
                new(56, 13, '9', "amount_currency"),
                new(69, 15, 'X', "invoice_number"),
                new(84, 6, 'X', "invoice_date"),
                new(90, 6, '9', "service_code"),
                new(96, 1, 'X', "supply_mode"),
                new(97, 1, 'X', "payment_method"),
                new(98, 2, 'X', "payment_country_code"),
            ],
            ["purchases.4"] =
            [
                new(29, 6, '9', "corrected_customs_section"),
                new(35, 2, '9', "corrected_protocol_year"),
                new(37, 6, '9', "corrected_protocol_number"),
                new(43, 5, '9', "corrected_line_number"),
                new(48, 2, 'X', "partner_country_code"),
                new(50, 12, 'X', "partner_vat_number"),
                new(62, 13, '9', "amount_eur"),
                new(75, 13, '9', "amount_currency"),
                new(88, 15, 'X', "invoice_number"),
                new(103, 6, 'X', "invoice_date"),
                new(109, 6, '9', "service_code"),
                new(115, 1, 'X', "supply_mode"),
                new(116, 1, 'X', "payment_method"),
                new(117, 2, 'X', "payment_country_code"),
            ],
        };
}
