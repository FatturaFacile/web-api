<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Application\Adapters;

use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Returns\Support\Decimal;
use Modules\RmaEngine\Application\Contracts\CreditNoteGateway;
use Modules\RmaEngine\Application\Support\FiscalAdvice;
use Modules\RmaEngine\Application\Support\GatewayResult;
use Modules\RmaEngine\Application\Support\RmaError;
use Modules\RmaEngine\Domain\Enums\FiscalCountry;
use Modules\RmaEngine\Models\RmaAuthorization;

/**
 * Credit note of the refund against the original invoice. A posted original gets a posted credit note (numbered on the credit note series, linked
 * with DatiFattureCollegate for Italy, within the credited limits of the original); a draft original gets a draft credit note for the accountant.
 */
final readonly class InvoicingCreditNoteGateway implements CreditNoteGateway
{
    public function __construct(private InvoicingServiceInterface $invoicing) {}

    public function issue(RmaAuthorization $rma, array $items, FiscalAdvice $advice, bool $issueNow, ?string $userId): GatewayResult
    {
        $original = SalesInvoice::query()->find($rma->original_sales_invoice_id);

        if ($original === null) {
            throw RmaError::on('original_sales_invoice_id', 'settle.original_invoice_required');
        }

        $natura = $advice->natura;
        $rows = array_map(static fn (array $item): array => [
            'product_id' => $item['product_id'],
            'description' => $item['description'],
            'quantity' => $item['quantity'],
            'unit_price' => $item['unit_price'],
            'tax_rate' => $item['natura'] !== null ? '0.00' : $item['tax_rate'],
            'natura' => $item['natura'],
        ], $items);

        $data = [
            'tenant_id' => (string) $rma->tenant_id,
            'contact_id' => (string) $rma->customer_id,
            'invoice_type' => 'credit_note',
            'document_type' => $advice->country === FiscalCountry::IT ? FiscalAdvice::DocumentTd04 : null,
            'related_invoice_id' => (string) $original->id,
            'linked_document_number' => (string) $original->invoice_number,
            'linked_document_date' => $original->date->toDateString(),
            'vat_nature' => $natura,
            'jurisdiction' => $advice->country->value,
            'date' => now()->toDateString(),
            'currency' => (string) ($original->currency ?? $rma->currency),
            'notes' => __('rma_errors.settle.credit_note_note', ['rma' => $rma->rma_number, 'invoice' => (string) $original->invoice_number]),
            'sdi_extra' => ['dati_fatture_collegate' => $advice->linkedDocument, 'art26_one_year_exceeded' => $advice->oneYearExceeded],
            'created_by' => $userId,
        ];

        $creditNote = $issueNow && $original->isPosted()
            ? $this->invoicing->issueCreditNote($original, $data, $rows)
            : $this->invoicing->createInvoice($data, $rows);

        $net = '0';

        foreach ($items as $item) {
            $net = Decimal::add($net, Decimal::mul($item['quantity'], $item['unit_price']));
        }

        return new GatewayResult((string) $creditNote->id, (string) $creditNote->invoice_number, Decimal::round($net, 2), [
            'document_type' => $advice->documentType,
            'posted' => $creditNote->isPosted(),
            'original_invoice_id' => (string) $original->id,
        ]);
    }
}
