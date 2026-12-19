// <copyright file="DeletePolicyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Deletes a leave entitlement policy; the ledgers accrued by it keep their balances.</summary>
/// <param name="Id">The policy.</param>
public sealed record DeletePolicyCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
