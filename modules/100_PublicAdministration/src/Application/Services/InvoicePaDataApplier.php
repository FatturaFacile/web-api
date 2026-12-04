<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\SalesOrder;
use Illuminate\Support\Facades\DB;
use Modules\PublicAdministration\Domain\Services\PaCodeValidator;
use Modules\PublicAdministration\Domain\Services\SplitPaymentPolicy;
use Modules\PublicAdministration\Models\IpaOffice;

/**
 * Carries the public administration data (CIG / CUP of the header and of the lines, exemptions, reference block, link to the NSO order) from the payload or the
 * sales order to the invoice, and decides the split payment of a sale to a public administration. The invoice writer of the invoicing module keeps its own
 * columns: this service stores the PA columns right after the invoice is written, in the same transaction of the caller.
 */
final class InvoicePaDataApplier
{
    public const array HEADER_FIELDS = [
        'pa_cig', 'pa_cup', 'pa_cig_exemption_reason', 'pa_split_payment_exemption', 'pa_reference_block', 'pa_reference_id', 'pa_reference_date', 'nso_order_id',
    ];

    public const array LINE_FIELDS = ['pa_cig', 'pa_cup', 'nso_order_line_id'];

    public function __construct(private readonly SplitPaymentPolicy $splitPayment) {}

    /**
     * Separates the PA fields from a creation payload.
     *
     * @param  array<string, mixed>  $data
     * @return array{data: array<string, mixed>, header: array<string, mixed>, items: array<int, array<string, mixed>>}
     */
    public function extract(array $data): array
    {
        $header = [];

        foreach (self::HEADER_FIELDS as $field) {
            if (array_key_exists($field, $data)) {
                $header[$field] = $this->clean($field, $data[$field]);
                unset($data[$field]);
            }
        }

        $items = [];

        foreach (array_values((array) ($data['items'] ?? [])) as $index => $item) {
            foreach (self::LINE_FIELDS as $field) {
                if (is_array($item) && array_key_exists($field, $item)) {
                    $items[$index][$field] = $this->clean($field, $item[$field]);
                }
            }
        }

        return ['data' => $data, 'header' => $header, 'items' => $items];
    }

    /**
     * Enables the split payment of a sale to a public administration when the payload does not state it. A value the caller states always stands: turning
     * it off is checked against the exemptions at transmission.
     *
     * @param  array<string, mixed>  $data  the payload with the nested fiscal options already flattened
     * @return array<string, mixed>
     */
    public function resolveSplitPayment(array $data): array
    {
        if (isset($data['split_payment']) || ! isset($data['contact_id'])) {
            return $data;
        }

        $contact = Contact::query()->find((string) $data['contact_id']);

        if ($contact === null || ! PaInvoiceGuard::isPublicAdministration($contact)) {
            return $data;
        }

        $hasVat = collect((array) ($data['items'] ?? []))->contains(static fn (mixed $item): bool => is_array($item) && (float) ($item['tax_rate'] ?? 0) > 0.0);
        $office = PaCodeValidator::isValidIpaCode($contact->sdi_code)
            ? IpaOffice::query()->where('office_code', PaCodeValidator::normalize($contact->sdi_code))->first()
            : null;
        $decision = $this->splitPayment->decide(true, (bool) ($data['reverse_charge'] ?? false), $hasVat, (bool) ($data['withholding_tax_enabled'] ?? false), $office?->split_payment_applicable);

        $data['split_payment'] = $decision['applies'];

        if (! $decision['applies'] && ! isset($data['pa_split_payment_exemption'])) {
            $data['pa_split_payment_exemption'] = $decision['reason'];
        }

        return $data;
    }

    /**
     * Stores the PA fields on the invoice and its lines (the lines in the order of the payload).
     *
     * @param  array<string, mixed>  $header
     * @param  array<int, array<string, mixed>>  $items
     */
    public function persist(Invoice $invoice, array $header, array $items): void
    {
        DB::transaction(function () use ($invoice, $header, $items): void {
            if ($header !== []) {
                DB::table('invoices')->where('id', $invoice->id)->update($header);
            }

            if ($items === []) {
                return;
            }

            $lines = DB::table('invoice_items')->where('invoice_id', $invoice->id)->orderBy('id')->pluck('id')->values();

            foreach ($items as $index => $fields) {
                if (isset($lines[$index]) && $fields !== []) {
                    DB::table('invoice_items')->where('id', $lines[$index])->update($fields);
                }
            }
        });

        $invoice->refresh();
    }

    /**
     * An invoice generated from a sales order inherits its PA data: the CIG / CUP and the exemption of the header, the CIG / CUP and the NSO line of each
     * line (through the order line it bills), the link to the NSO order, and the split payment of the public administration.
     */
    public function inheritFromOrder(Invoice $invoice, SalesOrder $order): void
    {
        $header = array_filter([
            'pa_cig' => $order->pa_cig,
            'pa_cup' => $order->pa_cup,
            'pa_cig_exemption_reason' => $order->pa_cig_exemption_reason,
            'nso_order_id' => $order->nso_order_id,
        ], static fn (mixed $value): bool => $value !== null && $value !== '');

        $contact = $invoice->contact ?? Contact::query()->find($invoice->contact_id);

        if ($contact !== null && PaInvoiceGuard::isPublicAdministration($contact)) {
            $invoice->loadMissing('items');
            $hasVat = $invoice->items->contains(static fn ($item): bool => (float) $item->tax_rate > 0.0);
            $decision = $this->splitPayment->decide(true, (bool) $invoice->reverse_charge, $hasVat, (bool) $invoice->withholding_tax_enabled);

            if (! $invoice->split_payment && $decision['applies']) {
                $header['split_payment'] = true;
            }

            if ($contact->is_healthcare_entity && $order->nso_order_id !== null) {
                $header['pa_reference_block'] = 'order';
            }
        }

        $orderLines = DB::table('sales_order_items')->where('sales_order_id', $order->id)->get(['id', 'pa_cig', 'pa_cup', 'nso_order_line_id'])->keyBy('id');
        $lines = DB::table('invoice_items')->where('invoice_id', $invoice->id)->whereNotNull('sales_order_item_id')->get(['id', 'sales_order_item_id']);

        DB::transaction(function () use ($invoice, $header, $lines, $orderLines): void {
            if ($header !== []) {
                DB::table('invoices')->where('id', $invoice->id)->update($header);
            }

            foreach ($lines as $line) {
                $source = $orderLines->get($line->sales_order_item_id);

                if ($source !== null) {
                    DB::table('invoice_items')->where('id', $line->id)->update(['pa_cig' => $source->pa_cig, 'pa_cup' => $source->pa_cup, 'nso_order_line_id' => $source->nso_order_line_id]);
                }
            }
        });

        $invoice->refresh();
    }

    private function clean(string $field, mixed $value): mixed
    {
        if ($value === null || (is_string($value) && trim($value) === '')) {
            return null;
        }

        return in_array($field, ['pa_cig', 'pa_cup'], true) ? PaCodeValidator::normalize((string) $value) : $value;
    }
}
