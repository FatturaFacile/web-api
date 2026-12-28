// <copyright file="PrintImportWarning.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Something of an imported template that this company does not have.</summary>
/// <param name="Code">The warning code.</param>
/// <param name="Entity">The entity of the custom field.</param>
/// <param name="Key">The key of the custom field.</param>
public sealed record PrintImportWarning(string Code, string Entity, string Key);
