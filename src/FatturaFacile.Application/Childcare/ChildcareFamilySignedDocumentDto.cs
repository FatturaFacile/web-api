// <copyright file="ChildcareFamilySignedDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The result of a signature.</summary>
/// <param name="Id">The document.</param>
/// <param name="Status">The status.</param>
/// <param name="SignedAt">When it was signed.</param>
public sealed record ChildcareFamilySignedDocumentDto(Guid Id, string Status, DateTime? SignedAt);
