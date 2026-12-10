// <copyright file="EmailBlacklistPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Reports;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Builds the view of a suppression list entry.
/// </summary>
public static class EmailBlacklistPresenter
{
    /// <summary>Builds the view.</summary>
    /// <param name="entry">The entry.</param>
    /// <returns>The view.</returns>
    public static EmailBlacklistEntryDto Present(EmailBlacklistEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return new EmailBlacklistEntryDto(entry.Id, entry.TenantId, entry.TenantId is null, entry.Email, entry.Reason, entry.Notes, entry.CreatedAt);
    }
}
