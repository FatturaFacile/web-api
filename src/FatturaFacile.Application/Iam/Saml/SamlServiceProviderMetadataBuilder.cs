// <copyright file="SamlServiceProviderMetadataBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Builds the SAML metadata document of this service for one tenant.
/// </summary>
public static class SamlServiceProviderMetadataBuilder
{
    /// <summary>
    /// Builds the metadata XML.
    /// </summary>
    /// <param name="urls">The service provider endpoints.</param>
    /// <param name="certificate">The signing certificate (PEM or base64 DER), when the service signs its requests.</param>
    /// <returns>The XML text.</returns>
    public static string Build(SamlServiceProviderUrls urls, string? certificate)
    {
        ArgumentNullException.ThrowIfNull(urls);
        var key = string.IsNullOrWhiteSpace(certificate)
            ? string.Empty
            : "<md:KeyDescriptor use=\"signing\"><ds:KeyInfo xmlns:ds=\"http://www.w3.org/2000/09/xmldsig#\"><ds:X509Data><ds:X509Certificate>"
                + StripArmor(certificate)
                + "</ds:X509Certificate></ds:X509Data></ds:KeyInfo></md:KeyDescriptor>";
        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>"
            + $"<md:EntityDescriptor xmlns:md=\"urn:oasis:names:tc:SAML:2.0:metadata\" entityID=\"{SecurityElement.Escape(urls.EntityId)}\">"
            + "<md:SPSSODescriptor AuthnRequestsSigned=\"false\" WantAssertionsSigned=\"true\" protocolSupportEnumeration=\"urn:oasis:names:tc:SAML:2.0:protocol\">"
            + key
            + "<md:NameIDFormat>urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress</md:NameIDFormat>"
            + $"<md:AssertionConsumerService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST\" Location=\"{SecurityElement.Escape(urls.AcsUrl)}\" index=\"0\" isDefault=\"true\"/>"
            + $"<md:SingleLogoutService Binding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect\" Location=\"{SecurityElement.Escape(urls.SloUrl)}\"/>"
            + "</md:SPSSODescriptor></md:EntityDescriptor>";
    }

    private static string StripArmor(string certificate) =>
        string.Concat(certificate
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .Where(line => !line.StartsWith("-----", StringComparison.Ordinal))
            .Select(line => line.Trim()));
}
