<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Application\Services;

use App\Actions\Purchases\RecordSupplierPayment;
use App\Models\PassiveInvoice;
use App\Models\SupplierPayment;
use Illuminate\Support\Collection;
use Modules\AccountsPayable\Enums\OpenItemKind;
use Modules\AccountsPayable\Enums\OpenItemStatus;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\AccountsPayable\Services\OpenItemService;
use Modules\AccountsPayable\Services\OpenItemSyncService;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Domain\Services\Money;
use Modules\BillsPortfolio\Models\EffectAllocation;
use Modules\BillsPortfolio\Models\PortfolioEffect;
use Modules\CollectionRemittances\Application\Services\InstallmentPortfolio;
use Modules\CollectionRemittances\Models\ReopenedInstallment;

/**
 * The link between the effects and the schedule (scadenzario). A receivable effect covers (Coperto da Effetto) installments of the customer invoices,
 * which leave the collection remittances; when the effect comes back unpaid the covered installments are reopened as overdue receivables. A payable
 * bill, and the endorsement of a receivable effect, settle open items of the supplier ledger; the return of an endorsed effect gives them back.
 */
final class ScheduleCoverage
{
    public function __construct(
        private readonly InstallmentPortfolio $portfolio,
        private readonly OpenItemService $openItems,
        private readonly OpenItemSyncService $sync,
        private readonly RecordSupplierPayment $supplierPayments,
    ) {}

    /**
     * The effect covers installments of the customer invoices.
     *
     * @param  list<array{invoice_installment_id: string, amount: string|float|int}>  $rows
     * @return list<EffectAllocation>
     */
    public function cover(PortfolioEffect $effect, array $rows): array
    {
        $allocations = [];
        $total = '0.00';
        $seen = [];

        foreach ($rows as $row) {
            $id = (string) $row['invoice_installment_id'];
            $amount = Money::norm($row['amount']);

            if (isset($seen[$id])) {
                throw PortfolioException::because('duplicate_allocation');
            }

            $seen[$id] = true;
            $open = $this->portfolio->open(['installment_ids' => [$id]])->first();

            if ($open === null) {
                throw PortfolioException::because('installment_not_open', ['installment' => $id]);
            }

            if ((string) $open['invoice']->contact_id !== (string) $effect->customer_id) {
                throw PortfolioException::because('installment_customer_mismatch');
            }

            if ((string) ($open['invoice']->currency ?? 'EUR') !== (string) $effect->currency) {
                throw PortfolioException::because('installment_currency_mismatch');
            }

            if (Money::compare($amount, $open['open_amount']) > 0 || ! Money::isPositive($amount)) {
                throw PortfolioException::because('allocation_exceeds_open', ['open' => $open['open_amount'], 'requested' => $amount]);
            }

            $total = Money::add($total, $amount);
            $allocations[] = EffectAllocation::query()->create([
                'tenant_id' => $effect->tenant_id,
                'company_id' => $effect->company_id,
                'portfolio_effect_id' => $effect->id,
                'kind' => EffectAllocation::COVERS_RECEIVABLE,
                'invoice_installment_id' => $id,
                'invoice_id' => $open['installment']->invoice_id,
                'amount' => $amount,
            ]);
        }

        if (Money::compare($total, (string) $effect->amount) > 0) {
            throw PortfolioException::because('allocation_exceeds_effect', ['effect' => (string) $effect->amount, 'allocated' => $total]);
        }

        return $allocations;
    }

