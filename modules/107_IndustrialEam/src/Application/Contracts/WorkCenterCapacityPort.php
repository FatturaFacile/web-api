<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Contracts;

use DateTimeInterface;
use Modules\IndustrialEam\Domain\Enums\CapacityBlockKind;
use Modules\IndustrialEam\Models\EamCapacityBlock;

/**
 * The capacity calendar of the work centers (Mod 060): the EAM takes capacity away while a machine is down for maintenance. The shipped adapter keeps the
 * blocks in the module's own table, ready for the planning to read; another adapter can push them into an external scheduler.
 */
interface WorkCenterCapacityPort
{
    /** A block from the start until the end (null = until the machine restarts). */
    public function block(?string $workCenterId, string $assetId, ?string $workOrderId, CapacityBlockKind $kind, DateTimeInterface $startsAt, ?DateTimeInterface $endsAt): EamCapacityBlock;

    /** Whether the work order already holds a block (open or released). */
    public function hasBlockForWorkOrder(string $workOrderId): bool;

    /** Closes the open blocks of a work order at the given time. */
    public function releaseForWorkOrder(string $workOrderId, DateTimeInterface $at): int;

    /** Closes all the open blocks of an asset at the given time. */
    public function releaseForAsset(string $assetId, DateTimeInterface $at): int;

    /**
     * Blocks overlapping a period (the open ended ones count until now).
     *
     * @return list<EamCapacityBlock>
     */
    public function overlapping(DateTimeInterface $from, DateTimeInterface $to, ?string $workCenterId = null): array;
}
