// <copyright file="GetPermitProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Reads the permit profile of an employee.</summary>
/// <param name="Id">The employee.</param>
public sealed record GetPermitProfileQuery(Guid Id) : IRequest<PermitProfileDto?>;