    /**
     * The effect settles open items of the supplier ledger: a payable bill (COVERS_PAYABLE) or the endorsement of a receivable effect
     * (ENDORSEMENT_OFFSET).
     *
     * @param  list<array{ap_open_item_id: string, amount: string|float|int}>  $rows
     * @return list<EffectAllocation>
     */
    public function settlePayables(PortfolioEffect $effect, string $supplierId, string $kind, array $rows, string $date, ?string $userId): array
    {
        $allocations = [];
        $total = '0.00';
        $seen = [];

        foreach ($rows as $row) {
            $id = (string) $row['ap_open_item_id'];
            $amount = Money::norm($row['amount']);

            if (isset($seen[$id])) {
                throw PortfolioException::because('duplicate_allocation');
            }

            $seen[$id] = true;
            $item = ApOpenItem::query()->whereKey($id)->lockForUpdate()->first() ?? throw PortfolioException::because('open_item_not_found', [], 404);

            if ((string) $item->supplier_id !== $supplierId) {
                throw PortfolioException::because('open_item_supplier_mismatch');
            }

            if ($item->kind !== OpenItemKind::Invoice->value || $item->status !== OpenItemStatus::Open->value) {
                throw PortfolioException::because('open_item_not_payable', ['status' => (string) $item->status]);
            }

            if (! Money::isPositive($amount) || Money::compare($amount, (string) $item->open_amount) > 0) {
                throw PortfolioException::because('allocation_exceeds_open', ['open' => (string) $item->open_amount, 'requested' => $amount]);
            }

            $total = Money::add($total, $amount);
            $paymentId = $this->applyToItem($item, $effect, $amount, $date, $kind, $userId);
            $allocations[] = EffectAllocation::query()->create([
                'tenant_id' => $effect->tenant_id,
                'company_id' => $effect->company_id,
                'portfolio_effect_id' => $effect->id,
                'kind' => $kind,
                'ap_open_item_id' => $id,
                'supplier_payment_id' => $paymentId,
                'amount' => $amount,
            ]);
        }

        if (Money::compare($total, (string) $effect->amount) > 0) {
            throw PortfolioException::because('allocation_exceeds_effect', ['effect' => (string) $effect->amount, 'allocated' => $total]);
        }

        return $allocations;
    }

    /**
     * The effect came back: the supplier open items it settled are open again.
     */
    public function reversePayables(PortfolioEffect $effect, ?string $userId): void
    {
        $rows = EffectAllocation::query()
            ->where('portfolio_effect_id', $effect->id)
            ->whereIn('kind', [EffectAllocation::ENDORSEMENT_OFFSET, EffectAllocation::COVERS_PAYABLE])
            ->whereNull('reversed_at')
            ->get();

        foreach ($rows as $row) {
            $item = ApOpenItem::query()->whereKey($row->ap_open_item_id)->lockForUpdate()->first();

            if ($item !== null) {
                $this->releaseItem($item, $row, $userId);
            }

            $row->reversed_at = now();
            $row->save();
        }
    }

    /**
     * The covered installments become overdue receivables again (one reopened installment per covered installment). The first one also carries the
     * part of the nominal not tied to an installment and the charged costs, so the receivables add up to what the ledger reopened.
     *
     * @return list<string> ids of the reopened installments
     */
    public function reopen(PortfolioEffect $effect, string $date, string $charges, ?string $userId): array
    {
        $rows = $this->activeReceivables($effect);

        if ($rows->isEmpty()) {
            return [];
        }

        $allocated = Money::sum($rows->map(static fn (EffectAllocation $row): string => (string) $row->amount)->all());
        $extra = Money::add($charges, Money::sub((string) $effect->amount, $allocated));
        $ids = [];

        foreach ($rows->values() as $index => $row) {
            $installment = $row->installment()->firstOrFail();
            $reopened = ReopenedInstallment::query()->create([
                'tenant_id' => $effect->tenant_id,
                'company_id' => $effect->company_id,
                'original_installment_id' => $row->invoice_installment_id,
                'invoice_id' => $installment->invoice_id,
                'customer_id' => $effect->customer_id,
                'due_date' => $date,
                'amount' => $index === 0 ? Money::add((string) $row->amount, $extra) : (string) $row->amount,
                'status' => ReopenedInstallment::STATUS_REOPENED,
                'created_by' => $userId,
            ]);
            $row->reversed_at = now();
            $row->save();
            $ids[] = (string) $reopened->id;
        }

        return $ids;
    }

