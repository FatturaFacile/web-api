<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Domain\Enums\OssRegimeType;

/**
 * Compile the OSS (Union scheme) or IOSS return of a calendar quarter ("2026-Q1") from the cross-border ledger.
 */
final readonly class CompileQuarterlyOssIossDeclarationCommand
{
    public function __construct(public OssRegimeType $regimeType, public string $quarterPeriod, public ?string $actorUserId = null) {}
}
