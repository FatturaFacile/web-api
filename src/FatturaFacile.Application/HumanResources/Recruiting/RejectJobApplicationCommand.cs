// <copyright file="RejectJobApplicationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Rejects an application: it takes the rejected stage and a date it is erased by.</summary>
/// <param name="Id">The application.</param>
public sealed record RejectJobApplicationCommand(Guid Id) : ICommand<JobApplicationDto>, ITransactionalRequest;
