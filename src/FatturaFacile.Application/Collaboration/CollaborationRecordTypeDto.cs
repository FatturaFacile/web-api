// <copyright file="CollaborationRecordTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>A record type the member may use.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The translated name.</param>
public sealed record CollaborationRecordTypeDto(
    string Key,
    string Label);
