<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Commands;

/**
 * Records a mid-shift cash in, cash out or safe drop (idempotent per `client_offline_uuid`).
 */
final readonly class RecordCashInOutDropCommand
{
    /**
     * @param  array{client_offline_uuid: string, type: string, amount: string, reason?: ?string, reference?: ?string, occurred_at?: ?string}  $movement
     */
    public function __construct(
        public string $posSessionId,
        public array $movement,
        public ?string $userId,
    ) {}
}
