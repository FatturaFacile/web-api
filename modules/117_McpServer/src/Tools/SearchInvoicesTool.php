<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use Modules\Invoicing\Models\SalesInvoice;
use Modules\McpServer\Protocol\McpContext;

final class SearchInvoicesTool extends AbstractTool
{
    public function name(): string
    {
        return 'search_invoices';
    }

    public function title(): string
    {
        return 'Search invoices';
    }

    public function description(): string
    {
        return 'Searches the sales documents (invoices, proformas, credit notes) of the company by status, type, payment status, date range, client and gross amount. Newest first.';
    }

    public function inputSchema(): array
    {
        return [
            'type' => 'object',
            'additionalProperties' => false,
            'properties' => [
                'query' => ['type' => 'string', 'maxLength' => 100, 'description' => 'Part of the document number.'],
                'status' => ['type' => 'string', 'enum' => ['draft', 'posted', 'cancelled'], 'description' => 'Document status.'],
                'invoice_type' => ['type' => 'string', 'enum' => ['standard', 'credit_note', 'proforma']],
                'payment_status' => ['type' => 'string', 'enum' => ['unpaid', 'partial', 'paid']],
                'client_id' => ['type' => 'string', 'format' => 'uuid', 'description' => 'Contact id of the client.'],
                'date_from' => ['type' => 'string', 'format' => 'date'],
                'date_to' => ['type' => 'string', 'format' => 'date'],
                'min_amount' => ['type' => 'number', 'minimum' => 0, 'description' => 'Minimum gross total.'],
                'max_amount' => ['type' => 'number', 'minimum' => 0, 'description' => 'Maximum gross total.'],
                'limit' => $this->limitProperty(),
            ],
        ];
    }

    public function execute(array $arguments, McpContext $context): array
    {
        $query = SalesInvoice::query()->orderByDesc('date')->orderByDesc('created_at');

        foreach (['status' => 'status', 'invoice_type' => 'invoice_type', 'payment_status' => 'payment_status', 'client_id' => 'contact_id'] as $argument => $column) {
            if (isset($arguments[$argument])) {
                $query->where($column, $arguments[$argument]);
            }
        }

        if (isset($arguments['query'])) {
            $query->whereRaw('LOWER(invoice_number) LIKE ?', [$this->like((string) $arguments['query'])]);
        }
        if (isset($arguments['date_from'])) {
            $query->whereDate('date', '>=', $arguments['date_from']);
        }
        if (isset($arguments['date_to'])) {
            $query->whereDate('date', '<=', $arguments['date_to']);
        }
        if (isset($arguments['min_amount'])) {
            $query->where('total_gross', '>=', $arguments['min_amount']);
        }
        if (isset($arguments['max_amount'])) {
            $query->where('total_gross', '<=', $arguments['max_amount']);
        }

        $total = (clone $query)->count();
        $invoices = $query->limit($this->limit($arguments))->get();

        return [
            'total' => $total,
            'returned' => $invoices->count(),
            'invoices' => $invoices->map(fn (SalesInvoice $invoice): array => [
                'id' => $invoice->id,
                'number' => $invoice->invoice_number,
                'type' => $invoice->invoice_type,
                'status' => $invoice->status,
                'payment_status' => $invoice->payment_status,
                'client_id' => $invoice->contact_id,
                'date' => $invoice->date?->toDateString(),
                'due_date' => $invoice->due_date?->toDateString(),
                'currency' => $invoice->currency,
                'total_net' => (string) $invoice->total_net,
                'total_tax' => (string) $invoice->total_tax,
                'total_gross' => (string) $invoice->total_gross,
                'total_paid' => (string) $invoice->total_paid,
            ])->all(),
        ];
    }
}
