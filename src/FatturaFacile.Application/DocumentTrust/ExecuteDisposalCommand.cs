// <copyright file="ExecuteDisposalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Executes an approved disposal proposal: the files of the package are destroyed and its manifest is kept (owners and administrators).</summary>
/// <param name="Id">The proposal.</param>
public sealed record ExecuteDisposalCommand(Guid Id) : ICommand<DisposalDto>;
