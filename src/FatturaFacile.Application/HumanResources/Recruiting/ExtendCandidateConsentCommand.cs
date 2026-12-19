// <copyright file="ExtendCandidateConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Extends the privacy consent of a candidate for 6 or 12 months from now.</summary>
/// <param name="Id">The application.</param>
/// <param name="Months">The months to keep the application, 6 or 12.</param>
public sealed record ExtendCandidateConsentCommand(Guid Id, Optional<int?> Months) : ICommand<CandidateApplicationDto>, ITransactionalRequest;
