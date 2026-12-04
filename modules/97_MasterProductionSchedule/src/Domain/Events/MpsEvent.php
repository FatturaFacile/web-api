<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Events;

use Modules\Manufacturing\Events\BaseManufacturingEvent;

/**
 * Integration event of the master production schedule for the outbox: a plan was recalculated, a cell was overridden inside the
 * frozen fence, or the plan was released to MRP. The payload is a plain array of scalars.
 */
final class MpsEvent extends BaseManufacturingEvent
{
    public const string Recalculated = 'mps.recalculated';

    public const string FrozenOverride = 'mps.frozen.overridden';

    public const string ReleasedToMrp = 'mps.released_to_mrp';

    /**
     * @param  array<string, mixed>  $payload
     */
    public function __construct(
        private readonly string $eventName,
        private readonly string $aggregateType,
        private readonly string $aggregateId,
        private readonly array $payload,
        string $tenantId,
    ) {
        parent::__construct($tenantId);
    }

    public function getAggregateType(): string
    {
        return $this->aggregateType;
    }

    public function getAggregateId(): string
    {
        return $this->aggregateId;
    }

    public function getEventName(): string
    {
        return $this->eventName;
    }

    /**
     * @return array<string, mixed>
     */
    public function toPayload(): array
    {
        return $this->payload;
    }
}
