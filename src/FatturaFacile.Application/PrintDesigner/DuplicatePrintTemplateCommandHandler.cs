// <copyright file="DuplicatePrintTemplateCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>Handles <see cref="DuplicatePrintTemplateCommand"/>.</summary>
/// <param name="loader">The template loader.</param>
/// <param name="validation">The template validation.</param>
/// <param name="writer">The template writer.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="texts">The texts.</param>
public sealed class DuplicatePrintTemplateCommandHandler(
    PrintTemplateLoader loader,
    PrintTemplateValidation validation,
    PrintTemplateWriter writer,
    PrintTemplatePresenter presenter,
    PrintDesignerTexts texts)
    : IRequestHandler<DuplicatePrintTemplateCommand, PrintTemplateDetailDto>
{
    private const int MaxName = 160;

    /// <inheritdoc/>
    public Task<PrintTemplateDetailDto> Handle(DuplicatePrintTemplateCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintTemplateDetailDto> HandleCoreAsync(DuplicatePrintTemplateCommand request, CancellationToken cancellationToken)
    {
        var source = await loader.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var state = await loader.StateAsync(source, cancellationToken).ConfigureAwait(false);
        var name = await texts.NameAsync(source, cancellationToken).ConfigureAwait(false);
        var values = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = name };
        var copyName = await texts.TextAsync("printDesigner.message.copyName", $"{name} (copy)", values, cancellationToken).ConfigureAwait(false);
        var summary = await texts.TextAsync("printDesigner.message.copySummary", $"Copy of \"{name}\"", values, cancellationToken).ConfigureAwait(false);
        var draft = PrintTemplateDraft.FromTemplate(state) with
        {
            Name = copyName.Length > MaxName ? copyName[..MaxName] : copyName,
            Description = await texts.DescriptionAsync(source, cancellationToken).ConfigureAwait(false),
            IsDefault = false,
            ChangeSummary = summary,
        };
        await validation.AssertCompliantAsync(draft, cancellationToken).ConfigureAwait(false);
        var copy = await writer.PersistAsync(existing: null, draft, summary: null, cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(copy, bindingFields: null, cancellationToken).ConfigureAwait(false);
    }
}
