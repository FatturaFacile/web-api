// <copyright file="ContractSignatureEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// An entry of the audit trail of a signature request as the API returns it.
/// </summary>
/// <param name="Id">The entry.</param>
/// <param name="Event">The event: created, sent, signed, declined, cancelled or expired.</param>
/// <param name="SignerId">The signer the event is about.</param>
/// <param name="ActorId">The user who caused the event.</param>
/// <param name="Metadata">The details of the event.</param>
/// <param name="CreatedAt">When the event happened.</param>
public sealed record ContractSignatureEventDto(Guid Id, string Event, Guid? SignerId, Guid? ActorId, JsonElement? Metadata, DateTime? CreatedAt);
