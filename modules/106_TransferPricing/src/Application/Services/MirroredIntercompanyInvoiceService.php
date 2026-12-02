<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Lang;
use Modules\GeneralLedger\Models\ConsolidationGroup;
use Modules\Intercompany\Enums\LinkStatus;
use Modules\Intercompany\Enums\MirrorMode;
use Modules\Intercompany\Models\TransactionLink;
use Modules\Intercompany\Services\MirrorPostingService;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\TransferPricing\Domain\Enums\CostClassification;
use Modules\TransferPricing\Domain\Enums\InvoiceLinkStatus;
use Modules\TransferPricing\Domain\Enums\JurisdictionAxis;
use Modules\TransferPricing\Domain\Enums\RunStatus;
use Modules\TransferPricing\Domain\Enums\RunType;
use Modules\TransferPricing\Domain\Exceptions\TransferPricingException;
use Modules\TransferPricing\Domain\Services\Cents;
use Modules\TransferPricing\Models\AllocationRun;
use Modules\TransferPricing\Models\AllocationRunLine;
use Modules\TransferPricing\Models\CountryFileDossier;
use Modules\TransferPricing\Models\IntercompanyAgreement;
use Modules\TransferPricing\Models\RunInvoice;

/**
 * Mirrored invoice generation of an approved run (Mod 016 intercompany engine): the active sales invoice in the books of the provider, and through the
 * intercompany mirror posting the passive purchase invoice in the books of each recipient, both referencing the benefit test dossier. A true-down of the
 * year-end adjustment and the reversal of an invoiced run are credit notes on the active invoice, mirrored to the recipient.
 */
final class MirroredIntercompanyInvoiceService
{
    public function __construct(
        private readonly InvoicingServiceInterface $invoicing,
        private readonly MirrorPostingService $mirror,
        private readonly TenantContext $tenants,
    ) {}

    /**
     * Lines of the invoice of an agreement: the eligible cost base, the pass-through costs at cost and the mark-up.
     *
     * @param  array<string, string>  $figures  eligible, passthrough, markup (formatted amounts)
     * @return list<array{kind: string, description: string, amount: string}>
     */
    public function itemsPreview(IntercompanyAgreement $agreement, array $figures): array
    {
        $items = [];
        $category = $this->label('category.'.$agreement->service_category->value, $agreement->service_category->value);

        if (Cents::from($figures['eligible']) !== 0) {
            $items[] = ['kind' => 'eligible', 'description' => __('transfer_pricing.invoice.cost_base', ['category' => $category, 'contract' => $agreement->contract_code]), 'amount' => $figures['eligible']];
        }

        if (Cents::from($figures['passthrough']) !== 0) {
            $items[] = ['kind' => 'passthrough', 'description' => __('transfer_pricing.invoice.pass_through', ['category' => $category, 'contract' => $agreement->contract_code]), 'amount' => $figures['passthrough']];
        }

        if (Cents::from($figures['markup']) !== 0) {
            $items[] = ['kind' => 'markup', 'description' => __('transfer_pricing.invoice.markup', ['pct' => number_format((float) $agreement->markup_percentage, 2, '.', ''), 'contract' => $agreement->contract_code]), 'amount' => $figures['markup']];
        }

        return $items;
    }

