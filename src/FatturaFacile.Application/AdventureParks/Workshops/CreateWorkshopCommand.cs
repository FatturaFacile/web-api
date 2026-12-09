// <copyright file="CreateWorkshopCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Creates a workshop of the company.
/// </summary>
public sealed record CreateWorkshopCommand : WorkshopFields, ICommand<WorkshopDto>, ITransactionalRequest;
