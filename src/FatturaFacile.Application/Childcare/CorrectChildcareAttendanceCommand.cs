// <copyright file="CorrectChildcareAttendanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Corrects an attendance; only the fields sent are changed.</summary>
/// <param name="Id">The attendance.</param>
/// <param name="Reason">Why it is corrected.</param>
/// <param name="Status">present or absent.</param>
/// <param name="AbsenceReason">The reason of an absence.</param>
/// <param name="CheckInAt">Arrival (UTC).</param>
/// <param name="CheckOutAt">Departure (UTC).</param>
/// <param name="Temperature">The temperature.</param>
public sealed record CorrectChildcareAttendanceCommand(Guid Id, string? Reason, Optional<string?> Status, Optional<string?> AbsenceReason, Optional<DateTime?> CheckInAt, Optional<DateTime?> CheckOutAt, Optional<decimal?> Temperature) : IRequest<ChildcareAttendanceDto>;