    /**
     * Issues the invoices of every recipient of the run. A failure of any recipient aborts the whole approval (the caller's transaction rolls back).
     *
     * @return list<RunInvoice>
     */
    public function issueForRun(AllocationRun $run, string $userId, CountryFileDossier $dossier): array
    {
        $issued = [];
        $user = User::query()->find($userId);

        foreach (IntercompanyAgreement::query()->whereIn('id', $run->agreement_ids)->orderBy('contract_code')->get() as $agreement) {
            $figures = $this->figures($run, $agreement);
            $net = Cents::from($figures['recharge']);

            if ($net === 0) {
                continue;
            }

            $party = $this->mirror->linkFor((string) $this->tenants->getTenantId(), (string) $agreement->recipient_contact_id);

            if ($agreement->recipient_contact_id === null || $party === null) {
                throw TransferPricingException::because('party_link_missing', ['contract' => $agreement->contract_code]);
            }

            $group = ConsolidationGroup::withoutGlobalScopes()->findOrFail($party->group_id);
            $reference = __('transfer_pricing.invoice.reference', ['run' => $run->run_code, 'contract' => $agreement->contract_code, 'dossier' => substr($dossier->checksum, 0, 12)]);

            if ($net < 0) {
                $issued[] = $this->creditAgainstLatest($run, $agreement, $group, abs($net), $reference, $userId, $user);

                continue;
            }

            $items = array_map(fn (array $item): array => $this->invoiceItem($agreement, $item), $this->itemsPreview($agreement, $figures));
            $invoice = $this->invoicing->issueInvoice($this->header($run, $agreement, $reference, $userId), $items, $userId);
            $link = $this->mirror->mirrorInvoice($group, $party, $invoice, $user, MirrorMode::Confirmed);

            if ($link->status === LinkStatus::Failed->value) {
                throw TransferPricingException::because('mirror_failed', ['contract' => $agreement->contract_code]);
            }

            $issued[] = RunInvoice::query()->create([
                'run_id' => $run->getKey(),
                'agreement_id' => $agreement->getKey(),
                'recipient_tenant_id' => $agreement->recipient_tenant_id,
                'active_invoice_id' => (string) $invoice->getKey(),
                'active_invoice_number' => (string) $invoice->invoice_number,
                'passive_invoice_id' => $link->mirror_document_id,
                'transaction_link_id' => (string) $link->getKey(),
                'status' => InvoiceLinkStatus::ISSUED->value,
                'net_amount' => Cents::format($net),
                'currency' => $run->currency,
                'created_by' => $userId,
            ]);
        }

        return $issued;
    }

    /**
     * Credit notes on the active invoices of an invoiced run, mirrored to the recipients.
     */
    public function creditRun(AllocationRun $run, string $reason, string $userId): void
    {
        $user = User::query()->find($userId);

        foreach (RunInvoice::query()->where('run_id', $run->getKey())->where('status', InvoiceLinkStatus::ISSUED->value)->get() as $row) {
            $original = SalesInvoice::query()->with('items')->findOrFail((string) $row->active_invoice_id);
            $link = TransactionLink::withoutGlobalScopes()->findOrFail((string) $row->transaction_link_id);
            $group = ConsolidationGroup::withoutGlobalScopes()->findOrFail((string) $link->group_id);

            $items = $original->items->map(static fn ($item): array => [
                'description' => (string) $item->description,
                'quantity' => (float) $item->quantity,
                'unit_price' => (float) $item->unit_price,
                'tax_rate' => (float) $item->tax_rate,
            ] + ($item->natura !== null ? ['natura' => (string) $item->natura] : []))->all();

            $creditNote = $this->invoicing->issueCreditNote($original, ['date' => now()->toDateString(), 'notes' => $reason, 'created_by' => $userId], $items);
            $this->mirror->propagateCredit($group, $link, $creditNote, $user);
            $row->fill(['status' => InvoiceLinkStatus::CREDITED->value, 'credit_note_id' => (string) $creditNote->getKey(), 'updated_by' => $userId])->save();
        }
    }

    /**
     * Charged figures of an agreement in a run, from the stored lines.
     *
     * @return array{eligible: string, passthrough: string, markup: string, recharge: string}
     */
    public function figures(AllocationRun $run, IntercompanyAgreement $agreement): array
    {
        $eligible = $pass = $markup = 0;

        foreach (AllocationRunLine::query()->where('run_id', $run->getKey())->where('agreement_id', $agreement->getKey())->get() as $line) {
            if ($line->cost_classification === CostClassification::SHAREHOLDER_COST_EXCLUDED) {
                continue;
            }

            if ($line->cost_classification === CostClassification::PASS_THROUGH_NO_MARKUP) {
                $pass += Cents::from($line->allocated_base_amount);
            } else {
                $eligible += Cents::from($line->allocated_base_amount);
            }

            $markup += Cents::from($line->markup_amount);
        }

        return ['eligible' => Cents::format($eligible), 'passthrough' => Cents::format($pass), 'markup' => Cents::format($markup), 'recharge' => Cents::format($eligible + $pass + $markup)];
    }

