// <copyright file="HoldMeetingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="HoldMeetingCommand"/>.</summary>
public sealed class HoldMeetingCommandValidator : AbstractValidator<HoldMeetingCommand>
{
    private static readonly string[] Calls = ["first", "second"];

    /// <summary>Initializes a new instance of the <see cref="HoldMeetingCommandValidator"/> class.</summary>
    public HoldMeetingCommandValidator()
    {
        _ = RuleFor(x => x.Call).Must(v => Calls.Contains(v, StringComparer.Ordinal)).OverridePropertyName("call");
    }
}
