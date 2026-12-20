// <copyright file="OcrConfirmationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The record a confirmation created.</summary>
/// <param name="EntityType">The kind of record.</param>
/// <param name="EntityId">The record.</param>
public sealed record OcrConfirmationResult(string EntityType, Guid EntityId);
