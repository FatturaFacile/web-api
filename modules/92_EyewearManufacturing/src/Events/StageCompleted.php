<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Events;

/**
 * A stage of a production lot was completed and its frames handed over.
 */
final readonly class StageCompleted
{
    public function __construct(
        public string $lotId,
        public string $stageId,
        public string $stage,
        public int $quantity,
        public int $scrap,
    ) {}
}
