// <copyright file="AllocateCrossDockOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Validates <see cref="AllocateCrossDockOrderCommand"/>.
/// </summary>
public sealed class AllocateCrossDockOrderCommandValidator : AbstractValidator<AllocateCrossDockOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AllocateCrossDockOrderCommandValidator"/> class.
    /// </summary>
    public AllocateCrossDockOrderCommandValidator()
    {
        this.Check((command, failures) =>
        {
            var lines = command.Lines.Value ?? [];
            if (lines.Count == 0)
            {
                ContractRules.Add(failures, "lines", "The lines field is required.");
            }

            CrossDockLookups.CheckQuantities(failures, lines, "outbound_quantity");
        });
    }
}
