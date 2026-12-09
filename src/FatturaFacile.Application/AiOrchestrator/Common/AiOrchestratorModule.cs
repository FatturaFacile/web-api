// <copyright file="AiOrchestratorModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Common;

/// <summary>
/// The access modules of the AI orchestrator (Laravel "config/permissions.php"): administrators and finance read the policies and the
/// telemetry and configure; every member who may invoke the orchestrator sends prompts and searches.
/// </summary>
public static class AiOrchestratorModule
{
    /// <summary>The administration: reading the policies and the telemetry, configuring the routing (grants "ai.orchestrator.view" and "ai.orchestrator.configure").</summary>
    public const string Name = "ai_orchestrator";

    /// <summary>The invocation: sending prompts and searching the knowledge base (grant "ai.orchestrator.invoke").</summary>
    public const string Invoke = "ai_orchestrator_invoke";
}
