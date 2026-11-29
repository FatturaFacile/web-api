<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Modules\Wms\Models\PickingTask;
use Modules\Wms\Models\PickingTaskLine;
use Modules\Wms\Models\PickingTaskLineAllocation;
use Modules\Wms\Models\PickingWave;
use Modules\Wms\Models\PickingWaveOrder;
use Modules\Wms\Picking\Enums\PickingStrategy;
use Modules\Wms\Picking\Enums\WaveOrderStatus;
use Modules\Wms\Picking\Enums\WaveStatus;

/**
 * Derives the state of the tasks, the orders and the wave from their pick lines after every pick:
 *  - a task completes when none of its lines is pending or skipped;
 *  - an order is "picking" while some of its lines are closed, then "picked" (or "staged" for batch and zone waves,
 *    whose goods still need consolidating) or "short_picked" when anything of it came up short;
 *  - the wave is "in_progress" once picking started, "partially_picked" while some tasks are done and others are not,
 *    and "picked" when every line is closed.
 */
final class WaveProgressService
{
    private const array Open = ['pending', 'skipped'];

    public function refresh(string $waveId): PickingWave
    {
        /** @var PickingWave $wave */
        $wave = PickingWave::query()->whereKey($waveId)->lockForUpdate()->firstOrFail();
        $lines = PickingTaskLine::query()->where('picking_wave_id', $wave->id)->get();
        $tasks = PickingTask::query()->where('picking_wave_id', $wave->id)->get();

        foreach ($tasks as $task) {
            $taskLines = $lines->where('picking_task_id', $task->id);
            $open = $taskLines->filter(static fn (PickingTaskLine $line): bool => in_array($line->status, self::Open, true))->count();

            if ($taskLines->isNotEmpty() && $open === 0 && $task->status !== PickingTask::Completed && $task->status !== PickingTask::Cancelled) {
                $task->update(['status' => PickingTask::Completed, 'completed_at' => Carbon::now()]);
            } elseif ($task->status === PickingTask::Pending && $taskLines->contains(static fn (PickingTaskLine $line): bool => ! in_array($line->status, ['pending'], true))) {
                $task->update(['status' => PickingTask::InProgress, 'started_at' => $task->started_at ?? Carbon::now()]);
            }
        }

        $this->refreshOrders($wave, $lines);

        if (in_array($wave->status, [WaveStatus::Released->value, WaveStatus::InProgress->value, WaveStatus::PartiallyPicked->value], true)) {
            $openLines = $lines->filter(static fn (PickingTaskLine $line): bool => in_array($line->status, self::Open, true))->count();
            $anyClosed = $lines->contains(static fn (PickingTaskLine $line): bool => ! in_array($line->status, ['pending'], true));
            $doneTasks = PickingTask::query()->where('picking_wave_id', $wave->id)->where('status', PickingTask::Completed)->count();

            $status = match (true) {
                $lines->isNotEmpty() && $openLines === 0 => WaveStatus::Picked,
                $doneTasks > 0 => WaveStatus::PartiallyPicked,
                $anyClosed || $tasks->contains(static fn (PickingTask $task): bool => $task->status === PickingTask::InProgress) => WaveStatus::InProgress,
                default => WaveStatus::from($wave->status),
            };

            $wave->update([
                'status' => $status->value,
                'started_at' => $wave->started_at ?? ($status !== WaveStatus::Released ? Carbon::now() : null),
            ]);
        }

        return $wave->refresh();
    }

    /**
     * @param  Collection<int, PickingTaskLine>  $lines
     */
    private function refreshOrders(PickingWave $wave, Collection $lines): void
    {
        $stats = [];
        $allocations = PickingTaskLineAllocation::query()->whereIn('picking_task_line_id', $lines->pluck('id'))->get()->groupBy('picking_task_line_id');

        foreach ($lines as $line) {
            $closed = ! in_array($line->status, self::Open, true);

            if ($line->sales_order_id !== null) {
                $stats[(string) $line->sales_order_id][] = ['closed' => $closed, 'short' => $line->status === 'short_picked'];

                continue;
            }

            foreach ($allocations->get($line->id, []) as $allocation) {
                $stats[(string) $allocation->sales_order_id][] = [
                    'closed' => $closed,
                    'short' => $closed && bccomp((string) $allocation->quantity_picked, (string) $allocation->quantity, 4) < 0,
                ];
            }
        }

        $consolidated = in_array($wave->strategy, [PickingStrategy::Batch->value, PickingStrategy::Zone->value], true);
        $changeable = [WaveOrderStatus::Pending->value, WaveOrderStatus::Picking->value, WaveOrderStatus::Picked->value, WaveOrderStatus::Staged->value, WaveOrderStatus::ShortPicked->value];

        foreach (PickingWaveOrder::query()->where('picking_wave_id', $wave->id)->get() as $waveOrder) {
            $entries = $stats[(string) $waveOrder->sales_order_id] ?? [];

            if ($entries === [] || ! in_array($waveOrder->status, $changeable, true)) {
                continue;
            }

            $closed = count(array_filter($entries, static fn (array $entry): bool => $entry['closed']));
            $short = count(array_filter($entries, static fn (array $entry): bool => $entry['short'])) > 0;

            $status = match (true) {
                $closed === count($entries) && $short => WaveOrderStatus::ShortPicked,
                $closed === count($entries) => $consolidated ? WaveOrderStatus::Staged : WaveOrderStatus::Picked,
                $closed > 0 => WaveOrderStatus::Picking,
                default => WaveOrderStatus::Pending,
            };

            if ($waveOrder->status !== $status->value) {
                $waveOrder->update(['status' => $status->value]);
            }
        }
    }
}
