// <copyright file="ConfirmFactorEnrolmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Confirms the e-mail or SMS factor with the code that was sent.
/// </summary>
/// <param name="Method">The channel ("email" or "sms").</param>
/// <param name="Code">The code.</param>
public sealed record ConfirmFactorEnrolmentCommand(string Method, string? Code) : ICommand<FactorEnrolmentDto>, ITransactionalRequest;
