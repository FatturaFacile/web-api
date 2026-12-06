// <copyright file="CreateAlertCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Validates <see cref="CreateAlertCommand"/>: the title is required.
/// </summary>
public sealed class CreateAlertCommandValidator() : AlertFieldsValidator<CreateAlertCommand>(titleRequired: true);
