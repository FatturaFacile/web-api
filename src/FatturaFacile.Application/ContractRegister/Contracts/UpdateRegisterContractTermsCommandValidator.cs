// <copyright file="UpdateRegisterContractTermsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;

namespace FatturaFacile.Application.ContractRegister.Contracts;

/// <summary>
/// Validates <see cref="UpdateRegisterContractTermsCommand"/>: "auto_renew" and "alert_days_before" cannot be null when sent.
/// </summary>
public sealed class UpdateRegisterContractTermsCommandValidator : RegisterContractTermsValidator<UpdateRegisterContractTermsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateRegisterContractTermsCommandValidator"/> class.
    /// </summary>
    public UpdateRegisterContractTermsCommandValidator()
        : base(Presence.RequiredWhenSent)
    {
    }
}
