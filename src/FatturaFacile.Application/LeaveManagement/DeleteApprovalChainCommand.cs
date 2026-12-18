// <copyright file="DeleteApprovalChainCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Deletes an approval chain (soft delete); the requests in flight keep their steps.</summary>
/// <param name="Id">The chain.</param>
public sealed record DeleteApprovalChainCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
