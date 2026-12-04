<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\Payroll\Exceptions\PayrollRunClosedException;
use Modules\Payroll\Models\PayrollInput;

/**
 * Hands the fringe benefit of a month to payroll. Switzerland: a wage input of the month on the wage type 4010 (private share of the
 * company car), which the salary certificate adds up in box 2.2 (Mod 076); the input is created once per result and updated when the
 * month is calculated again, and a closed payroll month blocks it with the reason. Italy: the amount is marked ready for the monthly
 * attendance validation of the Italian payroll (Mod 077), which reads it through the fringe feed.
 */
final readonly class PayrollFringeSync
{
    /** Wage type of the private share of the company car in the Swiss catalog (box 2.2). */
    public const string SwissWageType = '4010';

    public function sync(FleetFringeBenefitResult $result): FleetFringeBenefitResult
    {
        if (! FleetDecimal::isPositive((string) $result->net_benefit)) {
            $this->removeInput($result);

            return $this->mark($result, FleetFringeBenefitResult::PayrollNotApplicable, (string) __('fleet_fiscal_errors.payroll.no_benefit'));
        }

        if ($result->employee_id === null) {
            return $this->mark($result, FleetFringeBenefitResult::PayrollBlocked, (string) __('fleet_fiscal_errors.payroll.no_employee'));
        }

        if ($result->jurisdiction === 'IT') {
            return $result->payroll_status === FleetFringeBenefitResult::PayrollSynced
                ? $result
                : $this->mark($result, FleetFringeBenefitResult::PayrollReady, null);
        }

        [$year, $month] = FringeBenefitService::parsePeriod($result->period);
        $key = $this->key($result);
        $amount = FleetDecimal::round((string) $result->net_benefit);

        try {
            $input = PayrollInput::query()->where('tenant_id', $result->tenant_id)->where('employee_id', $result->employee_id)->where('year', $year)->where('month', $month)
                ->where('wage_type_code', self::SwissWageType)->where('note', 'like', $key.'%')->first();

            $values = ['quantity' => '1', 'rate' => $amount, 'amount' => $amount, 'note' => $key.' '.$this->plate($result)];

            if ($input === null) {
                PayrollInput::create($values + ['tenant_id' => $result->tenant_id, 'employee_id' => $result->employee_id, 'year' => $year, 'month' => $month, 'wage_type_code' => self::SwissWageType]);
            } else {
                $input->update($values);
            }
        } catch (PayrollRunClosedException $exception) {
            return $this->mark($result, FleetFringeBenefitResult::PayrollBlocked, $exception->getMessage());
        }

        return $this->mark($result, FleetFringeBenefitResult::PayrollSynced, null);
    }

    private function removeInput(FleetFringeBenefitResult $result): void
    {
        if ($result->jurisdiction !== 'CH' || $result->employee_id === null) {
            return;
        }

        [$year, $month] = FringeBenefitService::parsePeriod($result->period);

        try {
            PayrollInput::query()->where('tenant_id', $result->tenant_id)->where('employee_id', $result->employee_id)->where('year', $year)->where('month', $month)
                ->where('wage_type_code', self::SwissWageType)->where('note', 'like', $this->key($result).'%')->get()->each->delete();
        } catch (PayrollRunClosedException) {
            // The month is closed: the input stays with the payslip it was paid in.
        }
    }

    private function mark(FleetFringeBenefitResult $result, string $status, ?string $message): FleetFringeBenefitResult
    {
        $result->update([
            'payroll_status' => $status,
            'payroll_message' => $message === null ? null : mb_substr($message, 0, 255),
            'payroll_synced_at' => $status === FleetFringeBenefitResult::PayrollSynced ? now() : $result->payroll_synced_at,
        ]);

        return $result->refresh();
    }

    private function key(FleetFringeBenefitResult $result): string
    {
        return 'fleet:'.$result->id;
    }

    private function plate(FleetFringeBenefitResult $result): string
    {
        return (string) ($result->vehicle->license_plate);
    }
}
