// <copyright file="GetRetentionBalanceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Reads the guarantee retention of the billing contract of a project.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetRetentionBalanceQuery(Guid ProjectId) : IQuery<RetentionBalanceDto>;
