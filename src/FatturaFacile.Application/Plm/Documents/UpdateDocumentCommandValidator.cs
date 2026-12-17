// <copyright file="UpdateDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Plm;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Validates a change of a document.</summary>
public sealed class UpdateDocumentCommandValidator : AbstractValidator<UpdateDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateDocumentCommandValidator"/> class.</summary>
    public UpdateDocumentCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.Text(failures, "title", command.Title, Presence.RequiredWhenSent, 190);
            if (command.Category.HasValue)
            {
                ContractRules.OneOf(failures, "category", command.Category, Presence.RequiredWhenSent, PlmVocabulary.DocumentCategories);
            }

            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            foreach (var field in command.Prohibited)
            {
                MasterDataRules.Prohibited(failures, field, sent: true);
            }
        });
    }
}
