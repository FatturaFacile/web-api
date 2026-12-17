// <copyright file="TimesheetRowKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>What identifies a row of the weekly grid.</summary>
/// <param name="ProjectId">The project.</param>
/// <param name="WbsNodeId">The WBS node.</param>
/// <param name="ActivityTypeCode">The activity type.</param>
/// <param name="IsBillable">The billability.</param>
public sealed record TimesheetRowKey(Guid ProjectId, Guid? WbsNodeId, string ActivityTypeCode, bool IsBillable)
{
    /// <summary>Reads the row of an entry.</summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The row.</returns>
    public static TimesheetRowKey Of(PrjTimeEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new TimesheetRowKey(entry.ProjectId, entry.WbsNodeId, entry.ActivityTypeCode, entry.IsBillable);
    }

    /// <inheritdoc/>
    public override string ToString() =>
        string.Create(CultureInfo.InvariantCulture, $"{ProjectId}|{WbsNodeId}|{ActivityTypeCode}|{(IsBillable ? 1 : 0)}");
}
