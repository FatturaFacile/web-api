<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Handlers;

use App\Models\PosSession;
use Modules\PosTerminal\Application\Queries\GetPosSessionXReportQuery;
use Modules\PosTerminal\Application\Services\PosReportService;
use Modules\PosTerminal\Domain\Exceptions\PosException;

/**
 * GetPosSessionXReportQuery: mid-shift totals by tender and VAT rate, cash float and drops, order and parked-order counts, without closing.
 */
final readonly class GetPosSessionXReportHandler
{
    public function __construct(private PosReportService $reports) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(GetPosSessionXReportQuery $query): array
    {
        $session = PosSession::query()->find($query->posSessionId) ?? throw PosException::because('session_not_found', [], 404);

        return $this->reports->xReport($session, $query->blind);
    }
}
