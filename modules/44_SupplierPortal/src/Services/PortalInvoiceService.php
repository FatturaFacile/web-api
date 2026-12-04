<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services;

use App\Exceptions\BusinessRuleException;
use App\Models\PassiveInvoice;
use App\Models\SupplierPayment;
use Illuminate\Database\Eloquent\ModelNotFoundException;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Models\ThreeWayMatchLog;
use Modules\SupplierPortal\Models\Asn;
use Modules\SupplierPortal\Models\SupplierInvoiceSubmission;
use Modules\SupplierPortal\Models\SupplierPortalAttachment;

/**
 * Invoices of a supplier on the portal: the supplier sends its invoice (PDF or XML e-invoice), optionally against an order
 * or a shipment, and follows it up to the payment. The invoice lands in the payables like any received invoice, so the
 * matching and the approval of the buyer apply to it unchanged.
 */
final readonly class PortalInvoiceService
{
    public function __construct(private SupplierDocumentStorage $storage, private SupplierPortalLedger $ledger) {}

    /**
     * @param  array{invoice_number: string, date: string, due_date?: ?string, total_net?: numeric-string|float|int|null, total_tax?: numeric-string|float|int|null, total_amount: numeric-string|float|int, currency?: ?string, purchase_order_id?: ?string, asn_id?: ?string, notes?: ?string}  $data
     *
     * @throws BusinessRuleException
     */
    public function submit(Supplier $supplier, array $data, UploadedFile $file): PassiveInvoice
    {
        $format = strtolower($file->getClientOriginalExtension()) === 'xml' ? 'xml' : 'pdf';
        $xml = $format === 'xml' ? $this->readXml($file) : null;

        if (($data['purchase_order_id'] ?? null) !== null && ! PurchaseOrder::query()->where('supplier_id', $supplier->id)->whereKey($data['purchase_order_id'])->exists()) {
            throw new BusinessRuleException('The purchase order does not belong to the supplier.');
        }

        if (($data['asn_id'] ?? null) !== null && ! Asn::query()->where('supplier_id', $supplier->id)->whereKey($data['asn_id'])->exists()) {
            throw new BusinessRuleException('The shipment notice does not belong to the supplier.');
        }

        $hash = hash('sha256', mb_strtolower($supplier->id.'|'.trim($data['invoice_number']).'|'.$data['date']));

        if (PassiveInvoice::query()->where('document_hash', $hash)->exists()) {
            throw new BusinessRuleException('An invoice with this number and date was already received from this supplier.');
        }

        $invoice = DB::transaction(function () use ($supplier, $data, $format, $xml, $hash, $file): PassiveInvoice {
            $invoice = PassiveInvoice::query()->create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'invoice_number' => trim($data['invoice_number']),
                'date' => $data['date'],
                'due_date' => $data['due_date'] ?? null,
                'total_amount' => $data['total_amount'],
                'total_net' => $data['total_net'] ?? null,
                'total_tax' => $data['total_tax'] ?? null,
                'currency' => strtoupper((string) ($data['currency'] ?? $supplier->currency ?? 'EUR')),
                'document_type' => 'TD01',
                'payment_status' => 'unpaid',
                'document_hash' => $hash,
                'sdi_file_name' => $format === 'xml' ? mb_substr($file->getClientOriginalName(), 0, 255) : null,
                'xml_payload' => $xml,
                'purchase_order_id' => $data['purchase_order_id'] ?? null,
            ]);

            $submission = SupplierInvoiceSubmission::query()->create([
                'tenant_id' => $supplier->tenant_id,
                'supplier_id' => $supplier->id,
                'passive_invoice_id' => $invoice->id,
                'purchase_order_id' => $data['purchase_order_id'] ?? null,
                'asn_id' => $data['asn_id'] ?? null,
                'format' => $format,
                'notes' => $data['notes'] ?? null,
            ]);

            $this->ledger->record('SUPPLIER_INVOICE_SUBMITTED_FROM_PORTAL', $submission, ['supplier_id' => $supplier->id, 'invoice_id' => $invoice->id, 'total_amount' => (string) $invoice->total_amount]);

            return $invoice;
        });

        $this->storage->store($supplier, SupplierPortalAttachment::OwnerInvoice, (string) $invoice->id, $file);

        return $invoice;
    }

    /**
     * The invoice with the steps the supplier follows: received, approval, approved for payment, paid.
     *
     * @return array<string, mixed>
     *
     * @throws ModelNotFoundException
     */
    public function detail(Supplier $supplier, string $invoiceId): array
    {
        $invoice = PassiveInvoice::query()->where('supplier_id', $supplier->id)->findOrFail($invoiceId);
        $submission = SupplierInvoiceSubmission::query()->where('passive_invoice_id', $invoice->id)->first();
        $payments = SupplierPayment::query()->where('passive_invoice_id', $invoice->id)->where('type', 'payment')->orderBy('paid_at')->get();
        $processing = SupplierSelfService::processingStatus($invoice);
        $paid = $invoice->payment_status === 'paid';
        $approved = in_array($processing, ['approved'], true) || ($invoice->approval_status === 'not_required' && $processing === 'received');

        return [
            'id' => (string) $invoice->id,
            'invoice_number' => (string) $invoice->invoice_number,
            'date' => $invoice->date->toDateString(),
            'due_date' => $invoice->due_date?->toDateString(),
            'total_amount' => (string) $invoice->total_amount,
            'total_paid' => (string) ($invoice->total_paid ?? '0.00'),
            'currency' => (string) ($invoice->currency ?? 'EUR'),
            'processing_status' => $processing,
            'payment_status' => $invoice->payment_status,
            'purchase_order_id' => data_get($submission, 'purchase_order_id') ?? $invoice->purchase_order_id,
            'asn_id' => $submission?->asn_id,
            'matching' => $this->matching($supplier, $invoice, (string) (data_get($submission, 'purchase_order_id') ?? $invoice->purchase_order_id)),
            'timeline' => [
                ['step' => 'received', 'reached' => true, 'at' => $invoice->created_at?->toIso8601String()],
                ['step' => 'under_approval', 'reached' => $processing !== 'received' || $approved, 'at' => null],
                ['step' => $processing === 'rejected' ? 'rejected' : ($processing === 'on_hold' ? 'on_hold' : 'approved_for_payment'), 'reached' => $approved || in_array($processing, ['rejected', 'on_hold'], true), 'at' => $invoice->approval_decided_at?->toIso8601String()],
                ['step' => 'paid', 'reached' => $paid, 'at' => $payments->last()?->paid_at?->toDateString()],
            ],
            'payments' => $payments->map(static fn (SupplierPayment $payment): array => [
                'value_date' => $payment->paid_at->toDateString(),
                'amount' => (string) $payment->amount,
                'currency' => (string) $payment->currency,
                'payment_reference' => $payment->reference,
            ])->values()->all(),
        ];
    }

    /**
     * What the buyer compares the invoice with, read only: the result of the three-way match (ordered, received and invoiced value, variance)
     * and, for every line of the order, the quantity ordered, received and already invoiced at the agreed price, with the flags a supplier
     * needs to correct an invoice (invoiced beyond what was received or ordered, nothing received yet). Tolerances, approvers and the reasons
     * of an override stay internal. Null while the invoice is not tied to an order of the supplier.
     *
     * @return array<string, mixed>|null
     */
    private function matching(Supplier $supplier, PassiveInvoice $invoice, string $purchaseOrderId): ?array
    {
        if ($purchaseOrderId === '' || ! PurchaseOrder::query()->where('supplier_id', $supplier->id)->whereKey($purchaseOrderId)->exists()) {
            return null;
        }

        $log = ThreeWayMatchLog::query()->where('passive_invoice_id', $invoice->id)->latest('evaluated_at')->first();
        $lines = PurchaseOrderLine::query()->where('purchase_order_id', $purchaseOrderId)->orderBy('line_number')->get();

        return [
            'status' => $invoice->match_status,
            'purchase_order_id' => $purchaseOrderId,
            'evaluated_at' => $log?->evaluated_at?->toIso8601String(),
            'totals' => $log === null ? null : [
                'ordered_value' => (string) $log->po_total_amount,
                'received_value' => (string) $log->grn_total_amount,
                'invoice_net' => (string) $log->invoice_total_amount,
                'variance_amount' => (string) $log->variance_amount,
                'variance_percentage' => (string) $log->variance_percentage,
            ],
            'lines' => $lines->map(static function (PurchaseOrderLine $line): array {
                $ordered = (float) $line->quantity_ordered - (float) $line->quantity_cancelled;
                $received = (float) $line->quantity_received - (float) $line->quantity_returned;
                $invoiced = (float) $line->quantity_invoiced;
                $flags = array_values(array_filter([
                    $received <= 0.0 ? 'not_received' : null,
                    $invoiced > $received + 0.0005 ? 'invoiced_beyond_received' : null,
                    $invoiced > $ordered + 0.0005 ? 'invoiced_beyond_ordered' : null,
                ]));

                return [
                    'line_number' => $line->line_number,
                    'description' => $line->description,
                    'uom' => $line->uom,
                    'unit_price' => (string) $line->unit_price,
                    'quantity_ordered' => number_format($ordered, 4, '.', ''),
                    'quantity_received' => number_format($received, 4, '.', ''),
                    'quantity_invoiced' => number_format($invoiced, 4, '.', ''),
                    'quantity_to_invoice' => number_format(max(0.0, $received - $invoiced), 4, '.', ''),
                    'quantity_over_invoiced' => number_format(max(0.0, $invoiced - $received), 4, '.', ''),
                    'received_value' => number_format($received * (float) $line->unit_price, 2, '.', ''),
                    'flags' => $flags,
                ];
            })->values()->all(),
        ];
    }

    /**
     * Reads the e-invoice without resolving external entities and refuses anything that is not well-formed XML.
     *
     * @throws BusinessRuleException
     */
    private function readXml(UploadedFile $file): string
    {
        $content = (string) file_get_contents((string) $file->getRealPath());
        $previous = libxml_use_internal_errors(true);
        $document = new \DOMDocument;
        $loaded = $document->loadXML($content, LIBXML_NONET);
        libxml_clear_errors();
        libxml_use_internal_errors($previous);

        if (! $loaded || str_contains($content, '<!ENTITY')) {
            throw new BusinessRuleException('The XML file is not a well-formed e-invoice.');
        }

        return $content;
    }
}
