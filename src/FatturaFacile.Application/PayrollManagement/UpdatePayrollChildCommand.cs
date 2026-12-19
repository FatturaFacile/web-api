// <copyright file="UpdatePayrollChildCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Changes the child of an employee; the values that are not sent stay as they are.</summary>
public sealed record UpdatePayrollChildCommand : PayrollEmployeeChildFields, ICommand<PayrollEmployeeChildDto>, ITransactionalRequest
{
    /// <summary>Gets the child.</summary>
    public Guid Id { get; init; }
}
