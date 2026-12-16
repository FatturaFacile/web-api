// <copyright file="RecordTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Validates <see cref="RecordTransactionCommand"/> (Laravel "RecordTransactionRequest").</summary>
public sealed class RecordTransactionCommandValidator : AbstractValidator<RecordTransactionCommand>
{
    private const int NotesMaxLength = 255;

    /// <summary>Initializes a new instance of the <see cref="RecordTransactionCommandValidator"/> class.</summary>
    public RecordTransactionCommandValidator()
    {
        this.Check(Rules);
    }

    private static void Rules(RecordTransactionCommand body, ICollection<ValidationFailure> failures)
    {
        ContractRules.OneOf(failures, "transaction_type", body.TransactionType, Presence.Required, FxSecurityTransactionTypes.All);
        _ = ContractRules.Filled(failures, "trade_date", body.TradeDate, Presence.Required);
        var type = body.TransactionType.Value;
        var tradesQuantity = string.Equals(type, FxSecurityTransactionTypes.Buy, StringComparison.Ordinal) || string.Equals(type, FxSecurityTransactionTypes.Sell, StringComparison.Ordinal);
        var needsPrice = tradesQuantity || string.Equals(type, FxSecurityTransactionTypes.YearEndValuation, StringComparison.Ordinal);
        var isCoupon = string.Equals(type, FxSecurityTransactionTypes.CouponReceipt, StringComparison.Ordinal);
        Conditional(failures, "quantity", body.Quantity, tradesQuantity, type, min: 0m, minExclusive: true);
        Conditional(failures, "price", body.Price, needsPrice, type, min: 0m, minExclusive: false);
        Conditional(failures, "amount", body.Amount, isCoupon, type, min: 0m, minExclusive: true);
        ContractRules.Amount(failures, "fees", body.Fees, Presence.Optional, min: 0m, max: null);
        ContractRules.Amount(failures, "accrued_interest", body.AccruedInterest, Presence.Optional, min: 0m, max: null);
        ContractRules.Amount(failures, "withholding_tax", body.WithholdingTax, Presence.Optional, min: 0m, max: null);
        ContractRules.Text(failures, "notes", body.Notes, Presence.Optional, NotesMaxLength);
    }

    private static void Conditional(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, bool required, string? type, decimal min, bool minExclusive)
    {
        if (required && value.Value is null)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required when transaction type is {type}.");
            return;
        }

        ContractRules.Amount(failures, field, value, Presence.Optional, min, max: null, minExclusive);
    }
}
