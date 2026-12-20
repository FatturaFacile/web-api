// <copyright file="PreservationInspectedFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A file of a package that was read from the vault and found intact.</summary>
/// <param name="Item">The document.</param>
/// <param name="Content">The content of the file.</param>
public sealed record PreservationInspectedFile(PreservationItem Item, ReadOnlyMemory<byte> Content);
