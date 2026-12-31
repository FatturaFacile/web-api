// <copyright file="DispatchApprovalCardsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Sends the cards of the waiting approvals of the active company and closes the ones that no longer wait (background run).</summary>
public sealed record DispatchApprovalCardsCommand : IRequest<int>;
