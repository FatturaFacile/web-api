// <copyright file="GetChildcareStaffHoursQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the minutes worked per staff member in a month.</summary>
/// <param name="Month">The month, yyyy-MM.</param>
public sealed record GetChildcareStaffHoursQuery(string? Month) : IRequest<IReadOnlyList<ChildcareStaffHoursDto>>;
