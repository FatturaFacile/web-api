// <copyright file="SubmitEnrolmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>Submits a public enrolment form.</summary>
/// <param name="Token">The public token.</param>
/// <param name="Person">The data.</param>
/// <param name="Extra">The values of the extra fields.</param>
/// <param name="Uploads">The files.</param>
/// <param name="IpAddress">The client address.</param>
public sealed record SubmitEnrolmentCommand(string Token, EnrolmentPerson Person, IReadOnlyDictionary<string, string> Extra, IReadOnlyList<EnrolmentUploadInput> Uploads, string? IpAddress) : IRequest<SubmitEnrolmentResultDto>;
