// <copyright file="ResolveDepositCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Validates <see cref="ResolveDepositCommand"/> (Laravel "ResolveDepositRequest").
/// </summary>
public sealed class ResolveDepositCommandValidator : AbstractValidator<ResolveDepositCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResolveDepositCommandValidator"/> class.
    /// </summary>
    public ResolveDepositCommandValidator()
    {
        this.Check((command, failures) => DepositResolutionRules.Check(failures, command.Resolution, command.Date, command.RefundMode, command.PaymentAccount, command.Notes));
    }
}
