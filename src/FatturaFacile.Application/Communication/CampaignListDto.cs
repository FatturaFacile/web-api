// <copyright file="CampaignListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A recipient list, read or stored.</summary>
/// <param name="Columns">The merge fields.</param>
/// <param name="EmailColumn">The field of the address.</param>
/// <param name="Count">The number of recipients.</param>
/// <param name="Sample">The first recipients, one value per field.</param>
/// <param name="InvalidCount">The number of refused rows.</param>
/// <param name="Issues">The first refused rows.</param>
/// <param name="Duplicates">The rows with an address that already appears.</param>
public sealed record CampaignListDto(
    IReadOnlyList<CampaignListColumn> Columns,
    string EmailColumn,
    int Count,
    IReadOnlyList<IReadOnlyList<string>> Sample,
    int InvalidCount,
    IReadOnlyList<CampaignListIssue> Issues,
    int Duplicates)
{
    /// <summary>Shows a list that was just read.</summary>
    /// <param name="list">The list.</param>
    /// <returns>The representation.</returns>
    public static CampaignListDto From(CampaignListParse list)
    {
        ArgumentNullException.ThrowIfNull(list);
        return new(
            list.Columns,
            list.EmailColumn,
            list.Rows.Count,
            [.. list.Rows.Take(CampaignListLimits.SampleSize)],
            list.Issues.Count,
            [.. list.Issues.Take(CampaignListLimits.MaxReportedIssues)],
            list.Duplicates);
    }

    /// <summary>Shows a stored list.</summary>
    /// <param name="content">The list.</param>
    /// <returns>The representation.</returns>
    public static CampaignListDto From(CampaignListContent content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return new(content.Columns, content.EmailColumn, content.Rows.Count, [.. content.Rows.Take(CampaignListLimits.SampleSize)], 0, [], 0);
    }
}
