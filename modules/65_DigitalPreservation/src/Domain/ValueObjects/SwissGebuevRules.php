<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Domain\ValueObjects;

use Carbon\CarbonImmutable;
use Carbon\CarbonInterface;
use Modules\DigitalPreservation\Domain\Enums\JurisdictionMode;

/**
 * Swiss rule set of the preservation (GeBüV/Olico, CO Art. 958f): a fixed 10-year retention counted from the end of the
 * business year, a procedure documentation dossier and periodic availability/readability/integrity checks. Used whenever
 * {@see JurisdictionMode::appliesSwitzerland()}; the Italian AgID path does not use it.
 *
 * The business year is assumed to be the calendar year. Which GeBüV article each manifest field answers has to be
 * confirmed by the legal owner of the preservation procedure.
 */
final readonly class SwissGebuevRules
{
    public const int RetentionYears = 10;

    public function __construct(public int $checkIntervalDays = 365) {}

    /**
     * Retention is never shorter than 10 years.
     */
    public function retentionYears(int $requestedYears = self::RetentionYears): int
    {
        return max($requestedYears, self::RetentionYears);
    }

    /**
     * Last day of the retention: end of the business year in which the period ends, plus the retention years.
     */
    public function retentionUntil(CarbonInterface $periodEnd, int $requestedYears = self::RetentionYears): CarbonImmutable
    {
        return CarbonImmutable::parse($periodEnd)->endOfYear()->startOfDay()->addYears($this->retentionYears($requestedYears));
    }

    /**
     * Retention lock under the jurisdiction of a batch. The Italian rule is unchanged; a dual batch takes the longer lock.
     */
    public function lockUntil(JurisdictionMode $jurisdiction, CarbonInterface $periodEnd, int $requestedYears): CarbonImmutable
    {
        $italian = (new RetentionPolicy($requestedYears))->lockUntil($periodEnd);

        if (! $jurisdiction->appliesSwitzerland()) {
            return $italian;
        }

        $swiss = $this->retentionUntil($periodEnd, $requestedYears);

        return $jurisdiction->appliesItaly() && $italian->greaterThan($swiss) ? $italian : $swiss;
    }

    /**
     * Sections the procedure documentation must describe.
     *
     * @return list<string>
     */
    public function requiredDossierSections(): array
    {
        return ['organisation_description', 'responsibilities', 'process_description', 'technical_description', 'security_measures', 'periodic_check_policy'];
    }

    /**
     * Whether a periodic check is due: never done, or older than the interval.
     */
    public function isCheckDue(?CarbonInterface $lastCheck, ?CarbonInterface $now = null): bool
    {
        if ($lastCheck === null) {
            return true;
        }

        return CarbonImmutable::parse($lastCheck)->addDays($this->checkIntervalDays)->lessThanOrEqualTo(CarbonImmutable::parse($now ?? now()));
    }
}
