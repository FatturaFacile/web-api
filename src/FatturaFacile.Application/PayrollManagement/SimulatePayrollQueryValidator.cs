// <copyright file="SimulatePayrollQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SimulatePayrollQuery"/>: the only field is optional, the type check of the request is all there is.</summary>
public sealed class SimulatePayrollQueryValidator : AbstractValidator<SimulatePayrollQuery>;
