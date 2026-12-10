// <copyright file="EmailBlacklistEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// An address that must not receive e-mail (table "email_blacklist"): a company entry, or a global one (no tenant) from
/// bounces and complaints that every company honors but cannot change.
/// </summary>
/// <param name="email">The address; it is stored trimmed and in lower case.</param>
/// <param name="reason">The reason, see <see cref="EmailBlacklistReasons"/>.</param>
public sealed class EmailBlacklistEntry(string email, string reason) : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Longest address.</summary>
    public const int EmailMaxLength = 190;

    /// <summary>Longest note.</summary>
    public const int NotesMaxLength = 1000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the address, in lower case.</summary>
    public string Email { get; } = Normalize(email);

    /// <summary>Gets the reason.</summary>
    public string Reason { get; private set; } = CatalogText.Required(reason, 30, nameof(reason));

    /// <summary>Gets the free note.</summary>
    public string? Notes { get; private set; }

    /// <summary>Normalizes an address the way it is stored and compared.</summary>
    /// <param name="email">The address.</param>
    /// <returns>The trimmed lower case address.</returns>
    public static string Normalize(string? email) =>
        CatalogText.Required(email, EmailMaxLength, nameof(email)).ToLowerInvariant();

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Replaces the reason and the note.</summary>
    /// <param name="newReason">The reason.</param>
    /// <param name="newNotes">The note, or null.</param>
    public void Revise(string newReason, string? newNotes)
    {
        Reason = CatalogText.Required(newReason, 30, nameof(newReason));
        Notes = CatalogText.Optional(newNotes, NotesMaxLength, nameof(newNotes));
    }
}
