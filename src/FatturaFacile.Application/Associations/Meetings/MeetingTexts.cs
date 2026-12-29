// <copyright file="MeetingTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>The translated texts of the meeting documents.</summary>
/// <param name="translator">The translator.</param>
public sealed class MeetingTexts(ITranslator translator)
{
    /// <summary>Translates a key of the governance group.</summary>
    /// <param name="key">The key without the group.</param>
    /// <param name="fallback">The text when the key is not seeded.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="parameters">The placeholders.</param>
    /// <returns>The text.</returns>
    public Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken, params (string Name, object? Value)[] parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        return TextCoreAsync(key, fallback, parameters, cancellationToken);
    }

    /// <summary>The name of the body of a meeting.</summary>
    /// <param name="meeting">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name.</returns>
    public Task<string> BodyAsync(AssociationMeeting meeting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(meeting);
        return string.Equals(meeting.Body, "other", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(meeting.BodyName)
            ? Task.FromResult(meeting.BodyName)
            : TextAsync("body." + meeting.Body, meeting.Body, cancellationToken);
    }

    private async Task<string> TextCoreAsync(string key, string fallback, (string Name, object? Value)[] parameters, CancellationToken cancellationToken)
    {
        var values = parameters.ToDictionary(p => p.Name, p => p.Value, StringComparer.Ordinal);
        return await translator.TranslateAsync("association_governance." + key, parameters: values, cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? fallback;
    }
}
