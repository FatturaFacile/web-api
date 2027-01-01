// <copyright file="SupplierPortalHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Portal;
using FatturaFacile.Application.SupplierPortals;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>Reads the origin of supplier requests.</summary>
public static class SupplierPortalHttp
{
    /// <summary>The origin of the request.</summary>
    /// <param name="context">The request context.</param>
    /// <returns>The origin.</returns>
    public static SupplierPortalClient Client(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return new SupplierPortalClient(PortalHttpRequest.IpAddress(context), PortalHttpRequest.UserAgent(context.Request));
    }
}
