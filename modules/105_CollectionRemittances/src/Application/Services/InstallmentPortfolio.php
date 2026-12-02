<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Application\Services;

use App\Enums\InvoiceStatus;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\CollectionRemittances\Domain\Enums\ItemStatus;
use Modules\CollectionRemittances\Domain\Services\AdvanceCalculator as Calc;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;
use Modules\Invoicing\Models\InvoiceInstallment;
use Modules\Invoicing\Models\SalesInvoice;

/**
 * The receivables a remittance can take: the installments of the posted sales invoices that are still open and not already inside an active
 * remittance. What is open on an installment is derived as the invoices do: the payments of the invoice are applied to the earliest installments first.
 */
final class InstallmentPortfolio
{
    /**
     * @param  array<string, mixed>  $filters  due_from, due_to, customer_id, payment_method, currency, installment_ids
     * @return Collection<int, array{installment: InvoiceInstallment, invoice: SalesInvoice, open_amount: string}>
     */
    public function open(array $filters = [], int $limit = 500): Collection
    {
        $invoices = SalesInvoice::query()
            ->whereIn('status', [InvoiceStatus::Approved->value, InvoiceStatus::Posted->value])
            ->whereIn('payment_status', ['unpaid', 'partially_paid'])
            ->where('invoice_type', 'standard');

        foreach (['customer_id' => 'contact_id', 'currency' => 'currency'] as $filter => $column) {
            if (! empty($filters[$filter])) {
                $invoices->where($column, (string) $filters[$filter]);
            }
        }

        if (! empty($filters['payment_method'])) {
            $invoices->whereRaw('LOWER(payment_method) = ?', [mb_strtolower((string) $filters['payment_method'])]);
        }

        $installments = InvoiceInstallment::query()
            ->whereIn('invoice_id', $invoices->select('id'))
            ->whereNotIn('id', CollectionRemittanceItem::query()->whereIn('status', [ItemStatus::PENDING->value, ItemStatus::PRESENTED->value])->select('installment_id'))
            // An installment covered by an effect of the bills and checks portfolio (Mod 229) is settled by the effect, not by a remittance.
            ->whereNotIn('id', DB::table('portfolio_effect_allocations')->where('kind', 'COVERS_RECEIVABLE')->whereNull('reversed_at')->whereNull('deleted_at')->whereNotNull('invoice_installment_id')->select('invoice_installment_id'))
            ->when(! empty($filters['due_from']), static fn ($query) => $query->whereDate('due_date', '>=', (string) $filters['due_from']))
            ->when(! empty($filters['due_to']), static fn ($query) => $query->whereDate('due_date', '<=', (string) $filters['due_to']))
            ->when(! empty($filters['installment_ids']), static fn ($query) => $query->whereIn('id', (array) $filters['installment_ids']))
            ->orderBy('due_date')
            ->orderBy('sequence')
            ->limit($limit)
            ->get();

        $byInvoice = SalesInvoice::query()->whereIn('id', $installments->pluck('invoice_id')->unique()->all())->get()->keyBy('id');
        $siblings = InvoiceInstallment::query()->whereIn('invoice_id', $byInvoice->keys()->all())->orderBy('sequence')->get()->groupBy('invoice_id');
        $rows = [];

        foreach ($installments as $installment) {
            $invoice = $byInvoice->get($installment->invoice_id);

            if ($invoice === null) {
                continue;
            }

            $open = $this->openAmount($installment, $invoice, $siblings->get($installment->invoice_id, collect()));

            if (Calc::compare($open, '0.00') > 0) {
                $rows[] = ['installment' => $installment, 'invoice' => $invoice, 'open_amount' => $open];
            }
        }

        return collect($rows);
    }

    /**
     * @param  Collection<int, InvoiceInstallment>  $siblings  every installment of the invoice, by sequence
     */
    public function openAmount(InvoiceInstallment $installment, SalesInvoice $invoice, Collection $siblings): string
    {
        $paid = (string) ($invoice->total_paid ?? '0');

        foreach ($siblings as $sibling) {
            $applied = Calc::compare($paid, (string) $sibling->amount) >= 0 ? (string) $sibling->amount : $paid;
            $paid = Calc::sub($paid, $applied);

            if ($sibling->id === $installment->id) {
                return Calc::sub((string) $installment->amount, $applied);
            }
        }

        return (string) $installment->amount;
    }
}
