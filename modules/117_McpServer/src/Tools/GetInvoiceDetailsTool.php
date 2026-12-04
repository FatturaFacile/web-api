<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use Modules\Invoicing\Models\InvoiceInstallment;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;
use Modules\McpServer\Protocol\McpContext;
use Modules\McpServer\Protocol\ToolExecutionException;
use Modules\SDI\Models\FpaDocument;

final class GetInvoiceDetailsTool extends AbstractTool
{
    public function name(): string
    {
        return 'get_invoice_details';
    }

    public function title(): string
    {
        return 'Get invoice details';
    }

    public function description(): string
    {
        return 'Returns one sales document with its lines, instalments (payment schedule), payments received and the SDI transmission status.';
    }

    public function inputSchema(): array
    {
        return [
            'type' => 'object',
            'additionalProperties' => false,
            'required' => ['invoice_id'],
            'properties' => [
                'invoice_id' => ['type' => 'string', 'format' => 'uuid'],
            ],
        ];
    }

    public function execute(array $arguments, McpContext $context): array
    {
        $invoice = SalesInvoice::query()->with(['items', 'installments'])->find((string) $arguments['invoice_id']);

        if ($invoice === null) {
            throw new ToolExecutionException('Invoice not found.');
        }

        $sdi = FpaDocument::query()->where('invoice_id', $invoice->id)->latest('created_at')->first();

        return [
            'id' => $invoice->id,
            'number' => $invoice->invoice_number,
            'type' => $invoice->invoice_type,
            'document_type' => $invoice->document_type,
            'status' => $invoice->status,
            'payment_status' => $invoice->payment_status,
            'client_id' => $invoice->contact_id,
            'date' => $invoice->date?->toDateString(),
            'due_date' => $invoice->due_date?->toDateString(),
            'currency' => $invoice->currency,
            'totals' => [
                'net' => (string) $invoice->total_net,
                'tax' => (string) $invoice->total_tax,
                'gross' => (string) $invoice->total_gross,
                'paid' => (string) $invoice->total_paid,
                'outstanding' => number_format((float) $invoice->total_gross - (float) $invoice->total_paid, 2, '.', ''),
            ],
            'split_payment' => (bool) $invoice->split_payment,
            'reverse_charge' => (bool) $invoice->reverse_charge,
            'notes' => $invoice->notes,
            'lines' => $invoice->items->map(fn (SalesInvoiceItem $item): array => [
                'description' => $item->description,
                'quantity' => (string) $item->quantity,
                'unit_price' => (string) $item->unit_price,
                'tax_rate' => (string) $item->tax_rate,
                'discount_percentage' => (string) $item->discount_percentage,
                'line_total' => (string) $item->line_total,
            ])->all(),
            'installments' => $invoice->installments->map(fn (InvoiceInstallment $installment): array => [
                'sequence' => $installment->sequence,
                'due_date' => $installment->due_date?->toDateString(),
                'amount' => (string) $installment->amount,
            ])->all(),
            'sdi' => $sdi === null ? null : [
                'status' => $sdi->status,
                'identifier' => $sdi->sdi_identifier,
                'file_name' => $sdi->file_name,
                'transmitted_at' => $sdi->transmitted_at?->toIso8601String(),
            ],
        ];
    }
}
