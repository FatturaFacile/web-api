// <copyright file="SamlAuthnRequestBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO.Compression;
using System.Security;
using System.Text;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Builds the SAML authentication request and its HTTP-Redirect binding URL (deflate, base64, URL encoding).
/// </summary>
public static class SamlAuthnRequestBuilder
{
    /// <summary>
    /// Builds the request XML.
    /// </summary>
    /// <param name="requestId">The unique request identifier (an XML ID, starting with a letter or underscore).</param>
    /// <param name="issueInstant">The issue instant.</param>
    /// <param name="destination">The identity provider single sign-on URL.</param>
    /// <param name="urls">The service provider endpoints.</param>
    /// <returns>The XML text.</returns>
    public static string BuildXml(string requestId, DateTime issueInstant, string destination, SamlServiceProviderUrls urls)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestId);
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentNullException.ThrowIfNull(urls);
        var instant = issueInstant.ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
        return "<samlp:AuthnRequest xmlns:samlp=\"urn:oasis:names:tc:SAML:2.0:protocol\" xmlns:saml=\"urn:oasis:names:tc:SAML:2.0:assertion\""
            + $" ID=\"{SecurityElement.Escape(requestId)}\" Version=\"2.0\" IssueInstant=\"{instant}\""
            + $" Destination=\"{SecurityElement.Escape(destination)}\""
            + " ProtocolBinding=\"urn:oasis:names:tc:SAML:2.0:bindings:HTTP-POST\""
            + $" AssertionConsumerServiceURL=\"{SecurityElement.Escape(urls.AcsUrl)}\">"
            + $"<saml:Issuer>{SecurityElement.Escape(urls.EntityId)}</saml:Issuer>"
            + "<samlp:NameIDPolicy Format=\"urn:oasis:names:tc:SAML:1.1:nameid-format:emailAddress\" AllowCreate=\"true\"/>"
            + "</samlp:AuthnRequest>";
    }

    /// <summary>
    /// Builds the redirect URL carrying the deflated request and the relay state.
    /// </summary>
    /// <param name="destination">The identity provider single sign-on URL.</param>
    /// <param name="requestXml">The request XML.</param>
    /// <param name="relayState">The relay state.</param>
    /// <returns>The URL.</returns>
    [SuppressMessage("Major Code Smell", "S3995:URI return values should not be strings", Justification = "The value is appended to by callers and compared as text by existing tests; the redirect binding is a plain query string.")]
    public static string BuildRedirectUrl(string destination, string requestXml, string relayState)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(destination);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestXml);
        ArgumentException.ThrowIfNullOrWhiteSpace(relayState);
        using var output = new MemoryStream();
        using (var deflate = new DeflateStream(output, CompressionLevel.Optimal, leaveOpen: true))
        {
            var bytes = Encoding.UTF8.GetBytes(requestXml);
            deflate.Write(bytes, 0, bytes.Length);
        }

        var separator = destination.Contains('?', StringComparison.Ordinal) ? '&' : '?';
        return destination + separator + "SAMLRequest=" + Uri.EscapeDataString(Convert.ToBase64String(output.ToArray())) + "&RelayState=" + Uri.EscapeDataString(relayState);
    }
}
