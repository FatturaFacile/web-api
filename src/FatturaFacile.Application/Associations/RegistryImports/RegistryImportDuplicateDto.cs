// <copyright file="RegistryImportDuplicateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.RegistryImports;

/// <summary>The person a row may already belong to.</summary>
/// <param name="MemberId">The registered person; empty when the clash is with an earlier row of the file.</param>
/// <param name="Reason">What matched.</param>
public sealed record RegistryImportDuplicateDto(Guid? MemberId, string Reason);
