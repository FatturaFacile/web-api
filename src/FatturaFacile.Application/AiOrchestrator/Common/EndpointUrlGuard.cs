// <copyright file="EndpointUrlGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.AiOrchestrator;

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// Accepts only safe endpoint URLs of a provider (Laravel "EndpointUrlGuard"): http or https, no credentials in the URL, https for a
/// hosted provider and no link-local address (the cloud metadata services).
/// </summary>
public static class EndpointUrlGuard
{
    /// <summary>Checks an endpoint; an empty one is fine.</summary>
    /// <param name="url">The endpoint, or <see langword="null"/>.</param>
    /// <param name="provider">The provider it belongs to.</param>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The endpoint is not safe.</exception>
    public static void AssertValid(string? url, string provider)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return;
        }

        var trimmed = url.Trim();
        if (trimmed.Length > TenantAiProviderRouting.EndpointMaxLength || !Uri.TryCreate(trimmed, UriKind.Absolute, out var uri) || !IsSafe(uri, provider))
        {
            throw AiOrchestratorErrors.Endpoint();
        }
    }

    private static bool IsSafe(Uri uri, string provider)
    {
        var secureEnough = !OrchestratorProviders.IsCloud(provider) || string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);
        return string.IsNullOrEmpty(uri.UserInfo) && IsWebScheme(uri.Scheme) && !IsLinkLocal(uri.Host) && secureEnough;
    }

    private static bool IsWebScheme(string scheme) =>
        string.Equals(scheme, Uri.UriSchemeHttp, StringComparison.OrdinalIgnoreCase) || string.Equals(scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase);

    private static bool IsLinkLocal(string host)
    {
        var bare = host.Trim('[', ']');
        return IPAddress.TryParse(bare, out _)
            && (bare.Contains(':', StringComparison.Ordinal)
                ? bare.StartsWith("fe80:", StringComparison.OrdinalIgnoreCase) || bare.StartsWith("fd00:ec2:", StringComparison.OrdinalIgnoreCase)
                : bare.StartsWith("169.254.", StringComparison.Ordinal));
    }
}
