// <copyright file="DissolvePalletBuildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Takes a built pallet apart.
/// </summary>
/// <param name="PalletBuildId">The pallet.</param>
public sealed record DissolvePalletBuildCommand(Guid PalletBuildId) : ICommand<PalletBuildDto>, ITransactionalRequest;
