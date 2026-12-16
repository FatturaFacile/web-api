// <copyright file="StartWorkOrderCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Validates <see cref="StartWorkOrderCommand"/>: the flag is only checked by the reader of the body.</summary>
public sealed class StartWorkOrderCommandValidator : AbstractValidator<StartWorkOrderCommand>;
