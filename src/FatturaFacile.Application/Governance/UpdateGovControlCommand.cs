// <copyright file="UpdateGovControlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Changes a control.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The changes.</param>
public sealed record UpdateGovControlCommand(Guid Id, GovControlInput Input) : ICommand<GovControlDto>, ITransactionalRequest;
