// <copyright file="CountryReturnsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The routes and the helpers of the national VAT return, DATEV, SII and accounting tests.
/// </summary>
public static class CountryReturnsTestSupport
{
    /// <summary>
    /// The query string of March 2026 of the national returns ("from" and "to").
    /// </summary>
    public const string March = "?from=2026-03-01&to=2026-03-31";

    /// <summary>
    /// The query string of March 2026 of the accounting endpoints ("from_date" and "to_date").
    /// </summary>
    public const string MarchDates = "?from_date=2026-03-01&to_date=2026-03-31";

    /// <summary>
    /// The route of the German UStVA.
    /// </summary>
    public const string UstvaRoot = Root + "/de/ustva";

    /// <summary>
    /// The route of the DATEV export.
    /// </summary>
    public const string DatevRoot = Root + "/de/datev/export";

    /// <summary>
    /// The route of the Spanish model 303.
    /// </summary>
    public const string Modelo303Root = Root + "/es/modelo-303";

    /// <summary>
    /// The route of the Spanish model 390.
    /// </summary>
    public const string Modelo390Root = Root + "/es/modelo-390";

    /// <summary>
    /// The route of the French CA3.
    /// </summary>
    public const string Ca3Root = Root + "/fr/ca3";

    /// <summary>
    /// The route of the SII exports.
    /// </summary>
    public const string SiiRoot = Root + "/sii";

    /// <summary>
    /// The route of the accounting general ledger of the mobile API.
    /// </summary>
    public const string AccountingLedgerRoot = "/api/v1/accounting/general-ledger";

    /// <summary>
    /// The route of the accounting vendor aging of the mobile API.
    /// </summary>
    public const string VendorAgingRoot = "/api/v1/accounting/vendor-aging";

    /// <summary>
    /// Finds a box of a return by its code.
    /// </summary>
    /// <param name="vatReturn">The "data" of the return.</param>
    /// <param name="code">The box code.</param>
    /// <returns>The box.</returns>
    public static JsonElement Box(this JsonElement vatReturn, string code) =>
        vatReturn.GetProperty("boxes").EnumerateArray().Single(b => string.Equals(b.GetProperty("code").GetString(), code, StringComparison.Ordinal));

    /// <summary>
    /// Reads the amount of a box of a return.
    /// </summary>
    /// <param name="vatReturn">The "data" of the return.</param>
    /// <param name="code">The box code.</param>
    /// <returns>The amount.</returns>
    public static double Amount(this JsonElement vatReturn, string code) => vatReturn.Box(code).GetProperty("amount").GetDouble();
}
