// <copyright file="GatewayPayloadMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.SwissEbill.Gateways;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Infrastructure.SwissEbill;

/// <summary>
/// Maps the loosely named fields of the SIX Paynet and PostFinance answers onto the records of the module.
/// </summary>
public static class GatewayPayloadMapper
{
    /// <summary>
    /// Reads a directory entry.
    /// </summary>
    /// <param name="data">The answer.</param>
    /// <returns>The participant, or <see langword="null"/> when the answer carries no participant id.</returns>
    public static ParticipantRecord? Participant(JsonObject data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var id = Pick(data, "participant_id", "participantId", "recipientId", "id");
        if (id is null)
        {
            return null;
        }

        var status = Lower(Pick(data, "status", "enrollmentStatus") ?? EbillParticipantStatuses.Enrolled);
        var channel = Lower(Pick(data, "channel_type", "channelType", "type") ?? string.Empty) switch
        {
            "b2b" or EbillChannelTypes.B2bEnterprise or "business" => EbillChannelTypes.B2bEnterprise,
            "b2c" or EbillChannelTypes.B2cPrivate or "private" => EbillChannelTypes.B2cPrivate,
            _ => null,
        };
        return new ParticipantRecord(
            id,
            EbillParticipantStatuses.All.Contains(status, StringComparer.Ordinal) ? status : EbillParticipantStatuses.Unknown,
            channel,
            Pick(data, "display_name", "displayName", "name"),
            Pick(data, "uid"),
            Pick(data, "email"));
    }

    /// <summary>
    /// Reads the first of the named fields that carries a value.
    /// </summary>
    /// <param name="data">The object.</param>
    /// <param name="names">The names, in order of preference.</param>
    /// <returns>The trimmed text, or <see langword="null"/>.</returns>
    public static string? Pick(JsonObject data, params ReadOnlySpan<string> names)
    {
        ArgumentNullException.ThrowIfNull(data);
        foreach (var name in names)
        {
            if (data.TryGetPropertyValue(name, out var node) && node is JsonValue value)
            {
                var text = value.ToString().Trim();
                if (text.Length > 0)
                {
                    return text;
                }
            }
        }

        return null;
    }

    private static string Lower(string value) => string.Concat(value.Select(char.ToLowerInvariant));
}
