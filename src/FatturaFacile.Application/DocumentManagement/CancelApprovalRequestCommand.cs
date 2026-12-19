// <copyright file="CancelApprovalRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Cancels a pending approval request (the requester, owners and administrators).</summary>
/// <param name="Id">The request.</param>
public sealed record CancelApprovalRequestCommand(Guid Id) : ICommand<DmsApprovalRequestDto>, ITransactionalRequest;
