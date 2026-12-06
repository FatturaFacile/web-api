// <copyright file="SsoSignInPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Sso;

/// <summary>
/// The provider settings that govern who may sign in and with which role.
/// </summary>
/// <param name="AllowedDomains">The e-mail domains allowed to sign in.</param>
/// <param name="RoleMapping">The external value to tenant role mapping.</param>
/// <param name="DefaultRole">The role of users without a mapped role.</param>
/// <param name="SyncRoleOnLogin">Whether the role is refreshed at every sign-in.</param>
/// <param name="JitProvisioning">Whether unknown users are created.</param>
public sealed record SsoSignInPolicy(
    IReadOnlyList<string> AllowedDomains,
    IReadOnlyDictionary<string, string> RoleMapping,
    string? DefaultRole,
    bool SyncRoleOnLogin,
    bool JitProvisioning);
