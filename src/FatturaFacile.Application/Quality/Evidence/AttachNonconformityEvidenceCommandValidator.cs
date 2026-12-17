// <copyright file="AttachNonconformityEvidenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Validates <see cref="AttachNonconformityEvidenceCommand"/>.</summary>
public sealed class AttachNonconformityEvidenceCommandValidator : AbstractValidator<AttachNonconformityEvidenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachNonconformityEvidenceCommandValidator"/> class.</summary>
    public AttachNonconformityEvidenceCommandValidator()
    {
        this.Check((command, failures) => EvidenceRules.Check(failures, command.File, command.Caption));
    }
}
