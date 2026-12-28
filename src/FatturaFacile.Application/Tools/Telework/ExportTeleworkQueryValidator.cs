// <copyright file="ExportTeleworkQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Telework;

/// <summary>Validates <see cref="ExportTeleworkQuery"/>.</summary>
public sealed class ExportTeleworkQueryValidator : TeleworkInputValidator<ExportTeleworkQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportTeleworkQueryValidator"/> class.</summary>
    public ExportTeleworkQueryValidator()
        : base(q => q.Input)
    {
    }
}
