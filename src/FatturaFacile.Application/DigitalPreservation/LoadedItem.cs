// <copyright file="LoadedItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>A document kept in a batch, with the batch that holds it.</summary>
/// <param name="Item">The document.</param>
/// <param name="Batch">The batch and its package.</param>
public sealed record LoadedItem(PreservationItem Item, LoadedBatch Batch);
