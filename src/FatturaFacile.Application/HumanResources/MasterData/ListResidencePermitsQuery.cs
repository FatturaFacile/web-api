// <copyright file="ListResidencePermitsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Lists the permits of an employee, latest expiry first.</summary>
/// <param name="EmployeeId">The employee.</param>
public sealed record ListResidencePermitsQuery(Guid EmployeeId) : IRequest<IReadOnlyList<ResidencePermitDto>>;
