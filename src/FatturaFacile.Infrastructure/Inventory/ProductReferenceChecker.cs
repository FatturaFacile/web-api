// <copyright file="ProductReferenceChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Reflection;
using FatturaFacile.Application.Inventory.Variants;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Inventory;

/// <summary>
/// <see cref="IProductReferenceChecker"/> over the EF model: every mapped entity with a "ProductId", "FinishedProductId" or
/// "RawProductId" property is searched, whatever the tenant or the deletion state of its rows. The catalogue products
/// themselves and the price list items (which follow the product) do not count.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class ProductReferenceChecker(ApplicationDbContext context) : IProductReferenceChecker
{
    private static readonly string[] ReferenceProperties = ["ProductId", "FinishedProductId", "RawProductId"];
    private static readonly string[] IgnoredEntities = [nameof(CatalogProduct), nameof(PriceListItem)];

    private static readonly MethodInfo AnyMethod = typeof(ProductReferenceChecker)
        .GetMethod(nameof(AnyAsync), BindingFlags.Public | BindingFlags.Instance)!;

    /// <inheritdoc/>
    public async Task<bool> ExistsAsync(Guid productId, CancellationToken cancellationToken)
    {
        foreach (var entity in context.Model.GetEntityTypes().Where(e => !e.IsOwned() && !IgnoredEntities.Contains(e.ClrType.Name, StringComparer.Ordinal)))
        {
            foreach (var property in entity.GetProperties().Where(p => ReferenceProperties.Contains(p.Name, StringComparer.Ordinal) && (p.ClrType == typeof(Guid) || p.ClrType == typeof(Guid?))))
            {
                var task = (Task<bool>)AnyMethod.MakeGenericMethod(entity.ClrType).Invoke(this, [property.Name, property.ClrType, productId, cancellationToken])!;
                if (await task.ConfigureAwait(false))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// Tells whether any row of an entity type, in any tenant and deletion state, references the product through a property.
    /// </summary>
    /// <typeparam name="TEntity">The entity type.</typeparam>
    /// <param name="property">The name of the referencing property.</param>
    /// <param name="propertyType">The type of the property, <see cref="Guid"/> or a nullable one.</param>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a row references the product.</returns>
    public async Task<bool> AnyAsync<TEntity>(string property, Type propertyType, Guid productId, CancellationToken cancellationToken)
        where TEntity : class
    {
        var parameter = Expression.Parameter(typeof(TEntity), "e");
        var value = Expression.Call(typeof(EF), nameof(EF.Property), [propertyType], parameter, Expression.Constant(property));
        var predicate = Expression.Lambda<Func<TEntity, bool>>(Expression.Equal(value, Expression.Constant(productId, propertyType)), parameter);
        return await context.Set<TEntity>().IgnoreQueryFilters().AnyAsync(predicate, cancellationToken).ConfigureAwait(false);
    }
}