    /**
     * Costs added after the reopening (an unpaid that is protested later): they join the first reopened installment of the effect.
     *
     * @param  list<string>  $reopenedIds
     */
    public function addCharges(array $reopenedIds, string $charges): void
    {
        if ($reopenedIds === [] || ! Money::isPositive($charges)) {
            return;
        }

        $first = ReopenedInstallment::query()->whereKey($reopenedIds[0])->first();

        if ($first !== null) {
            $first->amount = Money::add((string) $first->amount, $charges);
            $first->save();
        }
    }

    /**
     * @param  list<string>  $reopenedIds
     */
    public function closeReopened(array $reopenedIds, string $status): void
    {
        if ($reopenedIds !== []) {
            ReopenedInstallment::query()->whereIn('id', $reopenedIds)->update(['status' => $status]);
        }
    }

    /**
     * The allocations of the effect that cover receivables, history included (a renewal inherits them).
     *
     * @return Collection<int, EffectAllocation>
     */
    public function receivablesOf(PortfolioEffect $effect): Collection
    {
        return EffectAllocation::query()->where('portfolio_effect_id', $effect->id)->where('kind', EffectAllocation::COVERS_RECEIVABLE)->orderBy('created_at')->get();
    }

    /**
     * @return Collection<int, EffectAllocation>
     */
    private function activeReceivables(PortfolioEffect $effect): Collection
    {
        return $this->receivablesOf($effect)->filter(static fn (EffectAllocation $row): bool => $row->reversed_at === null);
    }

    /**
     * Records the offset on the supplier invoice (so the invoice and the open item show it) or, for a manual open item, on its own balance.
     */
    private function applyToItem(ApOpenItem $item, PortfolioEffect $effect, string $amount, string $date, string $kind, ?string $userId): ?string
    {
        $paymentId = null;

        if ($item->passive_invoice_id !== null) {
            $invoice = PassiveInvoice::query()->findOrFail($item->passive_invoice_id);
            $payment = $invoice->payments()->create([
                'tenant_id' => $invoice->tenant_id,
                'amount' => $amount,
                'currency' => $invoice->currency ?: 'EUR',
                'paid_at' => $date,
                'type' => 'effect_offset',
                'reference' => $effect->protocol_number,
                'notes' => ($kind === EffectAllocation::ENDORSEMENT_OFFSET ? 'Endorsed effect ' : 'Payable bill ').$effect->effect_number,
            ]);
            $paymentId = (string) $payment->id;
            $this->supplierPayments->recalculate($invoice);
            $this->sync->syncInvoice($invoice->refresh());
        } else {
            $paid = Money::add((string) $item->paid_amount, $amount);
            $item->forceFill(['paid_amount' => $paid, 'open_amount' => Money::sub((string) $item->original_amount, $paid)])->save();
        }

        $item->refresh();
        $item->update(['status' => $item->hasOpenBalance() ? OpenItemStatus::Open->value : OpenItemStatus::Paid->value]);
        $this->openItems->record($item, 'effect_offset', OpenItemStatus::Open, OpenItemStatus::from((string) $item->status), $effect->protocol_number, $userId, ['effect_id' => $effect->id, 'amount' => $amount]);

        return $paymentId;
    }

    private function releaseItem(ApOpenItem $item, EffectAllocation $row, ?string $userId): void
    {
        if ($item->passive_invoice_id !== null) {
            $invoice = PassiveInvoice::query()->find($item->passive_invoice_id);

            if ($invoice !== null) {
                SupplierPayment::query()->whereKey($row->supplier_payment_id)->delete();
                $this->supplierPayments->recalculate($invoice);
                $this->sync->syncInvoice($invoice->refresh());
            }
        } else {
            $paid = Money::sub((string) $item->paid_amount, (string) $row->amount);
            $item->forceFill(['paid_amount' => $paid, 'open_amount' => Money::sub((string) $item->original_amount, $paid)])->save();
        }

        $before = OpenItemStatus::from((string) $item->status);
        $item->refresh();
        $item->update(['status' => OpenItemStatus::Open->value]);
        $this->openItems->record($item, 'effect_returned', $before, OpenItemStatus::Open, null, $userId, ['amount' => (string) $row->amount]);
    }
}
