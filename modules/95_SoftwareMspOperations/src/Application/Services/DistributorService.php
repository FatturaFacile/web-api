<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Facades\DB;
use Modules\SoftwareMspOperations\Domain\Enums\CloudStatus;
use Modules\SoftwareMspOperations\Domain\Enums\FindingFlag;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Domain\Services\ReconciliationEngine;
use Modules\SoftwareMspOperations\Domain\Support\Decimal;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\MspDistributorInvoice;
use Modules\SoftwareMspOperations\Models\MspDistributorInvoiceLine;
use Modules\SoftwareMspOperations\Models\MspReconciliationFinding;
use Modules\SoftwareMspOperations\Models\MspReconciliationRun;

/**
 * Distributor bills (Microsoft CSP / NCE, Google Workspace, backup, cybersecurity) entered or imported, and their reconciliation with the subscriptions billed
 * to the customers: what is paid and not billed, what is billed and not paid, and the margin that leaks. A finding can be fixed in one action.
 */
final class DistributorService
{
    public function __construct(
        private readonly ReconciliationEngine $engine,
        private readonly CloudSubscriptionService $subscriptions,
    ) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, MspDistributorInvoice>
     */
    public function searchInvoices(array $filters, int $perPage): LengthAwarePaginator
    {
        return MspDistributorInvoice::query()
            ->withCount('lines')
            ->when(! empty($filters['vendor']), static fn (Builder $query) => $query->where('vendor', (string) $filters['vendor']))
            ->orderByDesc('period_end')
            ->orderByDesc('created_at')
            ->paginate($perPage);
    }

    /**
     * @throws MspException distributor_invoice_not_found
     */
    public function findInvoice(string $id): MspDistributorInvoice
    {
        return MspDistributorInvoice::query()->withCount('lines')->with(['lines.customer'])->find($id) ?? throw MspException::because('distributor_invoice_not_found', [], 404);
    }

    /**
     * Stores a distributor bill. A line without a customer is mapped through the distributor reference (the customer tenant id at the vendor) of an
     * existing subscription of the same vendor.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws MspException distributor_invoice_duplicate
     */
    public function import(array $data, ?string $userId): MspDistributorInvoice
    {
        $vendor = (string) $data['vendor'];

        if (MspDistributorInvoice::query()->where('vendor', $vendor)->where('invoice_number', (string) $data['invoice_number'])->exists()) {
            throw MspException::because('distributor_invoice_duplicate');
        }

        return DB::transaction(function () use ($data, $vendor, $userId): MspDistributorInvoice {
            $total = '0';
            $rows = [];

            foreach ((array) $data['lines'] as $line) {
                $lineTotal = Decimal::money(Decimal::mul((string) $line['quantity'], (string) $line['unit_cost'], 8));
                $total = Decimal::add($total, $lineTotal, 2);
                $rows[] = [$line, $lineTotal];
            }

            $invoice = MspDistributorInvoice::query()->create([
                'vendor' => $vendor,
                'distributor_name' => $data['distributor_name'] ?? null,
                'invoice_number' => (string) $data['invoice_number'],
                'period_start' => (string) $data['period_start'],
                'period_end' => (string) $data['period_end'],
                'currency' => (string) ($data['currency'] ?? 'EUR'),
                'total_cost' => $total,
                'created_by' => $userId,
            ]);

            foreach ($rows as [$line, $lineTotal]) {
                [$customerId, $subscriptionId] = $this->mapping($vendor, $line);

                MspDistributorInvoiceLine::query()->create([
                    'distributor_invoice_id' => (string) $invoice->id,
                    'customer_id' => $customerId,
                    'cloud_subscription_id' => $subscriptionId,
                    'customer_ref' => $line['customer_ref'] ?? null,
                    'sku' => (string) $line['sku'],
                    'description' => $line['description'] ?? null,
                    'quantity' => (string) $line['quantity'],
                    'unit_cost' => (string) $line['unit_cost'],
                    'total_cost' => $lineTotal,
                    'created_by' => $userId,
                ]);
            }

            return $this->findInvoice((string) $invoice->id);
        });
    }

    public function deleteInvoice(string $id, ?string $userId): void
    {
        $invoice = $this->findInvoice($id);

        DB::transaction(function () use ($invoice, $userId): void {
            $invoice->lines()->delete();
            $invoice->forceFill(['deleted_by' => $userId])->save();
            $invoice->delete();
        });
    }

    /**
     * Maps a distributor line to a customer (and optionally to the subscription it belongs to).
     */
    public function mapLine(string $lineId, string $customerId, ?string $subscriptionId, ?string $userId): MspDistributorInvoiceLine
    {
        $line = MspDistributorInvoiceLine::query()->findOrFail($lineId);
        $line->forceFill(['customer_id' => $customerId, 'cloud_subscription_id' => $subscriptionId, 'updated_by' => $userId])->save();

        return $line->load('customer');
    }

