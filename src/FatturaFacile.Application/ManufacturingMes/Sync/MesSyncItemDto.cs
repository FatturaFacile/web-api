// <copyright file="MesSyncItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>One change of the pull.</summary>
/// <param name="Id">The entity.</param>
/// <param name="Seq">The sequence.</param>
/// <param name="Revision">The revision of the entity, the sequence of its last change.</param>
/// <param name="Deleted">Whether it is a tombstone.</param>
/// <param name="Payload">The published state of the entity.</param>
public sealed record MesSyncItemDto(Guid Id, long Seq, long Revision, bool Deleted, JsonNode Payload);
