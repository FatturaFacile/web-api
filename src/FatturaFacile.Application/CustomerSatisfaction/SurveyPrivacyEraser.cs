// <copyright file="SurveyPrivacyEraser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Wipes what a customer wrote or said in the surveys when the personal data is erased; the scores stay as statistics.
/// </summary>
/// <param name="responses">The answers.</param>
/// <param name="voices">The voice notes.</param>
public sealed class SurveyPrivacyEraser(IRepository<SurveyResponse> responses, ISurveyVoiceStore voices)
{
    /// <summary>Wipes the answers of a contact; the caller saves.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of answers changed.</returns>
    public async Task<int> AnonymiseAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var rows = await responses.ListAsync(r => r.CustomerId == contactId, cancellationToken).ConfigureAwait(false);
        var changed = 0;
        foreach (var row in rows.Where(HoldsPersonalData))
        {
            if (row.VoicePath is { } path)
            {
                voices.Delete(path);
            }

            row.CommentText = null;
            row.VoicePath = null;
            row.VoiceDurationSeconds = null;
            row.VoiceTranscript = null;
            row.ClientIp = null;
            row.UserAgent = null;
            responses.Update(row);
            changed++;
        }

        return changed;
    }

    private static bool HoldsPersonalData(SurveyResponse row)
    {
        var spoken = row.VoicePath is not null || row.VoiceTranscript is not null;
        var origin = row.ClientIp is not null || row.UserAgent is not null;
        return row.CommentText is not null || spoken || origin;
    }
}
