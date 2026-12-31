// <copyright file="MarkChildcareAbsenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records that a child is absent on a day.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="Date">The day.</param>
/// <param name="Reason">sick, holiday or other.</param>
public sealed record MarkChildcareAbsenceCommand(Guid? ChildId, DateOnly? Date, string? Reason) : IRequest<ChildcareAttendanceDto>;
