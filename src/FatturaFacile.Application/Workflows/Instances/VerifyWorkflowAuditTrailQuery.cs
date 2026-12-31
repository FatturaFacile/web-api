// <copyright file="VerifyWorkflowAuditTrailQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Recomputes the audit chain of an instance.</summary>
/// <param name="Id">The instance.</param>
public sealed record VerifyWorkflowAuditTrailQuery(Guid Id) : IQuery<WorkflowAuditVerificationDto>;
