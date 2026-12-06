// <copyright file="LedgerReferenceCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger;

/// <summary>
/// The codes of the records an account points to, resolved for a set of accounts.
/// </summary>
/// <param name="VatCodes">The VAT code of each VAT code identifier.</param>
/// <param name="CostCenters">The code of each cost center identifier.</param>
public sealed record LedgerReferenceCodes(IReadOnlyDictionary<Guid, string> VatCodes, IReadOnlyDictionary<Guid, string> CostCenters)
{
    /// <summary>
    /// Gets a result without any code.
    /// </summary>
    public static LedgerReferenceCodes Empty { get; } = new(new Dictionary<Guid, string>(), new Dictionary<Guid, string>());

    /// <summary>
    /// Finds the code of a VAT code.
    /// </summary>
    /// <param name="vatCodeId">The VAT code identifier.</param>
    /// <returns>The code, or <see langword="null"/> when unknown.</returns>
    public string? VatCode(Guid? vatCodeId) => vatCodeId is { } id && VatCodes.TryGetValue(id, out var code) ? code : null;

    /// <summary>
    /// Finds the code of a cost center.
    /// </summary>
    /// <param name="costCenterId">The cost center identifier.</param>
    /// <returns>The code, or <see langword="null"/> when unknown.</returns>
    public string? CostCenter(Guid? costCenterId) => costCenterId is { } id && CostCenters.TryGetValue(id, out var code) ? code : null;
}
