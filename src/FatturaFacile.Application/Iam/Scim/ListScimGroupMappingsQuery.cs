// <copyright file="ListScimGroupMappingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Lists the SCIM group mappings of the active tenant.
/// </summary>
public sealed record ListScimGroupMappingsQuery : IQuery<IReadOnlyList<ScimGroupMappingDto>>;
