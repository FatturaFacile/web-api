// <copyright file="DmsLinkDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A link from a document to another record, with the name of that record.</summary>
/// <param name="Id">The link.</param>
/// <param name="LinkableType">The type of the record.</param>
/// <param name="LinkableId">The record.</param>
/// <param name="Label">What the record is called; empty when the record no longer exists.</param>
/// <param name="Exists">Whether the record still exists.</param>
/// <param name="CreatedAt">When the link was made.</param>
public sealed record DmsLinkDetailDto(Guid Id, string LinkableType, Guid LinkableId, string? Label, bool Exists, DateTime? CreatedAt);
