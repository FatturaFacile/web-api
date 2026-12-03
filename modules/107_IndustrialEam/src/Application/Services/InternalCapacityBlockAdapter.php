<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use Carbon\CarbonImmutable;
use DateTimeInterface;
use Illuminate\Database\Eloquent\Builder;
use Modules\IndustrialEam\Application\Contracts\WorkCenterCapacityPort;
use Modules\IndustrialEam\Domain\Enums\CapacityBlockKind;
use Modules\IndustrialEam\Models\EamCapacityBlock;

/**
 * Keeps the maintenance blocks of the work center calendar in the module's own table.
 */
final class InternalCapacityBlockAdapter implements WorkCenterCapacityPort
{
    public function block(?string $workCenterId, string $assetId, ?string $workOrderId, CapacityBlockKind $kind, DateTimeInterface $startsAt, ?DateTimeInterface $endsAt): EamCapacityBlock
    {
        return EamCapacityBlock::query()->create([
            'work_center_id' => $workCenterId,
            'asset_id' => $assetId,
            'work_order_id' => $workOrderId,
            'kind' => $kind,
            'starts_at' => $startsAt,
            'ends_at' => $endsAt,
        ]);
    }

    public function hasBlockForWorkOrder(string $workOrderId): bool
    {
        return EamCapacityBlock::query()->where('work_order_id', $workOrderId)->exists();
    }

    public function releaseForWorkOrder(string $workOrderId, DateTimeInterface $at): int
    {
        return $this->release(EamCapacityBlock::query()->where('work_order_id', $workOrderId), $at);
    }

    public function releaseForAsset(string $assetId, DateTimeInterface $at): int
    {
        return $this->release(EamCapacityBlock::query()->where('asset_id', $assetId), $at);
    }

    public function overlapping(DateTimeInterface $from, DateTimeInterface $to, ?string $workCenterId = null): array
    {
        return EamCapacityBlock::query()
            ->when($workCenterId !== null, static fn (Builder $query) => $query->where('work_center_id', $workCenterId))
            ->where('starts_at', '<=', $to)
            ->where(static function (Builder $query) use ($from): void {
                $query->whereNull('ends_at')->whereNull('released_at')->orWhere('ends_at', '>=', $from)->orWhere('released_at', '>=', $from);
            })
            ->orderBy('starts_at')
            ->get()
            ->all();
    }

    /**
     * @param  Builder<EamCapacityBlock>  $query
     */
    private function release(Builder $query, DateTimeInterface $at): int
    {
        $moment = CarbonImmutable::instance($at);
        $count = 0;

        foreach ($query->whereNull('released_at')->get() as $block) {
            // A block released before it started has no length; otherwise it ends at the planned end or at the release, whichever is first.
            $end = match (true) {
                $moment->lessThan($block->starts_at) => $block->starts_at,
                $block->ends_at !== null && $block->ends_at->lessThan($moment) => $block->ends_at,
                default => $moment,
            };
            $block->forceFill(['released_at' => $moment, 'ends_at' => $end])->save();
            $count++;
        }

        return $count;
    }
}
