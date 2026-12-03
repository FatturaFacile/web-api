<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Commands;

use Modules\PackagingCompliance\Domain\Enums\DeclarationForm;
use Modules\PackagingCompliance\Domain\Enums\PeriodType;

/**
 * Builds the periodic declaration of a form from the contribution entries of a period; stored as a draft, or only previewed.
 */
final readonly class GeneratePeriodicEnvironmentalDeclarationCommand
{
    public function __construct(
        public DeclarationForm $form,
        public PeriodType $periodType,
        public string $periodStart,
        public ?string $periodEnd = null,
        public bool $persist = true,
        public ?string $userId = null,
    ) {}
}
