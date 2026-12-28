// <copyright file="ScheduleCampaignInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>When a campaign starts.</summary>
public sealed class ScheduleCampaignInput
{
    /// <summary>Gets the time, which must lie in the future.</summary>
    public DateTimeOffset? ScheduledAt { get; init; }
}
