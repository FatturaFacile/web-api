// <copyright file="UpsertOverridesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Saves company texts across locales in one transaction.</summary>
/// <param name="Overrides">The texts.</param>
/// <param name="AcknowledgeFiscalWarning">Accepts changing fiscal labels.</param>
public sealed record UpsertOverridesCommand(IReadOnlyList<OverrideItem>? Overrides, bool AcknowledgeFiscalWarning = false) : IRequest<OverrideSaveDto>;
