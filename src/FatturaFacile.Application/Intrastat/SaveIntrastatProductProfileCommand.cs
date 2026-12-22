// <copyright file="SaveIntrastatProductProfileCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Creates or changes the INTRASTAT profile of a product; a field that is not sent keeps its value.</summary>
public sealed record SaveIntrastatProductProfileCommand : ICommand<IntrastatProductProfileDto>, ITransactionalRequest
{
    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets whether the product is goods or a service; required.</summary>
    public Optional<string?> SupplyKind { get; init; }

    /// <summary>Gets the CN8 code of the goods.</summary>
    public Optional<string?> Cn8Code { get; init; }

    /// <summary>Gets the net mass of one unit, in kilograms.</summary>
    public Optional<decimal?> NetMassKg { get; init; }

    /// <summary>Gets the supplementary units in one unit of the product.</summary>
    public Optional<decimal?> SupplementaryUnitsPerUnit { get; init; }

    /// <summary>Gets the CPA code of the service.</summary>
    public Optional<string?> ServiceCode { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public Optional<string?> OriginCountryCode { get; init; }

    /// <summary>Gets the province of origin.</summary>
    public Optional<string?> OriginProvinceCode { get; init; }
}
