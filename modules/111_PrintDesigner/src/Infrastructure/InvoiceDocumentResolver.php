<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Infrastructure;

use App\Contracts\SwissQrBill\SwissQrBillGeneratorInterface;
use App\Exceptions\QrBillGenerationException;
use App\Models\Invoice;
use App\Models\Tenant;
use App\Services\ItalianSdi\FatturaPaBuilderService;
use App\Services\SwissQrBill\GeneratedQrBill;
use Modules\PrintDesigner\Application\Contracts\DocumentDataResolver;
use Modules\PrintDesigner\Application\Services\RecipientLocale;
use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;
use Throwable;

/**
 * A stored sales invoice as render data: the customer and its language, the lines, the VAT breakdown, the totals and, for a CHF or EUR invoice of a company
 * with a Swiss account, the validated Swiss QR-bill payment data.
 */
final class InvoiceDocumentResolver implements DocumentDataResolver
{
    public function __construct(
        private readonly DocumentDataBuilder $builder,
        private readonly BrandAssets $brands,
        private readonly SwissQrBillGeneratorInterface $qrBills,
        private readonly FatturaPaBuilderService $fatturaPa,
    ) {}

    public function supports(DocumentType $type): bool
    {
        return $type === DocumentType::INVOICE;
    }

    public function resolve(string $documentId, ?TenantLetterheadProfile $brand = null, bool $withXml = false): RenderDocument
    {
        $invoice = Invoice::query()->with(['contact.addresses', 'items'])->find($documentId);

        if ($invoice === null) {
            throw PrintDesignerException::because('document_not_found', ['id' => $documentId], 404);
        }

        $tenant = Tenant::query()->find($invoice->tenant_id) ?? throw PrintDesignerException::because('document_not_found', ['id' => $documentId], 404);
        $customer = $this->builder->customer($invoice->contact);
        $country = $customer['Country'] ?: null;
        $language = RecipientLocale::resolve($invoice->contact?->document_language, $invoice->locale, $country, 'it');
        $currency = strtoupper((string) $invoice->currency);

        $lines = [];

        foreach ($invoice->items as $index => $item) {
            $lines[] = ['Line' => [
                'Position' => $index + 1,
                'Description' => (string) $item->description,
                'Quantity' => (float) $item->quantity,
                'Unit' => (string) $item->uom,
                'UnitPrice' => (float) $item->unit_price,
                'TaxRate' => (float) $item->tax_rate,
                'Discount' => (float) $item->discount_percentage,
                'Total' => (float) $item->line_total,
                'Natura' => $item->natura,
            ]];
        }

        $net = (float) $invoice->total_net;
        $gross = (float) $invoice->total_gross;
        $document = [
            'Number' => (string) $invoice->invoice_number,
            'Date' => $invoice->date->toDateString(),
            'DueDate' => $invoice->due_date?->toDateString(),
            'Type' => (string) $invoice->invoice_type,
            'Currency' => $currency,
            'Language' => $language,
            'Notes' => $invoice->notes,
            'Reference' => (string) $invoice->invoice_number,
            'SplitPayment' => (bool) $invoice->split_payment,
            'StampDuty' => (bool) $invoice->stamp_duty_applied,
            'ReverseCharge' => (bool) $invoice->reverse_charge,
            'Customer' => $customer,
            'Totals' => [
                'Net' => $net,
                'Discount' => (float) $invoice->discount_amount,
                'Tax' => (float) $invoice->total_tax,
                'GrandTotal' => $gross,
                'StampDutyAmount' => (float) ($invoice->stamp_duty_amount ?? 0),
                'WithholdingAmount' => (float) ($invoice->withholding_tax_amount ?? 0),
                'AmountDue' => max(0.0, $gross - (float) $invoice->total_paid),
            ],
            'Payment' => [
                'Method' => $invoice->payment_method,
                'Terms' => $invoice->payment_terms,
                'Iban' => $invoice->bank_iban,
                'Reference' => (string) $invoice->invoice_number,
            ],
        ];

        $qrBill = $this->qrBill($invoice, $currency);

        return new RenderDocument(
            DocumentType::INVOICE,
            $language,
            $country,
            $currency,
            [
                'Document' => $document,
                'Company' => $this->builder->company($tenant),
                'Brand' => $this->brands->data($brand, (string) ($tenant->legal_name ?: $tenant->name)),
                'Legal' => $this->builder->legal($language),
                'Payment' => ['QrBill' => $qrBill?->payload, 'Qr' => $qrBill?->payload],
            ],
            $lines,
            $this->vatRows($invoice),
            $qrBill,
            'invoice-'.preg_replace('/[^A-Za-z0-9_-]+/', '-', (string) $invoice->invoice_number),
            $withXml ? $this->xml($invoice) : null,
        );
    }

    public function lookup(?string $search, int $limit = 20): array
    {
        $query = Invoice::query()->with('contact:id,company_name,first_name,last_name,document_language')->latest('date');

        if ($search !== null && trim($search) !== '') {
            $query->where('invoice_number', 'like', '%'.str_replace(['%', '_'], ['\\%', '\\_'], trim($search)).'%');
        }

        return $query->limit($limit)->get()->map(static fn (Invoice $invoice): array => [
            'id' => (string) $invoice->getKey(),
            'number' => (string) $invoice->invoice_number,
            'label' => trim($invoice->invoice_number.' · '.($invoice->contact?->company_name ?: trim($invoice->contact?->first_name.' '.$invoice->contact?->last_name))),
            'language' => RecipientLocale::resolve($invoice->contact?->document_language, $invoice->locale, $invoice->contact?->country),
        ])->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function vatRows(Invoice $invoice): array
    {
        $groups = [];

        foreach ($invoice->items as $item) {
            $key = number_format((float) $item->tax_rate, 2, '.', '').'|'.(string) $item->natura;
            $groups[$key] ??= ['rate' => (float) $item->tax_rate, 'natura' => $item->natura, 'taxable' => 0.0];
            $groups[$key]['taxable'] += (float) $item->line_total;
        }

        return array_values(array_map(static fn (array $group): array => ['Vat' => [
            'Description' => $group['natura'] === null ? number_format($group['rate'], 2, '.', '').'%' : (string) $group['natura'],
            'Rate' => $group['rate'],
            'Taxable' => round($group['taxable'], 2),
            'Tax' => round($group['taxable'] * $group['rate'] / 100, 2),
            'Natura' => $group['natura'],
        ]], $groups));
    }

    private function qrBill(Invoice $invoice, string $currency): ?GeneratedQrBill
    {
        if (! in_array($currency, ['CHF', 'EUR'], true)) {
            return null;
        }

        try {
            return $this->qrBills->generate($invoice);
        } catch (QrBillGenerationException) {
            return null;
        }
    }

    /** The FatturaPA XML attached to the courtesy copy (PDF/A-3 associated file); an invoice that cannot be exported prints without it. */
    private function xml(Invoice $invoice): ?string
    {
        try {
            return $this->fatturaPa->buildFatturaPaXml($invoice);
        } catch (Throwable) {
            return null;
        }
    }
}
