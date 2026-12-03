<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\PrivateSecurityVigilance\Domain\Enums\ContractStatus;
use Modules\PrivateSecurityVigilance\Domain\Exceptions\PrivateSecurityException;
use Modules\PrivateSecurityVigilance\Domain\Services\VigilanceBillingCalculator;
use Modules\PrivateSecurityVigilance\Models\AlarmIntervention;
use Modules\PrivateSecurityVigilance\Models\ContractInvoice;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;

/**
 * Billing bridge to the core invoicing: the recurring fee of every active contract of the period and one line per callout beyond the free allowance
 * (plus the false alarm surcharge). The preview is a dry run of the very same plan; generating marks every billed callout with its invoice, so a
 * callout is never billed twice, and stores the invoice of the contract period, so a period is never billed twice.
 */
final class BillingService
{
    public function __construct(
        private readonly TenantContext $tenant,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly VigilanceBillingCalculator $calculator,
    ) {}

    /**
     * @return array{year: int, month: int, contracts: list<array<string, mixed>>, totals: array{net: string, vat: string, gross: string, invoices: int}}
     */
    public function preview(int $year, int $month, ?string $customerId, ?string $contractId): array
    {
        $plans = [];

        foreach ($this->contracts($customerId, $contractId) as $contract) {
            $plans[] = $this->plan($contract, $year, $month);
        }

        return ['year' => $year, 'month' => $month, 'contracts' => $plans, 'totals' => $this->totals($plans)];
    }

    /**
     * @return array{year: int, month: int, contracts: list<array<string, mixed>>, totals: array{net: string, vat: string, gross: string, invoices: int}}
     */
    public function generate(int $year, int $month, ?string $customerId, ?string $contractId, ?string $userId): array
    {
        $results = [];

        foreach ($this->contracts($customerId, $contractId) as $contract) {
            $results[] = DB::transaction(function () use ($contract, $year, $month, $userId): array {
                $locked = VigilanceContract::query()->whereKey($contract->id)->lockForUpdate()->first() ?? $contract;
                $plan = $this->plan($locked, $year, $month);

                return $plan['status'] === 'ready' ? $this->invoice($locked, $plan, $userId) : $plan;
            });
        }

        return ['year' => $year, 'month' => $month, 'contracts' => $results, 'totals' => $this->totals($results)];
    }

    /**
     * @return list<VigilanceContract>
     */
    private function contracts(?string $customerId, ?string $contractId): array
    {
        return VigilanceContract::query()->where('status', ContractStatus::ACTIVE->value)
            ->when($customerId !== null, static fn ($query) => $query->where('customer_id', $customerId))
            ->when($contractId !== null, static fn ($query) => $query->whereKey($contractId))
            ->orderBy('contract_code')->get()->all();
    }

