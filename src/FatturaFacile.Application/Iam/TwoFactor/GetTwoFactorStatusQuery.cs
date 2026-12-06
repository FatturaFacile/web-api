// <copyright file="GetTwoFactorStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.TwoFactor;

/// <summary>
/// Gets the second factor status of the signed-in user.
/// </summary>
public sealed record GetTwoFactorStatusQuery : IQuery<TwoFactorStatusDto>;
