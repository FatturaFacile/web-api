// <copyright file="VerifyEmailCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Verification;

/// <summary>
/// Verifies an e-mail address with the token of the verification link.
/// </summary>
/// <param name="Token">The opaque token of the link.</param>
public sealed record VerifyEmailCommand(string? Token) : ICommand<bool>, ITransactionalRequest;
