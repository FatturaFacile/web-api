// <copyright file="ChildcareChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A child, decrypted for authorised staff.</summary>
/// <param name="Id">The child.</param>
/// <param name="ReferenceCode">The reference code.</param>
/// <param name="GroupId">The group.</param>
/// <param name="GroupName">The group name.</param>
/// <param name="BillingContactId">The contact billed.</param>
/// <param name="BillingContactName">Its name.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
/// <param name="BirthDate">Birth date.</param>
/// <param name="Allergies">Allergies.</param>
/// <param name="DietaryNotes">Dietary notes.</param>
/// <param name="HealthNotes">Health notes.</param>
/// <param name="SubsidyInputs">Inputs of the subsidy.</param>
/// <param name="SubsidyCanton">Canton.</param>
/// <param name="EnrolledOn">Enrolment date.</param>
/// <param name="LeftOn">Leaving date.</param>
/// <param name="Status">Status.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
/// <param name="Position">Position on the waiting list.</param>
/// <param name="ReferencePersons">Reference persons.</param>
/// <param name="WeeklyPlans">Weekly plans.</param>
public sealed record ChildcareChildDto(Guid Id, string ReferenceCode, Guid? GroupId, string? GroupName, Guid BillingContactId, string? BillingContactName, string FirstName, string LastName, DateOnly? BirthDate, string? Allergies, string? DietaryNotes, string? HealthNotes, IReadOnlyDictionary<string, decimal>? SubsidyInputs, string? SubsidyCanton, DateOnly EnrolledOn, DateOnly? LeftOn, string Status, DateTime? CreatedAt, DateTime? UpdatedAt, int? Position, IReadOnlyList<ChildcareReferencePersonDto>? ReferencePersons, IReadOnlyList<ChildcareWeeklyPlanDto>? WeeklyPlans);
