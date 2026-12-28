// <copyright file="RecordGovControlTestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Governance;

/// <summary>Records the test of an active control.</summary>
/// <param name="Id">The record.</param>
/// <param name="Input">The result.</param>
public sealed record RecordGovControlTestCommand(Guid Id, GovControlTestInput Input) : ICommand<GovControlTestDto>, ITransactionalRequest;
