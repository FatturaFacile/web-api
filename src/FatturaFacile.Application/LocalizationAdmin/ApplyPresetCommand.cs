// <copyright file="ApplyPresetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Applies a terminology preset to the company.</summary>
/// <param name="Code">The preset.</param>
/// <param name="OverwriteManualOverrides">Replaces texts written by hand.</param>
public sealed record ApplyPresetCommand(string Code, bool OverwriteManualOverrides) : IRequest<PresetApplyDto>;
