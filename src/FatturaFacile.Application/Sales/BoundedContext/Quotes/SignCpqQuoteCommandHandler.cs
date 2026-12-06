// <copyright file="SignCpqQuoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;
using MediatR;

namespace FatturaFacile.Application.Sales.BoundedContext.Quotes;

/// <summary>
/// Handles <see cref="SignCpqQuoteCommand"/> (Laravel "SignAndConvertQuoteHandler::sign"): appends the signature to the audit trail
/// with the SHA-256 hash of the quote and accepts the quote.
/// </summary>
/// <param name="quotes">The quote repository.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SignCpqQuoteCommandHandler(IRepository<SbcCpqQuote> quotes, IDateTimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<SignCpqQuoteCommand, SbcCpqQuoteDto>
{
    private const string LocalAddress = "127.0.0.1";
    private const int SerialLength = 10;

    /// <summary>
    /// Computes the hash of the signed document: the SHA-256 of the quote number, version, gross total and lines.
    /// </summary>
    /// <param name="quote">The quote.</param>
    /// <returns>The lower-case hexadecimal hash.</returns>
    public static string DocumentHash(SbcCpqQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        var text = string.Create(CultureInfo.InvariantCulture, $"{quote.QuoteNumber}|v{quote.VersionNumber}|{quote.TotalGross:0.00}|{quote.Lines}");
        return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    }

    /// <inheritdoc/>
    public Task<SbcCpqQuoteDto> Handle(SignCpqQuoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SbcCpqQuoteDto> HandleCoreAsync(SignCpqQuoteCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(SbcCpqQuote), command.Id);
        var standard = command.SignatureStandard.Value ?? quote.SignatureStandard;
        var trail = JsonNode.Parse(quote.SignatureAuditTrail ?? "[]") as JsonArray ?? [];
        trail.Add(new JsonObject
        {
            ["standard"] = standard,
            ["signer_name"] = command.SignerName.Value,
            ["signer_email"] = command.SignerEmail.Value,
            ["ip_address"] = LocalAddress,
            ["document_sha256"] = DocumentHash(quote),
            ["certificate_serial"] = command.CertificateSerial.Value ?? SbcCodes.Next("ZERTES-", SerialLength),
            ["signed_at"] = SbcJson.Stamp(clock.UtcNow),
        });
        quote.Sign(standard, trail.ToJsonString());
        quotes.Update(quote);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<SbcCpqQuoteDto>(quote);
    }
}
