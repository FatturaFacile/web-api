// <copyright file="ScimListGroupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Lists the groups (SCIM group mappings) of the tenant of the SCIM token.
/// </summary>
/// <param name="Filter">An optional displayName eq "x" filter.</param>
/// <param name="StartIndex">The 1-based index of the first group.</param>
/// <param name="Count">The maximum number of groups (capped at 100).</param>
public sealed record ScimListGroupsQuery(string? Filter, int StartIndex = 1, int Count = ScimListUsersQuery.MaxPageSize) : IQuery<ScimGroupPage>;
