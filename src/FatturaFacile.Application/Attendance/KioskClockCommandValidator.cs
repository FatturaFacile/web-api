// <copyright file="KioskClockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="KioskClockCommand"/>: a kiosk never sends the instant, the server time is used.</summary>
public sealed class KioskClockCommandValidator : AbstractValidator<KioskClockCommand>
{
    /// <summary>Initializes a new instance of the <see cref="KioskClockCommandValidator"/> class.</summary>
    public KioskClockCommandValidator()
    {
        this.Check<KioskClockCommand>((command, failures) => TerminalSwipeRules.Check(failures, string.Empty, command.Swipe, allowInstant: false));
    }
}
