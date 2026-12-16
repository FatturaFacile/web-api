// <copyright file="RecordPecReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>Validates <see cref="RecordPecReceiptCommand"/>.</summary>
public sealed class RecordPecReceiptCommandValidator : AbstractValidator<RecordPecReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordPecReceiptCommandValidator"/> class.</summary>
    public RecordPecReceiptCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "kind", command.Kind, Presence.Required, DebtCollectionLookups.ReceiptKinds);
            ContractRules.Text(failures, "message_id", command.MessageId, Presence.Optional, 255);
            ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, 2000);
        });
    }
}
