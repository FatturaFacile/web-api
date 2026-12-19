// <copyright file="DmsTagDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A tag of a document.</summary>
/// <param name="Id">The tag.</param>
/// <param name="Name">The name.</param>
public sealed record DmsTagDto(string Id, string Name);
