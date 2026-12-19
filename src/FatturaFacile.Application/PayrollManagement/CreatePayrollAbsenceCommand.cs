// <copyright file="CreatePayrollAbsenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Records an absence of an employee.</summary>
public sealed record CreatePayrollAbsenceCommand : PayrollAbsenceFields, ICommand<PayrollAbsenceDto>, ITransactionalRequest;
