// <copyright file="CallTruckToDockCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FluentValidation;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Validates <see cref="CallTruckToDockCommand"/>.</summary>
public sealed class CallTruckToDockCommandValidator : AbstractValidator<CallTruckToDockCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CallTruckToDockCommandValidator"/> class.</summary>
    public CallTruckToDockCommandValidator()
    {
        _ = RuleFor(c => c.Channels).Must(channels => channels is null || channels.Count <= DockStatuses.Channels.Count).OverridePropertyName("channels");
        _ = RuleForEach(c => c.Channels).Must(DockStatuses.Channels.Contains).OverridePropertyName("channels");
    }
}
