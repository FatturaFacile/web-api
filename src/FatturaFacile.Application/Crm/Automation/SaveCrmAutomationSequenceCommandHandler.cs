// <copyright file="SaveCrmAutomationSequenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Handles <see cref="SaveCrmAutomationSequenceCommand"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="steps">The steps.</param>
/// <param name="segments">The segments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCrmAutomationSequenceCommandHandler(
    IRepository<CrmAutomationSequence> sequences,
    IRepository<CrmAutomationStep> steps,
    IRepository<CrmSegment> segments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCrmAutomationSequenceCommand, CrmAutomationSequenceDto>
{
    /// <inheritdoc/>
    public Task<CrmAutomationSequenceDto> Handle(SaveCrmAutomationSequenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmAutomationSequenceDto> HandleCoreAsync(SaveCrmAutomationSequenceCommand request, CancellationToken cancellationToken)
    {
        var sequence = request.Id is { } id
            ? await sequences.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CrmAutomationSequence), id)
            : new CrmAutomationSequence();
        if (request.SegmentId.Value is { } segment && !await segments.AnyAsync(s => s.Id == segment, cancellationToken).ConfigureAwait(false))
        {
            throw CrmReferences.Unknown("segment_id");
        }

        sequence.Name = request.Name ?? sequence.Name;
        sequence.Entity = request.Entity ?? sequence.Entity;
        sequence.TriggerType = request.TriggerType ?? sequence.TriggerType;
        sequence.SegmentId = request.SegmentId.HasValue ? request.SegmentId.Value : sequence.SegmentId;
        sequence.ExitConditions = request.ExitConditions is null ? sequence.ExitConditions : CrmAutomationConditions.Join(request.ExitConditions);
        sequence.IsActive = request.IsActive ?? sequence.IsActive;
        var key = sequence.Id;
        var stored = await steps.ListAsync(s => s.SequenceId == key, cancellationToken).ConfigureAwait(false);
        if (request.Id is null)
        {
            await sequences.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            sequences.Update(sequence);
        }

        var current = stored.ToList();
        if (request.Steps is { } inputs)
        {
            foreach (var old in current)
            {
                if (await steps.GetByIdAsync(old.Id, cancellationToken).ConfigureAwait(false) is { } tracked)
                {
                    steps.Remove(tracked);
                }
            }

            current = [];
            for (var index = 0; index < inputs.Count; index++)
            {
                var step = new CrmAutomationStep
                {
                    SequenceId = key,
                    Position = index + 1,
                    StepType = inputs[index].StepType!,
                    DelayDays = inputs[index].DelayDays!.Value,
                    Subject = inputs[index].Subject,
                    Body = inputs[index].Body,
                };
                await steps.AddAsync(step, cancellationToken).ConfigureAwait(false);
                current.Add(step);
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CrmAutomationSequenceDto.From(sequence, current);
    }
}
