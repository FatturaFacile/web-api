// <copyright file="GetPalletBuildQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Reads a pallet build.
/// </summary>
/// <param name="PalletBuildId">The pallet.</param>
public sealed record GetPalletBuildQuery(Guid PalletBuildId) : IQuery<PalletBuildDto>;
