// <copyright file="AddAuditFindingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Quality;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Validates <see cref="AddAuditFindingCommand"/>.</summary>
public sealed class AddAuditFindingCommandValidator : AbstractValidator<AddAuditFindingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AddAuditFindingCommandValidator"/> class.</summary>
    /// <param name="references">The references of the quality records.</param>
    public AddAuditFindingCommandValidator(NonconformityReferences references)
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "classification", command.Classification, Presence.Required, QualityVocabulary.FindingClassifications);
            ContractRules.Text(failures, "description", command.Description, Presence.Required, 4000);
        });
        this.CheckLookups((command, failures, cancellationToken) => references.CheckOwnerAsync(failures, command.OwnerId.Value, cancellationToken));
    }
}