    // ------------------------------------------------------------------ reconciliation

    /**
     * Runs the comparison of a distributor bill with the active subscriptions of its vendor.
     */
    public function run(string $invoiceId, ?string $minMarginPercent, ?string $userId): MspReconciliationRun
    {
        $invoice = $this->findInvoice($invoiceId);
        $minMargin = $minMarginPercent ?? (string) config('msp_operations.reconciliation.min_margin_percent');

        $lines = $invoice->lines->map(static fn (MspDistributorInvoiceLine $line): array => [
            'id' => (string) $line->id,
            'customer_id' => $line->customer_id,
            'sku' => (string) $line->sku,
            'quantity' => (string) $line->getRawOriginal('quantity'),
            'unit_cost' => (string) $line->getRawOriginal('unit_cost'),
        ])->all();

        $subscriptions = MspCloudSubscription::query()
            ->where('vendor', $invoice->vendor->value)
            ->where('status', CloudStatus::ACTIVE->value)
            ->whereNotNull('customer_id')
            ->get()
            ->map(static fn (MspCloudSubscription $subscription): array => [
                'id' => (string) $subscription->id,
                'customer_id' => (string) $subscription->customer_id,
                'sku' => (string) $subscription->sku,
                'quantity' => (string) $subscription->getRawOriginal('quantity'),
                'unit_price' => (string) $subscription->getRawOriginal('unit_price'),
                'unit_cost' => (string) $subscription->getRawOriginal('unit_cost'),
            ])->all();

        $findings = $this->engine->reconcile($lines, $subscriptions, $minMargin);

        return DB::transaction(function () use ($invoice, $findings, $minMargin, $userId): MspReconciliationRun {
            $summary = ['total' => count($findings), 'matched' => 0, 'unbilled_customer' => 0, 'unbilled_seats' => 0, 'over_billed' => 0, 'margin_leak' => 0, 'unmapped' => 0, 'leakage_total' => '0', 'cost_total' => '0', 'revenue_total' => '0'];
            $run = MspReconciliationRun::query()->create([
                'distributor_invoice_id' => (string) $invoice->id,
                'vendor' => $invoice->vendor,
                'min_margin_percent' => $minMargin,
                'ran_at' => now(),
                'created_by' => $userId,
            ]);

            foreach ($findings as $finding) {
                $summary[$finding->flag->value]++;
                $summary['leakage_total'] = Decimal::add($summary['leakage_total'], $finding->leakageAmount, 2);
                $summary['cost_total'] = Decimal::add($summary['cost_total'], $finding->costTotal, 2);
                $summary['revenue_total'] = Decimal::add($summary['revenue_total'], $finding->revenueTotal, 2);

                MspReconciliationFinding::query()->create([
                    'msp_reconciliation_run_id' => (string) $run->id,
                    'distributor_line_id' => $finding->distributorLineId,
                    'customer_id' => $finding->customerId,
                    'cloud_subscription_id' => $finding->cloudSubscriptionId,
                    'flag' => $finding->flag,
                    'sku' => $finding->sku,
                    'distributor_quantity' => $finding->distributorQuantity,
                    'billed_quantity' => $finding->billedQuantity,
                    'unit_cost' => $finding->unitCost,
                    'unit_price' => $finding->unitPrice,
                    'cost_total' => $finding->costTotal,
                    'revenue_total' => $finding->revenueTotal,
                    'margin_percent' => $finding->marginPercent,
                    'leakage_amount' => $finding->leakageAmount,
                    'created_by' => $userId,
                ]);
            }

            $run->forceFill(['summary' => $summary])->save();
            $invoice->forceFill(['status' => 'reconciled'])->save();

            return $this->findRun((string) $run->id);
        });
    }

    /**
     * @return Collection<int, MspReconciliationRun>
     */
    public function runs(): Collection
    {
        return MspReconciliationRun::query()->with('invoice')->orderByDesc('ran_at')->limit(100)->get();
    }

    /**
     * @throws MspException reconciliation_run_not_found
     */
    public function findRun(string $id): MspReconciliationRun
    {
        return MspReconciliationRun::query()->with(['invoice', 'findings'])->find($id) ?? throw MspException::because('reconciliation_run_not_found', [], 404);
    }

