// <copyright file="UpdateAlertCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Validates <see cref="UpdateAlertCommand"/>: every field is optional.
/// </summary>
public sealed class UpdateAlertCommandValidator() : AlertFieldsValidator<UpdateAlertCommand>(titleRequired: false);
