// <copyright file="SsoSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Sample documents and bodies of the single sign-on tests.
/// </summary>
public static class SsoSamples
{
    public const string Issuer = "https://idp.example.test/tenant";

    public const string IdpMetadata =
        "<md:EntityDescriptor xmlns:md=\"urn:oasis:names:tc:SAML:2.0:metadata\" entityID=\"https://saml.idp.test/entity\">"
        + "<md:IDPSSODescriptor protocolSupportEnumeration=\"urn:oasis:names:tc:SAML:2.0:protocol\">"
        + "<md:KeyDescriptor use=\"signing\"><ds:KeyInfo xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\"><ds:X509Data><ds:X509Certificate>MIIBcertA\nMIIBcertB</ds:X509Certificate></ds:X509Data></ds:KeyInfo></md:KeyDescriptor>"
        + "<md:SingleLogoutService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect\" Location=\"https://saml.idp.test/slo\"/>"
        + "<md:SingleSignOnService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST\" Location=\"https://saml.idp.test/post\"/>"
        + "<md:SingleSignOnService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect\" Location=\"https://saml.idp.test/sso\"/>"
        + "</md:IDPSSODescriptor></md:EntityDescriptor>";

    public static object OidcBody(string domain, bool enabled = true, bool discovery = true, bool sync = false, bool jit = false) => new
    {
        name = "Corporate IdP",
        issuer = Issuer,
        use_discovery = discovery,
        redirect_uri = "https://app.example.test/auth/callback",
        client_id = "client-1",
        client_secret = "s3cret-value",
        allowed_email_domains = new[] { domain },
        role_claim = "groups",
        role_mapping = new Dictionary<string, string> { ["finance"] = "accountant" },
        default_role = "member",
        sync_role_on_login = sync,
        jit_provisioning = jit,
        enabled,
    };

    public static object SamlBody(string domain, bool enabled = true) => new
    {
        name = "Corporate SAML",
        idp_metadata_xml = IdpMetadata,
        allowed_email_domains = new[] { domain },
        default_role = "member",
        enabled,
    };
}
