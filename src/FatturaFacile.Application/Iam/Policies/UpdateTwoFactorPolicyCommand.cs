// <copyright file="UpdateTwoFactorPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Requires, or stops requiring, a second factor from every member of the active tenant.
/// </summary>
/// <param name="RequireTwoFactor">Whether a second factor is required.</param>
public sealed record UpdateTwoFactorPolicyCommand(bool? RequireTwoFactor) : ICommand<TwoFactorPolicyDto>, ITransactionalRequest;
