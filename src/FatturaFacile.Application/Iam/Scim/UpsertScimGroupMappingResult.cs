// <copyright file="UpsertScimGroupMappingResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The outcome of <see cref="UpsertScimGroupMappingCommand"/>.
/// </summary>
/// <param name="Mapping">The stored mapping.</param>
/// <param name="Created">Whether the mapping was created (otherwise it was updated).</param>
public sealed record UpsertScimGroupMappingResult(ScimGroupMappingDto Mapping, bool Created);
