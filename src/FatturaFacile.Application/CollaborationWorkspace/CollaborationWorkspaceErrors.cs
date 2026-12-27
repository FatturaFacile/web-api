// <copyright file="CollaborationWorkspaceErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The refusals of the workspace endpoints.</summary>
public static class CollaborationWorkspaceErrors
{
    /// <summary>The route names no platform.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownPlatform() => new("collab_ws_unknown_platform", "Unknown platform.", parameters: null);

    /// <summary>The company has no such integration.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException IntegrationNotFound() => new("collab_ws_integration_not_found", "Integration not found.", parameters: null);

    /// <summary>The installation has no application on the platform.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException PlatformNotConfigured() => new("collab_ws_platform_not_configured", "This platform is not available on this installation.");

    /// <summary>The company has not connected the platform.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException WorkspaceNotConnected() => new("collab_ws_workspace_not_connected", "The company has not connected this workspace yet.");

    /// <summary>Another member linked the account.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException IdentityInUse() => new("collab_ws_identity_in_use", "This account is already linked to another user.");

    /// <summary>The state is unknown, expired, used or bound to something else.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException InvalidState() => new("collab_ws_invalid_state", "state", "The connection expired or is not valid. Start again.");

    /// <summary>The provider refused the authorisation.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException OAuthFailed() => new("collab_ws_oauth_failed", "code", "The provider refused the authorisation.");

    /// <summary>The account is not of the connected workspace.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException WorkspaceMismatch() => new("collab_ws_workspace_mismatch", "The account does not belong to the connected workspace.");

    /// <summary>Only owners and administrators connect a workspace.</summary>
    /// <returns>The exception (403).</returns>
    public static ForbiddenAccessException WorkspaceForbidden() => new("collab_ws_workspace_forbidden", "Only an administrator may connect a workspace.");

    /// <summary>The member has no such binding.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException BindingNotFound() => new("collab_ws_binding_not_found", "Calendar binding not found.", parameters: null);

    /// <summary>The member has not linked the account of the calendar.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException CalendarNotLinked() => new("collab_ws_calendar_not_linked", "Link your account before binding a calendar.");

    /// <summary>The calendar is already bound.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException CalendarAlreadyBound() => new("collab_ws_calendar_already_bound", "This calendar is already bound.");

    /// <summary>The account has no such calendar.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException CalendarNotFound() => new("collab_ws_calendar_not_found", "external_calendar_id", "The account has no such calendar.");
}
