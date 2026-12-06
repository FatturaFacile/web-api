// <copyright file="QueryFilterBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Domain.Primitives;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.QueryFilters;

/// <summary>
/// Builds the named query filters of every entity from the interfaces it implements.
/// </summary>
/// <remarks>
/// The filters read the active tenant and company scope from the context instance, so EF Core evaluates them per
/// query: <see cref="ITenantEntity"/> rows are visible only for the active tenant (none without one);
/// <see cref="IGlobalRecordEntity"/> rows also when global; <see cref="ICompanyEntity"/> rows are limited to the
/// company scope plus the rows without company; <see cref="ISoftDeletable"/> rows are hidden once deleted.
/// </remarks>
public static class QueryFilterBuilder
{
    /// <summary>
    /// Applies the filters to every entity type of the model.
    /// </summary>
    /// <param name="modelBuilder">The model builder.</param>
    /// <param name="context">The context instance whose scope the filters read.</param>
    public static void Apply(ModelBuilder modelBuilder, ApplicationDbContext context)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(context);

        var scope = Expression.Constant(context);
        // Only filtered types are reopened: "modelBuilder.Entity(Type)" re-runs property discovery, which would turn
        // complex JSON properties of framework entities (Identity passkey data) into keyless entity types.
        foreach (var clrType in modelBuilder.Model.GetEntityTypes()
            .Where(t => t.BaseType is null && !t.IsOwned() && IsFiltered(t.ClrType))
            .Select(t => t.ClrType)
            .ToList())
        {
            var builder = modelBuilder.Entity(clrType);

            if (typeof(ITenantEntity).IsAssignableFrom(clrType))
            {
                _ = builder.HasQueryFilter(QueryFilterNames.Tenant, BuildTenantFilter(clrType, scope));
            }

            if (typeof(ICompanyEntity).IsAssignableFrom(clrType))
            {
                _ = builder.HasQueryFilter(QueryFilterNames.Company, BuildCompanyFilter(clrType, scope));
            }

            if (typeof(ISoftDeletable).IsAssignableFrom(clrType))
            {
                _ = builder.HasQueryFilter(QueryFilterNames.SoftDelete, BuildSoftDeleteFilter(clrType));
            }
        }
    }

    /// <summary>
    /// Determines whether an entity type receives at least one global query filter.
    /// </summary>
    /// <param name="clrType">The entity type.</param>
    /// <returns><see langword="true"/> for tenant, company or soft-deletable entities.</returns>
    public static bool IsFiltered(Type clrType)
    {
        ArgumentNullException.ThrowIfNull(clrType);
        return typeof(ITenantEntity).IsAssignableFrom(clrType)
            || typeof(ICompanyEntity).IsAssignableFrom(clrType)
            || typeof(ISoftDeletable).IsAssignableFrom(clrType);
    }

    /// <summary>
    /// Builds the tenant filter of an entity type.
    /// </summary>
    /// <param name="clrType">The entity type.</param>
    /// <param name="scope">The expression of the context instance.</param>
    /// <returns>The filter.</returns>
    public static LambdaExpression BuildTenantFilter(Type clrType, Expression scope)
    {
        ArgumentNullException.ThrowIfNull(clrType);
        ArgumentNullException.ThrowIfNull(scope);

        var entity = Expression.Parameter(clrType, "e");
        var tenantId = Expression.Property(entity, nameof(ITenantEntity.TenantId));
        var current = Expression.Property(scope, nameof(ApplicationDbContext.CurrentTenantId));
        var none = Expression.Constant(null, typeof(Guid?));
        var sameTenant = Expression.Equal(tenantId, current);

        Expression body = typeof(IGlobalRecordEntity).IsAssignableFrom(clrType)
            ? Expression.OrElse(Expression.Equal(tenantId, none), sameTenant)
            : Expression.AndAlso(Expression.NotEqual(current, none), sameTenant);
        return Expression.Lambda(body, entity);
    }

    /// <summary>
    /// Builds the company filter of an entity type.
    /// </summary>
    /// <param name="clrType">The entity type.</param>
    /// <param name="scope">The expression of the context instance.</param>
    /// <returns>The filter.</returns>
    public static LambdaExpression BuildCompanyFilter(Type clrType, Expression scope)
    {
        ArgumentNullException.ThrowIfNull(clrType);
        ArgumentNullException.ThrowIfNull(scope);

        var entity = Expression.Parameter(clrType, "e");
        var companyId = Expression.Property(entity, nameof(ICompanyEntity.CompanyId));
        var unscoped = Expression.Not(Expression.Property(scope, nameof(ApplicationDbContext.IsCompanyScoped)));
        var shared = Expression.Equal(companyId, Expression.Constant(null, typeof(Guid?)));
        var inScope = Expression.Call(
            typeof(Enumerable),
            nameof(Enumerable.Contains),
            [typeof(Guid)],
            Expression.Property(scope, nameof(ApplicationDbContext.CompanyScopeIds)),
            Expression.Property(companyId, nameof(Nullable<>.Value)));

        return Expression.Lambda(Expression.OrElse(unscoped, Expression.OrElse(shared, inScope)), entity);
    }

    /// <summary>
    /// Builds the soft-delete filter of an entity type.
    /// </summary>
    /// <param name="clrType">The entity type.</param>
    /// <returns>The filter.</returns>
    public static LambdaExpression BuildSoftDeleteFilter(Type clrType)
    {
        ArgumentNullException.ThrowIfNull(clrType);
        var entity = Expression.Parameter(clrType, "e");
        var deletedAt = Expression.Property(entity, nameof(ISoftDeletable.DeletedAt));
        return Expression.Lambda(Expression.Equal(deletedAt, Expression.Constant(null, typeof(DateTime?))), entity);
    }
}
