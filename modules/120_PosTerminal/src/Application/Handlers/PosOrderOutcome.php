<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use Modules\PosTerminal\Domain\Enums\SyncStatus;
use Modules\PosTerminal\Models\PosOrder;

/**
 * Result of completing one order: the stored order, whether it was stored by this call and the conflicts flagged for the manager.
 */
final readonly class PosOrderOutcome
{
    /**
     * @param  list<array{code: string, message: string, product_id?: string}>  $conflicts
     */
    public function __construct(
        public SyncStatus $status,
        public PosOrder $order,
        public bool $created,
        public array $conflicts = [],
    ) {}
}
