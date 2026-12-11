// <copyright file="RenderBarcodeLabelQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Validates <see cref="RenderBarcodeLabelQuery"/>.
/// </summary>
public sealed class RenderBarcodeLabelQueryValidator : AbstractValidator<RenderBarcodeLabelQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RenderBarcodeLabelQueryValidator"/> class.
    /// </summary>
    public RenderBarcodeLabelQueryValidator()
    {
        this.Required(q => q.Target.Value, "target");
        this.OneOf(q => q.Target.Value, "target", RenderBarcodeLabelQueryHandler.Targets);
        this.Required(q => q.Id.Value, "id");
        this.Required(q => q.Symbology.Value, "symbology");
        this.OneOf(q => q.Symbology.Value, "symbology", RenderBarcodeLabelQueryHandler.Symbologies);
        this.OneOf(q => q.Format.Value, "format", RenderBarcodeLabelQueryHandler.Formats);
    }
}
