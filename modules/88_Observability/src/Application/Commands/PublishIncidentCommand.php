<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

/**
 * Shows an incident on the public status page (with the wording an administrator chose) or hides it again.
 */
final readonly class PublishIncidentCommand
{
    public function __construct(public string $id, public bool $public, public ?string $title = null, public ?string $message = null) {}
}
