// <copyright file="UpdatePayrollAbsenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Changes an absence; the values that are not sent stay as they are.</summary>
public sealed record UpdatePayrollAbsenceCommand : PayrollAbsenceFields, ICommand<PayrollAbsenceDto>, ITransactionalRequest
{
    /// <summary>Gets the absence.</summary>
    public Guid Id { get; init; }
}
