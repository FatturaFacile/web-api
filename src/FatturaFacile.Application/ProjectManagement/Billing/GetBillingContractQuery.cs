// <copyright file="GetBillingContractQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>Reads the billing contract of a project; the answer is empty when the project has none.</summary>
/// <param name="ProjectId">The project.</param>
public sealed record GetBillingContractQuery(Guid ProjectId) : IQuery<BillingContractDto?>;
