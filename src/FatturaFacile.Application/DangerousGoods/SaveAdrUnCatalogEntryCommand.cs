// <copyright file="SaveAdrUnCatalogEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Creates or updates a company catalogue entry.</summary>
public sealed record SaveAdrUnCatalogEntryCommand : ICommand<AdrUnCatalogEntryDto>, ITransactionalRequest
{
    /// <summary>Gets the Id value.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the UnNumber value.</summary>
    public Optional<string?> UnNumber { get; init; }

    /// <summary>Gets the ProperShippingNameIt value.</summary>
    public Optional<string?> ProperShippingNameIt { get; init; }

    /// <summary>Gets the ProperShippingNameDe value.</summary>
    public Optional<string?> ProperShippingNameDe { get; init; }

    /// <summary>Gets the ProperShippingNameFr value.</summary>
    public Optional<string?> ProperShippingNameFr { get; init; }

    /// <summary>Gets the ProperShippingNameEn value.</summary>
    public Optional<string?> ProperShippingNameEn { get; init; }

    /// <summary>Gets the HazardClass value.</summary>
    public Optional<string?> HazardClass { get; init; }

    /// <summary>Gets the ClassificationCode value.</summary>
    public Optional<string?> ClassificationCode { get; init; }

    /// <summary>Gets the PackingGroup value.</summary>
    public Optional<string?> PackingGroup { get; init; }

    /// <summary>Gets the Labels value.</summary>
    public Optional<IReadOnlyList<string>?> Labels { get; init; }

    /// <summary>Gets the TunnelRestrictionCode value.</summary>
    public Optional<string?> TunnelRestrictionCode { get; init; }

    /// <summary>Gets the TransportCategory value.</summary>
    public Optional<int?> TransportCategory { get; init; }

    /// <summary>Gets the QuantityBasis value.</summary>
    public Optional<string?> QuantityBasis { get; init; }

    /// <summary>Gets the LqMaxQuantity value.</summary>
    public Optional<decimal?> LqMaxQuantity { get; init; }

    /// <summary>Gets the LqUnit value.</summary>
    public Optional<string?> LqUnit { get; init; }

    /// <summary>Gets the EqCode value.</summary>
    public Optional<string?> EqCode { get; init; }

    /// <summary>Gets the SpecialProvisions value.</summary>
    public Optional<IReadOnlyList<string>?> SpecialProvisions { get; init; }

    /// <summary>Gets the EnvironmentalHazard value.</summary>
    public Optional<bool?> EnvironmentalHazard { get; init; }

    /// <summary>Gets the RequiresTechnicalName value.</summary>
    public Optional<bool?> RequiresTechnicalName { get; init; }
}
