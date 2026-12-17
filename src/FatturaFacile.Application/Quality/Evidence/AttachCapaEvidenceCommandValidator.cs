// <copyright file="AttachCapaEvidenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Validates <see cref="AttachCapaEvidenceCommand"/>.</summary>
public sealed class AttachCapaEvidenceCommandValidator : AbstractValidator<AttachCapaEvidenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AttachCapaEvidenceCommandValidator"/> class.</summary>
    public AttachCapaEvidenceCommandValidator()
    {
        this.Check((command, failures) => EvidenceRules.Check(failures, command.File, command.Caption));
    }
}
