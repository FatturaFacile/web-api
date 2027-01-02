// <copyright file="ShiftDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Shifts;

/// <summary>A service shift.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Title">The title.</param>
/// <param name="Service">The service.</param>
/// <param name="Location">The place.</param>
/// <param name="StartsAt">The start (UTC).</param>
/// <param name="EndsAt">The end (UTC).</param>
/// <param name="RequiredVolunteers">The volunteers needed.</param>
/// <param name="Status">The status.</param>
/// <param name="Notes">The notes.</param>
public sealed record ShiftDto(Guid Id, string Title, string? Service, string? Location, DateTime StartsAt, DateTime EndsAt, int RequiredVolunteers, string Status, string? Notes);
