// <copyright file="ClassroomDashboardAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// An assigned track.
/// </summary>
/// <param name="TrackId">The track.</param>
/// <param name="TrackCode">The track code, null when the track no longer exists.</param>
/// <param name="DueDate">The due date.</param>
public sealed record ClassroomDashboardAssignmentDto(Guid TrackId, string? TrackCode, DateOnly? DueDate);
