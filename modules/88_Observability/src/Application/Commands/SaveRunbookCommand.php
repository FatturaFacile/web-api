<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

/**
 * Creates (no id) or updates a runbook: remediation steps, diagnostic checks, escalation policy and on-call rotation.
 */
final readonly class SaveRunbookCommand
{
    /**
     * @param  array<string, mixed>  $values
     */
    public function __construct(public ?string $id, public array $values) {}
}
