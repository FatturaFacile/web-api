// <copyright file="ResetOverridesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Resets company texts to the system texts.</summary>
/// <param name="Keys">The keys.</param>
/// <param name="LocaleCodes">The locales, all when omitted.</param>
/// <param name="ModuleScope">A whole module.</param>
/// <param name="All">Every company text.</param>
public sealed record ResetOverridesCommand(IReadOnlyList<string>? Keys = null, IReadOnlyList<string>? LocaleCodes = null, string? ModuleScope = null, bool All = false) : IRequest<OverrideResetDto>;
