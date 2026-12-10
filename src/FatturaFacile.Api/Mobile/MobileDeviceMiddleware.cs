// <copyright file="MobileDeviceMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Infrastructure.Identity;

namespace FatturaFacile.Api.Mobile;

/// <summary>
/// Binds the session of the access token to its mobile device (Laravel "EnsureMobileDeviceActive"): a revoked device (lost phone,
/// employee offboarding) is refused on every route with a 401 "device_revoked" problem and an "X-Mobile-Wipe" header, except on
/// the acknowledgement of the wipe. Requests without a session, or whose session is not bound to a device, pass through.
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class MobileDeviceMiddleware(RequestDelegate next)
{
    /// <summary>The code of the problem of a revoked device.</summary>
    public const string DeviceRevoked = "device_revoked";

    /// <summary>The header that tells the app whether it still has to wipe its offline cache ("required") or did ("done").</summary>
    public const string WipeHeader = "X-Mobile-Wipe";

    /// <summary>The route a revoked device may still call.</summary>
    public const string WipeAckPath = "/mobile/devices/current/wipe-ack";

    /// <summary>Checks the device of the request, then continues the pipeline.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="gate">The device gate.</param>
    /// <param name="writer">The problem writer.</param>
    /// <returns>A task that completes with the request.</returns>
    public Task InvokeAsync(HttpContext context, MobileDeviceGate gate, ProblemResponseWriter writer)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(gate);
        ArgumentNullException.ThrowIfNull(writer);
        return InvokeCoreAsync(context, gate, writer);
    }

    private async Task InvokeCoreAsync(HttpContext context, MobileDeviceGate gate, ProblemResponseWriter writer)
    {
        if (Guid.TryParse(context.User.FindFirstValue(FatturaFacileClaimTypes.SessionId), CultureInfo.InvariantCulture, out var sessionId))
        {
            var standing = await gate.CheckAsync(sessionId, context.RequestAborted).ConfigureAwait(false);
            if (standing is { IsRevoked: true } && context.Request.Path.Value?.EndsWith(WipeAckPath, StringComparison.OrdinalIgnoreCase) != true)
            {
                context.Response.Headers[WipeHeader] = standing.NeedsWipe ? "required" : "done";
                await writer.WriteAsync(context, new ProblemDescriptor(StatusCodes.Status401Unauthorized, DeviceRevoked, "This device has been revoked. Wipe the local cache and sign in again.")).ConfigureAwait(false);
                return;
            }
        }

        await next(context).ConfigureAwait(false);
    }
}
