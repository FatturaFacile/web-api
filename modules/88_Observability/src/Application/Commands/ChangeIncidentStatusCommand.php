<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

/**
 * Acknowledges or manually resolves an incident.
 */
final readonly class ChangeIncidentStatusCommand
{
    public function __construct(public string $id, public string $action, public ?string $actor = null) {}
}
