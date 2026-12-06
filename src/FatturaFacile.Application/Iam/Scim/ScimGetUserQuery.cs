// <copyright file="ScimGetUserQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Reads one user of the tenant of the SCIM token (404 for an account that is not a member).
/// </summary>
/// <param name="Id">The account identifier.</param>
public sealed record ScimGetUserQuery(Guid Id) : IQuery<ScimUserResource>;
