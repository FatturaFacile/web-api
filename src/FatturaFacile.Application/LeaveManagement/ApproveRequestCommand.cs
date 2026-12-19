// <copyright file="ApproveRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Approves a pending request: a request with an approval chain is decided at the open step (the user must be its approver or a
/// substitute), a request without one is approved by a user who decides leave requests. An approved request stays approved.
/// </summary>
/// <param name="Id">The request.</param>
public sealed record ApproveRequestCommand(Guid Id) : ICommand<LmRequestDto>, ITransactionalRequest;
