// <copyright file="GetWorkflowRemoteApprovalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Remote;

/// <summary>Reads a usable link without consuming it.</summary>
/// <param name="Token">The secret.</param>
/// <param name="Action">The action of the link address, when named.</param>
public sealed record GetWorkflowRemoteApprovalQuery(string Token, string? Action) : IQuery<WorkflowRemoteApprovalDto>;
