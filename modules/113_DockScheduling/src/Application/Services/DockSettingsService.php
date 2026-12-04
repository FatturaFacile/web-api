<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use Modules\DockScheduling\Models\DockSchedulingSetting;

/**
 * Tenant settings of the module (grace period, arrival tolerance, lifetime of the carrier link) over the defaults of config/dock_scheduling.php.
 */
final class DockSettingsService
{
    /**
     * @return array{grace_period_minutes: int, late_arrival_tolerance_minutes: int, booking_link_ttl_hours: int}
     */
    public function current(): array
    {
        $row = DockSchedulingSetting::query()->first();

        return [
            'grace_period_minutes' => (int) ($row->grace_period_minutes ?? config('dock_scheduling.grace_period_minutes')),
            'late_arrival_tolerance_minutes' => (int) ($row->late_arrival_tolerance_minutes ?? config('dock_scheduling.late_arrival_tolerance_minutes')),
            'booking_link_ttl_hours' => (int) ($row->booking_link_ttl_hours ?? config('dock_scheduling.booking_link_ttl_hours')),
        ];
    }

    public function gracePeriodMinutes(): int
    {
        return $this->current()['grace_period_minutes'];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array{grace_period_minutes: int, late_arrival_tolerance_minutes: int, booking_link_ttl_hours: int}
     */
    public function update(array $data, ?string $userId): array
    {
        $row = DockSchedulingSetting::query()->first() ?? new DockSchedulingSetting;
        $row->fill(array_intersect_key($data, array_flip(['grace_period_minutes', 'late_arrival_tolerance_minutes', 'booking_link_ttl_hours'])));
        $row->updated_by = $userId;

        if (! $row->exists) {
            $row->created_by = $userId;
        }

        $row->save();

        return $this->current();
    }
}
