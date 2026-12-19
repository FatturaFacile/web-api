// <copyright file="SyncSignatureTrustListsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ElectronicSignature;
using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="SyncSignatureTrustListsCommand"/>.</summary>
public sealed class SyncSignatureTrustListsCommandValidator : AbstractValidator<SyncSignatureTrustListsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SyncSignatureTrustListsCommandValidator"/> class.</summary>
    public SyncSignatureTrustListsCommandValidator()
    {
        _ = RuleFor(c => c.Source).Custom((source, context) =>
        {
            if (source is not null && !SignatureTrustSources.All.Contains(source, StringComparer.Ordinal))
            {
                context.AddFailure("source", "The selected source is invalid.");
            }
        });
    }
}
