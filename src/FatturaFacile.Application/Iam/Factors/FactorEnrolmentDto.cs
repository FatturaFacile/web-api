// <copyright file="FactorEnrolmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Factors;

/// <summary>
/// The state of a code-channel second factor after an enrolment step.
/// </summary>
/// <param name="Method">The method ("email" or "sms").</param>
/// <param name="Enabled">Whether the factor is confirmed.</param>
/// <param name="Pending">Whether a code was sent and awaits confirmation.</param>
/// <param name="Destination">The masked destination of the codes.</param>
public sealed record FactorEnrolmentDto(string Method, bool Enabled, bool Pending, string? Destination);
