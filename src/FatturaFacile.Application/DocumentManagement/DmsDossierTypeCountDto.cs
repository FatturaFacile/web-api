// <copyright file="DmsDossierTypeCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>How many documents of one type a dossier holds.</summary>
/// <param name="DocumentType">The type of the documents; empty for the documents without a type.</param>
/// <param name="Count">The number of documents.</param>
public sealed record DmsDossierTypeCountDto(string? DocumentType, int Count);
