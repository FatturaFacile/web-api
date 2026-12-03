<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Commands;

/**
 * Sign one phase of the WHO Surgical Safety Checklist.
 */
final readonly class CompleteChecklistPhaseCommand
{
    /**
     * @param  list<array{key: string, checked: bool, note?: string|null}>  $items
     */
    public function __construct(
        public string $procedureId,
        public string $phase,
        public array $items,
        public ?string $userId,
    ) {}
}
