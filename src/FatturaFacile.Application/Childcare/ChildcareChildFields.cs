// <copyright file="ChildcareChildFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Childcare;

/// <summary>The values of a child as sent; absent fields are not set.</summary>
/// <param name="GroupId">The group.</param>
/// <param name="BillingContactId">The contact billed.</param>
/// <param name="FirstName">First name.</param>
/// <param name="LastName">Last name.</param>
/// <param name="BirthDate">Birth date.</param>
/// <param name="Allergies">Allergies.</param>
/// <param name="DietaryNotes">Dietary notes.</param>
/// <param name="HealthNotes">Health notes.</param>
/// <param name="SubsidyCanton">Canton.</param>
/// <param name="SubsidyInputs">Subsidy inputs.</param>
/// <param name="EnrolledOn">Enrolment date.</param>
/// <param name="LeftOn">Leaving date.</param>
/// <param name="Status">Status.</param>
public sealed record ChildcareChildFields(Optional<Guid?> GroupId, Optional<Guid?> BillingContactId, Optional<string?> FirstName, Optional<string?> LastName, Optional<DateOnly?> BirthDate, Optional<string?> Allergies, Optional<string?> DietaryNotes, Optional<string?> HealthNotes, Optional<string?> SubsidyCanton, Optional<IReadOnlyDictionary<string, decimal>?> SubsidyInputs, Optional<DateOnly?> EnrolledOn, Optional<DateOnly?> LeftOn, Optional<string?> Status);
