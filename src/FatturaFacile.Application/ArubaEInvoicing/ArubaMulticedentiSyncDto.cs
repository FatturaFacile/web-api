// <copyright file="ArubaMulticedentiSyncDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of the read of the companies of the account.</summary>
/// <param name="Synced">The companies that were read.</param>
public sealed record ArubaMulticedentiSyncDto(int Synced);
