<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\ValueObjects;

use Modules\SupplierPortal\Enums\VendorRatingTier;

/**
 * The computed rating of a supplier for a window: the total score (null when no KPI has data), the tier (null when the
 * supplier is unrated: no data and no block), the per-KPI breakdown and the blocking reasons of the compliance dossier.
 */
final readonly class RatingResult
{
    /**
     * @param  array<string, array{value: ?string, weight: string, effective_weight: ?string, data_available: bool, sample: array<string, int|string|null>}>  $kpis  by KPI value
     * @param  list<array{requirement_id: string, code: string, reason: string}>  $blockingReasons
     */
    public function __construct(
        public ?Score $score,
        public ?VendorRatingTier $tier,
        public array $kpis,
        public array $blockingReasons,
        public RatingProfile $profile,
        public string $periodFrom,
        public string $periodTo,
    ) {}
}
