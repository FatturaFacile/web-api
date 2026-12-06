// <copyright file="PurchasesEndpoint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// One of the purchases endpoints, with the request that exercises it.
/// </summary>
/// <param name="Method">The HTTP method.</param>
/// <param name="Path">The path, with the identifiers filled in.</param>
/// <param name="Write">Whether the endpoint changes data (needs the write access level).</param>
public sealed record PurchasesEndpoint(HttpMethod Method, string Path, bool Write)
{
    public HttpRequestMessage ToRequest() => new(Method, new Uri(Path, UriKind.Relative)) { Content = BuildContent() };

    public string Describe(HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return string.Create(CultureInfo.InvariantCulture, $"{Method} {Path} answered {(int)response.StatusCode}");
    }

    private HttpContent? BuildContent()
    {
        var isMultipart = Path.EndsWith("/import-sdi", StringComparison.Ordinal) || Path.EndsWith("/receive-xml", StringComparison.Ordinal);
        return (Write && Method != HttpMethod.Delete, isMultipart) switch
        {
            (false, _) => null,
            (true, true) => new MultipartFormDataContent(),
            _ => JsonContent.Create(new { }),
        };
    }
}
