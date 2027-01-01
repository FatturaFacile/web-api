// <copyright file="OnboardingAnswerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>A stored answer.</summary>
/// <param name="Value">The values.</param>
/// <param name="EvidenceAttachmentId">The evidence.</param>
/// <param name="Score">The score.</param>
public sealed record OnboardingAnswerDto(JsonElement? Value, Guid? EvidenceAttachmentId, decimal? Score);
