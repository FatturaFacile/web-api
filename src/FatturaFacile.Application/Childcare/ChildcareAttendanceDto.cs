// <copyright file="ChildcareAttendanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The attendance of a child on a day.</summary>
/// <param name="Id">The attendance.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Date">The day.</param>
/// <param name="Status">present or absent.</param>
/// <param name="AbsenceReason">The reason of an absence.</param>
/// <param name="CheckInAt">Arrival (UTC).</param>
/// <param name="CheckOutAt">Departure (UTC).</param>
/// <param name="CheckedInBy">Who checked the child in.</param>
/// <param name="CheckedOutBy">Who checked the child out.</param>
/// <param name="PickedUpBy">The reference person who picked the child up.</param>
/// <param name="Temperature">The measured temperature.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareAttendanceDto(Guid Id, Guid ChildId, DateOnly Date, string Status, string? AbsenceReason, DateTime? CheckInAt, DateTime? CheckOutAt, Guid? CheckedInBy, Guid? CheckedOutBy, Guid? PickedUpBy, decimal? Temperature, DateTime? CreatedAt, DateTime? UpdatedAt);
