// <copyright file="CollaborationSearchHitDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>A record found by the global search.</summary>
/// <param name="Type">The record type key.</param>
/// <param name="TypeLabel">The translated type name.</param>
/// <param name="Id">The record.</param>
/// <param name="Title">The title.</param>
/// <param name="Subtitle">The secondary text.</param>
/// <param name="Path">The frontend route.</param>
public sealed record CollaborationSearchHitDto(
    string Type,
    string TypeLabel,
    Guid Id,
    string Title,
    string? Subtitle,
    string Path);
