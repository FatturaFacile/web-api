// <copyright file="DmsDossierTypeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A type of record that has a dossier of documents.</summary>
/// <param name="Type">The name of the type, as used in the dossier routes and in linkable_type.</param>
/// <param name="LabelKey">The translation key of the name shown to people.</param>
public sealed record DmsDossierTypeDto(string Type, string LabelKey);
