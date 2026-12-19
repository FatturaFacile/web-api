// <copyright file="DeleteMileageClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Removes a mileage claim and its line from a draft or rejected expense report.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="ClaimId">The mileage claim.</param>
public sealed record DeleteMileageClaimCommand(Guid ReportId, Guid ClaimId) : ICommand<Unit>, ITransactionalRequest;