    /**
     * @return array<string, mixed>
     */
    private function plan(VigilanceContract $contract, int $year, int $month): array
    {
        $base = [
            'contract_id' => (string) $contract->id,
            'contract_code' => $contract->contract_code,
            'customer_id' => (string) $contract->customer_id,
            'customer_name' => $this->customerName((string) $contract->customer_id),
            'currency' => $contract->currency,
            'vat_rate' => (float) $contract->vat_rate,
            'billing_cycle' => $contract->billing_cycle->value,
        ];
        $period = $this->calculator->period($contract->billing_cycle, $contract->start_date->toImmutable(), $year, $month);

        if ($period === null) {
            return $this->skipped($base, 'not_billing_month');
        }

        if (! $this->calculator->overlaps($contract->start_date->toImmutable(), $contract->end_date?->toImmutable(), $period['start'], $period['end'])) {
            return $this->skipped($base + ['period_start' => $period['start']->format('Y-m-d'), 'period_end' => $period['end']->format('Y-m-d')], 'contract_not_in_force');
        }

        $from = $period['start']->format('Y-m-d');
        $to = $period['end']->format('Y-m-d');
        $recurringBilled = ContractInvoice::query()->where('vigilance_contract_id', $contract->id)->where('period_start', $from)->where('period_end', $to)->where('recurring_fee_billed', true)->exists();

        $closed = AlarmIntervention::query()->where('vigilance_contract_id', $contract->id)->whereNotNull('intervention_closed_at')
            ->whereBetween('intervention_closed_at', [$period['start']->setTime(0, 0), $period['end']->setTime(23, 59, 59)])
            ->orderBy('intervention_closed_at')->orderBy('id')->get();
        $allocation = $this->calculator->allocate(
            $closed->map(static fn (AlarmIntervention $alarm): array => ['id' => (string) $alarm->id, 'outcome' => $alarm->outcome?->value, 'billed' => $alarm->billed_invoice_id !== null])->all(),
            (int) $contract->included_free_callouts_per_period,
        );

        $lines = [];
        $netCents = 0;

        if (! $recurringBilled && $this->calculator->cents($contract->recurring_fee_amount) > 0) {
            $cents = $this->calculator->cents($contract->recurring_fee_amount);
            $lines[] = ['kind' => 'recurring', 'description' => __('private_security_vigilance.billing.recurring_line', ['code' => $contract->contract_code, 'from' => $from, 'to' => $to]), 'quantity' => 1, 'unit_price' => $cents / 100, 'net' => $cents / 100];
            $netCents += $cents;
        }

        $extraIds = array_column($allocation['extra'], 'id');
        $surcharges = 0;

        foreach ($closed->whereIn('id', $extraIds) as $alarm) {
            $unit = $this->calculator->cents($contract->extra_callout_unit_price);
            $lines[] = ['kind' => 'extra_callout', 'description' => __('private_security_vigilance.billing.extra_callout_line', ['number' => $alarm->report_number, 'date' => $alarm->intervention_closed_at?->toDateString()]), 'quantity' => 1, 'unit_price' => $unit / 100, 'net' => $unit / 100, 'alarm_id' => (string) $alarm->id];
            $netCents += $unit;

            $surcharge = $this->calculator->cents($contract->false_alarm_surcharge_amount);

            if ($alarm->outcome?->value === 'false_alarm_user' && $surcharge > 0) {
                $lines[] = ['kind' => 'false_alarm_surcharge', 'description' => __('private_security_vigilance.billing.false_alarm_line', ['number' => $alarm->report_number]), 'quantity' => 1, 'unit_price' => $surcharge / 100, 'net' => $surcharge / 100, 'alarm_id' => (string) $alarm->id];
                $netCents += $surcharge;
                $surcharges++;
            }
        }

        $vatCents = (int) round($netCents * ((float) $contract->vat_rate) / 100);
        $plan = $base + [
            'status' => $lines === [] ? 'skipped' : 'ready',
            'skip_reason' => $lines === [] ? ($recurringBilled ? 'already_billed' : 'nothing_to_bill') : null,
            'period_start' => $from,
            'period_end' => $to,
            'recurring' => ['due' => ! $recurringBilled, 'net' => number_format($this->calculator->cents($contract->recurring_fee_amount) / 100, 2, '.', '')],
            'callouts' => [
                'total' => $closed->count(),
                'free_allowance' => (int) $contract->included_free_callouts_per_period,
                'covered' => count($allocation['covered']),
                'extra' => count($extraIds),
                'false_alarm_surcharges' => $surcharges,
            ],
            'lines' => $lines,
            'totals' => ['net' => number_format($netCents / 100, 2, '.', ''), 'vat' => number_format($vatCents / 100, 2, '.', ''), 'gross' => number_format(($netCents + $vatCents) / 100, 2, '.', '')],
            'recurring_billed' => ! $recurringBilled && $lines !== [] && $lines[0]['kind'] === 'recurring',
            'extra_alarm_ids' => $extraIds,
            'invoice_id' => null,
        ];

        return $plan;
    }

