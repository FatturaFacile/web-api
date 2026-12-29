// <copyright file="IssueChildcareFamilyAccessCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Mails a guardian a new personal link to the family portal.</summary>
/// <param name="ReferencePersonId">The reference person.</param>
public sealed record IssueChildcareFamilyAccessCommand(Guid ReferencePersonId) : IRequest;
