// <copyright file="ImportPain002CommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Validates <see cref="ImportPain002Command"/>: the report is required.
/// </summary>
public sealed class ImportPain002CommandValidator : AbstractValidator<ImportPain002Command>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ImportPain002CommandValidator"/> class.
    /// </summary>
    public ImportPain002CommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "xml", command.Xml, Presence.Required, int.MaxValue));
    }
}
