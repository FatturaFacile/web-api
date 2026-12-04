<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Queries;

/**
 * Lightweight snapshot of everything a terminal needs to sell offline.
 */
final readonly class GetPosProductCatalogSnapshotQuery
{
    public function __construct(public string $posTerminalId) {}
}
