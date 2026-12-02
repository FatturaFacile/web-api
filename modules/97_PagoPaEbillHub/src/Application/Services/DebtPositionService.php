<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Application\Services;

use App\Models\Invoice;
use App\Services\Tenancy\TenantContext;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\PagoPaEbillHub\Domain\Enums\GpdSyncStatus;
use Modules\PagoPaEbillHub\Domain\Enums\InstallmentStatus;
use Modules\PagoPaEbillHub\Domain\Enums\PaymentStatus;
use Modules\PagoPaEbillHub\Domain\Exceptions\HubException;
use Modules\PagoPaEbillHub\Domain\Services\SplitCalculator;
use Modules\PagoPaEbillHub\Infrastructure\Gateways\PagoPaGatewayFactory;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaInstallment;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

/**
 * Debt positions of the creditor institution: creation (from an invoice or free standing, single payment or installment plan, with the split over the
 * beneficiary accounts), listing, cancellation and the expiry of the positions whose validity is over.
 */
final class DebtPositionService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly PagoPaIuvGeneratorService $identifiers,
        private readonly SplitCalculator $splits,
        private readonly PagoPaGatewayFactory $gateways,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  config_id, payment_status, gpd_sync_status, customer_id, invoice_id, search, from, to
     * @return LengthAwarePaginator<int, PagoPaDebtPosition>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return $this->filtered($filters)->with(['installments', 'config', 'invoice'])->orderByDesc('created_at')->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<PagoPaDebtPosition>
     */
    public function filtered(array $filters): Builder
    {
        $query = PagoPaDebtPosition::query();

        foreach (['config_id', 'payment_status', 'gpd_sync_status', 'customer_id', 'invoice_id'] as $field) {
            if (! empty($filters[$field])) {
                $query->where($field, (string) $filters[$field]);
            }
        }

        if (! empty($filters['search'])) {
            $term = '%'.mb_strtolower((string) $filters['search']).'%';
            $query->where(static fn (Builder $inner): Builder => $inner
                ->whereRaw('LOWER(debtor_full_name) LIKE ?', [$term])
                ->orWhereRaw('LOWER(debtor_fiscal_code) LIKE ?', [$term])
                ->orWhere('iuv', 'like', $term)
                ->orWhere('notice_number', 'like', $term));
        }

        if (! empty($filters['from'])) {
            $query->whereDate('due_date', '>=', (string) $filters['from']);
        }

        if (! empty($filters['to'])) {
            $query->whereDate('due_date', '<=', (string) $filters['to']);
        }

        return $query;
    }

    public function find(string $id): PagoPaDebtPosition
    {
        return PagoPaDebtPosition::query()->with(['installments', 'config', 'invoice'])->findOrFail($id);
    }

    public function findByInvoice(string $invoiceId): ?PagoPaDebtPosition
    {
        return PagoPaDebtPosition::query()->with(['installments', 'config', 'invoice'])
            ->where('invoice_id', $invoiceId)
            ->where('gpd_sync_status', '!=', GpdSyncStatus::Cancelled->value)
            ->latest('created_at')
            ->first();
    }

    /**
     * Opens a draft debt position with its identifiers, installments and transfers. Publishing is a separate step (PublishDebtPositionsBatchHandler).
     *
     * @param  array<string, mixed>  $data  Validated payload of StoreDebtPositionRequest
     *
     * @throws HubException config_inactive, invoice_already_has_position, installments_mismatch, split_exceeds_amount, primary_iban_missing
     */
    public function create(array $data, ?string $userId = null): PagoPaDebtPosition
    {
        $config = PagoPaIntermediaryConfig::query()->findOrFail((string) $data['config_id']);

        if (! $config->is_active) {
            throw HubException::because('config_inactive');
        }

        $invoice = ! empty($data['invoice_id']) ? Invoice::query()->with('contact')->findOrFail((string) $data['invoice_id']) : null;

        if ($invoice !== null && $this->findByInvoice((string) $invoice->id) !== null) {
            throw HubException::because('invoice_already_has_position', [], 409);
        }

        $contact = $invoice?->contact;
        $amount = (int) ($data['amount_cents'] ?? ($invoice !== null ? (int) round(((float) $invoice->outstandingAmount()) * 100) : 0));

        if ($amount <= 0) {
            throw HubException::because('amount_invalid');
        }

        $installments = $this->installmentPlan($amount, (array) ($data['installments'] ?? []));
        $rules = (array) ($data['splits'] ?? $config->split_rules ?? []);

        return DB::transaction(function () use ($data, $config, $invoice, $contact, $amount, $installments, $rules, $userId): PagoPaDebtPosition {
            $codes = $this->identifiers->next($config);

            $position = PagoPaDebtPosition::query()->create([
                'tenant_id' => $config->tenant_id ?? $this->tenantContext->getTenantId(),
                'config_id' => $config->id,
                'company_id' => $config->company_id,
                'customer_id' => $data['customer_id'] ?? $invoice?->contact_id,
                'invoice_id' => $invoice?->id,
                'iuv' => $codes['iuv'],
                'notice_number' => $codes['notice_number'],
                'cbill_code' => $config->cbill_code,
                'causale' => $data['causale'] ?? ($invoice !== null ? 'Invoice '.$invoice->invoice_number : null),
                'debtor_fiscal_code' => $data['debtor_fiscal_code'] ?? ($contact === null ? null : ($contact->fiscal_code ?: $contact->vat_number)),
                'debtor_full_name' => $data['debtor_full_name'] ?? $this->contactName($contact),
                'amount_cents' => $amount,
                'currency' => 'EUR',
                'due_date' => $data['due_date'] ?? $invoice?->getAttribute('due_date') ?? now()->addDays(30)->toDateString(),
                'validity_date' => $data['validity_date'] ?? null,
                'is_installment_plan' => $installments !== [],
                'multi_beneficiary_splits' => $this->splits->allocate($amount, $rules, $config->default_iban),
                'gpd_sync_status' => GpdSyncStatus::Draft,
                'payment_status' => PaymentStatus::Unpaid,
                'created_by' => $userId,
            ]);

            foreach ($installments as $index => $installment) {
                $installmentCodes = $this->identifiers->next($config);

                PagoPaInstallment::query()->create([
                    'tenant_id' => $position->tenant_id,
                    'debt_position_id' => $position->id,
                    'installment_number' => $index + 1,
                    'iuv' => $installmentCodes['iuv'],
                    'notice_number' => $installmentCodes['notice_number'],
                    'amount_cents' => $installment['amount_cents'],
                    'due_date' => $installment['due_date'],
                    'status' => InstallmentStatus::Unpaid,
                    'transfer_breakdown' => $this->splits->allocate($installment['amount_cents'], $rules, $config->default_iban),
                ]);
            }

            return $position->load(['installments', 'config']);
        });
    }

    /**
     * Withdraws a position that has no payment: on the platform when it was published, then locally.
     *
     * @throws HubException payment_already_received
     */
    public function cancel(PagoPaDebtPosition $position): PagoPaDebtPosition
    {
        if ($position->paid_amount_cents > 0 || in_array($position->payment_status, [PaymentStatus::PaidRt, PaymentStatus::ReconciledFdr], true)) {
            throw HubException::because('payment_already_received', [], 409);
        }

        if (in_array($position->gpd_sync_status, [GpdSyncStatus::Published, GpdSyncStatus::Updated], true)) {
            $config = $position->config ?? PagoPaIntermediaryConfig::query()->findOrFail($position->config_id);
            $this->gateways->gateway($config)->cancel($config, $position);
        }

        $position->forceFill(['gpd_sync_status' => GpdSyncStatus::Cancelled])->save();
        $position->installments()->update(['status' => InstallmentStatus::Cancelled->value]);

        return $position->refresh();
    }

    /**
     * Marks the published positions whose validity (or, without one, due) date is over and that nobody paid.
     *
     * @return int number of positions expired
     */
    public function expireOverdue(?Carbon $today = null): int
    {
        $today ??= Carbon::today();

        return PagoPaDebtPosition::query()
            ->whereIn('gpd_sync_status', [GpdSyncStatus::Published->value, GpdSyncStatus::Updated->value])
            ->where('payment_status', PaymentStatus::Unpaid->value)
            ->whereRaw('COALESCE(validity_date, due_date) < ?', [$today->toDateString()])
            ->update(['gpd_sync_status' => GpdSyncStatus::Expired->value]);
    }

    /**
     * @param  list<array{amount_cents: int|string, due_date: string}>  $rows
     * @return list<array{amount_cents: int, due_date: string}>
     *
     * @throws HubException installments_mismatch
     */
    private function installmentPlan(int $amount, array $rows): array
    {
        if ($rows === []) {
            return [];
        }

        $plan = array_map(static fn (array $row): array => ['amount_cents' => (int) $row['amount_cents'], 'due_date' => (string) $row['due_date']], $rows);

        if (array_sum(array_column($plan, 'amount_cents')) !== $amount) {
            throw HubException::because('installments_mismatch', ['amount_cents' => $amount]);
        }

        return $plan;
    }

    private function contactName(mixed $contact): string
    {
        if ($contact === null) {
            throw HubException::because('debtor_missing');
        }

        $name = trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name)));

        if ($name === '') {
            throw HubException::because('debtor_missing');
        }

        return $name;
    }
}
