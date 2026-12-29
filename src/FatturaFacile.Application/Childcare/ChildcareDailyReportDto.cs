// <copyright file="ChildcareDailyReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>The day of a child as the family sees it.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="Date">The day.</param>
/// <param name="Status">present, absent or null when nothing is recorded.</param>
/// <param name="CheckInAt">Arrival, HH:mm (UTC).</param>
/// <param name="CheckOutAt">Departure, HH:mm (UTC).</param>
/// <param name="PickedUpBy">The name of the person who picked the child up.</param>
/// <param name="Meals">The planned meals.</param>
/// <param name="Notes">The notes visible to the family.</param>
public sealed record ChildcareDailyReportDto(Guid ChildId, DateOnly Date, string? Status, string? CheckInAt, string? CheckOutAt, string? PickedUpBy, IReadOnlyList<string> Meals, IReadOnlyList<ChildcareDailyReportNoteDto> Notes);
