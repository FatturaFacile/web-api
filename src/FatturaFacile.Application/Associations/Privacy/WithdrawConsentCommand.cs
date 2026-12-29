// <copyright file="WithdrawConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Records the withdrawal of a consent.</summary>
/// <param name="Id">The consent.</param>
public sealed record WithdrawConsentCommand(Guid Id) : IRequest<ConsentDto>;
