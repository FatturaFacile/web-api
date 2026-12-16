// <copyright file="RevaluationAccountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>The accounts the unrealised differences are posted on.</summary>
/// <param name="UnrealizedGain">The account of the unrealised gains.</param>
/// <param name="UnrealizedLoss">The account of the unrealised losses.</param>
/// <param name="UnrealizedGainProvision">The account that holds the gains kept back.</param>
public sealed record RevaluationAccountsDto(Guid? UnrealizedGain, Guid? UnrealizedLoss, Guid? UnrealizedGainProvision);
