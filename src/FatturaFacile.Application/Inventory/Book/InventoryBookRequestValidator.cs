// <copyright file="InventoryBookRequestValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Validates the parameters of an inventory book: the year is required and must lie between 1900 and 2999, the format is "json" or
/// "csv".
/// </summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class InventoryBookRequestValidator<T> : AbstractValidator<T>
    where T : IInventoryBookRequest
{
    private static readonly string[] Formats = ["json", "csv"];

    /// <summary>
    /// Initializes a new instance of the <see cref="InventoryBookRequestValidator{T}"/> class.
    /// </summary>
    protected InventoryBookRequestValidator()
    {
        this.Required(r => r.Year.Value, "year");
        this.BetweenInt(r => r.Year.Value, "year", 1900, 2999);
        this.OneOf(r => r.Format.Value, "format", Formats);
    }
}
