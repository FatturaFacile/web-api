// <copyright file="ImportPackageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Builds the package of an entity from a file.</summary>
/// <param name="NodeId">The entity.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The file content.</param>
public sealed record ImportPackageCommand(Guid NodeId, string? FileName, ReadOnlyMemory<byte> Content)
    : ICommand<PackageDto>, ITransactionalRequest;
