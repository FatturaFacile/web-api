// <copyright file="ApproveThreeWayVarianceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.ThreeWayMatching;

/// <summary>
/// Approves the variance of a failed three-way match (Laravel "ProcurementOperationsController::approveVariance").
/// </summary>
/// <param name="Id">The match log.</param>
/// <param name="Reason">Why the variance beyond tolerance is accepted.</param>
public sealed record ApproveThreeWayVarianceCommand(Guid Id, string? Reason) : ICommand<ThreeWayMatchLogDto>, ITransactionalRequest;
