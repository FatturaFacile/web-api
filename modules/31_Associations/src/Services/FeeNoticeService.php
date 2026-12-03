<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use App\Contracts\PdfGenerator;
use App\Models\Invoice;
use App\Models\Tenant;
use App\Services\SwissQrBill\QrBillPdfOptions;
use App\Services\SwissQrBill\SwissQrBillService;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Collection;
use Modules\Associations\Enums\FeeCampaignItemStatus;
use Modules\Associations\Enums\FeeChannel;
use Modules\Associations\Enums\InstalmentStatus;
use Modules\Associations\Exceptions\AssociationException;
use Modules\Associations\Models\FeeCampaign;
use Modules\Associations\Models\FeeCampaignItem;
use Modules\Associations\Models\FeeInstalment;

/**
 * The payment notices of a fee campaign. In Switzerland every notice is a Swiss QR-bill (SIX payment part) for the first open instalment, followed, when the
 * campaign asks for it, by a second slip without an amount so that the member can add a voluntary donation (the amount box stays empty, as the Swiss payment
 * standard prescribes for an open amount). In Italy the notice is a letter with the amount, the due date and the instructions of the channel (SEPA direct debit,
 * FatturaPA invoice at payment, Stripe link). The bulk download is one PDF with one notice per member.
 */
final class FeeNoticeService
{
    public function __construct(
        private readonly SwissQrBillService $qrBill,
        private readonly PdfGenerator $pdf,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  ?list<string>  $itemIds  a subset of the campaign; all the billed items when null
     */
    public function pdf(FeeCampaign $campaign, ?array $itemIds = null): string
    {
        $items = $this->items($campaign, $itemIds);

        if ($items->isEmpty()) {
            throw new AssociationException(__('association_nonprofit.notices_none'));
        }

        return $campaign->payment_channel === FeeChannel::SwissQrBill ? $this->swiss($campaign, $items) : $this->letters($campaign, $items);
    }

    /**
     * An open-amount slip for a donation, for example to send to the members after the campaign.
     */
    public function openAmountSlip(string $message): string
    {
        $tenant = $this->tenant();

        return $this->qrBill->generateSlipsPdf([[
            'context' => $this->context($tenant, null, 'OPEN'.substr((string) crc32((string) $tenant->id), 0, 8)),
            'amount' => null,
            'message' => $message,
        ]], new QrBillPdfOptions(language: $this->language()));
    }

    /**
     * @param  Collection<int, FeeCampaignItem>  $items
     */
    private function swiss(FeeCampaign $campaign, Collection $items): string
    {
        $tenant = $this->tenant();
        $slips = [];

        foreach ($items as $item) {
            $instalment = $this->firstOpenInstalment($item);
            $amount = $instalment === null ? (float) $item->final_amount : (float) $instalment->outstanding();
            $message = (string) __('association_nonprofit.fee_notice_message', ['year' => $campaign->fiscal_year, 'campaign' => $campaign->campaign_name]);
            $seed = (string) ($item->payment_reference ?: preg_replace('/\D/', '', $item->id));
            $context = $this->context($tenant, $item, $seed);
            $slips[] = ['context' => $context, 'amount' => $amount, 'message' => $message];

            if ($campaign->include_open_amount_donation_slip) {
                $slips[] = [
                    'context' => $this->context($tenant, $item, substr($seed, 0, 12).'0'.substr((string) crc32('donation'.$item->id), 0, 8)),
                    'amount' => null,
                    'message' => (string) __('association_nonprofit.donation_slip_message', ['year' => $campaign->fiscal_year]),
                ];
            }
        }

        return $this->qrBill->generateSlipsPdf($slips, new QrBillPdfOptions(language: $this->language()));
    }

    /**
     * @param  Collection<int, FeeCampaignItem>  $items
     */
    private function letters(FeeCampaign $campaign, Collection $items): string
    {
        return $this->pdf->render('associations::pdf.fee-notice', [
            'tenant' => $this->tenant(),
            'campaign' => $campaign,
            'notices' => $items->map(fn (FeeCampaignItem $item): array => [
                'name' => $this->name($item),
                'amount' => (string) ($this->firstOpenInstalment($item)?->outstanding() ?? $item->final_amount),
                'discount' => (string) $item->discount_amount,
                'due_on' => $this->firstOpenInstalment($item)?->due_on?->toDateString() ?? $campaign->due_date->toDateString(),
            ])->all(),
        ]);
    }

    /**
     * @param  ?list<string>  $itemIds
     * @return Collection<int, FeeCampaignItem>
     */
    private function items(FeeCampaign $campaign, ?array $itemIds): Collection
    {
        return FeeCampaignItem::query()
            ->with(['member.contact.addresses', 'assignment.instalments'])
            ->where('campaign_id', $campaign->id)
            ->whereIn('status', [FeeCampaignItemStatus::Invoiced->value])
            ->when($itemIds !== null, static fn ($query) => $query->whereIn('id', $itemIds))
            ->orderBy('created_at')->orderBy('id')
            ->get();
    }

    private function firstOpenInstalment(FeeCampaignItem $item): ?FeeInstalment
    {
        return $item->assignment?->instalments
            ->filter(static fn (FeeInstalment $instalment): bool => in_array($instalment->status, [InstalmentStatus::Open, InstalmentStatus::Partial], true))
            ->sortBy('sequence')->first();
    }

    /**
     * An unsaved invoice that only carries the creditor, the debtor and the number the QR-bill service reads.
     */
    private function context(Tenant $tenant, ?FeeCampaignItem $item, string $seed): Invoice
    {
        $invoice = new Invoice;
        $invoice->forceFill(['tenant_id' => $tenant->id, 'invoice_number' => $seed, 'currency' => $tenant->default_currency ?: 'CHF']);
        $invoice->setRelation('tenant', $tenant);
        $invoice->setRelation('contact', $item?->member->contact);
        $invoice->setRelation('qrBillData', null);

        return $invoice;
    }

    private function name(FeeCampaignItem $item): string
    {
        $contact = $item->member->contact;

        return trim((string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name)));
    }

    private function tenant(): Tenant
    {
        $tenant = $this->tenantContext->getTenant();

        if (! $tenant instanceof Tenant) {
            throw new AssociationException(__('association_nonprofit.tenant_missing'));
        }

        return $tenant;
    }

    private function language(): string
    {
        $locale = substr(app()->getLocale(), 0, 2);

        return in_array($locale, QrBillPdfOptions::LANGUAGES, true) ? $locale : 'en';
    }
}
