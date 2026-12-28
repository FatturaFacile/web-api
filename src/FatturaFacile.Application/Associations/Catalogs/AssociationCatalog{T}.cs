// <copyright file="AssociationCatalog{T}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>List, read, create, update and delete of one catalog.</summary>
/// <typeparam name="T">The entity.</typeparam>
/// <param name="definition">The catalog.</param>
/// <param name="entries">The repository.</param>
/// <param name="support">The shared collaborators.</param>
public sealed class AssociationCatalog<T>(CatalogDefinition<T> definition, IRepository<T> entries, CatalogSupport support) : IAssociationCatalog
    where T : BaseEnterpriseEntity, ITenantEntity, new()
{
    /// <inheritdoc/>
    public async Task<GridResult<IReadOnlyDictionary<string, object?>>> ListAsync(GridRequest grid, CancellationToken cancellationToken)
    {
        var columns = new GridColumnMap<T>();
        foreach (var field in definition.Fields.Where(f => f.Kind is not (CatalogFieldKind.Secret or CatalogFieldKind.TextList or CatalogFieldKind.IdList)))
        {
            field.Column(columns);
        }

        var result = await support.Grid.ExecuteAsync(
            entries.Query().OrderBy(e => e.CreatedAt).ThenBy(e => e.Id),
            columns,
            grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        return result.Map(Present);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, object?>> GetAsync(Guid id, CancellationToken cancellationToken) =>
        Present(await FindAsync(id, cancellationToken).ConfigureAwait(false));

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, object?>> CreateAsync(JsonElement payload, CancellationToken cancellationToken)
    {
        var entry = new T();
        await ApplyAsync(entry, payload, creating: true, cancellationToken).ConfigureAwait(false);
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await support.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Present(entry);
    }

    /// <inheritdoc/>
    public async Task<IReadOnlyDictionary<string, object?>> UpdateAsync(Guid id, JsonElement payload, CancellationToken cancellationToken)
    {
        var entry = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        await ApplyAsync(entry, payload, creating: false, cancellationToken).ConfigureAwait(false);
        _ = await support.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Present(entry);
    }

    /// <inheritdoc/>
    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entry = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        entries.Remove(entry);
        _ = await support.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private static Expression<Func<T, bool>> SameValue(CatalogField<T> field, object value, Guid? tenantId, Guid id)
    {
        var entity = field.Selector.Parameters[0];
        var same = Expression.Equal(field.Selector.Body, Expression.Constant(value, field.Selector.Body.Type));
        var company = Expression.Equal(Expression.Property(entity, nameof(ITenantEntity.TenantId)), Expression.Constant(tenantId, typeof(Guid?)));
        var other = Expression.NotEqual(Expression.Property(entity, nameof(IEntity.Id)), Expression.Constant(id));
        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(same, Expression.AndAlso(company, other)), entity);
    }

    private static (bool Skip, object? Value, string? Error) Read(CatalogField<T> field, JsonElement payload, bool creating)
    {
        JsonElement raw = default;
        var present = payload.ValueKind == JsonValueKind.Object && payload.TryGetProperty(field.Name, out raw);

        // An empty text means "no value", as in the Laravel application.
        if (present && !IsEmpty(raw))
        {
            var error = CatalogValueReader.Read(field, raw, out var value);
            return (false, value, error);
        }

        var demanded = field.Required || (creating && field.RequiredOnCreate);
        var cleared = present && !field.Nullable;
        return demanded || cleared ? (false, null, $"The {field.Name} field is required.") : (!present, null, null);
    }

    private static bool IsEmpty(JsonElement value) =>
        value.ValueKind == JsonValueKind.Null || (value.ValueKind == JsonValueKind.String && value.GetString()!.Length == 0);

    private async Task<T> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await entries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssociationErrors.NotFound("Catalog entry not found.");

    private async Task ApplyAsync(T entry, JsonElement payload, bool creating, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var written = new List<(CatalogField<T> Field, object? Value)>();
        foreach (var field in definition.Fields)
        {
            var (skip, value, error) = Read(field, payload, creating);
            if (!skip && error is null && value is not null)
            {
                error = await CheckAsync(entry, field, value, cancellationToken).ConfigureAwait(false);
            }

            if (error is not null)
            {
                errors[field.Name] = [error];
            }
            else if (!skip)
            {
                written.Add((field, value));
            }
        }

        CheckOrder(entry, written, errors);
        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }

        foreach (var (field, value) in written)
        {
            field.Write(entry, field.Kind == CatalogFieldKind.Secret && value is string text ? support.Protector.Protect(text) : value);
        }

        definition.Prepare?.Invoke(entry, support.Tenants.TenantId!.Value, support);
    }

    private async Task<string?> CheckAsync(T entry, CatalogField<T> field, object value, CancellationToken cancellationToken)
    {
        if (field.Reference is { } reference && !await support.References.ExistsAsync(reference, (Guid)value, cancellationToken).ConfigureAwait(false))
        {
            return $"The selected {field.Name} does not exist.";
        }

        var taken = field.Unique
            && await entries.AnyAsync(SameValue(field, value, support.Tenants.TenantId, entry.Id), cancellationToken).ConfigureAwait(false);
        return taken ? $"The {field.Name} has already been taken." : null;
    }

    private void CheckOrder(T entry, List<(CatalogField<T> Field, object? Value)> written, Dictionary<string, IReadOnlyList<string>> errors)
    {
        object? Effective(string name)
        {
            var (field, value) = written.Find(w => string.Equals(w.Field.Name, name, StringComparison.Ordinal));
            return field is null ? definition.Fields.First(f => string.Equals(f.Name, name, StringComparison.Ordinal)).Read(entry) : value;
        }

        foreach (var field in definition.Fields.Where(f => f.NotBefore is not null))
        {
            var later = Effective(field.Name);
            if (Effective(field.NotBefore!) is not IComparable earlier || later is null || errors.ContainsKey(field.NotBefore!))
            {
                continue;
            }

            var compared = earlier.CompareTo(later);
            if (compared > 0 || (field.Later && compared == 0))
            {
                errors[field.Name] = [$"The {field.Name} field must be after {field.NotBefore}."];
            }
        }
    }

    private IReadOnlyDictionary<string, object?> Present(T entry)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = entry.Id, ["tenant_id"] = entry.TenantId };
        foreach (var field in definition.Fields)
        {
            var stored = field.Read(entry);
            values[field.Name] = stored switch
            {
                string secret when field.Kind == CatalogFieldKind.Secret => support.Protector.Unprotect(secret),
                string json when field.Kind is CatalogFieldKind.TextList or CatalogFieldKind.IdList => JsonSerializer.Deserialize<JsonElement>(json),
                _ => stored,
            };
        }

        definition.Extend?.Invoke(entry, values);
        values["created_at"] = entry.CreatedAt;
        values["updated_at"] = entry.UpdatedAt;
        return values;
    }
}
