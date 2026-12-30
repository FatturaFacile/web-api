// <copyright file="UpdateAssociationMemberHouseholdPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The household of a person. A setter runs only for a property that was sent, so an explicit null clears a field.</summary>
public sealed class UpdateAssociationMemberHouseholdPayload
{
    /// <summary>Gets or sets the household.</summary>
    [JsonPropertyName("family_id")]
    public Guid? FamilyId
    {
        get => FamilyIdChange.Value;
        set => FamilyIdChange = new(value);
    }

    /// <summary>Gets or sets whether the person heads the household.</summary>
    [JsonPropertyName("is_household_head")]
    public bool? IsHouseholdHead
    {
        get => IsHouseholdHeadChange.Value;
        set => IsHouseholdHeadChange = new(value);
    }

    /// <summary>Gets or sets the voting right.</summary>
    [JsonPropertyName("voting_rights")]
    public bool? VotingRights
    {
        get => VotingRightsChange.Value;
        set => VotingRightsChange = new(value);
    }

    /// <summary>Gets the change of the household, absent when it was not sent.</summary>
    internal Optional<Guid?> FamilyIdChange { get; private set; }

    /// <summary>Gets the change of the head mark, absent when it was not sent.</summary>
    internal Optional<bool?> IsHouseholdHeadChange { get; private set; }

    /// <summary>Gets the change of the voting right, absent when it was not sent.</summary>
    internal Optional<bool?> VotingRightsChange { get; private set; }
}
