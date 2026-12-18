// <copyright file="SplitPayslipsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Validates <see cref="SplitPayslipsCommand"/>.</summary>
public sealed class SplitPayslipsCommandValidator : AbstractValidator<SplitPayslipsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SplitPayslipsCommandValidator"/> class.</summary>
    /// <param name="companies">The legal entities.</param>
    public SplitPayslipsCommandValidator(IRepository<Company> companies)
    {
        ArgumentNullException.ThrowIfNull(companies);
        this.Check<SplitPayslipsCommand>((command, failures) =>
        {
            if (command.File is not { } file || file.Content.IsEmpty)
            {
                ContractRules.Add(failures, "file", "The file field is required.");
            }
            else if (file.Content.Length > DocumentFileRules.MaxKilobytes * 1024)
            {
                ContractRules.Add(failures, "file", $"The file field must not be greater than {DocumentFileRules.MaxKilobytes} kilobytes.");
            }
            else if (!string.Equals(DocumentFileRules.ContentTypeOf(file), "application/pdf", StringComparison.Ordinal))
            {
                ContractRules.Add(failures, "file", "The file field must be a PDF document.");
            }

            ContractRules.Text(failures, "document_type", command.DocumentType, Presence.Optional, 48);
            if (command.PeriodYear.Or(fallback: null) is < 2000 or > 2100)
            {
                ContractRules.Add(failures, "period_year", "The period year field must be between 2000 and 2100.");
            }

            if (command.PeriodMonth.Or(fallback: null) is < 1 or > 12)
            {
                ContractRules.Add(failures, "period_month", "The period month field must be between 1 and 12.");
            }
        });
        this.CheckLookups<SplitPayslipsCommand>(async (command, failures, cancellationToken) =>
        {
            if (command.LegalEntityId.Or(fallback: null) is { } entity && !await companies.AnyAsync(x => x.Id == entity, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "legal_entity_id", "The selected legal entity id is invalid.");
            }
        });
    }
}
