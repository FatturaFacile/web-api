// <copyright file="FindTrustedSignInQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Iam.Challenge;

/// <summary>
/// Finds the account a password login may sign in without its second factor, because the device is trusted.
/// </summary>
/// <param name="Email">The email address.</param>
/// <param name="Password">The password.</param>
/// <param name="TrustedDeviceToken">The token of the trusted device.</param>
public sealed record FindTrustedSignInQuery(string Email, string Password, string TrustedDeviceToken) : IRequest<Guid?>;
