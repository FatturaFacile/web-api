// <copyright file="ExportTimeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Validates <see cref="ExportTimeQuery"/>.</summary>
public sealed class ExportTimeQueryValidator : AbstractValidator<ExportTimeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportTimeQueryValidator"/> class.</summary>
    public ExportTimeQueryValidator()
    {
        this.Check<ExportTimeQuery>((query, failures) =>
        {
            TimePeriodRules.Check(failures, query.From, query.To, limitToYear: false);
            if (string.IsNullOrWhiteSpace(query.Format))
            {
                ContractRules.Add(failures, "format", "The format field is required.");
            }
            else if (!TimeExportFormats.All.Contains(query.Format, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "format", "The selected format is invalid.");
            }

            if (string.IsNullOrWhiteSpace(query.Jurisdiction))
            {
                ContractRules.Add(failures, "jurisdiction", "The jurisdiction field is required.");
            }
            else if (!TimeJurisdictions.All.Contains(query.Jurisdiction, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "jurisdiction", "The selected jurisdiction is invalid.");
            }
        });
    }
}
