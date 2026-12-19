// <copyright file="DeclineJobOfferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Records that the candidate declined a job offer.</summary>
/// <param name="Id">The offer.</param>
/// <param name="Note">The note of the candidate, or null.</param>
public sealed record DeclineJobOfferCommand(Guid Id, Optional<string?> Note) : ICommand<JobOfferDto>, ITransactionalRequest;
