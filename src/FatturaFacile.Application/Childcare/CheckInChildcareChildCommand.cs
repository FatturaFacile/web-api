// <copyright file="CheckInChildcareChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Checks a child in.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="At">When it arrived; now when empty.</param>
/// <param name="Temperature">The measured temperature.</param>
public sealed record CheckInChildcareChildCommand(Guid? ChildId, string? At, decimal? Temperature) : IRequest<ChildcareAttendanceDto>;
