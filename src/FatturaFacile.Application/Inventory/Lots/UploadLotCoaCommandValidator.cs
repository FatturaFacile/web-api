// <copyright file="UploadLotCoaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="UploadLotCoaCommand"/> (the legacy "UploadLotCoaRequest").
/// </summary>
public sealed class UploadLotCoaCommandValidator : AbstractValidator<UploadLotCoaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UploadLotCoaCommandValidator"/> class.
    /// </summary>
    public UploadLotCoaCommandValidator()
    {
        _ = RuleFor(c => c.File).Custom((file, context) => LotCoaUploadRules.Check(context, "file", file));
        this.MaxLength(c => c.CoaReference.Value, "coa_reference", 150);
        this.MaxLength(c => c.CertificationScheme.Value, "certification_scheme", 100);
    }
}
