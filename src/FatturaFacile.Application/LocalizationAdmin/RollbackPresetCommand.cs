// <copyright file="RollbackPresetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Removes the texts a preset supplied.</summary>
/// <param name="Code">The preset.</param>
public sealed record RollbackPresetCommand(string Code) : IRequest<PresetRollbackDto>;
