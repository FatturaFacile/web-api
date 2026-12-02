<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

use DateTimeImmutable;
use Modules\DebtAndLeasing\Application\Services\GuaranteeService;
use Modules\DebtAndLeasing\Domain\Enums\GuaranteeStatus;
use Modules\DebtAndLeasing\Domain\Services\FinancialActuarialEngine;
use Modules\DebtAndLeasing\Models\BankGuaranteeAlert;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\GuaranteeFacilityLine;

/**
 * Raises (idempotently, one alert per guarantee, type and date) the alerts that make the CFO ask the bank for the return
 * of the original deed in time: the commissions stop only when the guarantee is released.
 */
final readonly class CheckBankGuaranteeExpiriesAndReleaseAlertsHandler
{
    public function __construct(private GuaranteeService $guarantees, private FinancialActuarialEngine $engine) {}

    /**
     * @return array{guarantees_checked: int, alerts_created: int, status_changes: int, facilities_checked: int}
     */
    public function handle(CheckBankGuaranteeExpiriesAndReleaseAlertsCommand $command): array
    {
        $today = new DateTimeImmutable($command->asOf);
        $soonDays = (int) config('debt_and_leasing.guarantees.expiring_soon_days');
        $leadDays = (int) config('debt_and_leasing.guarantees.renewal_notice_lead_days');
        $created = 0;
        $changes = 0;
        $checked = 0;

        $outstanding = BankGuaranteeSurety::query()->outstanding()->get();
        foreach ($outstanding as $guarantee) {
            $checked++;
            $expiry = new DateTimeImmutable($guarantee->expiry_date->toDateString());
            $daysToExpiry = (int) $today->diff($expiry)->format('%r%a');
            $number = (string) $guarantee->guarantee_number;
            $perPeriod = $this->engine->round(bcmul((string) $guarantee->guaranteed_amount, bcdiv((string) $guarantee->commission_rate_percent, '100', FinancialActuarialEngine::CALC_SCALE), FinancialActuarialEngine::CALC_SCALE));

            if ($daysToExpiry < 0 && ! $guarantee->auto_renewal_flag) {
                $created += $this->raise($guarantee, BankGuaranteeAlert::EXPIRED_NOT_RELEASED, 'critical', $expiry, ['guarantee_number' => $number, 'days_overdue' => -$daysToExpiry, 'commission_per_period' => $perPeriod]);
            } elseif ($daysToExpiry >= 0 && $daysToExpiry <= $soonDays) {
                $created += $this->raise($guarantee, BankGuaranteeAlert::EXPIRY_APPROACHING, $daysToExpiry <= 7 ? 'critical' : 'warning', $expiry, ['guarantee_number' => $number, 'days_left' => $daysToExpiry]);
                if ($guarantee->status === GuaranteeStatus::ACTIVE) {
                    $guarantee->status = GuaranteeStatus::EXPIRING_SOON;
                    $guarantee->save();
                    $changes++;
                }
            }

            if ($guarantee->auto_renewal_flag && $guarantee->auto_renewal_notice_days > 0) {
                $deadline = $expiry->modify(sprintf('-%d days', $guarantee->auto_renewal_notice_days));
                $daysToDeadline = (int) $today->diff($deadline)->format('%r%a');
                if ($daysToDeadline <= $leadDays && $daysToExpiry >= 0) {
                    $created += $this->raise($guarantee, BankGuaranteeAlert::RENEWAL_NOTICE_DEADLINE, $daysToDeadline <= 0 ? 'critical' : 'warning', $deadline, ['guarantee_number' => $number, 'notice_days' => $guarantee->auto_renewal_notice_days, 'days_to_deadline' => $daysToDeadline, 'commission_per_period' => $perPeriod]);
                }
            }

            $completion = $guarantee->project_completion_expected_date;
            if ($completion !== null && $guarantee->released_returned_at === null && $completion->toDateString() <= $today->format('Y-m-d')) {
                $created += $this->raise($guarantee, BankGuaranteeAlert::RELEASE_REQUEST_DUE, 'critical', new DateTimeImmutable($completion->toDateString()), ['guarantee_number' => $number, 'commission_per_period' => $perPeriod]);
                if ($guarantee->status !== GuaranteeStatus::PENDING_RELEASE) {
                    $guarantee->status = GuaranteeStatus::PENDING_RELEASE;
                    $guarantee->save();
                    $changes++;
                }
            }
        }

        $facilities = GuaranteeFacilityLine::query()->where('is_active', true)->get();
        foreach ($facilities as $facility) {
            $created += $this->checkFacility($facility, $today);
        }

        return ['guarantees_checked' => $checked, 'alerts_created' => $created, 'status_changes' => $changes, 'facilities_checked' => $facilities->count()];
    }

    private function checkFacility(GuaranteeFacilityLine $facility, DateTimeImmutable $today): int
    {
        $ceiling = (string) $facility->ceiling_amount;
        if (bccomp($ceiling, '0', 4) <= 0) {
            return 0;
        }
        $used = $this->guarantees->facilityUsage((string) $facility->id);
        $percent = bcmul(bcdiv($used, $ceiling, 6), '100', 2);
        $month = $today->format('Y-m');
        $params = ['facility' => (string) $facility->code, 'used' => $used, 'ceiling' => $ceiling, 'percent' => $percent];

        $type = null;
        $severity = 'warning';
        if (bccomp($percent, '100', 2) > 0) {
            $type = BankGuaranteeAlert::FACILITY_EXCEEDED;
            $severity = 'critical';
        } elseif (bccomp($percent, (string) config('debt_and_leasing.guarantees.facility_warning_percent'), 2) >= 0) {
            $type = BankGuaranteeAlert::FACILITY_UTILIZATION_HIGH;
        }
        if ($type === null) {
            return 0;
        }

        $alert = BankGuaranteeAlert::query()->firstOrCreate(
            ['tenant_id' => $facility->tenant_id, 'dedupe_key' => $type.':facility:'.$facility->id.':'.$month],
            ['company_id' => $facility->company_id, 'credit_facility_line_id' => $facility->id, 'alert_type' => $type, 'severity' => $severity, 'due_date' => $today->format('Y-m-d'), 'params' => $params, 'status' => BankGuaranteeAlert::OPEN],
        );

        return $alert->wasRecentlyCreated ? 1 : 0;
    }

    /**
     * @param  array<string, mixed>  $params
     */
    private function raise(BankGuaranteeSurety $guarantee, string $type, string $severity, DateTimeImmutable $due, array $params): int
    {
        $alert = BankGuaranteeAlert::query()->firstOrCreate(
            ['tenant_id' => $guarantee->tenant_id, 'dedupe_key' => $type.':'.$guarantee->id.':'.$due->format('Y-m-d')],
            ['company_id' => $guarantee->company_id, 'bank_guarantee_id' => $guarantee->id, 'alert_type' => $type, 'severity' => $severity, 'due_date' => $due->format('Y-m-d'), 'params' => $params, 'status' => BankGuaranteeAlert::OPEN],
        );

        return $alert->wasRecentlyCreated ? 1 : 0;
    }
}
