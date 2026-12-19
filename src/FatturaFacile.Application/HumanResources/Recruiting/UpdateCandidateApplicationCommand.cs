// <copyright file="UpdateCandidateApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Changes the internal notes and the phone number of a candidate application; only the fields that were sent change.</summary>
/// <param name="Id">The application.</param>
/// <param name="Notes">The internal notes, or null to clear them.</param>
/// <param name="Phone">The phone number, or null to clear it.</param>
public sealed record UpdateCandidateApplicationCommand(Guid Id, Optional<string?> Notes, Optional<string?> Phone) : ICommand<CandidateApplicationDto>, ITransactionalRequest;
