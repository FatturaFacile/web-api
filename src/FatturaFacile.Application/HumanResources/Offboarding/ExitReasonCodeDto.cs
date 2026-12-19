// <copyright file="ExitReasonCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>A reason for leaving.</summary>
/// <param name="Code">The code.</param>
/// <param name="Voluntary">Whether the employee chose to leave.</param>
public sealed record ExitReasonCodeDto(string Code, bool Voluntary);
