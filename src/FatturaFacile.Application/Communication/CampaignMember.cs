// <copyright file="CampaignMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Communication;

/// <summary>A member of the audience of a campaign.</summary>
/// <param name="Contact">The contact; <see langword="null"/> for a recipient of a list that no contact holds.</param>
/// <param name="Address">The address on the channel.</param>
/// <param name="SuppressionReason">Why nothing may be sent, or null.</param>
public sealed record CampaignMember(Contact? Contact, string? Address, string? SuppressionReason)
{
    /// <summary>Gets every contact that holds the address: the preferences of each of them apply.</summary>
    public IReadOnlyList<Guid> ContactIds { get; init; } = [];

    /// <summary>Gets the merge fields of a recipient of a list; <see langword="null"/> for a segment member.</summary>
    public IReadOnlyDictionary<string, string>? Fields { get; init; }
}
