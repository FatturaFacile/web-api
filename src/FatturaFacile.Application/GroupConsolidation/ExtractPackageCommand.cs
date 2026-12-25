// <copyright file="ExtractPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Builds the package of an entity from its books.</summary>
/// <param name="NodeId">The entity.</param>
public sealed record ExtractPackageCommand(Guid NodeId)
    : ICommand<PackageDto>, ITransactionalRequest;
