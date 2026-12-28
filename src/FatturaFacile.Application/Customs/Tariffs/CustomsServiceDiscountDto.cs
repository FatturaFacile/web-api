// <copyright file="CustomsServiceDiscountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>The discount of a customer on a service type.</summary>
public sealed record CustomsServiceDiscountDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the customer contact.</summary>
    public Guid ContactId { get; init; }

    /// <summary>Gets the type of service.</summary>
    public string ServiceType { get; init; } = string.Empty;

    /// <summary>Gets the discount in percent.</summary>
    public decimal DiscountPercent { get; init; }
}
