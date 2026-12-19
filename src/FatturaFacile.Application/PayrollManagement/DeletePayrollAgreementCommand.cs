// <copyright file="DeletePayrollAgreementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes a collective agreement with its levels (soft delete).</summary>
/// <param name="Id">The agreement.</param>
public sealed record DeletePayrollAgreementCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
