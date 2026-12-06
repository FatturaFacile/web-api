// <copyright file="ScimUserResource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// A provisioned user as seen by the identity provider: an account and its membership of the tenant.
/// </summary>
/// <param name="Id">The account identifier.</param>
/// <param name="UserName">The user name (the e-mail address).</param>
/// <param name="Email">The e-mail address.</param>
/// <param name="DisplayName">The display name.</param>
/// <param name="Active">Whether the account is active and the membership not suspended.</param>
/// <param name="Role">The tenant role.</param>
/// <param name="CreatedAt">When the account was created (UTC).</param>
public sealed record ScimUserResource(Guid Id, string UserName, string Email, string DisplayName, bool Active, string Role, DateTime? CreatedAt);
