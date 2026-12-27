// <copyright file="ApplyPresetBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The options of applying a terminology preset.</summary>
/// <param name="OverwriteManualOverrides">Replaces texts written by hand.</param>
public sealed record ApplyPresetBody(bool OverwriteManualOverrides = false);
