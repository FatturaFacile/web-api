// <copyright file="AcademyLearningTrack.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// A learning track. Rows of the shared catalogue have no tenant.
/// </summary>
public sealed class AcademyLearningTrack : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>The maximum length of the code.</summary>
    public const int CodeMaxLength = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="AcademyLearningTrack"/> class.
    /// </summary>
    /// <param name="code">The code, unique in its tenant.</param>
    public AcademyLearningTrack(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Code = code;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; }

    /// <summary>Gets the difficulty.</summary>
    public string Difficulty { get; private set; } = AcademyDifficulties.Beginner;

    /// <summary>Gets the position in the catalogue.</summary>
    public int SortOrder { get; private set; }

    /// <summary>Gets the texts by locale and field.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> TranslationsJson { get; private set; } = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Sets the content.</summary>
    /// <param name="difficulty">The difficulty.</param>
    /// <param name="sortOrder">The position.</param>
    /// <param name="translations">The texts by locale and field.</param>
    public void Describe(string difficulty, int sortOrder, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> translations)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(difficulty);
        ArgumentOutOfRangeException.ThrowIfNegative(sortOrder);
        ArgumentNullException.ThrowIfNull(translations);
        Difficulty = difficulty;
        SortOrder = sortOrder;
        TranslationsJson = translations;
    }

    /// <summary>Gets a text in the first available language of the fallback chain.</summary>
    /// <param name="field">The field.</param>
    /// <param name="locale">The content locale.</param>
    /// <returns>The text.</returns>
    public string Text(string field, string locale) => AcademyTexts.Pick(TranslationsJson, field, locale);
}
