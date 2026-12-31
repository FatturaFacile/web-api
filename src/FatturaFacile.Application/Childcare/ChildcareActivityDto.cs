// <copyright file="ChildcareActivityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>An extracurricular activity.</summary>
/// <param name="Id">The activity.</param>
/// <param name="Name">The name.</param>
/// <param name="Weekday">ISO weekday, 1 (Monday) to 7.</param>
/// <param name="StartsAt">Start, HH:mm.</param>
/// <param name="EndsAt">End, HH:mm.</param>
/// <param name="Capacity">The capacity; 0 means no limit.</param>
/// <param name="MonthlyFee">The monthly fee.</param>
/// <param name="TaxRate">The tax rate in percent.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
/// <param name="Enrolments">The enrolments, when listed.</param>
public sealed record ChildcareActivityDto(Guid Id, string Name, int Weekday, string StartsAt, string EndsAt, int Capacity, decimal MonthlyFee, decimal TaxRate, DateTime? CreatedAt, DateTime? UpdatedAt, IReadOnlyList<ChildcareActivityEnrolmentDto>? Enrolments);
