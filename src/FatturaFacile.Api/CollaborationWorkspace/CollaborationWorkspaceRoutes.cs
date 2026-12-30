// <copyright file="CollaborationWorkspaceRoutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.CollaborationWorkspace;

/// <summary>The routes of the collaboration workspace.</summary>
public static class CollaborationWorkspaceRoutes
{
    /// <summary>The module of the personal links, open to every member.</summary>
    public const string PersonalModule = "collaboration_personal";

    /// <summary>The module of the workspace administration.</summary>
    public const string AdministrationModule = "collaboration_workspace";

    /// <summary>The root of the routes.</summary>
    public const string Root = "api/v{version:apiVersion}/collaboration";
}
