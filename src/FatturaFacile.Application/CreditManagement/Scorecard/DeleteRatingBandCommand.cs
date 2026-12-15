// <copyright file="DeleteRatingBandCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Deletes a rating band.</summary>
/// <param name="Id">The band.</param>
public sealed record DeleteRatingBandCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
