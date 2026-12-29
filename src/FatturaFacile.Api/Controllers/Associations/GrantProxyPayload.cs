// <copyright file="GrantProxyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A proxy.</summary>
/// <param name="GrantorParticipantId">Who gives it.</param>
/// <param name="HolderParticipantId">Who receives it.</param>
public sealed record GrantProxyPayload(
    [property: JsonPropertyName("grantor_participant_id")] Guid? GrantorParticipantId,
    [property: JsonPropertyName("holder_participant_id")] Guid? HolderParticipantId);
