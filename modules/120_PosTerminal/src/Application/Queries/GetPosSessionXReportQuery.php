<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Queries;

/**
 * Real-time X report of a session, without closing it.
 */
final readonly class GetPosSessionXReportQuery
{
    public function __construct(public string $posSessionId, public bool $blind = false) {}
}
