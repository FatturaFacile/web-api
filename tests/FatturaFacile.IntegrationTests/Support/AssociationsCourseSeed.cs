// <copyright file="AssociationsCourseSeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The identifiers of the seeded courses.</summary>
/// <param name="Base">The association seed.</param>
/// <param name="CourseId">A daily course with one place.</param>
/// <param name="FeePlanId">The fee plan of the association.</param>
/// <param name="InstructorId">The instructor assignment.</param>
/// <param name="ScheduleId">The daily schedule.</param>
/// <param name="SuspensionId">A suspension three days ago.</param>
/// <param name="EventId">An event with tickets.</param>
public sealed record AssociationsCourseSeed(AssociationsSeed Base, Guid CourseId, Guid FeePlanId, Guid InstructorId, Guid ScheduleId, Guid SuspensionId, Guid EventId);
