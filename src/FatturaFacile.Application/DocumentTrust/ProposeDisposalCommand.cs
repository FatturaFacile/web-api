// <copyright file="ProposeDisposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Proposes to dispose of a closed package whose retention is over.</summary>
/// <param name="PackageId">The package.</param>
/// <param name="Note">Why, at most 500 characters.</param>
public sealed record ProposeDisposalCommand(Guid? PackageId, string? Note) : ICommand<DisposalProposalDto>, ITransactionalRequest;
