// <copyright file="CrmSubscriptionCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Intake;

/// <summary>The subscription check of an advertising platform.</summary>
/// <param name="Mode">The mode.</param>
/// <param name="Challenge">The value to echo.</param>
/// <param name="Token">The verification token.</param>
public sealed record CrmSubscriptionCheck(string? Mode, string? Challenge, string? Token);
