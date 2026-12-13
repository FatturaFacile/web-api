// <copyright file="GetManifestDocumentQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Wms.Common;
using FluentValidation;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Validates <see cref="GetManifestDocumentQuery"/>.
/// </summary>
public sealed class GetManifestDocumentQueryValidator : AbstractValidator<GetManifestDocumentQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetManifestDocumentQueryValidator"/> class.</summary>
    public GetManifestDocumentQueryValidator()
    {
        this.Check((query, failures) => WmsRules.ChoiceFilter(failures, "format", query.Format, ["html", "pdf"]));
    }
}
