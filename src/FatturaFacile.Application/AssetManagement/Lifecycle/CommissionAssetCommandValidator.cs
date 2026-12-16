// <copyright file="CommissionAssetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Validates <see cref="CommissionAssetCommand"/> (Laravel "CommissionAssetRequest"): the only field is an optional date, checked when the body is read.</summary>
public sealed class CommissionAssetCommandValidator : AbstractValidator<CommissionAssetCommand>;
