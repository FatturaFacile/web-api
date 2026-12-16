// <copyright file="FreezeRollupVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Makes a simulated version the active standard of its period.</summary>
/// <param name="Id">The version.</param>
public sealed record FreezeRollupVersionCommand(Guid Id) : ICommand<RollupVersionDto>, ITransactionalRequest;
