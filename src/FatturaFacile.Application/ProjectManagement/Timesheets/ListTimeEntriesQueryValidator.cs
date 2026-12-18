// <copyright file="ListTimeEntriesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates the period filter.</summary>
public sealed class ListTimeEntriesQueryValidator : AbstractValidator<ListTimeEntriesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTimeEntriesQueryValidator"/> class.</summary>
    public ListTimeEntriesQueryValidator()
    {
        this.Check((query, failures) =>
        {
            TimesheetRules.OptionalDate(failures, "from", query.From);
            TimesheetRules.OptionalDate(failures, "to", query.To);
        });
    }
}
