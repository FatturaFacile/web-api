// <copyright file="SwissdecCheckDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>One check of the readiness of the salary declaration.</summary>
/// <param name="Code">The code of the check.</param>
/// <param name="Passed">Whether the check passed.</param>
/// <param name="Message">What the check looked at.</param>
public sealed record SwissdecCheckDto(string Code, bool Passed, string Message);
