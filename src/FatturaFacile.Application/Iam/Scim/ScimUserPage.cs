// <copyright file="ScimUserPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A page of provisioned users.
/// </summary>
/// <param name="Items">The users.</param>
/// <param name="Total">The number of users matching the filter.</param>
/// <param name="StartIndex">The 1-based index of the first user.</param>
public sealed record ScimUserPage(IReadOnlyList<ScimUserResource> Items, int Total, int StartIndex);
