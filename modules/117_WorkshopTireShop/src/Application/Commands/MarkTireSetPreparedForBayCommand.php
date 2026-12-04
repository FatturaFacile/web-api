<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

/**
 * The warehouse has picked the set and brought it to the bay.
 */
final readonly class MarkTireSetPreparedForBayCommand
{
    public function __construct(public string $depositId, public ?string $userId = null)
    {
    }
}
