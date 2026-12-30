// <copyright file="AeoReconciliationCompletedNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// An AEO reconciliation ran.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="Audits">The number of audit entries.</param>
/// <param name="Critical">The findings to report to the authority.</param>
public sealed record AeoReconciliationCompletedNotification(Guid AuthorizationId, int Audits, int Critical) : INotification;
