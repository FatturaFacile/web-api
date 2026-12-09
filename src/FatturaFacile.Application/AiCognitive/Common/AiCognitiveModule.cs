// <copyright file="AiCognitiveModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// The access modules of the AI cognitive layer (Laravel "config/permissions.php"): the finance and sales teams work the review
/// queue, owners and administrators configure the providers and the policies and read the usage and audit trail.
/// </summary>
public static class AiCognitiveModule
{
    /// <summary>The review queue: finance, sales and purchasing read it, finance, sales and purchasing decide (grants "ai.suggestions.*").</summary>
    public const string Review = "ai_review";

    /// <summary>The configuration, the usage and the audit trail: owners and administrators (grant "ai.admin.configure").</summary>
    public const string Admin = "ai_admin";

    /// <summary>The module of the contextual copilot: questions, drafts. Everyone with a role may use it.</summary>
    public const string Copilot = "ai_copilot";
}
