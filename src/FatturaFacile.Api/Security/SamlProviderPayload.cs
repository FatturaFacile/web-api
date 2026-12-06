// <copyright file="SamlProviderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Saml;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Reads the body of "PUT settings/security/saml" with the type checks of <see cref="JsonFieldReader"/>.
/// </summary>
public static class SamlProviderPayload
{
    /// <summary>
    /// Reads the command.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The field reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static UpsertSamlProviderCommand Read(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpsertSamlProviderCommand
        {
            Name = reader.ReadString(body, "name"),
            IdpMetadataUrl = reader.ReadString(body, "idp_metadata_url"),
            IdpMetadataXml = reader.ReadString(body, "idp_metadata_xml"),
            IdpEntityId = reader.ReadString(body, "idp_entity_id"),
            IdpSsoUrl = reader.ReadString(body, "idp_sso_url"),
            IdpSloUrl = reader.ReadString(body, "idp_slo_url"),
            IdpCertificates = reader.ReadStringList(body, "idp_certificates"),
            EmailAttribute = reader.ReadString(body, "email_attribute"),
            NameAttribute = reader.ReadString(body, "name_attribute"),
            RoleAttribute = reader.ReadString(body, "role_attribute"),
            RoleMapping = reader.ReadStringMap(body, "role_mapping"),
            DefaultRole = reader.ReadString(body, "default_role"),
            SyncRoleOnLogin = reader.ReadBoolean(body, "sync_role_on_login"),
            JitProvisioning = reader.ReadBoolean(body, "jit_provisioning"),
            AllowedEmailDomains = reader.ReadStringList(body, "allowed_email_domains"),
            SpPrivateKey = reader.ReadString(body, "sp_private_key"),
            SpCertificate = reader.ReadString(body, "sp_certificate"),
            Enabled = reader.ReadBoolean(body, "enabled"),
        };
    }
}
