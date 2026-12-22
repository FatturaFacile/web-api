// <copyright file="ExportIntrastatDeclarationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>
/// Handles <see cref="ExportIntrastatDeclarationsCommand"/>: a declaration that is not of the company is refused, and so is one with
/// issues; a draft without issues becomes validated, and every declaration keeps the name of the file as its last export.
/// </summary>
/// <param name="store">The declarations and their lines.</param>
/// <param name="declarations">The declarations.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExportIntrastatDeclarationsCommandHandler(
    IntrastatDeclarationStore store,
    IRepository<IntrastatDeclaration> declarations,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ExportIntrastatDeclarationsCommand, IntrastatFile>
{
    /// <inheritdoc/>
    public Task<IntrastatFile> Handle(ExportIntrastatDeclarationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IntrastatFile> HandleCoreAsync(ExportIntrastatDeclarationsCommand request, CancellationToken cancellationToken)
    {
        var ids = request.DeclarationIds.Value ?? [];
        var items = new List<IntrastatFileDeclaration>();
        var issues = new List<IntrastatIssue>();
        for (var index = 0; index < ids.Count; index++)
        {
            var field = string.Create(CultureInfo.InvariantCulture, $"declaration_ids.{index}");
            var declaration = await declarations.GetByIdAsync(Guid.Parse(ids[index], CultureInfo.InvariantCulture), cancellationToken).ConfigureAwait(false);
            if (declaration is not { IsDeleted: false })
            {
                issues.Add(new IntrastatIssue(field, $"The selected {field} is invalid."));
                continue;
            }

            var lines = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
            issues.AddRange(IntrastatDeclarationChecker.Check(declaration, lines).Select(i => new IntrastatIssue($"{field}.{i.Field}", i.Message)));
            items.Add(new IntrastatFileDeclaration(declaration, lines));
        }

        if (issues.Count > 0)
        {
            throw IntrastatDeclarationChecker.ToException(issues);
        }

        var now = clock.UtcNow;
        var file = IntrastatFileBuilder.Build(items, request.File, DateOnly.FromDateTime(now));
        foreach (var declaration in items.Select(i => i.Declaration))
        {
            declaration.LastExportFileName = file.FileName;
            declaration.LastExportedAt = now;
            if (string.Equals(declaration.Status, IntrastatDeclarationStatuses.Draft, StringComparison.Ordinal))
            {
                IntrastatDeclarationStore.MarkValidated(declaration, now);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return file;
    }
}
