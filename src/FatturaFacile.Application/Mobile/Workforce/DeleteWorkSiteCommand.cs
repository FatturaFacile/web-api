// <copyright file="DeleteWorkSiteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Deletes a work site; the shifts that pointed at it keep their time but lose the place (Laravel "MobileWorkforceController@destroyWorkSite").
/// </summary>
/// <param name="Id">The work site.</param>
public sealed record DeleteWorkSiteCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
