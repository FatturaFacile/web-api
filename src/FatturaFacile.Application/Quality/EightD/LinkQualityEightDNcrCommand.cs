// <copyright file="LinkQualityEightDNcrCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.EightD;

/// <summary>Links one more NCR to an 8D investigation.</summary>
/// <param name="Id">The investigation.</param>
/// <param name="NcrId">The NCR.</param>
public sealed record LinkQualityEightDNcrCommand(Guid Id, Optional<Guid?> NcrId) : ICommand<QualityEightDDto>, ITransactionalRequest;
