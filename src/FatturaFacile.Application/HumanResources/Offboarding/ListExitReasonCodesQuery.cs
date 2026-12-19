// <copyright file="ListExitReasonCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Lists the reasons an employee can leave for.</summary>
public sealed record ListExitReasonCodesQuery : IRequest<IReadOnlyList<ExitReasonCodeDto>>;
