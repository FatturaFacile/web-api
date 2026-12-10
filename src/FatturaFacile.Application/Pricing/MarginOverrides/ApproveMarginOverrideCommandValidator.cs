// <copyright file="ApproveMarginOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Pricing;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Validates <see cref="ApproveMarginOverrideCommand"/> (Laravel "MarginApprovalRequest").
/// </summary>
public sealed class ApproveMarginOverrideCommandValidator : AbstractValidator<ApproveMarginOverrideCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ApproveMarginOverrideCommandValidator"/> class.
    /// </summary>
    public ApproveMarginOverrideCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.OneOf(failures, "document_type", command.DocumentType, Presence.Required, MarginDocumentTypes.All);
            _ = ContractRules.Filled(failures, "document_id", command.DocumentId, Presence.Required);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, MarginOverrideApproval.NotesMaxLength);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
