// <copyright file="ScimUserDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// The attributes the identity provider sends for a user.
/// </summary>
/// <param name="UserName">The user name (the e-mail address).</param>
/// <param name="Email">The e-mail address; the user name when empty.</param>
/// <param name="DisplayName">The display name; the user name when empty.</param>
/// <param name="Active">Whether the user is active.</param>
/// <param name="Role">The tenant role; the default role on creation and unchanged on replacement when <see langword="null"/>.</param>
public sealed record ScimUserDraft(string? UserName, string? Email, string? DisplayName, bool Active = true, string? Role = null);
