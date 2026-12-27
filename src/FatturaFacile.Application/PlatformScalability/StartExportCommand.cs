// <copyright file="StartExportCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Starts a background export.</summary>
/// <param name="Resource">The dataset.</param>
/// <param name="Format">The format.</param>
/// <param name="Filter">The filters.</param>
public sealed record StartExportCommand(string? Resource, string? Format, DataFilter Filter) : IRequest<BackgroundTaskDto>, ITransactionalRequest;
