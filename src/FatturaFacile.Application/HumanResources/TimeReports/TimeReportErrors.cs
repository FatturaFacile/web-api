// <copyright file="TimeReportErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The errors of the time profiles, timesheets and meal bookings.</summary>
public static class TimeReportErrors
{
    /// <summary>An individual agreement for the simplified recording is allowed only in small companies.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AgreementBasisNotAllowed() =>
        new("hr_time_agreement_basis_not_allowed", "agreement_basis", "An individual agreement for the simplified recording is allowed only in companies with fewer than 50 employees.");

    /// <summary>The timesheet does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TimesheetNotFound() => new("hr_timesheet_not_found", "Timesheet not found.", parameters: null);
}
