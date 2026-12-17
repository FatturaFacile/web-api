// <copyright file="UpdateQmcNcrDetailsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Validates <see cref="UpdateQmcNcrDetailsCommand"/>.</summary>
public sealed class UpdateQmcNcrDetailsCommandValidator : AbstractValidator<UpdateQmcNcrDetailsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateQmcNcrDetailsCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public UpdateQmcNcrDetailsCommandValidator(NcrValidation rules)
    {
        this.Check((command, failures) => NcrValidation.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckReferencesAsync(failures, command.OwnerId, command.ProductId, cancellationToken));
    }
}
