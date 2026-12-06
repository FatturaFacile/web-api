// <copyright file="SsoProviderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Sso;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Reads the body of "PUT settings/security/sso" with the type checks of <see cref="JsonFieldReader"/>.
/// </summary>
public static class SsoProviderPayload
{
    /// <summary>
    /// Reads the command.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The field reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static UpsertSsoProviderCommand Read(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpsertSsoProviderCommand
        {
            Name = reader.ReadString(body, "name"),
            Issuer = reader.ReadString(body, "issuer"),
            UseDiscovery = reader.ReadBoolean(body, "use_discovery"),
            AuthorizationEndpoint = reader.ReadString(body, "authorization_endpoint"),
            TokenEndpoint = reader.ReadString(body, "token_endpoint"),
            JwksUri = reader.ReadString(body, "jwks_uri"),
            RedirectUri = reader.ReadString(body, "redirect_uri"),
            ClientId = reader.ReadString(body, "client_id"),
            ClientSecret = reader.ReadString(body, "client_secret"),
            TokenEndpointAuthMethod = reader.ReadString(body, "token_endpoint_auth_method"),
            EndSessionEndpoint = reader.ReadString(body, "end_session_endpoint"),
            PostLogoutRedirectUri = reader.ReadString(body, "post_logout_redirect_uri"),
            Scopes = reader.ReadString(body, "scopes"),
            AllowedEmailDomains = reader.ReadStringList(body, "allowed_email_domains"),
            RoleClaim = reader.ReadString(body, "role_claim"),
            RoleMapping = reader.ReadStringMap(body, "role_mapping"),
            DefaultRole = reader.ReadString(body, "default_role"),
            SyncRoleOnLogin = reader.ReadBoolean(body, "sync_role_on_login"),
            JitProvisioning = reader.ReadBoolean(body, "jit_provisioning"),
            Enabled = reader.ReadBoolean(body, "enabled"),
        };
    }
}
