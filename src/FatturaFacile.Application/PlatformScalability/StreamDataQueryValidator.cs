// <copyright file="StreamDataQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Validates a stream request.</summary>
public sealed class StreamDataQueryValidator : AbstractValidator<StreamDataQuery>
{
    /// <summary>Initializes a new instance of the <see cref="StreamDataQueryValidator"/> class.</summary>
    public StreamDataQueryValidator()
    {
        _ = RuleFor(q => q.Format).Must(v => v is null || PlatformRowWriter.Formats.Contains(v, StringComparer.Ordinal)).WithMessage("The format is not supported.");
        _ = RuleFor(q => q.Filter).SetValidator(new DataFilterValidator());
    }
}
