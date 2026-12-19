// <copyright file="DmsLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A link from a document to another record.</summary>
/// <param name="Id">The link.</param>
/// <param name="LinkableType">The type of the record.</param>
/// <param name="LinkableId">The record.</param>
public sealed record DmsLinkDto(string Id, string LinkableType, string LinkableId);
