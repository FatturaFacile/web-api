<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonInterface;
use Modules\ServiceManagement\Services\Helpdesk\HolidayCatalog;
use Modules\SoftwareMspOperations\Domain\Enums\MultiplierMode;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;
use Modules\SoftwareMspOperations\Domain\Services\TimeBandClassifier;
use Modules\SoftwareMspOperations\Domain\ValueObjects\BusinessWindow;
use Modules\SoftwareMspOperations\Domain\ValueObjects\DeductionPolicy;
use Modules\SoftwareMspOperations\Models\MspContract;

/**
 * Turns the stored rules of a prepaid-hours contract into the value objects of the domain: the deduction policy, the working window and the time band
 * of a moment (public holidays of the contract country and region included).
 */
final class ContractRules
{
    /** @var array<string, array<string, true>> */
    private array $holidayCache = [];

    public function __construct(private readonly TimeBandClassifier $classifier, private readonly HolidayCatalog $holidays) {}

    public function policy(MspContract $contract): DeductionPolicy
    {
        $defaults = (array) config('msp_operations.contract_defaults');

        return new DeductionPolicy(
            (int) $contract->increment_minutes,
            (int) $contract->grace_minutes,
            $this->stringMap([...(array) $defaults['band_multipliers'], ...(array) $contract->band_multipliers]),
            $this->stringMap([...(array) $defaults['priority_multipliers'], ...(array) $contract->priority_multipliers]),
            $contract->multiplier_mode ?? MultiplierMode::HIGHEST,
        );
    }

    public function window(MspContract $contract): BusinessWindow
    {
        return BusinessWindow::fromArray($contract->business_hours ?: (array) config('msp_operations.contract_defaults.business_hours'), (string) ($contract->timezone ?: 'Europe/Rome'));
    }

    public function band(MspContract $contract, CarbonInterface $at): TimeBand
    {
        $window = $this->window($contract);
        $local = $at->copy()->setTimezone($window->timezone);

        return $this->classifier->classify($at, $window, $this->holidaysOf((string) $contract->holiday_country, $contract->holiday_region, (int) $local->year));
    }

    /**
     * @return array<string, true>
     */
    private function holidaysOf(string $country, ?string $region, int $year): array
    {
        $key = $country.'|'.$region.'|'.$year;

        if (! isset($this->holidayCache[$key])) {
            $set = [];

            if ($this->holidays->supports($country, $region)) {
                foreach ($this->holidays->forYear(strtoupper($country), $region, $year) as $date) {
                    $set[(string) $date] = true;
                }
            }

            $this->holidayCache[$key] = $set;
        }

        return $this->holidayCache[$key];
    }

    /**
     * @param  array<array-key, mixed>  $values
     * @return array<string, string>
     */
    private function stringMap(array $values): array
    {
        $map = [];

        foreach ($values as $key => $value) {
            $map[(string) $key] = (string) $value;
        }

        return $map;
    }
}
