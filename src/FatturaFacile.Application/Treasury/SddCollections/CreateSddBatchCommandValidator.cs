// <copyright file="CreateSddBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Treasury;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>The rules of a new batch.</summary>
public sealed class CreateSddBatchCommandValidator : AbstractValidator<CreateSddBatchCommand>
{
    private const int MaxDebits = 5000;
    private const int CucLength = 8;

    /// <summary>Initializes a new instance of the <see cref="CreateSddBatchCommandValidator"/> class.</summary>
    public CreateSddBatchCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "bank_account_id", command.BankAccountId, Presence.Required);
            ContractRules.OneOf(failures, "scheme", command.Scheme, Presence.Required, SddSchemes.All);
            _ = ContractRules.Filled(failures, "collection_date", command.CollectionDate, Presence.Required);
            ContractRules.Text(failures, "creditor_identifier", command.CreditorIdentifier, Presence.Optional, 35);
            if (command.CbiCuc.Value is { } cuc && (cuc.Length != CucLength || !cuc.All(char.IsAsciiLetterOrDigit)))
            {
                ContractRules.Add(failures, "cbi_cuc", "The cbi cuc field must be 8 letters or digits.");
            }

            var ids = command.ReceivableItemIds.Value;
            if (ids is null || ids.Count == 0 || ids.Count > MaxDebits)
            {
                ContractRules.Add(failures, "receivable_item_ids", "The receivable item ids field must contain between 1 and 5000 items.");
                return;
            }

            var seen = new HashSet<Guid>();
            for (var index = 0; index < ids.Count; index++)
            {
                if (!Guid.TryParse(ids[index], out var id) || !seen.Add(id))
                {
                    var field = string.Create(CultureInfo.InvariantCulture, $"receivable_item_ids.{index}");
                    ContractRules.Add(failures, field, "The receivable item ids must be distinct identifiers.");
                }
            }
        });
    }
}
