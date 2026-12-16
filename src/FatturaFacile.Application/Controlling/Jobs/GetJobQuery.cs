// <copyright file="GetJobQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Gets one job.</summary>
/// <param name="Id">The job.</param>
public sealed record GetJobQuery(Guid Id) : IQuery<JobDto>;
