// <copyright file="DeleteLeaveAccrualPolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Deletes an accrual policy (soft delete); the accrual journal keeps its reference.</summary>
/// <param name="Id">The policy.</param>
public sealed record DeleteLeaveAccrualPolicyCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
