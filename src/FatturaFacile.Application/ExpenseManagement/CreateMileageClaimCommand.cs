// <copyright file="CreateMileageClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Claims a journey on a draft or rejected expense report: the rate is applied and a mileage line is added.</summary>
/// <param name="ReportId">The report.</param>
/// <param name="Claim">The journey.</param>
public sealed record CreateMileageClaimCommand(Guid ReportId, QuoteMileageQuery Claim) : ICommand<ExpenseClaimLineDto>, ITransactionalRequest;
