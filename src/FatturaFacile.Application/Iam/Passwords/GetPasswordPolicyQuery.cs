// <copyright file="GetPasswordPolicyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Passwords;

/// <summary>
/// Gets the password rules that apply to the signed-in user: those of the active tenant.
/// </summary>
public sealed record GetPasswordPolicyQuery : IQuery<PasswordPolicyDto>;
