// <copyright file="InteractiveMission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// A hands-on mission of a track, completed by doing something in a sandbox tenant.
/// </summary>
public sealed class InteractiveMission : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>The maximum length of the code and of a badge code.</summary>
    public const int CodeMaxLength = 80;

    /// <summary>
    /// Initializes a new instance of the <see cref="InteractiveMission"/> class.
    /// </summary>
    /// <param name="trackId">The track.</param>
    /// <param name="code">The code, unique in its tenant.</param>
    public InteractiveMission(Guid trackId, string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        TrackId = trackId;
        Code = code;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the track.</summary>
    public Guid TrackId { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; }

    /// <summary>Gets the difficulty.</summary>
    public string Difficulty { get; private set; } = AcademyDifficulties.Beginner;

    /// <summary>Gets the position in the track.</summary>
    public int Sequence { get; private set; } = 1;

    /// <summary>Gets the experience points awarded on completion.</summary>
    public int XpReward { get; private set; }

    /// <summary>Gets the badge awarded on completion.</summary>
    public string? BadgeCode { get; private set; }

    /// <summary>Gets the completion rule.</summary>
    public VerificationRule VerificationRuleJson { get; private set; } = new(string.Empty);

    /// <summary>Gets the spotlight tour.</summary>
    public IReadOnlyList<GuidedTourStep> TourStepsJson { get; private set; } = [];

    /// <summary>Gets the texts by locale and field.</summary>
    public IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> TranslationsJson { get; private set; } = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Places the mission in a track.</summary>
    /// <param name="trackId">The track.</param>
    /// <param name="sequence">The position.</param>
    /// <param name="difficulty">The difficulty.</param>
    public void Place(Guid trackId, int sequence, string difficulty)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(sequence, 1);
        ArgumentException.ThrowIfNullOrWhiteSpace(difficulty);
        TrackId = trackId;
        Sequence = sequence;
        Difficulty = difficulty;
    }

    /// <summary>Sets what completion awards and requires.</summary>
    /// <param name="xpReward">The experience points.</param>
    /// <param name="badgeCode">The badge.</param>
    /// <param name="rule">The completion rule, which needs a target event.</param>
    /// <exception cref="ArgumentException">The rule has no target event.</exception>
    public void Reward(int xpReward, string? badgeCode, VerificationRule rule)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(xpReward);
        ArgumentNullException.ThrowIfNull(rule);
        if (string.IsNullOrWhiteSpace(rule.TargetEvent))
        {
            throw new ArgumentException("A verification rule needs a target domain event.", nameof(rule));
        }

        XpReward = xpReward;
        BadgeCode = badgeCode;
        VerificationRuleJson = rule;
    }

    /// <summary>Sets the texts and the tour.</summary>
    /// <param name="translations">The texts by locale and field.</param>
    /// <param name="tourSteps">The tour steps.</param>
    public void Describe(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> translations, IEnumerable<GuidedTourStep> tourSteps)
    {
        ArgumentNullException.ThrowIfNull(translations);
        ArgumentNullException.ThrowIfNull(tourSteps);
        TranslationsJson = translations;
        TourStepsJson = [.. tourSteps];
    }

    /// <summary>Gets a text in the first available language of the fallback chain.</summary>
    /// <param name="field">The field.</param>
    /// <param name="locale">The content locale.</param>
    /// <returns>The text.</returns>
    public string Text(string field, string locale) => AcademyTexts.Pick(TranslationsJson, field, locale);
}
