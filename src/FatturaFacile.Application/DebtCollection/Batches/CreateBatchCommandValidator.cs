// <copyright file="CreateBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Validates <see cref="CreateBatchCommand"/>.</summary>
public sealed class CreateBatchCommandValidator : AbstractValidator<CreateBatchCommand>
{
    private const int MaxNotices = 1000;

    /// <summary>Initializes a new instance of the <see cref="CreateBatchCommandValidator"/> class.</summary>
    public CreateBatchCommandValidator()
    {
        this.Check((command, failures) =>
        {
            if (DebtFilterRules.Listed(failures, "notice_ids", command.NoticeIds))
            {
                if (command.NoticeIds.Value!.Count == 0)
                {
                    ContractRules.Add(failures, "notice_ids", "The notice ids field must have at least 1 items.");
                }
                else if (command.NoticeIds.Value.Count > MaxNotices)
                {
                    ContractRules.Add(failures, "notice_ids", "The notice ids field must not have more than 1000 items.");
                }
            }

            ClmValidation.Uuids(failures, "notice_ids", command.NoticeIds);
            ContractRules.OneOf(failures, "channel", command.Channel, Presence.Required, DunningChannels.All);
        });
    }
}
