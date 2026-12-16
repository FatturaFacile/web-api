// <copyright file="RetryBatchCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.DebtCollection;
using FluentValidation;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Validates <see cref="RetryBatchCommand"/>.</summary>
public sealed class RetryBatchCommandValidator : AbstractValidator<RetryBatchCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RetryBatchCommandValidator"/> class.</summary>
    public RetryBatchCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "channel", command.Channel, Presence.Optional, DunningChannels.All));
    }
}
