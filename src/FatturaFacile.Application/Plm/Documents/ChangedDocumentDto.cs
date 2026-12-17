// <copyright file="ChangedDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>A document whose file differs between two revisions.</summary>
/// <param name="Code">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="From">The older file.</param>
/// <param name="To">The newer file.</param>
public sealed record ChangedDocumentDto(string Code, string Title, ComparedDocumentDto From, ComparedDocumentDto To);
