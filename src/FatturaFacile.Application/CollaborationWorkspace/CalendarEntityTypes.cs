// <copyright file="CalendarEntityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>The record kinds published to calendars.</summary>
public static class CalendarEntityTypes
{
    /// <summary>Approved absences.</summary>
    public const string Leave = "hr_leave";

    /// <summary>Tax due dates.</summary>
    public const string TaxDeadline = "tax_deadline";
}
