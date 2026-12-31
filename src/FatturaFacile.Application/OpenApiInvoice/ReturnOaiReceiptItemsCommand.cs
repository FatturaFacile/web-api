// <copyright file="ReturnOaiReceiptItemsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Returns products of a sale, partially or totally.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
/// <param name="Id">The sale.</param>
/// <param name="Body">The products and, for an e-receipt, their origin.</param>
public sealed record ReturnOaiReceiptItemsCommand(string Segment, Guid Id, JsonObject Body) : IRequest<OaiReceiptResultDto>;
