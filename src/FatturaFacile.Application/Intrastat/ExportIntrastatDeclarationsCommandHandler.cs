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
/// Handles <see cref="ExportIntrastatDeclarationsCommand"/>: every declaration must be of the company, validated or submitted and
/// still free of issues; the file name is kept as the last export of each.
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

            if (string.Equals(declaration.Status, IntrastatDeclarationStatuses.Draft, StringComparison.Ordinal))
            {
                issues.Add(new IntrastatIssue($"{field}.status", "Validate the list before exporting it."));
                continue;
            }

            var lines = await store.LinesOfAsync(declaration.Id, cancellationToken).ConfigureAwait(false);
            issues.AddRange(IntrastatDeclarationValidator.Check(declaration, lines).Select(i => new IntrastatIssue($"{field}.{i.Field}", i.Message)));
            items.Add(new IntrastatFileDeclaration(declaration, lines));
        }

        if (issues.Count > 0)
        {
            throw IntrastatDeclarationValidator.ToException(issues);
        }

        var now = clock.UtcNow;
        var ordered = items.OrderBy(i => i.Declaration.ReferenceNumber).ToList();
        var file = IntrastatFileBuilder.Build(ordered, request.File, DateOnly.FromDateTime(now));
        foreach (var declaration in ordered.Select(i => i.Declaration))
        {
            declaration.LastExportFileName = file.FileName;
            declaration.LastExportedAt = now;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return file;
    }
}
