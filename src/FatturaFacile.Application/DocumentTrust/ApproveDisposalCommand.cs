// <copyright file="ApproveDisposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Approves a pending disposal proposal (owners and administrators, never the person who proposed it).</summary>
/// <param name="Id">The proposal.</param>
/// <param name="Note">The note of who approves, at most 500 characters.</param>
public sealed record ApproveDisposalCommand(Guid Id, string? Note) : ICommand<DisposalProposalDto>, ITransactionalRequest;
