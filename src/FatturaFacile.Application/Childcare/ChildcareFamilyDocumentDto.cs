// <copyright file="ChildcareFamilyDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A document of a child as the family sees it.</summary>
/// <param name="Id">The document.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Title">The title.</param>
/// <param name="Status">requested, returned or signed.</param>
/// <param name="HasFile">Whether there is a file to download.</param>
/// <param name="SignedAt">When it was signed.</param>
public sealed record ChildcareFamilyDocumentDto(Guid Id, Guid ChildId, string Title, string Status, bool HasFile, DateTime? SignedAt);
