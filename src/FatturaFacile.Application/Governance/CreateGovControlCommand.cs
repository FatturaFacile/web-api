// <copyright file="CreateGovControlCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Adds a control to the library.</summary>
/// <param name="Input">The control.</param>
public sealed record CreateGovControlCommand(GovControlInput Input) : ICommand<GovControlDto>, ITransactionalRequest;
