<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Strategies;

use Carbon\CarbonImmutable;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\RegulatoryTariffRepository;
use Modules\WorkshopTireShop\Domain\Contracts\VehicleRegulatoryStrategy;
use Modules\WorkshopTireShop\Domain\Enums\VatRegime;
use Modules\WorkshopTireShop\Domain\Enums\VehicleClass;
use Modules\WorkshopTireShop\Domain\Services\InspectionSchedule;
use Modules\WorkshopTireShop\Domain\ValueObjects\TypeApproval;
use Modules\WorkshopTireShop\Domain\ValueObjects\VehicleFacts;

/**
 * What the Swiss and the Italian regime share: the inspection chain built from the configured intervals and the type approval parsing helpers.
 */
abstract class AbstractRegulatoryStrategy implements VehicleRegulatoryStrategy
{
    /**
     * @param  array<string, array{first_years: int, then_years: list<int>, rule: string}>  $inspection  rules of the country by vehicle class
     * @param  array<string, float>  $vatRates  percent by regime (standard, reduced, exempt)
     */
    public function __construct(
        protected readonly Clock $clock,
        protected readonly RegulatoryTariffRepository $tariffs,
        protected readonly array $inspection,
        protected readonly array $vatRates,
    ) {
    }

    public function inspectionDue(VehicleFacts $facts): ?CarbonImmutable
    {
        if ($facts->firstRegistrationDate === null) {
            return null;
        }

        $rule = $this->ruleOf($facts->vehicleClass);

        return (new InspectionSchedule($rule['first_years'], $rule['then_years']))->nextDueOnOrAfter($facts->firstRegistrationDate, $this->clock->today());
    }

    public function inspectionRuleLabelKey(VehicleClass $class = VehicleClass::PASSENGER): string
    {
        return 'workshopTireShop.rule.'.$this->inspectionRuleCode($class);
    }

    public function inspectionRuleCode(VehicleClass $class = VehicleClass::PASSENGER): string
    {
        return $this->ruleOf($class)['rule'];
    }

    /**
     * @return array{first_years: int, then_years: list<int>, rule: string}
     */
    protected function ruleOf(VehicleClass $class): array
    {
        return $this->inspection[$class->value] ?? $this->inspection[VehicleClass::PASSENGER->value];
    }

    protected function vatRate(VatRegime $regime): string
    {
        return number_format($this->vatRates[$regime->value] ?? 0.0, 2, '.', '');
    }

    /**
     * Uppercase, without spaces, dots and dashes (the characters a user types to read the code).
     */
    protected function normalizeCode(string $raw): string
    {
        return strtoupper((string) preg_replace('/[\s.\-]+/', '', $raw));
    }

    /**
     * European whole vehicle type approval number (e1*2007/46*0123*05): the same format in both countries.
     */
    protected function parseEuApproval(string $raw, string $normalized): ?TypeApproval
    {
        return preg_match('/^E\d{1,2}\*\d{2,4}\/\d{2,4}\*\d{3,5}(\*\d{2,3})?$/', $normalized) === 1
            ? new TypeApproval($raw, $normalized, true, 'eu_wvta')
            : null;
    }
}
