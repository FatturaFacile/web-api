// <copyright file="SendFactorCodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Sends a fresh code of the e-mail or SMS factor to the signed-in user (resend during enrolment, or the code that
/// authorises removing a factor).
/// </summary>
/// <param name="Method">The channel ("email" or "sms").</param>
public sealed record SendFactorCodeCommand(string Method) : ICommand<FactorEnrolmentDto>;
