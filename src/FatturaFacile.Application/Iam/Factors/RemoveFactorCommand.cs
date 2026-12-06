// <copyright file="RemoveFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Removes the e-mail or SMS factor. The user proves possession of any enrolled factor.
/// </summary>
/// <param name="Method">The channel to remove ("email" or "sms").</param>
/// <param name="Code">The authenticator app code.</param>
/// <param name="RecoveryCode">The recovery code.</param>
/// <param name="EmailCode">The e-mailed code.</param>
/// <param name="SmsCode">The SMS code.</param>
public sealed record RemoveFactorCommand(string Method, string? Code, string? RecoveryCode, string? EmailCode, string? SmsCode)
    : ICommand<FactorEnrolmentDto>, ITransactionalRequest;
