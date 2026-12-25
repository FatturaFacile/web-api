// <copyright file="DeleteDesignedReportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Deletes a designed report.</summary>
/// <param name="Id">The report.</param>
public sealed record DeleteDesignedReportCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
