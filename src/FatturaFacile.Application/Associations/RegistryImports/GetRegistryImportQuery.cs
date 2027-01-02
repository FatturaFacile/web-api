// <copyright file="GetRegistryImportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Shows an import.</summary>
/// <param name="Id">The batch.</param>
public sealed record GetRegistryImportQuery(Guid Id) : IRequest<RegistryImportDto>;
