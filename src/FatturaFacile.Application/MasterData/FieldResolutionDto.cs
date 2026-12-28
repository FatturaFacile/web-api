// <copyright file="FieldResolutionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>What became of one differing field.</summary>
/// <param name="Winner">"survivor", "absorbed" or "filled".</param>
/// <param name="SourcePartnerId">The partner whose value was kept.</param>
/// <param name="PreviousValue">The survivor value before.</param>
/// <param name="NewValue">The survivor value after.</param>
public sealed record FieldResolutionDto(string Winner, Guid SourcePartnerId, string? PreviousValue, string? NewValue);
