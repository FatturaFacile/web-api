<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Commands;

/**
 * Bill the unbilled expenses of a horse in a period pro rata to the co-owners: one invoice per owner.
 */
final readonly class GenerateSyndicateSplitInvoicesForHorseCommand
{
    public function __construct(
        public string $dossierId,
        public string $from,
        public string $to,
        public ?string $userId = null,
    ) {}
}
