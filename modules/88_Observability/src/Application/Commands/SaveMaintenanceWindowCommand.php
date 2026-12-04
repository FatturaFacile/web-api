<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

/**
 * Schedules (no id) or changes a maintenance window announced on the status page.
 */
final readonly class SaveMaintenanceWindowCommand
{
    /**
     * @param  array<string, mixed>  $values
     */
    public function __construct(public ?string $id, public array $values) {}
}
