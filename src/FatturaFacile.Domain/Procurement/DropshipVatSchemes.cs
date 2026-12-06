// <copyright file="DropshipVatSchemes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The VAT schemes of a dropshipment (Laravel "DropshipVatScheme") and the sources that chose them.
/// </summary>
public static class DropshipVatSchemes
{
    /// <summary>
    /// Buyer, supplier and delivery in the same country.
    /// </summary>
    public const string Domestic = "domestic";

    /// <summary>
    /// Italian triangulation of the national kind (art. 58 c.1 DL 331/93).
    /// </summary>
    public const string NationalTriangulation = "national_triangulation";

    /// <summary>
    /// Triangulation between three EU member states.
    /// </summary>
    public const string EuTriangulation = "eu_triangulation";

    /// <summary>
    /// Intra-EU acquisition of the buyer (reverse charge on the purchase).
    /// </summary>
    public const string IntraEuAcquisition = "intra_eu_acquisition";

    /// <summary>
    /// Intra-EU supply of the buyer to a customer of another member state.
    /// </summary>
    public const string IntraEuSupply = "intra_eu_supply";

    /// <summary>
    /// The supplier is domestic where the goods are delivered, in a country other than the buyer's.
    /// </summary>
    public const string ForeignDomestic = "foreign_domestic";

    /// <summary>
    /// Import from a third country.
    /// </summary>
    public const string Import = "import";

    /// <summary>
    /// Export to a third country.
    /// </summary>
    public const string Export = "export";

    /// <summary>
    /// A transaction outside the VAT territory of the buyer.
    /// </summary>
    public const string OutOfScope = "out_of_scope";

    /// <summary>
    /// The scheme was determined from the countries.
    /// </summary>
    public const string SourceAuto = "auto";

    /// <summary>
    /// The scheme was forced by an accountant.
    /// </summary>
    public const string SourceManual = "manual";

    /// <summary>
    /// Gets every scheme.
    /// </summary>
    public static IReadOnlyList<string> All { get; } =
    [
        Domestic,
        NationalTriangulation,
        EuTriangulation,
        IntraEuAcquisition,
        IntraEuSupply,
        ForeignDomestic,
        Import,
        Export,
        OutOfScope,
    ];
}
