// <copyright file="DeleteFamilyAllowanceRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Deletes a family allowance rate of the company (soft delete).</summary>
/// <param name="Id">The rate.</param>
public sealed record DeleteFamilyAllowanceRateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
