// <copyright file="RunQuarantineCheckCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Validates <see cref="RunQuarantineCheckCommand"/>: the day is a date (checked when the body is read), so no other rule applies.
/// </summary>
public sealed class RunQuarantineCheckCommandValidator : AbstractValidator<RunQuarantineCheckCommand>;
