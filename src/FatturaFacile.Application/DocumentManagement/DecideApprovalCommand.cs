// <copyright file="DecideApprovalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Approves or rejects the step of an approval request that waits for a decision.</summary>
/// <param name="Id">The request.</param>
/// <param name="Approve">True to approve the step, false to reject the request.</param>
/// <param name="Comment">The comment; required to reject.</param>
public sealed record DecideApprovalCommand(Guid Id, bool Approve, string? Comment) : ICommand<DmsApprovalRequestDto>, ITransactionalRequest;
