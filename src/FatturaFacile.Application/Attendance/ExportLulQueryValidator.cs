// <copyright file="ExportLulQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ExportLulQuery"/>.</summary>
public sealed class ExportLulQueryValidator : AbstractValidator<ExportLulQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportLulQueryValidator"/> class.</summary>
    public ExportLulQueryValidator()
    {
        this.Check<ExportLulQuery>((query, failures) =>
        {
            if (query.Month is null)
            {
                ContractRules.Add(failures, "month", "The month field is required.");
            }
            else if (!AttExportRules.TryMonth(query.Month, out _, out _))
            {
                ContractRules.Add(failures, "month", "The month field format is invalid.");
            }

            AttExportRules.CheckFormat(failures, query.Format);
        });
    }
}
