// <copyright file="RejectDisposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Rejects a pending disposal proposal (owners and administrators).</summary>
/// <param name="Id">The proposal.</param>
/// <param name="Note">The note of who rejects, at most 500 characters.</param>
public sealed record RejectDisposalCommand(Guid Id, string? Note) : ICommand<DisposalProposalDto>, ITransactionalRequest;
