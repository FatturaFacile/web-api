<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

/**
 * The prepared set leaves the tire hotel (mounted on the vehicle or handed to the customer).
 */
final readonly class CheckOutTireSetFromHotelCommand
{
    public function __construct(public string $depositId, public ?string $notes = null, public ?string $userId = null)
    {
    }
}
