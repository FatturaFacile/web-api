// <copyright file="SessionValidationMiddleware.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Claims;
using FatturaFacile.Api.Errors;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Infrastructure.Identity;

namespace FatturaFacile.Api.Security;

/// <summary>
/// Refuses authenticated requests whose server-side session was revoked or exceeded the idle or absolute timeout of the
/// tenant security policy (HTTP 401, code "session_revoked" or "session_expired"). Requests without the session claim
/// (anonymous requests, identities issued before sessions existed) pass through.
/// </summary>
/// <param name="next">The next middleware.</param>
public sealed class SessionValidationMiddleware(RequestDelegate next)
{
    /// <summary>
    /// The error code of a revoked session.
    /// </summary>
    public const string SessionRevoked = "session_revoked";

    /// <summary>
    /// The error code of a session past its timeout.
    /// </summary>
    public const string SessionExpired = "session_expired";

    /// <summary>
    /// Validates the session of the request, then continues the pipeline.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="registry">The session registry.</param>
    /// <param name="writer">The problem writer.</param>
    /// <returns>A task that completes with the request.</returns>
    public Task InvokeAsync(HttpContext context, IUserSessionRegistry registry, ProblemResponseWriter writer)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(registry);
        ArgumentNullException.ThrowIfNull(writer);
        return InvokeCoreAsync(context, registry, writer);
    }

    private async Task InvokeCoreAsync(HttpContext context, IUserSessionRegistry registry, ProblemResponseWriter writer)
    {
        var principal = context.User;
        if (Guid.TryParse(principal.FindFirstValue(FatturaFacileClaimTypes.SessionId), CultureInfo.InvariantCulture, out var sessionId)
            && Guid.TryParse(principal.FindFirstValue(ClaimTypes.NameIdentifier), CultureInfo.InvariantCulture, out var userId))
        {
            var verdict = await registry.ValidateAsync(sessionId, userId, context.RequestAborted).ConfigureAwait(false);
            if (verdict != SessionValidation.Valid)
            {
                // Without this the browser would keep sending the dead impersonation and lock the owner out until it expires.
                ImpersonationCookie.Clear(context);
                var code = verdict == SessionValidation.Expired ? SessionExpired : SessionRevoked;
                await writer.WriteAsync(context, new ProblemDescriptor(StatusCodes.Status401Unauthorized, code, "The session is no longer valid.")).ConfigureAwait(false);
                return;
            }
        }

        await next(context).ConfigureAwait(false);
    }
}
