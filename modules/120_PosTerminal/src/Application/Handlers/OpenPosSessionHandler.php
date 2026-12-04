<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\PosSession;
use App\Models\PosTerminal;
use Modules\PosTerminal\Application\Commands\OpenPosSessionCommand;
use Modules\PosTerminal\Application\Services\PosSessionService;
use Modules\PosTerminal\Domain\Exceptions\PosException;

/**
 * OpenPosSessionCommand: no other session may hold the terminal; the opening cash float starts the drawer.
 */
final readonly class OpenPosSessionHandler
{
    public function __construct(private PosSessionService $sessions) {}

    public function handle(OpenPosSessionCommand $command): PosSession
    {
        $terminal = PosTerminal::query()->find($command->posTerminalId) ?? throw PosException::because('terminal_not_found', [], 404);

        return $this->sessions->open($terminal, $command->openingCashFloat, $command->clientOfflineUuid, $command->cashierUserId);
    }
}
