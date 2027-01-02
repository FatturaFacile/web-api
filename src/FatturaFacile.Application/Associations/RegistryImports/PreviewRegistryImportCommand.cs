// <copyright file="PreviewRegistryImportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>Analyses a CSV file without changing the registry.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="Content">The file.</param>
public sealed record PreviewRegistryImportCommand(string? FileName, ReadOnlyMemory<byte>? Content) : IRequest<RegistryImportDto>;
