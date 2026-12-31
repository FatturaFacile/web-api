// <copyright file="CheckOutChildcareChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Checks a child out to a person who may pick it up.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="At">When it left; now when empty.</param>
/// <param name="PickedUpBy">The reference person.</param>
public sealed record CheckOutChildcareChildCommand(Guid? ChildId, string? At, Guid? PickedUpBy) : IRequest<ChildcareAttendanceDto>;
