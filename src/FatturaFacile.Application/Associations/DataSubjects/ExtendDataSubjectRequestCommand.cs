// <copyright file="ExtendDataSubjectRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Extends the deadline of a request by two further months.</summary>
/// <param name="Id">The request.</param>
/// <param name="Reason">Why.</param>
public sealed record ExtendDataSubjectRequestCommand(Guid Id, string? Reason) : IRequest<DataSubjectRequestDto>;
