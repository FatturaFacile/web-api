// <copyright file="ConsumeRetainerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>Validates <see cref="ConsumeRetainerCommand"/>: the date is the only field and its type is checked when the body is read.</summary>
public sealed class ConsumeRetainerCommandValidator : AbstractValidator<ConsumeRetainerCommand>;
