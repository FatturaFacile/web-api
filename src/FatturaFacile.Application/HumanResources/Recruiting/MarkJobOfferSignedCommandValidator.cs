// <copyright file="MarkJobOfferSignedCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="MarkJobOfferSignedCommand"/>; the date is checked when the body is read, so no further rule applies.</summary>
public sealed class MarkJobOfferSignedCommandValidator : AbstractValidator<MarkJobOfferSignedCommand>;
