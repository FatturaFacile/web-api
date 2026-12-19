// <copyright file="MarkJobOfferSignedCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Records that the candidate signed the job offer.</summary>
/// <param name="Id">The offer.</param>
/// <param name="SignedAt">The instant the candidate signed; now when left out.</param>
public sealed record MarkJobOfferSignedCommand(Guid Id, Optional<DateTime?> SignedAt) : ICommand<JobOfferDto>, ITransactionalRequest;
