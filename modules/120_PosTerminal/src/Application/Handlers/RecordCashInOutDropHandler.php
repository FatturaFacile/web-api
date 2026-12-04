<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\PosSession;
use Modules\PosTerminal\Application\Commands\RecordCashInOutDropCommand;
use Modules\PosTerminal\Application\Services\PosSessionService;
use Modules\PosTerminal\Domain\Exceptions\PosException;
use Modules\PosTerminal\Models\PosCashMovement;

/**
 * RecordCashInOutDropCommand: cash in (pay-in), cash out (pay-out) or safe drop during the shift; the expected closing cash follows.
 */
final readonly class RecordCashInOutDropHandler
{
    public function __construct(private PosSessionService $sessions) {}

    /**
     * @return array{movement: PosCashMovement, created: bool}
     */
    public function handle(RecordCashInOutDropCommand $command): array
    {
        $session = PosSession::query()->find($command->posSessionId) ?? throw PosException::because('session_not_found', [], 404);

        return $this->sessions->recordMovement($session, $command->movement, $command->userId);
    }
}
