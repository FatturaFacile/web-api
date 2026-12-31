// <copyright file="ChildcareActivityEnrolmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A child enrolled in an activity.</summary>
/// <param name="Id">The enrolment.</param>
/// <param name="ActivityId">The activity.</param>
/// <param name="ChildId">The child.</param>
/// <param name="ValidFrom">First day.</param>
/// <param name="ValidTo">Last day.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareActivityEnrolmentDto(Guid Id, Guid ActivityId, Guid ChildId, DateOnly ValidFrom, DateOnly? ValidTo, DateTime? CreatedAt, DateTime? UpdatedAt);
