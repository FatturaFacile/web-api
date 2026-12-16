// <copyright file="ClosePackingSessionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PackingWorkbench;

/// <summary>Validates <see cref="ClosePackingSessionCommand"/>.</summary>
public sealed class ClosePackingSessionCommandValidator : AbstractValidator<ClosePackingSessionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ClosePackingSessionCommandValidator"/> class.</summary>
    public ClosePackingSessionCommandValidator()
    {
        this.Check((command, failures) => ContractRules.OneOf(failures, "label_format", command.LabelFormat, Presence.Optional, PackingWorkbenchRules.ClosureFormats));
    }
}
