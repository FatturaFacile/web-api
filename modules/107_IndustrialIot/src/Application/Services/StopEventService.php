<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Application\Services;

use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\IndustrialIot\Domain\Enums\StopCategory;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Models\MachineStopEvent;

/**
 * Stop events: the list for the board and the one-click assignment of the operator reason.
 */
final class StopEventService
{
    /**
     * @param  array<string, mixed>  $filters  open, requires_reason, gateway_id, from, to
     * @return LengthAwarePaginator<int, MachineStopEvent>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return MachineStopEvent::query()
            ->with('gateway')
            ->when(! empty($filters['open']), static fn ($q) => $q->whereNull('ended_at'))
            ->when(! empty($filters['requires_reason']), static fn ($q) => $q->where('requires_operator_reason', true))
            ->when(! empty($filters['gateway_id']), static fn ($q) => $q->where('gateway_id', $filters['gateway_id']))
            ->when(! empty($filters['from']), static fn ($q) => $q->where('started_at', '>=', $filters['from']))
            ->when(! empty($filters['to']), static fn ($q) => $q->where('started_at', '<=', $filters['to']))
            ->orderByDesc('started_at')
            ->paginate($perPage);
    }

    public function find(string $id): MachineStopEvent
    {
        return MachineStopEvent::query()->with('gateway')->find($id) ?? throw IndustrialIotException::because('stop_event_not_found', [], 404);
    }

    public function assignReason(string $id, string $reasonCode, ?string $notes): MachineStopEvent
    {
        $stop = $this->find($id);

        if ($stop->stop_category === StopCategory::PLANNED_MAINTENANCE) {
            throw IndustrialIotException::because('stop_reason_not_allowed');
        }

        $stop->forceFill(['operator_reason_code' => $reasonCode, 'operator_notes' => $notes, 'requires_operator_reason' => false])->save();

        return $stop->refresh()->load('gateway');
    }
}
