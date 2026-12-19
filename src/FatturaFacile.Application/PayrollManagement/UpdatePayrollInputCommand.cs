// <copyright file="UpdatePayrollInputCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Changes a variable payroll input.</summary>
public sealed record UpdatePayrollInputCommand : PayrollInputFields, ICommand<PayrollInputDto>, ITransactionalRequest
{
    /// <summary>Gets the input.</summary>
    public Guid Id { get; init; }
}
