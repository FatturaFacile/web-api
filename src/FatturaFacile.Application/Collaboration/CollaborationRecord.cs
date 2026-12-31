// <copyright file="CollaborationRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>A record that can be searched and commented.</summary>
/// <param name="Id">The record.</param>
/// <param name="Title">The name shown first.</param>
/// <param name="Subtitle">The secondary text, when there is one.</param>
/// <param name="Path">The frontend route of the record.</param>
public sealed record CollaborationRecord(Guid Id, string Title, string? Subtitle, string Path);
