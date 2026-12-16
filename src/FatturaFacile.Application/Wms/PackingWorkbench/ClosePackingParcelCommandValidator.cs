// <copyright file="ClosePackingParcelCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="ClosePackingParcelCommand"/>.</summary>
public sealed class ClosePackingParcelCommandValidator : AbstractValidator<ClosePackingParcelCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ClosePackingParcelCommandValidator"/> class.</summary>
    public ClosePackingParcelCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "label_format", command.LabelFormat, Presence.Optional, PackingWorkbenchRules.ClosureFormats));
    }
}
