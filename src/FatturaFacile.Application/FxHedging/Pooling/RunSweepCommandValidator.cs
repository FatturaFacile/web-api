// <copyright file="RunSweepCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// Validates <see cref="RunSweepCommand"/>. Both fields are optional; a value of the wrong type is reported by the reader of the request, so there is no
/// further rule to check.
/// </summary>
public sealed class RunSweepCommandValidator : AbstractValidator<RunSweepCommand>;
