// <copyright file="ArchiveRollupVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Archives the active standard.</summary>
/// <param name="Id">The version.</param>
public sealed record ArchiveRollupVersionCommand(Guid Id) : ICommand<RollupVersionDto>, ITransactionalRequest;
