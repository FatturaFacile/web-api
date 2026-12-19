// <copyright file="PublishJobOpeningCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Publishes a job opening on the careers page, or for internal candidates only.</summary>
/// <param name="Id">The opening.</param>
/// <param name="InternalOnly">Whether the opening is shown to internal candidates only.</param>
public sealed record PublishJobOpeningCommand(Guid Id, Optional<bool?> InternalOnly) : ICommand<JobOpeningDto>, ITransactionalRequest;
