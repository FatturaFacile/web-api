// <copyright file="GetDeliveryNoteAdrCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FluentValidation;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Validates the language of an ADR summary.</summary>
public sealed class GetDeliveryNoteAdrCommandValidator : AbstractValidator<GetDeliveryNoteAdrCommand>
{
    /// <summary>Initializes a new instance of the <see cref="GetDeliveryNoteAdrCommandValidator"/> class.</summary>
    public GetDeliveryNoteAdrCommandValidator()
    {
        _ = RuleFor(q => q.Language).Must(l => l is null || AdrValues.Languages.Contains(l, StringComparer.Ordinal))
            .OverridePropertyName("language").WithMessage("The selected language is invalid.");
    }
}
