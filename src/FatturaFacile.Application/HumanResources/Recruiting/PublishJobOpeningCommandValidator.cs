// <copyright file="PublishJobOpeningCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Validates <see cref="PublishJobOpeningCommand"/>; the flag is checked when the body is read, so no further rule applies.</summary>
public sealed class PublishJobOpeningCommandValidator : AbstractValidator<PublishJobOpeningCommand>;
