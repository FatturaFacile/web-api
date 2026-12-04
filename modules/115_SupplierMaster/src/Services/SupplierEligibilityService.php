<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Services;

use Modules\Procurement\Enums\SupplierQualificationStatus;
use Modules\Procurement\Models\Supplier;
use Modules\SupplierMaster\Domain\Enums\BlockMode;
use Modules\SupplierMaster\Models\PoOverride;

/**
 * Decides whether purchase orders may be created, approved or issued to a supplier: qualification status, mandatory
 * certifications and vendor rating, against the policy of the company and the active overrides.
 */
final readonly class SupplierEligibilityService
{
    public function __construct(
        private RatingSettingsService $settings,
        private CertificationService $certifications,
    ) {}

    /**
     * @return array{supplier_id: string, stage: string, mode: string, eligible: bool, issues: list<array{code: string, document_type?: string, severity: string}>, override: ?array{id: string, reason: string, valid_until: ?string}, rating: array{score: ?float, tier: ?string}}
     */
    public function evaluate(Supplier $supplier, string $stage = 'issue', ?string $onDate = null): array
    {
        $settings = $this->settings->current();
        $mode = $settings->modeFor($stage);
        $severity = $mode === BlockMode::Warn ? 'warn' : 'block';
        $issues = [];

        if ($settings->block_on_status) {
            $status = (string) $supplier->qualification_status;

            if (in_array($status, [SupplierQualificationStatus::Suspended->value, SupplierQualificationStatus::Blacklisted->value], true)) {
                $issues[] = ['code' => $status === SupplierQualificationStatus::Blacklisted->value ? 'supplier_blacklisted' : 'supplier_suspended', 'severity' => $severity];
            }
        }

        if ($settings->block_on_certifications) {
            foreach ($this->certifications->blockingIssues($supplier, $onDate) as $issue) {
                $issues[] = ['code' => $issue['code'], 'document_type' => $issue['document_type'], 'severity' => $severity];
            }
        }

        $score = $supplier->rating_score === null ? null : (float) $supplier->rating_score;

        if ($settings->block_on_rating && $score !== null && $score < (float) $settings->minimum_score) {
            $issues[] = ['code' => 'rating_below_minimum', 'severity' => $severity];
        }

        $override = $issues === [] ? null : $this->activeOverride($supplier, $stage, $onDate);

        return [
            'supplier_id' => (string) $supplier->id,
            'stage' => $stage,
            'mode' => $mode->value,
            'eligible' => $issues === [] || $mode !== BlockMode::Block || $override !== null,
            'issues' => $mode === BlockMode::Off ? [] : $issues,
            'override' => $override === null ? null : ['id' => $override->id, 'reason' => $override->reason, 'valid_until' => $override->valid_until?->toDateString()],
            'rating' => ['score' => $score, 'tier' => $score === null ? null : (string) $supplier->rating],
        ];
    }

    /**
     * Whether any stage blocks the supplier right now (used by the list badge).
     *
     * @return array{blocked: bool, reasons: list<string>}
     */
    public function blockSummary(Supplier $supplier): array
    {
        $evaluation = $this->evaluate($supplier, 'issue');

        return [
            'blocked' => $evaluation['mode'] === BlockMode::Block->value && $evaluation['issues'] !== [] && $evaluation['override'] === null,
            'reasons' => array_values(array_unique(array_map(static fn (array $issue): string => $issue['code'], $evaluation['issues']))),
        ];
    }

    private function activeOverride(Supplier $supplier, string $stage, ?string $onDate): ?PoOverride
    {
        return PoOverride::query()
            ->where('supplier_id', $supplier->id)
            ->whereNull('revoked_at')
            ->latest('created_at')
            ->get()
            ->first(static fn (PoOverride $override): bool => $override->isActive($stage, $onDate));
    }
}
