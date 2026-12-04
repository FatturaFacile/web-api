<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\ValueObjects;

use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;

/**
 * A declaration computed from the contribution entries of a period, before it is stored.
 */
final readonly class DeclarationDraft
{
    /**
     * @param  list<DeclarationLineData>  $lines
     */
    public function __construct(
        public DeclarationForm $form,
        public string $currency,
        public string $totalWeightKg,
        public string $totalUnits,
        public string $exemptAmount,
        public string $totalAmount,
        public array $lines,
    ) {}
}