    /**
     * Fixes a finding in one action: add the missing seats to the billed subscription, open the subscription of an unbilled customer, or dismiss it.
     *
     * @throws MspException finding_not_actionable
     */
    public function fix(string $findingId, string $action, ?string $unitPrice, ?string $userId): MspReconciliationFinding
    {
        return DB::transaction(function () use ($findingId, $action, $unitPrice, $userId): MspReconciliationFinding {
            $finding = MspReconciliationFinding::query()->with('run.invoice')->findOrFail($findingId);

            if ($finding->resolution !== null) {
                throw MspException::because('finding_not_actionable');
            }

            match ($action) {
                'add_seats' => $this->addSeats($finding, $userId),
                'create_subscription' => $this->createSubscription($finding, $unitPrice, $userId),
                'dismiss' => null,
                default => throw MspException::because('finding_not_actionable'),
            };

            $finding->forceFill(['resolution' => $action, 'resolved_at' => now(), 'resolved_by' => $userId, 'updated_by' => $userId])->save();

            return $finding;
        });
    }

    public function suggestedAction(FindingFlag $flag): string
    {
        return match ($flag) {
            FindingFlag::UNBILLED_CUSTOMER => 'create_subscription',
            FindingFlag::UNBILLED_SEATS => 'add_seats',
            FindingFlag::UNMAPPED => 'map_customer',
            FindingFlag::MARGIN_LEAK => 'reprice',
            FindingFlag::OVER_BILLED => 'review',
            FindingFlag::MATCHED => 'none',
        };
    }

    /**
     * Money not recovered by the open findings of the latest run (what the dashboard shows as unbilled leakage).
     */
    public function openLeakage(): string
    {
        $run = MspReconciliationRun::query()->orderByDesc('ran_at')->first();

        if ($run === null) {
            return '0';
        }

        return MspReconciliationFinding::query()->where('msp_reconciliation_run_id', $run->id)->whereNull('resolution')->get(['leakage_amount'])
            ->reduce(static fn (string $carry, MspReconciliationFinding $finding): string => Decimal::add($carry, (string) $finding->getRawOriginal('leakage_amount'), 2), '0');
    }

    private function addSeats(MspReconciliationFinding $finding, ?string $userId): void
    {
        if ($finding->flag !== FindingFlag::UNBILLED_SEATS || $finding->cloud_subscription_id === null) {
            throw MspException::because('finding_not_actionable');
        }

        $this->subscriptions->changeSeats((string) $finding->cloud_subscription_id, (string) $finding->getRawOriginal('distributor_quantity'), CarbonImmutable::today(), (string) __('msp_operations.reconciliation.fix_reason'), 'staff', false, $userId);
    }

    private function createSubscription(MspReconciliationFinding $finding, ?string $unitPrice, ?string $userId): void
    {
        $line = $finding->distributor_line_id !== null ? MspDistributorInvoiceLine::query()->find($finding->distributor_line_id) : null;

        if ($finding->flag !== FindingFlag::UNBILLED_CUSTOMER || $line === null || $finding->customer_id === null) {
            throw MspException::because('finding_not_actionable');
        }

        $cost = (string) $finding->getRawOriginal('unit_cost');
        $margin = (string) $finding->run->getRawOriginal('min_margin_percent');
        $price = $unitPrice ?? Decimal::round(Decimal::div($cost, Decimal::sub('1', Decimal::div($margin, '100', 8), 8), 8), 4);

        $this->subscriptions->create([
            'customer_id' => (string) $finding->customer_id,
            'vendor' => $finding->run->vendor->value,
            'sku' => (string) $finding->sku,
            'product_name' => (string) ($line->description ?: $finding->sku),
            'distributor_ref' => $line->customer_ref,
            'unit' => 'seat',
            'quantity' => (string) $finding->getRawOriginal('distributor_quantity'),
            'unit_price' => $price,
            'unit_cost' => $cost,
            'billing_cycle' => 'monthly',
            'started_on' => CarbonImmutable::today()->toDateString(),
            'currency' => (string) ($finding->run->invoice->currency ?? 'EUR'),
        ], $userId);
    }

    /**
     * Customer and subscription of a bill line: the stated customer, else the one of the subscription whose distributor reference matches.
     *
     * @param  array<string, mixed>  $line
     * @return array{0: string|null, 1: string|null}
     */
    private function mapping(string $vendor, array $line): array
    {
        $subscription = null;

        if (! empty($line['customer_ref'])) {
            $subscription = MspCloudSubscription::query()->where('vendor', $vendor)->where('distributor_ref', (string) $line['customer_ref'])->where('status', CloudStatus::ACTIVE->value)->first();
        }

        $customerId = ! empty($line['customer_id']) ? (string) $line['customer_id'] : ($subscription?->customer_id !== null ? (string) $subscription->customer_id : null);

        return [$customerId, $subscription !== null && (string) $subscription->customer_id === $customerId ? (string) $subscription->id : null];
    }
}
