// <copyright file="DecideGoodsReceiptToleranceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// Validates <see cref="DecideGoodsReceiptToleranceCommand"/>: the notes are required, 3 to 2000 characters.
/// </summary>
public sealed class DecideGoodsReceiptToleranceCommandValidator : AbstractValidator<DecideGoodsReceiptToleranceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DecideGoodsReceiptToleranceCommandValidator"/> class.
    /// </summary>
    public DecideGoodsReceiptToleranceCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            ContractRules.Text(failures, "notes", command.Notes, Presence.Required, GoodsReceivingReceipt.NotesMaxLength);
            var notes = command.Notes.Value;
            if (failures.Count == 0 && notes!.Trim().Length < DecideGoodsReceiptToleranceCommand.NotesMinLength)
            {
                ContractRules.Add(failures, "notes", string.Create(CultureInfo.InvariantCulture, $"The notes field must be at least {DecideGoodsReceiptToleranceCommand.NotesMinLength} characters."));
            }

            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }
}
