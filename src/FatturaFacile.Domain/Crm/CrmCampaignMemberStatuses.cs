// <copyright file="CrmCampaignMemberStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Crm;

/// <summary>The delivery statuses of a campaign member.</summary>
public static class CrmCampaignMemberStatuses
{
    /// <summary>The "planned" value.</summary>
    public const string Planned = "planned";

    /// <summary>The "sent" value.</summary>
    public const string Sent = "sent";

    /// <summary>The "suppressed" value.</summary>
    public const string Suppressed = "suppressed";

    /// <summary>The "responded" value.</summary>
    public const string Responded = "responded";

    /// <summary>The "converted" value.</summary>
    public const string Converted = "converted";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Planned, Sent, Suppressed, Responded, Converted];
}
