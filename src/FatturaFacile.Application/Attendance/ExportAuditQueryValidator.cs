// <copyright file="ExportAuditQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ExportAuditQuery"/>.</summary>
public sealed class ExportAuditQueryValidator : AbstractValidator<ExportAuditQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportAuditQueryValidator"/> class.</summary>
    public ExportAuditQueryValidator()
    {
        this.Check<ExportAuditQuery>((query, failures) =>
        {
            if (query.Jurisdiction is null)
            {
                ContractRules.Add(failures, "jurisdiction", "The jurisdiction field is required.");
            }
            else if (!AttJurisdictions.All.Contains(query.Jurisdiction, StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "jurisdiction", "The selected jurisdiction is invalid.");
            }

            AttExportRules.CheckPeriod(failures, query.From, query.To, query.Format);
        });
    }
}
