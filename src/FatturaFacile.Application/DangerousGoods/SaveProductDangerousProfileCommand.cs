// <copyright file="SaveProductDangerousProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Saves the dangerous profile of a product.</summary>
public sealed record SaveProductDangerousProfileCommand : ICommand<ProductDangerousProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the ProductId value.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the IsDangerousGood value.</summary>
    public Optional<bool?> IsDangerousGood { get; init; }

    /// <summary>Gets the AdrUnCatalogId value.</summary>
    public Optional<Guid?> AdrUnCatalogId { get; init; }

    /// <summary>Gets the CustomTechnicalNameIt value.</summary>
    public Optional<string?> CustomTechnicalNameIt { get; init; }

    /// <summary>Gets the CustomTechnicalNameDe value.</summary>
    public Optional<string?> CustomTechnicalNameDe { get; init; }

    /// <summary>Gets the CustomTechnicalNameFr value.</summary>
    public Optional<string?> CustomTechnicalNameFr { get; init; }

    /// <summary>Gets the CustomTechnicalNameEn value.</summary>
    public Optional<string?> CustomTechnicalNameEn { get; init; }

    /// <summary>Gets the NetExplosiveMassKg value.</summary>
    public Optional<decimal?> NetExplosiveMassKg { get; init; }

    /// <summary>Gets the DensityKgL value.</summary>
    public Optional<decimal?> DensityKgL { get; init; }

    /// <summary>Gets the ContentPerUnit value.</summary>
    public Optional<decimal?> ContentPerUnit { get; init; }

    /// <summary>Gets the ContentUnit value.</summary>
    public Optional<string?> ContentUnit { get; init; }

    /// <summary>Gets the IsLimitedQuantity value.</summary>
    public Optional<bool?> IsLimitedQuantity { get; init; }

    /// <summary>Gets the IsExceptedQuantity value.</summary>
    public Optional<bool?> IsExceptedQuantity { get; init; }

    /// <summary>Gets the SignalWord value.</summary>
    public Optional<string?> SignalWord { get; init; }

    /// <summary>Gets the UfiCode value.</summary>
    public Optional<string?> UfiCode { get; init; }

    /// <summary>Gets the SwissRpcSzid value.</summary>
    public Optional<string?> SwissRpcSzid { get; init; }

    /// <summary>Gets the StorageClassTrgs510 value.</summary>
    public Optional<string?> StorageClassTrgs510 { get; init; }

    /// <summary>Gets the SuvaVkfNotes value.</summary>
    public Optional<string?> SuvaVkfNotes { get; init; }

    /// <summary>Gets the GhsPictograms value.</summary>
    public Optional<IReadOnlyList<string>?> GhsPictograms { get; init; }

    /// <summary>Gets the HazardStatements value.</summary>
    public Optional<IReadOnlyList<string>?> HazardStatements { get; init; }

    /// <summary>Gets the PrecautionaryStatements value.</summary>
    public Optional<IReadOnlyList<string>?> PrecautionaryStatements { get; init; }

    /// <summary>Gets the CasNumbers value.</summary>
    public Optional<IReadOnlyList<string>?> CasNumbers { get; init; }

    /// <summary>Gets the EcNumbers value.</summary>
    public Optional<IReadOnlyList<string>?> EcNumbers { get; init; }
}