    /**
     * @param  array<string, mixed>  $plan
     * @return array<string, mixed>
     */
    private function invoice(VigilanceContract $contract, array $plan, ?string $userId): array
    {
        $items = array_map(static fn (array $line): array => [
            'description' => $line['description'],
            'quantity' => $line['quantity'],
            'unit_price' => $line['unit_price'],
            'tax_rate' => (float) $contract->vat_rate,
        ], $plan['lines']);

        $invoice = $this->invoicing->createInvoice([
            'tenant_id' => (string) $this->tenant->getTenantId(),
            'contact_id' => (string) $contract->customer_id,
            'invoice_type' => 'standard',
            'document_type' => (string) config('private_security_vigilance.billing.default_document_type'),
            'date' => now()->toDateString(),
            'currency' => $contract->currency,
            'jurisdiction' => $contract->currency === 'CHF' ? 'CH' : 'IT',
            'notes' => $contract->contract_code.' '.$plan['period_start'].' / '.$plan['period_end'],
            'created_by' => $userId,
        ], $items);

        $extraCents = 0;

        foreach ($plan['lines'] as $line) {
            $extraCents += $line['kind'] === 'recurring' ? 0 : $this->calculator->cents($line['net']);
        }

        ContractInvoice::query()->create([
            'tenant_id' => (string) $this->tenant->getTenantId(),
            'vigilance_contract_id' => (string) $contract->id,
            'period_start' => $plan['period_start'],
            'period_end' => $plan['period_end'],
            'invoice_id' => (string) $invoice->id,
            'recurring_fee_billed' => $plan['recurring_billed'],
            'extra_callouts_count' => $plan['callouts']['extra'],
            'recurring_net' => $plan['recurring_billed'] ? $plan['recurring']['net'] : 0,
            'extra_net' => $extraCents / 100,
            'total_net' => $plan['totals']['net'],
            'currency' => $contract->currency,
            'created_by' => $userId,
        ]);

        if ($plan['extra_alarm_ids'] !== []) {
            AlarmIntervention::query()->whereIn('id', $plan['extra_alarm_ids'])->get()->each(static fn (AlarmIntervention $alarm) => $alarm->forceFill(['billable_extra_callout' => true, 'billed_invoice_id' => (string) $invoice->id])->save());
        }

        $plan['invoice_id'] = (string) $invoice->id;
        $plan['invoice_number'] = $invoice->invoice_number;
        $plan['status'] = 'invoiced';

        return $plan;
    }

    /**
     * @param  array<string, mixed>  $base
     * @return array<string, mixed>
     */
    private function skipped(array $base, string $reason): array
    {
        return $base + ['status' => 'skipped', 'skip_reason' => $reason, 'lines' => [], 'totals' => ['net' => '0.00', 'vat' => '0.00', 'gross' => '0.00'], 'invoice_id' => null];
    }

    /**
     * @param  list<array<string, mixed>>  $plans
     * @return array{net: string, vat: string, gross: string, invoices: int}
     */
    private function totals(array $plans): array
    {
        $net = $vat = $gross = 0;
        $invoices = 0;

        foreach ($plans as $plan) {
            if (! in_array($plan['status'], ['ready', 'invoiced'], true)) {
                continue;
            }

            $net += $this->calculator->cents($plan['totals']['net']);
            $vat += $this->calculator->cents($plan['totals']['vat']);
            $gross += $this->calculator->cents($plan['totals']['gross']);
            $invoices++;
        }

        return ['net' => number_format($net / 100, 2, '.', ''), 'vat' => number_format($vat / 100, 2, '.', ''), 'gross' => number_format($gross / 100, 2, '.', ''), 'invoices' => $invoices];
    }

    private function customerName(string $customerId): string
    {
        $contact = Contact::query()->find($customerId);

        if ($contact === null) {
            return '';
        }

        $company = trim((string) $contact->company_name);

        return $company !== '' ? $company : trim($contact->first_name.' '.$contact->last_name);
    }

    /**
     * @throws PrivateSecurityException invalid_period
     */
    public static function assertPeriod(int $year, int $month): void
    {
        if ($month < 1 || $month > 12 || $year < 2000 || $year > 2100) {
            throw PrivateSecurityException::because('invalid_period');
        }
    }
}
