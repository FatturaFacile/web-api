// <copyright file="CompletePrivacyRequestCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;
using FluentValidation;

namespace FatturaFacile.Application.Privacy.Compliance.Requests;

/// <summary>
/// Validates <see cref="CompletePrivacyRequestCommand"/>.
/// </summary>
public sealed class CompletePrivacyRequestCommandValidator : AbstractValidator<CompletePrivacyRequestCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CompletePrivacyRequestCommandValidator"/> class.
    /// </summary>
    public CompletePrivacyRequestCommandValidator()
    {
        _ = RuleFor(c => c.ResponseSummary).OptionalText("response_summary", PrivacyDataSubjectRequest.ResponseMaxLength);
    }
}
