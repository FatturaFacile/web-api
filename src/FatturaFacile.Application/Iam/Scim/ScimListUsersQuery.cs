// <copyright file="ScimListUsersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Lists the users of the tenant of the SCIM token.
/// </summary>
/// <param name="Filter">An optional userName eq "x" filter.</param>
/// <param name="StartIndex">The 1-based index of the first user.</param>
/// <param name="Count">The maximum number of users (capped at 100).</param>
public sealed record ScimListUsersQuery(string? Filter, int StartIndex = 1, int Count = ScimListUsersQuery.MaxPageSize) : IQuery<ScimUserPage>
{
    /// <summary>
    /// The largest page.
    /// </summary>
    public const int MaxPageSize = 100;
}
