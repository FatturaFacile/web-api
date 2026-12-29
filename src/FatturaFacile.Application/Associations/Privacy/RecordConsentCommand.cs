// <copyright file="RecordConsentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Records a consent with the proof of how it was given.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="ContactId">The contact.</param>
/// <param name="ActivityId">The activity.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="Method">How it was collected.</param>
/// <param name="TextVersion">The version of the text shown.</param>
/// <param name="Proof">The proof.</param>
/// <param name="GivenAt">When it was given; now when absent.</param>
public sealed record RecordConsentCommand(Guid? MemberId, Guid? ContactId, Guid? ActivityId, string? Purpose, string? Method, string? TextVersion, string? Proof, DateTimeOffset? GivenAt) : IRequest<ConsentDto>;
