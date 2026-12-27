// <copyright file="DeleteGovRiskCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Deletes a risk that no open finding refers to.</summary>
/// <param name="Id">The record.</param>
public sealed record DeleteGovRiskCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
