// <copyright file="GetJobPnlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Jobs;

/// <summary>Gets the profit and loss of a job.</summary>
/// <param name="Id">The job.</param>
public sealed record GetJobPnlQuery(Guid Id) : IQuery<JobPnlDto>;
