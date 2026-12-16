// <copyright file="GenerateWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="GenerateWorkOrderCommand"/>: the date is only checked by the reader of the body.</summary>
public sealed class GenerateWorkOrderCommandValidator : AbstractValidator<GenerateWorkOrderCommand>;
