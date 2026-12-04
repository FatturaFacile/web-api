<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Commands;

/**
 * Opens the cashier shift of a terminal with the cash float counted into the drawer.
 */
final readonly class OpenPosSessionCommand
{
    public function __construct(
        public string $posTerminalId,
        public string $openingCashFloat,
        public ?string $clientOfflineUuid,
        public string $cashierUserId,
    ) {}
}
