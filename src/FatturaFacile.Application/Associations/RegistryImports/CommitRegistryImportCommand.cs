// <copyright file="CommitRegistryImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Applies an analysed import to the registry.</summary>
/// <param name="Id">The batch.</param>
/// <param name="OnDuplicate">Skip (default) or update.</param>
public sealed record CommitRegistryImportCommand(Guid Id, string? OnDuplicate) : IRequest<RegistryImportResultDto>;
