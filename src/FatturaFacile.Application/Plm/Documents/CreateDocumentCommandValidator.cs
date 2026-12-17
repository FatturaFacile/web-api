// <copyright file="CreateDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Plm.Documents;

/// <summary>Validates a new document.</summary>
public sealed partial class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateDocumentCommandValidator"/> class.</summary>
    /// <param name="items">The items.</param>
    /// <param name="revisions">The revisions.</param>
    public CreateDocumentCommandValidator(IRepository<ManufacturingItem> items, IRepository<ItemRevision> revisions)
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "mfg_item_id", command.MfgItemId, Presence.Required);
            ContractRules.Text(failures, "code", command.Code, Presence.Required, 60);
            if (command.Code.Value is { Length: > 0 } code && !CodePattern.IsMatch(code))
            {
                ContractRules.Add(failures, "code", "The code field format is invalid.");
            }

            ContractRules.Text(failures, "title", command.Title, Presence.Required, 190);
            ContractRules.OneOf(failures, "category", command.Category, Presence.Required, PlmVocabulary.DocumentCategories);
            ContractRules.Text(failures, "description", command.Description, Presence.Optional, 5000);
            ContractRules.Text(failures, "change_note", command.ChangeNote, Presence.Optional, 2000);
            DocumentUploadRules.Check(failures, command.File);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.MfgItemId.Value is { } itemId && !await items.AnyAsync(i => i.Id == itemId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "mfg_item_id");
            }

            if (command.RevisionId.Value is { } revisionId && !await revisions.AnyAsync(r => r.Id == revisionId, cancellationToken).ConfigureAwait(false))
            {
                MasterDataRules.Invalid(failures, "revision_id");
            }
        });
    }

    [GeneratedRegex("^[A-Za-z0-9._/-]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodePattern { get; }
}
