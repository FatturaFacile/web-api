// <copyright file="ImportSedaResponseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Xml.Linq;
using AutoMapper;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Seda;

/// <summary>Handles <see cref="ImportSedaResponseCommand"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="settler">The settler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ImportSedaResponseCommandHandler(IRepository<SedaMessage> messages, SedaSettler settler, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<ImportSedaResponseCommand, SedaResponseDto>
{
    private const string Answers = "UndrlygAccptncDtls";

    /// <inheritdoc/>
    public Task<SedaResponseDto> Handle(ImportSedaResponseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? Text(XElement? element) => string.IsNullOrWhiteSpace(element?.Value) ? null : element.Value.Trim();

    private static bool Is(XElement element, string name) => string.Equals(element.Name.LocalName, name, StringComparison.Ordinal);

    private static string? Reference(XElement answer) => Text(
        answer.Descendants().FirstOrDefault(e => Is(e, "MsgId") && e.Parent is { } parent && Is(parent, "OrgnlMsgInf"))
        ?? answer.Descendants().FirstOrDefault(e => Is(e, "OrgnlMsgId")));

    private async Task<SedaResponseDto> HandleCoreAsync(ImportSedaResponseCommand request, CancellationToken cancellationToken)
    {
        if (request.File is not { } file)
        {
            var id = request.MessageId.Value!.Value;
            var found = await messages.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (found is null || !string.Equals(found.Direction, SedaDirections.Outbound, StringComparison.Ordinal))
            {
                throw SedaErrors.MessageNotFound();
            }

            _ = await settler.SettleAsync(found, request.Accepted.Value!.Value, request.Code.Value, payload: null, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return new SedaResponseDto(Import: null, mapper.Map<SedaMessageDto>(found));
        }

        var xml = Encoding.UTF8.GetString(file.Content.Span).TrimStart('\uFEFF', ' ', '\t', '\r', '\n');
        var document = XmlSchemaFiles.DeclaresDocType(xml) ? null : XmlSchemaFiles.TryLoad(xml);
        var answers = document?.Descendants().Where(e => Is(e, Answers)).ToList();
        return answers is null || answers.Count == 0
            ? throw SedaErrors.FileInvalid()
            : new SedaResponseDto(await ImportAsync(answers, xml, cancellationToken).ConfigureAwait(false), Message: null);
    }

    private async Task<SedaImportDto> ImportAsync(List<XElement> answers, string xml, CancellationToken cancellationToken)
    {
        var accepted = 0;
        var rejected = 0;
        var unmatched = new List<string>();
        foreach (var answer in answers)
        {
            var reference = Reference(answer);
            var found = reference is null
                ? []
                : await messages.ListAsync(m => m.Reference == reference && m.Direction == SedaDirections.Outbound, cancellationToken).ConfigureAwait(false);
            if (found.FirstOrDefault() is not { } original)
            {
                unmatched.Add(reference ?? string.Empty);
                continue;
            }

            var ok = string.Equals(Text(answer.Descendants().FirstOrDefault(e => Is(e, "Accptd"))), "true", StringComparison.OrdinalIgnoreCase);
            var code = Text(answer.Descendants().Where(e => Is(e, "RjctRsn")).Descendants().FirstOrDefault(e => Is(e, "Cd")));
            var tracked = await messages.GetByIdAsync(original.Id, cancellationToken).ConfigureAwait(false) ?? original;
            if (!await settler.SettleAsync(tracked, ok, code is { Length: > 8 } ? code[..8] : code, xml, cancellationToken).ConfigureAwait(false))
            {
                continue;
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (ok)
            {
                accepted++;
            }
            else
            {
                rejected++;
            }
        }

        return new SedaImportDto(accepted, rejected, unmatched);
    }
}
