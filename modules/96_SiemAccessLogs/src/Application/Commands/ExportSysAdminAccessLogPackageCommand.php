<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Commands;

use Carbon\CarbonInterface;

/**
 * Generates the inspection package of the administrator access log for a jurisdiction: `IT` (Garante Privacy, provvedimento 27/11/2008) or `CH`
 * (nLPD / OFDo art. 4, IFPDT).
 */
final readonly class ExportSysAdminAccessLogPackageCommand
{
    public function __construct(
        public string $tenantId,
        public string $jurisdiction,
        public string $actorUserId,
        public ?CarbonInterface $from = null,
        public ?CarbonInterface $to = null,
        public bool $administratorAccessOnly = true,
    ) {}
}
