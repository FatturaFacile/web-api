<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\MultiBranch\Application\Commands\AllocateChronologicalBranchDocumentNumberCommand;
use Modules\MultiBranch\Application\Dto\AllocatedDocumentNumber;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Domain\Compliance\ComplianceStrategyResolver;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Domain\Services\ChronologicalContinuityPolicy;
use Modules\MultiBranch\Domain\Services\SequencePatternRenderer;
use Modules\MultiBranch\Models\CompanyBranchLocation;
use Modules\MultiBranch\Models\SectionalDocumentSequence;
use Modules\MultiBranch\Models\SeparateVatActivityArt36;

/**
 * Atomic, gap-free allocation of a document number inside a sectional register. The row of the sequence is read with a pessimistic lock (SELECT ... FOR UPDATE)
 * and updated conditionally on the counter it read, so two concurrent issuers never receive the same number, even on an engine without row locks. The date of the
 * document may not precede the last one of the same sequence while the strict chronological lock is on; another branch (another sequence) is not affected.
 */
final class AllocateChronologicalBranchDocumentNumberHandler
{
    public function __construct(
        private readonly ActiveBranchContext $context,
        private readonly ComplianceStrategyResolver $strategies,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @throws MultiBranchRuleViolation
     */
    public function handle(AllocateChronologicalBranchDocumentNumberCommand $command): AllocatedDocumentNumber
    {
        $year = $command->fiscalYear ?? (int) substr($command->documentDate, 0, 4);

        return DB::transaction(function () use ($command, $year): AllocatedDocumentNumber {
            $sequence = $this->lockSequence($command, $year);
            $branch = CompanyBranchLocation::query()->find($sequence->branch_id);

            if ($branch === null || ! $branch->is_active) {
                throw MultiBranchRuleViolation::because('branch_inactive', [], 409);
            }

            if (! $this->context->canAccess((string) $branch->id)) {
                throw MultiBranchRuleViolation::because('active_branch_forbidden', ['branch_id' => (string) $branch->id], 403);
            }

            $last = $sequence->last_issued_document_date?->format('Y-m-d');
            $previous = $sequence->current_last_number;
            ChronologicalContinuityPolicy::assert($sequence->strict_chronological_lock, $last, $command->documentDate, $this->formatted($sequence, $branch, $previous), (int) $sequence->fiscal_year);

            $activity = $sequence->separate_vat_activity_art36_id === null ? null : SeparateVatActivityArt36::query()->find($sequence->separate_vat_activity_art36_id);
            $number = $previous + 1;
            $formatted = SequencePatternRenderer::render($sequence->prefix_pattern, (int) $sequence->fiscal_year, $branch->branch_code, $activity?->activity_code, $number, $sequence->padding_length);
            $newest = $last === null || $command->documentDate > $last ? $command->documentDate : $last;

            $updated = SectionalDocumentSequence::query()
                ->whereKey($sequence->id)
                ->where('current_last_number', $previous)
                ->update(['current_last_number' => $number, 'last_issued_document_date' => $newest, 'updated_at' => now()]);

            if ($updated !== 1) {
                throw MultiBranchRuleViolation::because('sequence_conflict', [], 409);
            }

            $strategy = $this->strategies->forCountry($this->tenantContext->getTenant()?->country);

            return new AllocatedDocumentNumber(
                sequenceId: (string) $sequence->id,
                branchId: (string) $branch->id,
                branchCode: $branch->branch_code,
                documentType: $sequence->document_type->value,
                fiscalYear: (int) $sequence->fiscal_year,
                number: $number,
                formattedNumber: $formatted,
                documentDate: $command->documentDate,
                sdiSeriesCode: $sequence->sdi_series_code,
                documentTypeCode: $strategy->documentTypeCode($sequence->document_type),
                activityCode: $activity?->activity_code,
            );
        });
    }

    private function lockSequence(AllocateChronologicalBranchDocumentNumberCommand $command, int $year): SectionalDocumentSequence
    {
        $query = SectionalDocumentSequence::query()->lockForUpdate();

        if ($command->sequenceId !== null) {
            $sequence = $query->whereKey($command->sequenceId)->first();
        } else {
            $type = SequenceDocumentType::tryFrom((string) $command->documentType);

            if ($command->branchId === null || $type === null) {
                throw MultiBranchRuleViolation::because('sequence_not_specified');
            }

            $sequence = $query
                ->where('branch_id', $command->branchId)
                ->where('document_type', $type->value)
                ->where('fiscal_year', $year)
                ->when($command->activityId !== null, static fn ($inner) => $inner->where('separate_vat_activity_art36_id', $command->activityId), static fn ($inner) => $inner->whereNull('separate_vat_activity_art36_id'))
                ->orderBy('created_at')
                ->orderBy('id')
                ->first();
        }

        if ($sequence === null) {
            throw MultiBranchRuleViolation::because('sequence_not_found', [], 404);
        }

        return $sequence;
    }

    private function formatted(SectionalDocumentSequence $sequence, CompanyBranchLocation $branch, int $number): string
    {
        if ($number < 1) {
            return '-';
        }

        $activity = $sequence->separate_vat_activity_art36_id === null ? null : SeparateVatActivityArt36::query()->find($sequence->separate_vat_activity_art36_id);

        try {
            return SequencePatternRenderer::render($sequence->prefix_pattern, (int) $sequence->fiscal_year, $branch->branch_code, $activity?->activity_code, $number, $sequence->padding_length);
        } catch (MultiBranchRuleViolation) {
            return (string) $number;
        }
    }
}
