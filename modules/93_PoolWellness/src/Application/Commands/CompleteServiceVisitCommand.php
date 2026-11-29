<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Commands;

/**
 * Complete a service visit: water readings, checklist, consumables (with the van stock deduction), photos and the register facts of the visit.
 */
final readonly class CompleteServiceVisitCommand
{
    /**
     * @param  array<string, mixed>|null  $readings
     * @param  list<array{code: string, done: bool, note?: string|null}>  $checklist
     * @param  list<array<string, mixed>>  $consumables
     * @param  list<array{kind: string, data_url: string}>  $photos
     */
    public function __construct(
        public string $visitId,
        public ?string $completedAt,
        public ?array $readings,
        public array $checklist,
        public array $consumables,
        public ?string $vanWarehouseId,
        public array $photos,
        public ?string $technicianNotes,
        public ?bool $backwashPerformed,
        public ?float $waterMakeupM3,
        public ?string $userId,
    ) {}
}
