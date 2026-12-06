// <copyright file="SaveUnitOfMeasureCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Catalog.Units;

/// <summary>
/// Creates a unit of measure ("POST /api/v1/catalog/units") or updates the supplied fields of one
/// ("PUT|PATCH /api/v1/catalog/units/{id}"), like Laravel "StoreUnitOfMeasureRequest".
/// </summary>
/// <param name="Id">The unit to update, or <see langword="null"/> to create one.</param>
public sealed record SaveUnitOfMeasureCommand(Guid? Id = null) : ICommand<UnitOfMeasureDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code (required on creation, at most 10 characters, unique per tenant).
    /// </summary>
    public Optional<string?> Code { get; init; }

    /// <summary>
    /// Gets the name (required on creation, at most 50 characters).
    /// </summary>
    public Optional<string?> Name { get; init; }
}
