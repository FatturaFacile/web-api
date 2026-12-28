// <copyright file="SubmitCensusDeclarationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records the submission of a census declaration.
/// </summary>
/// <param name="Id">The declaration.</param>
/// <param name="SubmissionReference">The reference of the authority.</param>
public sealed record SubmitCensusDeclarationCommand(Guid Id, string? SubmissionReference) : IRequest<CensusDeclarationDto>;
