// <copyright file="ListBackordersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Validates <see cref="ListBackordersQuery"/> with the rules of Laravel "BackorderIndexRequest": the customer and the product
/// must exist and the page size is from 5 to 100. A malformed identifier arrives as the empty identifier and is refused too.
/// </summary>
public sealed class ListBackordersQueryValidator : AbstractValidator<ListBackordersQuery>
{
    /// <summary>
    /// The smallest page size.
    /// </summary>
    public const int MinPerPage = 5;

    /// <summary>
    /// The largest page size.
    /// </summary>
    public const int MaxPerPage = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="ListBackordersQueryValidator"/> class.
    /// </summary>
    /// <param name="contacts">The contact repository.</param>
    /// <param name="products">The product lookup.</param>
    public ListBackordersQueryValidator(IRepository<Contact> contacts, IProductLookup products)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(products);

        _ = When(q => q.ContactId is not null, () =>
            RuleFor(q => q.ContactId)
                .MustAsync(async (id, cancellationToken) => await contacts.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));

        _ = When(q => q.ProductId is not null, () =>
            RuleFor(q => q.ProductId)
                .MustAsync(async (id, cancellationToken) => await products.ExistsAsync(id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected product id is invalid.")
                .OverridePropertyName("product_id"));

        _ = RuleFor(q => q.Grid.PerPage)
            .InclusiveBetween(MinPerPage, MaxPerPage)
            .WithMessage("The per page field must be between 5 and 100.")
            .OverridePropertyName("per_page");
    }
}
