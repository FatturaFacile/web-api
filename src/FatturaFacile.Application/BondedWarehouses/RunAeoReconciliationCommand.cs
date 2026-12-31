// <copyright file="RunAeoReconciliationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Runs the AEO internal control of a customs warehouse.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="AuditDate">The audit date; today when absent.</param>
/// <param name="PartnerChecks">The partner checks.</param>
public sealed record RunAeoReconciliationCommand(
    Guid? AuthorizationId,
    DateOnly? AuditDate,
    IReadOnlyList<PartnerCheckInput>? PartnerChecks) : IRequest<AeoReconciliationDto>, ITransactionalRequest;
