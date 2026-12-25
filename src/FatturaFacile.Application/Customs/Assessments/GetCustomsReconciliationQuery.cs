// <copyright file="GetCustomsReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Compares what customs assessed with what the customs payable account holds.</summary>
/// <param name="DateFrom">The first document date.</param>
/// <param name="DateTo">The last document date.</param>
public sealed record GetCustomsReconciliationQuery(DateOnly? DateFrom, DateOnly? DateTo) : IRequest<CustomsReconciliationDto>;
