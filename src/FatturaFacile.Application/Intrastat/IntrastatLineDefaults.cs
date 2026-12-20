// <copyright file="IntrastatLineDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>The values the generation puts on a line when the documents do not tell.</summary>
public sealed record IntrastatLineDefaults
{
    /// <summary>Gets the first part of the nature of the transaction; "1" when not set.</summary>
    public string? TransactionNatureA { get; init; }

    /// <summary>Gets the second part of the nature of the transaction; "1" when not set.</summary>
    public string? TransactionNatureB { get; init; }

    /// <summary>Gets the delivery terms; those of the invoice when not set.</summary>
    public string? DeliveryTerms { get; init; }

    /// <summary>Gets the mode of transport.</summary>
    public string? TransportMode { get; init; }

    /// <summary>Gets the province.</summary>
    public string? ProvinceCode { get; init; }

    /// <summary>Gets the country of payment of the services; the country of the partner when not set.</summary>
    public string? PaymentCountryCode { get; init; }

    /// <summary>Gets the CPA code of the services.</summary>
    public string? ServiceCode { get; init; }
}
