// <copyright file="VerifyTimeIntegrityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Verifies the SHA-256 hash chain of the working time history of the company.</summary>
public sealed record VerifyTimeIntegrityQuery : IRequest<TimeIntegrityDto>;
