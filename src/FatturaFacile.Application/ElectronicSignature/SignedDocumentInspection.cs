// <copyright file="SignedDocumentInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What the inspector found in a signed document.</summary>
/// <param name="Signatures">The signatures, in the order they appear.</param>
/// <param name="Error">Why the file could not be read as a signed document, if it could not.</param>
public sealed record SignedDocumentInspection(IReadOnlyList<InspectedSignature> Signatures, string? Error);
