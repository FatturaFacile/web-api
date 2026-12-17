// <copyright file="ListEmergencyContactsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.MasterData;

/// <summary>Lists the emergency contacts of an employee, by priority.</summary>
/// <param name="EmployeeId">The employee.</param>
public sealed record ListEmergencyContactsQuery(Guid EmployeeId) : IRequest<IReadOnlyList<EmergencyContactDto>>;
