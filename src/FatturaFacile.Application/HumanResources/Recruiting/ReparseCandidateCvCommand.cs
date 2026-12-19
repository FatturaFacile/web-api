// <copyright file="ReparseCandidateCvCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Queues the stored CV of a candidate application for parsing again.</summary>
/// <param name="Id">The application.</param>
public sealed record ReparseCandidateCvCommand(Guid Id) : ICommand<CandidateApplicationDto>, ITransactionalRequest;
