// <copyright file="DmsExtractionProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>What a driver proposes for a document.</summary>
/// <param name="Driver">The name of the driver.</param>
/// <param name="Fields">The proposed fields, by name.</param>
public sealed record DmsExtractionProposal(string Driver, IReadOnlyDictionary<string, string> Fields);
