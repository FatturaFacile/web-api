<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Commands;

/**
 * Creates a work order (id null) or changes an editable one: schedule on a bay, intake, courtesy car, labour and part lines. Lines are replaced when the
 * key is present in the data and kept when it is absent.
 */
final readonly class CreateOrUpdateWorkshopWorkOrderCommand
{
    /**
     * @param  array<string, mixed>  $data  validated request
     */
    public function __construct(public ?string $workOrderId, public array $data, public ?string $userId = null)
    {
    }
}
