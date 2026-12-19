// <copyright file="CreatePayrollChildCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="CreatePayrollChildCommand"/>.</summary>
/// <param name="clock">The clock.</param>
public sealed class CreatePayrollChildCommandValidator(IDateTimeProvider clock) : PayrollEmployeeChildFieldsValidator<CreatePayrollChildCommand>(clock);
