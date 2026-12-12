// <copyright file="RecurringCashItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A recurring cash flow the liquidity forecast projects (rent, loan instalments, salaries, leases): an amount in or out every week,
/// month, quarter or year from its next date until its end date, table "treasury_recurring_items" (Laravel "RecurringCashItem").
/// </summary>
public sealed class RecurringCashItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 150;

    /// <summary>The longest category.</summary>
    public const int CategoryMaxLength = 50;

    /// <summary>The category of an item sent without one.</summary>
    public const string DefaultCategory = "other";

    private const int OccurrenceGuard = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringCashItem"/> class, active.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="category">The category, or <see langword="null"/> for "other".</param>
    /// <param name="direction">The direction, one of <see cref="ForecastFlowTypes"/>.</param>
    /// <param name="amount">The amount of every occurrence.</param>
    /// <param name="currency">The ISO 4217 currency.</param>
    /// <param name="frequency">The frequency, one of <see cref="RecurringFrequencies"/>.</param>
    /// <param name="nextDate">The date of the next occurrence.</param>
    /// <param name="endDate">The date after which it stops, if any.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public RecurringCashItem(string name, string? category, string direction, decimal amount, string currency, string frequency, DateOnly nextDate, DateOnly? endDate)
    {
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        Category = CatalogText.Optional(category, CategoryMaxLength, nameof(category)) ?? DefaultCategory;
        Direction = CatalogText.Required(direction, 10, nameof(direction));
        Amount = amount;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        Frequency = CatalogText.Required(frequency, 20, nameof(frequency));
        NextDate = nextDate;
        EndDate = endDate;
        IsActive = true;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RecurringCashItem"/> class for the persistence layer.
    /// </summary>
    private RecurringCashItem()
    {
        Name = string.Empty;
        Category = DefaultCategory;
        Direction = string.Empty;
        Currency = string.Empty;
        Frequency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the category.
    /// </summary>
    public string Category { get; }

    /// <summary>
    /// Gets the direction, one of <see cref="ForecastFlowTypes"/>.
    /// </summary>
    public string Direction { get; }

    /// <summary>
    /// Gets the amount of every occurrence.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the frequency, one of <see cref="RecurringFrequencies"/>.
    /// </summary>
    public string Frequency { get; }

    /// <summary>
    /// Gets the date of the next occurrence.
    /// </summary>
    public DateOnly NextDate { get; }

    /// <summary>
    /// Gets the date after which the item stops, if any.
    /// </summary>
    public DateOnly? EndDate { get; }

    /// <summary>
    /// Gets a value indicating whether the item is projected.
    /// </summary>
    public bool IsActive { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Lists the dates of the item between two days, inclusive. Every date is computed from the one before, the way Laravel adds months
    /// without overflow (a 31st becomes the 30th, and stays there).
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The dates, in order.</returns>
    public IReadOnlyList<DateOnly> OccurrencesBetween(DateOnly from, DateOnly to)
    {
        var dates = new List<DateOnly>();
        var date = NextDate;
        var end = EndDate is { } stop && stop < to ? stop : to;
        for (var guard = 0; date <= end && guard < OccurrenceGuard; guard++)
        {
            if (date >= from)
            {
                dates.Add(date);
            }

            date = Frequency switch
            {
                RecurringFrequencies.Weekly => date.AddDays(7),
                RecurringFrequencies.Quarterly => date.AddMonths(3),
                RecurringFrequencies.Yearly => date.AddYears(1),
                _ => date.AddMonths(1),
            };
        }

        return dates;
    }
}
