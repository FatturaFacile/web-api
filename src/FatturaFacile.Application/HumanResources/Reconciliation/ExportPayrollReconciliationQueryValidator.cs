// <copyright file="ExportPayrollReconciliationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Validates <see cref="ExportPayrollReconciliationQuery"/>.</summary>
public sealed class ExportPayrollReconciliationQueryValidator : AbstractValidator<ExportPayrollReconciliationQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportPayrollReconciliationQueryValidator"/> class.</summary>
    public ExportPayrollReconciliationQueryValidator()
    {
        this.Check<ExportPayrollReconciliationQuery>((query, failures) =>
        {
            TimeRulesValidation.Period(failures, query.Year, query.Month);
            ContractRules.OneOf(failures, "format", new Optional<string?>(query.Format), Presence.Required, ReconciliationFormats.All);
            ContractRules.OneOf(failures, "jurisdiction", new Optional<string?>(query.Jurisdiction), Presence.Optional, ReconciliationFormats.Jurisdictions);
        });
    }
}
