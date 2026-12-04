<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Contracts;

use Carbon\CarbonImmutable;

/**
 * The service bays of the workshop module (workshop_bays), which stay the source of truth, and what that module has already planned on them.
 */
interface WorkshopBayGateway
{
    /**
     * @return list<array{id: string, code: string, name: string, is_active: bool}>
     */
    public function bays(): array;

    /**
     * @return array{id: string, code: string, name: string, is_active: bool}|null
     */
    public function find(string $bayId): ?array;

    /**
     * @return array{id: string, code: string, name: string, is_active: bool}
     */
    public function create(string $code, string $name): array;

    public function rename(string $bayId, string $name, bool $isActive): void;

    /**
     * Planned or running job slots of the workshop module on the bay that overlap the window.
     */
    public function externalSlots(string $bayId, CarbonImmutable $from, CarbonImmutable $to): int;
}
