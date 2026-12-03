<?php

declare(strict_types=1);

namespace Modules\SiemAccessLogs\Application\Services;

use InvalidArgumentException;
use Modules\SiemAccessLogs\Domain\Compliance\ComplianceAuditStrategyInterface;
use Modules\SiemAccessLogs\Domain\Compliance\ItalyGaranteSysAdminStrategy;
use Modules\SiemAccessLogs\Domain\Compliance\SwitzerlandNlpdJournalisationStrategy;

/**
 * The compliance regimes by jurisdiction (`IT`, `CH`).
 */
final class ComplianceStrategyRegistry
{
    /** @var array<string, ComplianceAuditStrategyInterface> */
    private array $strategies;

    public function __construct(ItalyGaranteSysAdminStrategy $italy, SwitzerlandNlpdJournalisationStrategy $switzerland)
    {
        $this->strategies = [$italy->jurisdiction() => $italy, $switzerland->jurisdiction() => $switzerland];
    }

    public function for(string $jurisdiction): ComplianceAuditStrategyInterface
    {
        return $this->strategies[strtoupper($jurisdiction)] ?? throw new InvalidArgumentException("Unsupported compliance jurisdiction [{$jurisdiction}].");
    }

    /**
     * @return list<string>
     */
    public function jurisdictions(): array
    {
        return array_keys($this->strategies);
    }
}
