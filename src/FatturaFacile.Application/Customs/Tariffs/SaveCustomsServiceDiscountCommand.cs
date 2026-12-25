// <copyright file="SaveCustomsServiceDiscountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Creates or changes the discount of a customer on a service type.</summary>
public sealed record SaveCustomsServiceDiscountCommand : ICommand<CustomsServiceDiscountDto>, ITransactionalRequest
{
    /// <summary>Gets the customer contact.</summary>
    public Optional<Guid?> ContactId { get; init; }

    /// <summary>Gets the type of service.</summary>
    public Optional<string?> ServiceType { get; init; }

    /// <summary>Gets the discount in percent.</summary>
    public Optional<decimal?> DiscountPercent { get; init; }
}
