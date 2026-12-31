// <copyright file="GetChildcareOutstandingDocumentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns, for every active child, the mandatory forms not yet returned or signed.</summary>
public sealed record GetChildcareOutstandingDocumentsQuery : IRequest<ChildcareOutstandingDocumentsDto>;
