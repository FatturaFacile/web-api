// <copyright file="CaptureLeadCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Leads;

/// <summary>
/// Validates <see cref="CaptureLeadCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class CaptureLeadCommandValidator : AbstractValidator<CaptureLeadCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CaptureLeadCommandValidator"/> class.
    /// </summary>
    public CaptureLeadCommandValidator()
    {
        this.OptionalText(c => c.LeadCode.Value, "lead_code", 40);
        this.OptionalText(c => c.SourceChannel.Value, "source_channel", 64);
        this.RequiredText(c => c.FullName.Value, "full_name", 160);
        this.OptionalText(c => c.CompanyName.Value, "company_name", 180);
        this.OptionalEmail(c => c.Email.Value, "email", 180);
        this.OptionalText(c => c.Phone.Value, "phone", 48);
        this.OptionalExactText(c => c.Country.Value, "country", 2);
        this.OptionalText(c => c.FiscalIdentifier.Value, "fiscal_identifier", 40);
        this.OptionalInteger(c => c.DemographicScore.Value, "demographic_score", min: 0, max: 100);
        this.OptionalInteger(c => c.BehavioralScore.Value, "behavioral_score", min: 0, max: 100);
        this.OptionalInteger(c => c.FirmographicScore.Value, "firmographic_score", min: 0, max: 100);
        this.OptionalChoice(c => c.LifecycleStage.Value, "lifecycle_stage", LeadLifecycleStages.Values);
        this.OptionalText(c => c.AssignedRepName.Value, "assigned_rep_name", 120);
        this.OptionalText(c => c.AssignedTerritory.Value, "assigned_territory", 80);
    }
}
