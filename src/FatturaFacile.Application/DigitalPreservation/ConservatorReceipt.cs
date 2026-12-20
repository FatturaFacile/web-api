// <copyright file="ConservatorReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The receipt the conservator gives for a batch.</summary>
/// <param name="ConservatorId">The reference the conservator gave to the batch.</param>
/// <param name="Receipt">The receipt text.</param>
/// <param name="ReceivedAt">When the conservator took the batch.</param>
public sealed record ConservatorReceipt(string ConservatorId, string Receipt, DateTime ReceivedAt);
