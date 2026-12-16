// <copyright file="CenterFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>The fields shared by the creation and the change of a center (Laravel "CenterRequest").</summary>
public abstract record CenterFields
{
    /// <summary>Gets the parent center, null for a root.</summary>
    public Optional<Guid?> ParentId { get; init; }

    /// <summary>Gets the code (up to 40 characters, unique in the tenant).</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name (up to 160 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the names by locale (up to 160 characters each).</summary>
    public Optional<IReadOnlyDictionary<string, string?>?> NameTranslations { get; init; }

    /// <summary>Gets the type: COST_CENTER or PROFIT_CENTER.</summary>
    public Optional<string?> CenterType { get; init; }

    /// <summary>Gets the category: STRUCTURAL, AUXILIARY, PRODUCTION, LOGISTICS, COMMERCIAL or PROFIT.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the user who manages the center.</summary>
    public Optional<Guid?> ManagerUserId { get; init; }

    /// <summary>Gets the name of the manager (up to 160 characters).</summary>
    public Optional<string?> ManagerName { get; init; }

    /// <summary>Gets a value indicating whether the center accepts postings.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the first day the center is valid.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day the center is valid.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets the profit center that postings default to.</summary>
    public Optional<Guid?> DefaultProfitCenterId { get; init; }

    /// <summary>Gets the project that postings default to.</summary>
    public Optional<Guid?> DefaultProjectId { get; init; }

    /// <summary>Gets the product line that postings default to.</summary>
    public Optional<Guid?> DefaultProductLineId { get; init; }

    /// <summary>Gets the cost element type that postings default to.</summary>
    public Optional<string?> DefaultCostElementType { get; init; }

    /// <summary>Gets the free metadata (a JSON object or array).</summary>
    public Optional<JsonElement?> Metadata { get; init; }
}
