// <copyright file="SignatureTrustSyncResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>What a synchronisation did.</summary>
/// <param name="Synced">The lists that were read.</param>
/// <param name="Failed">The lists that could not be read.</param>
public sealed record SignatureTrustSyncResult(int Synced, int Failed);
