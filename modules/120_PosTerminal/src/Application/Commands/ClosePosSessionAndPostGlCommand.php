<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Commands;

/**
 * Blind Z closure: the cashier states the counted cash without knowing the expected cash; the session is closed, the Z report generated and
 * the General Ledger entry posted.
 */
final readonly class ClosePosSessionAndPostGlCommand
{
    /**
     * @param  list<array{value: string, count: int}>|null  $denominations
     */
    public function __construct(
        public string $posSessionId,
        public string $countedClosingCash,
        public ?array $denominations,
        public ?string $notes,
        public ?string $userId,
    ) {}
}
