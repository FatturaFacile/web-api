// <copyright file="RaiseInspectionNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quality.Nonconformities;

namespace FatturaFacile.Application.QualityMaintenance.Inspections;

/// <summary>Raises, or returns, the non-conformity of a completed inspection.</summary>
/// <param name="Id">The inspection.</param>
public sealed record RaiseInspectionNonconformityCommand(Guid Id) : ICommand<NonconformityDto>, ITransactionalRequest;
