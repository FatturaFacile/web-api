// <copyright file="ApproveLeaveRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Approves a pending request; approving an approved one changes nothing.</summary>
/// <param name="Id">The request.</param>
public sealed record ApproveLeaveRequestCommand(Guid Id) : ICommand<LeaveRequestDto>, ITransactionalRequest;
