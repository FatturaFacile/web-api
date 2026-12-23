// <copyright file="IntrastatCodesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The code lists of the INTRASTAT forms.</summary>
public sealed record IntrastatCodesDto
{
    /// <summary>Gets the flows.</summary>
    public IReadOnlyList<string> Flows { get; init; } = [];

    /// <summary>Gets the periodicities.</summary>
    public IReadOnlyList<string> Periodicities { get; init; } = [];

    /// <summary>Gets the statuses of a declaration.</summary>
    public IReadOnlyList<string> Statuses { get; init; } = [];

    /// <summary>Gets the kinds of supply.</summary>
    public IReadOnlyList<string> SupplyKinds { get; init; } = [];

    /// <summary>Gets the sections.</summary>
    public IReadOnlyList<int> Sections { get; init; } = [];

    /// <summary>Gets the content codes.</summary>
    public IReadOnlyDictionary<string, string> ContentCodes { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the special case codes.</summary>
    public IReadOnlyDictionary<string, string> SpecialCaseCodes { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the natures of the transaction.</summary>
    public IReadOnlyDictionary<string, string> TransactionNatures { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the letters of the triangular transactions.</summary>
    public IReadOnlyDictionary<string, string> TriangularNatureLetters { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the delivery terms.</summary>
    public IReadOnlyDictionary<string, string> DeliveryTermGroups { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the modes of transport.</summary>
    public IReadOnlyDictionary<string, string> TransportModes { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the ways a service is supplied.</summary>
    public IReadOnlyDictionary<string, string> SupplyModes { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the ways a service is paid.</summary>
    public IReadOnlyDictionary<string, string> PaymentMethods { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the column B codes allowed for each column A code.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> TransactionNatureColumnB { get; init; } = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);

    /// <summary>Gets the pairs of columns A and B that are not reported.</summary>
    public IReadOnlyList<string> NotReportedTransactionNatures { get; init; } = [];

    /// <summary>Gets the lengths of the VAT codes by member state.</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<int>> MemberStateVatLengths { get; init; } = new Dictionary<string, IReadOnlyList<int>>(StringComparer.Ordinal);

    /// <summary>Gets the single CN8 code of the shipments under 1,000 euro.</summary>
    public string SimplifiedCombinedNomenclatureCode { get; init; } = string.Empty;
}
