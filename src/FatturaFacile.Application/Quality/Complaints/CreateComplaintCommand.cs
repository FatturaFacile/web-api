// <copyright file="CreateComplaintCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Complaints;

/// <summary>Registers a customer complaint.</summary>
public sealed record CreateComplaintCommand : ComplaintFields, ICommand<ComplaintDto>, ITransactionalRequest;
