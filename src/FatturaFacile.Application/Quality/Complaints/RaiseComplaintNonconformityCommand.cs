// <copyright file="RaiseComplaintNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Raises a non-conformity from a complaint and links it.</summary>
/// <param name="Id">The complaint.</param>
/// <param name="TitleTemplate">The localized title, with the number and customer placeholders.</param>
public sealed record RaiseComplaintNonconformityCommand(Guid Id, string TitleTemplate) : ICommand<ComplaintDto>, ITransactionalRequest;
