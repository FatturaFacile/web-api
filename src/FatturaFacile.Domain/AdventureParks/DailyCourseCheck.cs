// <copyright file="DailyCourseCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// The signed daily opening check of the courses (UNI EN 15567-2); it fails when any point is not in order.
/// </summary>
public sealed class DailyCourseCheck : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest name of the checker.</summary>
    public const int CheckedByNameMaxLength = 150;

    /// <summary>Longest note of the check.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Longest note of a point.</summary>
    public const int ItemNotesMaxLength = 500;

    /// <summary>Most points of a check.</summary>
    public const int MaxItems = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="DailyCourseCheck"/> class.
    /// </summary>
    /// <param name="checkDate">The checked day.</param>
    /// <param name="checkedByName">Who checked.</param>
    public DailyCourseCheck(DateOnly checkDate, string checkedByName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(checkedByName);
        CheckDate = checkDate;
        CheckedByName = checkedByName;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the checked day.</summary>
    public DateOnly CheckDate { get; }

    /// <summary>Gets who checked.</summary>
    public string CheckedByName { get; }

    /// <summary>Gets the points.</summary>
    public IReadOnlyList<DailyCheckItem> Items { get; private set; } = [];

    /// <summary>Gets the result, one of <see cref="InspectionOutcomes"/>.</summary>
    public string Outcome { get; private set; } = InspectionOutcomes.Pass;

    /// <summary>Gets or sets the signature image.</summary>
    public string? Signature { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Records the points and derives the result.</summary>
    /// <param name="items">The points.</param>
    public void Record(IReadOnlyList<DailyCheckItem> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        Items = items;
        Outcome = items.All(item => item.Ok) ? InspectionOutcomes.Pass : InspectionOutcomes.Fail;
    }
}
