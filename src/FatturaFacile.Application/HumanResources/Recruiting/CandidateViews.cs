// <copyright file="CandidateViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Builds the cards of candidate applications.</summary>
public static class CandidateViews
{
    /// <summary>Shows an application as a card of the recruiting board.</summary>
    /// <param name="application">The application.</param>
    /// <param name="openingTitle">The title of the job opening in the language of the request.</param>
    /// <param name="protector">The protector the personal data were stored with.</param>
    /// <param name="scorecardsCount">The number of interview scorecards.</param>
    /// <param name="averageScore">The mean of the overall scores, or null without scorecards.</param>
    /// <returns>The card.</returns>
    public static CandidateCardDto CardOf(CandidateApplication application, string? openingTitle, ISecretProtector protector, int scorecardsCount = 0, decimal? averageScore = null)
    {
        ArgumentNullException.ThrowIfNull(application);
        ArgumentNullException.ThrowIfNull(protector);
        var erased = application.AnonymizedAt is not null;
        var firstName = Plain(application.FirstName, erased, protector) ?? string.Empty;
        var lastName = Plain(application.LastName, erased, protector) ?? string.Empty;
        return new CandidateCardDto
        {
            Id = application.Id,
            Reference = application.Reference,
            JobOpeningId = application.JobOpeningId,
            JobOpeningTitle = openingTitle,
            FirstName = firstName,
            LastName = lastName,
            FullName = $"{firstName} {lastName}".Trim(),
            Email = Plain(application.Email, erased, protector),
            Phone = Plain(application.Phone, erased, protector),
            Stage = application.Stage,
            StageEnteredAt = application.StageEnteredAt,
            BoardPosition = application.BoardPosition,
            Source = application.Source,
            CvParseStatus = application.CvParseStatus,
            Skills = Skills(application.Skills),
            AverageScore = averageScore,
            ScorecardsCount = scorecardsCount,
            PrivacyConsentExpiresAt = application.PrivacyConsentExpiresAt,
            IsAnonymized = erased,
            CreatedAt = application.CreatedAt,
        };
    }

    /// <summary>Reads the personal text of an application; an erased application keeps its fixed text, which was never protected.</summary>
    /// <param name="value">The stored text.</param>
    /// <param name="erased">Whether the personal data were erased.</param>
    /// <param name="protector">The protector.</param>
    /// <returns>The text, or <see langword="null"/> when there is none.</returns>
    public static string? Plain(string? value, bool erased, ISecretProtector protector)
    {
        ArgumentNullException.ThrowIfNull(protector);
        return string.IsNullOrEmpty(value) ? null : Reveal(value, erased, protector);
    }

    private static string Reveal(string value, bool erased, ISecretProtector protector) => erased ? value : protector.Unprotect(value);

    private static List<string> Skills(string? json)
    {
        try
        {
            return string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
