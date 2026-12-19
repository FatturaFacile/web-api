// <copyright file="UpdatePayrollChildCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="UpdatePayrollChildCommand"/>.</summary>
/// <param name="clock">The clock.</param>
public sealed class UpdatePayrollChildCommandValidator(IDateTimeProvider clock) : PayrollEmployeeChildFieldsValidator<UpdatePayrollChildCommand>(clock);
