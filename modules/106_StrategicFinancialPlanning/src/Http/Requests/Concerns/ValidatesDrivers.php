<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests\Concerns;

use Illuminate\Contracts\Validation\Validator;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;

/**
 * Checks that the driver names of a request exist in the driver catalog and that every value is inside the bounds of its driver.
 */
trait ValidatesDrivers
{
    public function withValidator(Validator $validator): void
    {
        $validator->after(function (Validator $validator): void {
            $definitions = DriverCatalog::definitions();

            foreach ((array) $this->input('drivers', []) as $key => $value) {
                $this->checkDriver($validator, "drivers.{$key}", (string) $key, $value, $definitions);
            }

            foreach ((array) $this->input('overrides', []) as $index => $override) {
                $override = (array) $override;
                $this->checkDriver($validator, "overrides.{$index}.value", (string) ($override['driver_key'] ?? ''), $override['value'] ?? null, $definitions);

                if (isset($override['month_from'], $override['month_to']) && (int) $override['month_from'] > (int) $override['month_to']) {
                    $validator->errors()->add("overrides.{$index}.month_to", __('strategic_financial_planning.errors.range_order'));
                }
            }
        });
    }

    /**
     * @param  array<string, array{group: string, unit: string, min: float, max: float, step: float, time_varying: bool}>  $definitions
     */
    private function checkDriver(Validator $validator, string $field, string $key, mixed $value, array $definitions): void
    {
        if (! isset($definitions[$key])) {
            $validator->errors()->add($field, __('strategic_financial_planning.errors.unknown_driver', ['driver' => $key]));

            return;
        }

        if (! is_numeric($value)) {
            return;
        }

        if ((float) $value < $definitions[$key]['min'] || (float) $value > $definitions[$key]['max']) {
            $validator->errors()->add($field, __('strategic_financial_planning.errors.driver_out_of_range', [
                'driver' => $key, 'min' => $definitions[$key]['min'], 'max' => $definitions[$key]['max'],
            ]));
        }
    }
}