    /**
     * True-down of a year-end adjustment: a credit note on the latest invoice of the agreement for the year.
     */
    private function creditAgainstLatest(AllocationRun $run, IntercompanyAgreement $agreement, ConsolidationGroup $group, int $cents, string $reference, string $userId, ?User $user): RunInvoice
    {
        $previous = RunInvoice::query()
            ->where('agreement_id', $agreement->getKey())
            ->where('status', InvoiceLinkStatus::ISSUED->value)
            ->whereIn('run_id', AllocationRun::query()->where('fiscal_year', $run->fiscal_year)->where('run_type', RunType::REGULAR->value)->where('status', RunStatus::INVOICED->value)->pluck('id'))
            ->orderByDesc('created_at')
            ->first();

        if ($previous === null) {
            throw TransferPricingException::because('no_invoice_to_credit', ['contract' => $agreement->contract_code]);
        }

        $original = SalesInvoice::query()->findOrFail((string) $previous->active_invoice_id);
        $link = TransactionLink::withoutGlobalScopes()->findOrFail((string) $previous->transaction_link_id);
        $item = [
            'description' => __('transfer_pricing.invoice.true_down', ['contract' => $agreement->contract_code, 'year' => $run->fiscal_year]),
            'quantity' => 1,
            'unit_price' => $cents / 100,
            'tax_rate' => (float) $agreement->vat_rate,
        ];
        $creditNote = $this->invoicing->issueCreditNote($original, ['date' => now()->toDateString(), 'notes' => $reference, 'created_by' => $userId], [$item]);
        $this->mirror->propagateCredit($group, $link, $creditNote, $user);

        return RunInvoice::query()->create([
            'run_id' => $run->getKey(),
            'agreement_id' => $agreement->getKey(),
            'recipient_tenant_id' => $agreement->recipient_tenant_id,
            'active_invoice_id' => (string) $original->getKey(),
            'active_invoice_number' => (string) $original->invoice_number,
            'passive_invoice_id' => $link->mirror_document_id,
            'transaction_link_id' => (string) $link->getKey(),
            'credit_note_id' => (string) $creditNote->getKey(),
            'status' => InvoiceLinkStatus::CREDITED->value,
            'net_amount' => Cents::format(-$cents),
            'currency' => $run->currency,
            'created_by' => $userId,
        ]);
    }

    /**
     * @return array<string, mixed>
     */
    private function header(AllocationRun $run, IntercompanyAgreement $agreement, string $reference, string $userId): array
    {
        $header = [
            'tenant_id' => (string) $this->tenants->getTenantId(),
            'contact_id' => (string) $agreement->recipient_contact_id,
            'invoice_type' => 'standard',
            'document_type' => 'TD01',
            'date' => $run->period_end->toDateString(),
            'currency' => $run->currency,
            'notes' => $reference,
            'created_by' => $userId,
        ];

        if ($run->currency !== $agreement->currency || (float) $run->exchange_rate !== 1.0) {
            $header['exchange_rate'] = (float) $run->exchange_rate;
        }

        return match ($agreement->jurisdiction_axis) {
            JurisdictionAxis::CH_IT => $header + ['jurisdiction' => 'CH'],
            JurisdictionAxis::IT_CH => $header + ['jurisdiction' => 'IT'],
            JurisdictionAxis::DOMESTIC => $header,
        };
    }

    /**
     * @param  array{kind: string, description: string, amount: string}  $item
     * @return array<string, mixed>
     */
    private function invoiceItem(IntercompanyAgreement $agreement, array $item): array
    {
        $line = ['description' => $item['description'], 'quantity' => 1, 'unit_price' => (float) $item['amount'], 'tax_rate' => (float) $agreement->vat_rate];

        // Italian provider, Swiss recipient: services outside the Italian VAT scope (art. 7-ter DPR 633/72).
        if ($agreement->jurisdiction_axis === JurisdictionAxis::IT_CH && (float) $agreement->vat_rate === 0.0) {
            $line['natura'] = 'N2.1';
        }

        return $line;
    }

    private function label(string $key, string $fallback): string
    {
        $full = 'transfer_pricing.'.$key;

        return Lang::has($full) ? (string) __($full) : $fallback;
    }
}
