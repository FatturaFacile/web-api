// <copyright file="ProcessUnpaidReturnsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FluentValidation;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Validates <see cref="ProcessUnpaidReturnsCommand"/>.</summary>
public sealed class ProcessUnpaidReturnsCommandValidator : AbstractValidator<ProcessUnpaidReturnsCommand>
{
    private const int MaxEntries = 200;

    /// <summary>Initializes a new instance of the <see cref="ProcessUnpaidReturnsCommandValidator"/> class.</summary>
    public ProcessUnpaidReturnsCommandValidator()
    {
        _ = RuleFor(c => c.Format).Must(f => f.IsAnyOf("cbi", "lsv", "camt054", "pain002")).When(c => c.Content is not null)
            .WithMessage("The selected format is invalid.").OverridePropertyName("format");
        _ = RuleFor(c => c.Content).Must((command, content) => content is not null || command.Entries.Count > 0)
            .WithMessage("The file field is required when entries is not present.").OverridePropertyName("file");
        _ = RuleFor(c => c.Entries).Must(e => e.Count <= MaxEntries).WithMessage("The entries field must not have more than 200 items.").OverridePropertyName("entries");
        _ = RuleFor(c => c.Entries).Must(e => e.All(x => x.ItemId is not null || !string.IsNullOrEmpty(x.EndToEndId)))
            .WithMessage("Each entry needs an item id or an end to end id.").OverridePropertyName("entries");
        _ = RuleFor(c => c.Entries).Must(e => e.All(x => x.ReasonCode is { Length: > 0 and <= 10 }))
            .WithMessage("Each entry needs a reason code of at most 10 characters.").OverridePropertyName("entries");
        _ = RuleFor(c => c.Entries).Must(e => e.All(x => x.ReasonSource?.IsAnyOf("ISO", "CBI", "LSV") != false))
            .WithMessage("The selected reason source is invalid.").OverridePropertyName("entries");
        _ = RuleFor(c => c.Entries).Must(e => e.All(x => x.RTransaction?.IsAnyOf("REJECT", "RETURN", "REFUND", "REVERSAL", "REVOCATION") != false))
            .WithMessage("The selected r transaction is invalid.").OverridePropertyName("entries");
        _ = RuleFor(c => c.Entries).Must(e => e.All(x => x.BankCharges is null or >= 0m && x.PenaltyRebill is null or >= 0m))
            .WithMessage("The charges must not be negative.").OverridePropertyName("entries");
        _ = RuleFor(c => c.DefaultBankCharges).GreaterThanOrEqualTo(0m).OverridePropertyName("default_bank_charges");
        _ = RuleFor(c => c.DefaultPenaltyRebill).GreaterThanOrEqualTo(0m).OverridePropertyName("default_penalty_rebill");
    }
}
