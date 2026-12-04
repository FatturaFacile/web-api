<?php

declare(strict_types=1);

namespace Modules\Fleet\Services;

use App\Models\PassiveInvoice;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Fleet\Fiscal\Enums\ExpenseCategory;
use Modules\Fleet\Fiscal\FleetDecimal;
use Modules\Fleet\Fiscal\FleetFiscalStrategyResolver;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Fleet\Models\FleetVehicle;

/**
 * The expense and fuel log of the vehicles. Every expense is split by the fiscal strategy of the jurisdiction of its vehicle:
 * the VAT that can be recovered, the VAT that stays a cost, and the cost that the direct tax allows. The split is frozen when
 * the expense is recorded (and recalculated when it changes). An expense can be linked to a supplier invoice (Mod 015), whose
 * totals are used when the amounts are not given. Fuel and charging also book their consumption in the carbon footprint (Mod 100).
 */
final readonly class ExpenseService
{
    private const array Fields = [
        'transaction_date', 'expense_category', 'fuel_type', 'fuel_liters_or_kwh', 'odometer_km', 'currency', 'vendor_invoice_id',
        'vendor', 'external_reference', 'notes',
    ];

    private const array AmountFields = ['net_amount', 'vat_amount', 'gross_amount'];

    public function __construct(
        private FleetOdometerService $odometer,
        private FleetFiscalProfileFactory $profiles,
        private FleetFiscalStrategyResolver $strategies,
        private EsgConsumptionPublisher $esg,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $tenantId, array $data, string $source = FleetExpenseLog::SourceManual, ?string $batchId = null, ?string $actorId = null): FleetExpenseLog
    {
        return DB::transaction(function () use ($tenantId, $data, $source, $batchId, $actorId): FleetExpenseLog {
            $vehicle = $this->odometer->lockVehicle((string) $data['vehicle_id']);
            $invoice = $this->invoiceOf($tenantId, $data['vendor_invoice_id'] ?? null);
            $data = $this->withInvoiceDefaults($data, $invoice);

            if (($data['external_reference'] ?? null) !== null && $this->referenceTaken($tenantId, (string) $data['external_reference'], null)) {
                throw ValidationException::withMessages(['external_reference' => [__('fleet_fiscal_errors.expense.duplicate_reference', ['reference' => $data['external_reference']])]]);
            }

            $expense = FleetExpenseLog::create([
                ...$this->values($vehicle, $data, null),
                'tenant_id' => $tenantId,
                'vehicle_id' => $vehicle->id,
                'source' => $invoice !== null && $source === FleetExpenseLog::SourceManual ? FleetExpenseLog::SourceInvoice : $source,
                'import_batch_id' => $batchId,
            ]);

            $this->afterWrite($vehicle, $expense, $actorId);

            return $expense->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(FleetExpenseLog $expense, array $data, ?string $actorId = null): FleetExpenseLog
    {
        return DB::transaction(function () use ($expense, $data, $actorId): FleetExpenseLog {
            $vehicle = $this->odometer->lockVehicle($expense->vehicle_id);
            $tenantId = (string) $expense->tenant_id;

            if (array_key_exists('vendor_invoice_id', $data)) {
                $invoice = $this->invoiceOf($tenantId, $data['vendor_invoice_id']);
                $data = $this->withInvoiceDefaults($data, $invoice, false);
            }

            if (($data['external_reference'] ?? null) !== null && $this->referenceTaken($tenantId, (string) $data['external_reference'], $expense->id)) {
                throw ValidationException::withMessages(['external_reference' => [__('fleet_fiscal_errors.expense.duplicate_reference', ['reference' => $data['external_reference']])]]);
            }

            $expense->update($this->values($vehicle, $data, $expense));
            $this->afterWrite($vehicle, $expense, $actorId);

            return $expense->refresh();
        });
    }

    /**
     * Links the expense to a supplier invoice of the company; with $useInvoiceAmounts the amounts of the expense become the
     * totals of the invoice and the fiscal split is recalculated.
     */
    public function linkInvoice(FleetExpenseLog $expense, string $invoiceId, bool $useInvoiceAmounts, ?string $actorId = null): FleetExpenseLog
    {
        $invoice = $this->invoiceOf((string) $expense->tenant_id, $invoiceId);
        $data = ['vendor_invoice_id' => $invoiceId];

        if ($useInvoiceAmounts && $invoice !== null) {
            $data += ['net_amount' => (string) $invoice->total_net, 'vat_amount' => (string) $invoice->total_tax, 'gross_amount' => (string) $invoice->total_amount, 'currency' => (string) $invoice->currency];
        }

        return $this->update($expense, $data, $actorId);
    }

    public function delete(FleetExpenseLog $expense): void
    {
        DB::transaction(function () use ($expense): void {
            $this->esg->withdraw($expense);
            $expense->delete();
        });
    }

    /**
     * The fiscal split of an amount for a vehicle at a date, without recording anything (the live preview of the form).
     *
     * @return array<string, string>
     */
    public function splitFor(FleetVehicle $vehicle, ExpenseCategory $category, string $net, string $vat, Carbon $date): array
    {
        $profile = $this->profiles->make($vehicle, null, $date);

        return $this->strategies->for($profile->jurisdiction)->expenseDeductibility($profile, $category, $net, $vat, $date)->toArray();
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function values(FleetVehicle $vehicle, array $data, ?FleetExpenseLog $current): array
    {
        $base = $current === null ? [] : $current->only([...self::Fields, 'vehicle_id']);
        $amountsGiven = array_filter(self::AmountFields, static fn (string $field): bool => array_key_exists($field, $data) && $data[$field] !== null && $data[$field] !== '');
        $merged = [...$base, ...$data];

        if ($current !== null && $amountsGiven === []) {
            [$net, $vat, $gross] = [(string) $current->net_amount, (string) $current->vat_amount, (string) $current->gross_amount];
        } else {
            [$net, $vat, $gross] = $this->amounts($data);
        }

        $category = ExpenseCategory::from((string) $merged['expense_category']);
        $date = Carbon::parse((string) $merged['transaction_date'])->startOfDay();
        $profile = $this->profiles->make($vehicle, null, $date);
        $split = $this->strategies->for($profile->jurisdiction)->expenseDeductibility($profile, $category, $net, $vat, $date);
        $odometer = isset($merged['odometer_km']) ? (int) $merged['odometer_km'] : null;

        if ($odometer !== null) {
            $this->odometer->assertReading($vehicle, $date, $odometer, 'odometer_km', FleetExpenseLog::class, $current?->id);
        }

        $isFuel = $category === ExpenseCategory::FuelOrEvCharging;

        return [
            ...array_intersect_key($merged, array_flip(self::Fields)),
            'transaction_date' => $date->toDateString(),
            'expense_category' => $category->value,
            'fuel_type' => $isFuel ? ($merged['fuel_type'] ?? null) : null,
            'fuel_liters_or_kwh' => $isFuel ? ($merged['fuel_liters_or_kwh'] ?? null) : null,
            'odometer_km' => $odometer,
            'distance_km' => $odometer === null ? null : $this->distance($vehicle, $date, $odometer, $current?->id),
            'currency' => (string) ($merged['currency'] ?? $profile->currency),
            'net_amount' => $net,
            'vat_amount' => $vat,
            'gross_amount' => $gross,
            'fiscal_jurisdiction' => $profile->jurisdiction->value,
            'usage_classification' => $profile->usage->value,
            ...$split->toArray(),
        ];
    }

    /**
     * Net, VAT and gross from any two of them (or the one given, with no VAT).
     *
     * @param  array<string, mixed>  $data
     * @return array{0: string, 1: string, 2: string}
     */
    private function amounts(array $data): array
    {
        $given = static fn (string $field): ?string => isset($data[$field]) && $data[$field] !== '' ? (string) $data[$field] : null;
        [$net, $vat, $gross] = [$given('net_amount'), $given('vat_amount'), $given('gross_amount')];

        if ($net === null && $gross === null) {
            throw ValidationException::withMessages(['gross_amount' => [__('fleet_fiscal_errors.expense.amount_required')]]);
        }

        if ($net === null) {
            $net = $vat !== null ? FleetDecimal::sub($gross, $vat) : $gross;
        }

        $vat ??= $gross !== null ? FleetDecimal::sub($gross, $net) : '0';
        $gross ??= FleetDecimal::add($net, $vat);

        if (FleetDecimal::compare(FleetDecimal::add($net, $vat), $gross) !== 0 && $given('net_amount') !== null && $given('vat_amount') !== null && $given('gross_amount') !== null) {
            throw ValidationException::withMessages(['gross_amount' => [__('fleet_fiscal_errors.expense.amounts_mismatch')]]);
        }

        if (FleetDecimal::compare($net, '0') < 0 || FleetDecimal::compare($vat, '0') < 0) {
            throw ValidationException::withMessages(['net_amount' => [__('fleet_fiscal_errors.expense.amounts_negative')]]);
        }

        return [FleetDecimal::round($net), FleetDecimal::round($vat), FleetDecimal::round($gross)];
    }

    /**
     * Kilometres since the previous reading of the log (null when the vehicle has none before).
     */
    private function distance(FleetVehicle $vehicle, Carbon $date, int $odometer, ?string $ignoreId): ?int
    {
        $previous = FleetExpenseLog::query()
            ->where('vehicle_id', $vehicle->id)
            ->whereNotNull('odometer_km')
            ->whereDate('transaction_date', '<=', $date->toDateString())
            ->when($ignoreId !== null, static fn ($query) => $query->whereKeyNot($ignoreId))
            ->orderByDesc('transaction_date')
            ->orderByDesc('odometer_km')
            ->value('odometer_km');

        return $previous === null ? null : max(0, $odometer - (int) $previous);
    }

    private function afterWrite(FleetVehicle $vehicle, FleetExpenseLog $expense, ?string $actorId): void
    {
        if ($expense->odometer_km !== null) {
            $this->odometer->raise($vehicle, (int) $expense->odometer_km);
        }

        $this->esg->publish($expense->setRelation('vehicle', $vehicle), $actorId);
    }

    private function referenceTaken(string $tenantId, string $reference, ?string $ignoreId): bool
    {
        return FleetExpenseLog::query()
            ->where('tenant_id', $tenantId)
            ->where('external_reference', $reference)
            ->when($ignoreId !== null, static fn ($query) => $query->whereKeyNot($ignoreId))
            ->exists();
    }

    private function invoiceOf(string $tenantId, mixed $invoiceId): ?PassiveInvoice
    {
        if ($invoiceId === null || $invoiceId === '') {
            return null;
        }

        return PassiveInvoice::query()->where('tenant_id', $tenantId)->find($invoiceId)
            ?? throw ValidationException::withMessages(['vendor_invoice_id' => [__('fleet_fiscal_errors.expense.invoice_missing')]]);
    }

    /**
     * An expense created from a supplier invoice takes its date, currency and totals unless they are given.
     *
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function withInvoiceDefaults(array $data, ?PassiveInvoice $invoice, bool $withDate = true): array
    {
        if ($invoice === null) {
            return $data;
        }

        $hasAmounts = array_filter(self::AmountFields, static fn (string $field): bool => isset($data[$field]) && $data[$field] !== '') !== [];

        if (! $hasAmounts) {
            $data += ['net_amount' => (string) $invoice->total_net, 'vat_amount' => (string) $invoice->total_tax, 'gross_amount' => (string) $invoice->total_amount];
        }

        if ($withDate) {
            $data['transaction_date'] ??= $invoice->date->toDateString();
        }

        $data['currency'] ??= (string) $invoice->currency;

        return $data;
    }
}
