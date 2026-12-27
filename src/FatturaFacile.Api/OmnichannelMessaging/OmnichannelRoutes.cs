// <copyright file="OmnichannelRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.OmnichannelMessaging;

/// <summary>The shared values of the omnichannel messaging routes.</summary>
public static class OmnichannelRoutes
{
    /// <summary>The route prefix.</summary>
    public const string Root = "api/v{version:apiVersion}/omnichannel";

    /// <summary>The module of those who talk to customers.</summary>
    public const string Module = "omnichannel";

    /// <summary>The module of the channel managers.</summary>
    public const string AdminModule = "omnichannel_admin";

    /// <summary>The address callbacks are built from: the configured one, else that of the request.</summary>
    /// <param name="configured">The configured public address.</param>
    /// <param name="request">The request.</param>
    /// <returns>The address.</returns>
    public static Uri PublicBase(Uri? configured, HttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        return configured ?? new Uri($"{request.Scheme}://{request.Host}{request.PathBase}");
    }
}
