// <copyright file="UpdateComplaintCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Changes a complaint that is neither closed nor rejected.</summary>
public sealed record UpdateComplaintCommand : ComplaintFields, ICommand<ComplaintDto>, ITransactionalRequest
{
    /// <summary>Gets the complaint.</summary>
    public Guid Id { get; init; }
}
