<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Infrastructure\Gateways;

use Carbon\CarbonImmutable;
use Modules\Workshop\Models\WorkshopBay;
use Modules\Workshop\Models\WorkshopJobSlot;
use Modules\WorkshopTireShop\Domain\Contracts\WorkshopBayGateway;

/**
 * The bays and the job slots of the workshop module (Mod 33) behind the bay gateway of the vertical.
 */
final class WorkshopModuleBayGateway implements WorkshopBayGateway
{
    public function bays(): array
    {
        return WorkshopBay::query()->orderBy('code')->get()->map(fn (WorkshopBay $bay): array => $this->row($bay))->all();
    }

    public function find(string $bayId): ?array
    {
        $bay = WorkshopBay::query()->find($bayId);

        return $bay === null ? null : $this->row($bay);
    }

    public function create(string $code, string $name): array
    {
        return $this->row(WorkshopBay::query()->create(['code' => $code, 'name' => $name, 'is_active' => true]));
    }

    public function rename(string $bayId, string $name, bool $isActive): void
    {
        WorkshopBay::query()->whereKey($bayId)->update(['name' => $name, 'is_active' => $isActive]);
    }

    public function externalSlots(string $bayId, CarbonImmutable $from, CarbonImmutable $to): int
    {
        return WorkshopJobSlot::query()
            ->where('bay_id', $bayId)
            ->whereIn('status', WorkshopJobSlot::Holding)
            ->where('starts_at', '<', $to)
            ->where('ends_at', '>', $from)
            ->count();
    }

    /**
     * @return array{id: string, code: string, name: string, is_active: bool}
     */
    private function row(WorkshopBay $bay): array
    {
        return ['id' => (string) $bay->id, 'code' => $bay->code, 'name' => $bay->name, 'is_active' => $bay->is_active];
    }
}
