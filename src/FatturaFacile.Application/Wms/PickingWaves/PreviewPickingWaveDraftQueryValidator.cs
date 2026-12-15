// <copyright file="PreviewPickingWaveDraftQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Validates <see cref="PreviewPickingWaveDraftQuery"/>.</summary>
public sealed class PreviewPickingWaveDraftQueryValidator : AbstractValidator<PreviewPickingWaveDraftQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewPickingWaveDraftQueryValidator"/> class.</summary>
    /// <param name="rules">The filter checks.</param>
    public PreviewPickingWaveDraftQueryValidator(PickingWaveFilterRules rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        this.CheckLookups((query, failures, cancellationToken) => rules.CheckAsync(failures, query.Filters, cancellationToken));
    }
}
