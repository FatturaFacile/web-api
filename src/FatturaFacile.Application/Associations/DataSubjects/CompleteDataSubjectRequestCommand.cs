// <copyright file="CompleteDataSubjectRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.DataSubjects;

/// <summary>Completes a request; an erasure runs within the limits of the legal retention.</summary>
/// <param name="Id">The request.</param>
/// <param name="Outcome">The answer to the data subject.</param>
public sealed record CompleteDataSubjectRequestCommand(Guid Id, string? Outcome) : IRequest<DataSubjectRequestDto>;
