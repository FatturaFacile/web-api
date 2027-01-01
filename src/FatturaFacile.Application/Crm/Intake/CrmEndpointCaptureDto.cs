// <copyright file="CrmEndpointCaptureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>The answer to a delivery to a web-to-lead address.</summary>
/// <param name="Lead">The lead.</param>
/// <param name="Merged">Whether an existing lead was completed.</param>
/// <param name="DuplicateIds">The leads it looks like.</param>
/// <param name="Created">Whether the lead is new.</param>
public sealed record CrmEndpointCaptureDto(CrmCapturedLeadDto Lead, bool Merged, IReadOnlyList<Guid> DuplicateIds, [property: JsonIgnore] bool Created);
