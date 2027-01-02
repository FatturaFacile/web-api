// <copyright file="GetRecoveryCaseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// One recovery case.
/// </summary>
/// <param name="Id">The case.</param>
public sealed record GetRecoveryCaseQuery(Guid Id) : IRequest<RecoveryCaseDto>;
