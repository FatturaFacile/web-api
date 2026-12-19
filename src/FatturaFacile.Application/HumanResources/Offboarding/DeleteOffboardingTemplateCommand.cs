// <copyright file="DeleteOffboardingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Deletes an offboarding template; checklists already started are not affected.</summary>
/// <param name="Id">The template.</param>
public sealed record DeleteOffboardingTemplateCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
