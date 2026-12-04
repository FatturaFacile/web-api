<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

final readonly class UpdateSloObjectiveCommand
{
    /**
     * @param  array<string, mixed>  $values  availability_target, latency_target_ms, latency_compliance_target, window_days
     */
    public function __construct(public string $component, public array $values) {}
}
