// <copyright file="CancelProtocolEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Protocol;

/// <summary>Validates <see cref="CancelProtocolEntryCommand"/>.</summary>
public sealed class CancelProtocolEntryCommandValidator : AbstractValidator<CancelProtocolEntryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelProtocolEntryCommandValidator"/> class.</summary>
    public CancelProtocolEntryCommandValidator()
    {
        _ = RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
    }
}
