// <copyright file="AnonymizeCandidateApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Erases the personal data of a candidate for good (the right to erasure); a hired candidate cannot be anonymized.</summary>
/// <param name="Id">The application.</param>
public sealed record AnonymizeCandidateApplicationCommand(Guid Id) : ICommand<CandidateApplicationDto>, ITransactionalRequest;
