// <copyright file="ScimGetGroupQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Reads one group of the tenant of the SCIM token (404 for an unknown group or one of another tenant).
/// </summary>
/// <param name="Id">The group (mapping) identifier.</param>
public sealed record ScimGetGroupQuery(Guid Id) : IQuery<ScimGroupResource>;
