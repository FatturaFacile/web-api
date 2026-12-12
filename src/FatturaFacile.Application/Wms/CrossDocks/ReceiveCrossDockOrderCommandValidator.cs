// <copyright file="ReceiveCrossDockOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.CrossDocks;

/// <summary>
/// Validates <see cref="ReceiveCrossDockOrderCommand"/>.
/// </summary>
public sealed class ReceiveCrossDockOrderCommandValidator : AbstractValidator<ReceiveCrossDockOrderCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReceiveCrossDockOrderCommandValidator"/> class.
    /// </summary>
    public ReceiveCrossDockOrderCommandValidator()
    {
        this.Check((command, failures) => CrossDockLookups.CheckQuantities(failures, command.Lines.Value ?? [], "quantity"));
    }
}
