// <copyright file="BeginFactorEnrolmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// Starts the enrolment of the e-mail or SMS factor: a code is sent and must be confirmed.
/// </summary>
/// <param name="Method">The channel ("email" or "sms").</param>
/// <param name="CurrentPassword">The current password of the signed-in user.</param>
/// <param name="Phone">The phone number in international format (SMS only).</param>
public sealed record BeginFactorEnrolmentCommand(string Method, string? CurrentPassword, string? Phone)
    : ICommand<FactorEnrolmentDto>, ITransactionalRequest;
