// <copyright file="DeletePayrollAbsenceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes an absence (soft delete).</summary>
/// <param name="Id">The absence.</param>
public sealed record DeletePayrollAbsenceCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
