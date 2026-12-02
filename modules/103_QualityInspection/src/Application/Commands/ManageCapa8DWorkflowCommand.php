<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Application\Commands;

/**
 * One step of the 8D / CAPA workflow: create, update, add_action, update_action, remove_action, link_ncr, advance, verify.
 */
final readonly class ManageCapa8DWorkflowCommand
{
    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(
        public string $operation,
        public ?string $eightDId = null,
        public array $payload = [],
        public ?string $actorId = null,
    ) {}
}
