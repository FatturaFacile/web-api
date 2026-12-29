// <copyright file="NetworkFiguresCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Network;

/// <summary>Counts of an affiliate, never people.</summary>
/// <param name="Members">The active members.</param>
/// <param name="ActiveMemberships">The active memberships.</param>
/// <param name="ActiveCourses">The active courses.</param>
/// <param name="CourseParticipants">The people enrolled in courses.</param>
public sealed record NetworkFiguresCountsDto(int Members, int ActiveMemberships, int ActiveCourses, int CourseParticipants);
