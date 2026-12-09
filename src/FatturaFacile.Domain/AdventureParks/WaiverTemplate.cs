// <copyright file="WaiverTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// The legal text of the liability waiver in one language and version. Rows without tenant are the standard text; a company can
/// publish its own version of the same identifier.
/// </summary>
public sealed class WaiverTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Longest locale.</summary>
    public const int LocaleMaxLength = 10;

    /// <summary>Longest title.</summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// Initializes a new instance of the <see cref="WaiverTemplate"/> class.
    /// </summary>
    /// <param name="versionId">The version of the text.</param>
    /// <param name="locale">The language of the text.</param>
    public WaiverTemplate(string versionId, string locale)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(versionId);
        ArgumentException.ThrowIfNullOrWhiteSpace(locale);
        VersionId = versionId;
        Locale = locale;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version of the text.</summary>
    public string VersionId { get; }

    /// <summary>Gets the language of the text.</summary>
    public string Locale { get; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the paragraphs of the text.</summary>
    public IReadOnlyList<string> Paragraphs { get; set; } = [];

    /// <summary>Gets or sets the rules the signer accepts.</summary>
    public IReadOnlyList<string> Rules { get; set; } = [];

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
