// <copyright file="RecordAmendmentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Validates <see cref="RecordAmendmentCommand"/>.</summary>
public sealed class RecordAmendmentCommandValidator : AbstractValidator<RecordAmendmentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordAmendmentCommandValidator"/> class.</summary>
    public RecordAmendmentCommandValidator()
    {
        this.Check<RecordAmendmentCommand>((command, failures) => AmendmentValidation.Check(failures, command));
    }
}
