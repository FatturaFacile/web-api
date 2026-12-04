<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use App\Models\Contact;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\McpServer\Protocol\McpContext;
use Modules\McpServer\Protocol\ToolExecutionException;

/**
 * Shared body of the tools that create a sales document as a draft. They only go through the invoicing service's
 * createInvoice(): nothing is issued, posted or sent to SDI, whatever the client asks.
 */
abstract class AbstractCreateDocumentTool extends AbstractTool
{
    public function __construct(private readonly InvoicingServiceInterface $invoicing) {}

    public function isWrite(): bool
    {
        return true;
    }

    abstract protected function documentType(): string;

    public function inputSchema(): array
    {
        return [
            'type' => 'object',
            'additionalProperties' => false,
            'required' => ['client_id', 'lines'],
            'properties' => [
                'client_id' => ['type' => 'string', 'format' => 'uuid', 'description' => 'Contact id of the client (see search_clients_suppliers).'],
                'date' => ['type' => 'string', 'format' => 'date', 'description' => 'Document date, today when omitted.'],
                'due_date' => ['type' => 'string', 'format' => 'date'],
                'currency' => ['type' => 'string', 'minLength' => 3, 'maxLength' => 3, 'description' => 'ISO 4217 code, default EUR.'],
                'notes' => ['type' => 'string', 'maxLength' => 2000],
                'lines' => [
                    'type' => 'array',
                    'minItems' => 1,
                    'maxItems' => 100,
                    'items' => [
                        'type' => 'object',
                        'additionalProperties' => false,
                        'required' => ['description', 'quantity', 'unit_price', 'tax_rate'],
                        'properties' => [
                            'description' => ['type' => 'string', 'minLength' => 1, 'maxLength' => 255],
                            'quantity' => ['type' => 'number', 'minimum' => 0.0001],
                            'unit_price' => ['type' => 'number', 'minimum' => 0],
                            'tax_rate' => ['type' => 'number', 'minimum' => 0, 'maximum' => 100, 'description' => 'VAT percentage.'],
                            'discount_percentage' => ['type' => 'number', 'minimum' => 0, 'maximum' => 100],
                        ],
                    ],
                ],
            ],
        ];
    }

    public function execute(array $arguments, McpContext $context): array
    {
        if (Contact::query()->whereKey((string) $arguments['client_id'])->doesntExist()) {
            throw new ToolExecutionException('Client not found.');
        }

        if (isset($arguments['date'], $arguments['due_date']) && $arguments['due_date'] < $arguments['date']) {
            throw new ToolExecutionException('due_date must not be before date.');
        }

        $items = array_map(static fn (array $line): array => [
            'description' => $line['description'],
            'quantity' => $line['quantity'],
            'unit_price' => $line['unit_price'],
            'tax_rate' => $line['tax_rate'],
            'discount_percentage' => $line['discount_percentage'] ?? 0,
        ], $arguments['lines']);

        $invoice = $this->invoicing->createInvoice(array_filter([
            'tenant_id' => $context->tenantId,
            'contact_id' => $arguments['client_id'],
            'invoice_type' => $this->documentType(),
            'date' => $arguments['date'] ?? null,
            'due_date' => $arguments['due_date'] ?? null,
            'currency' => $arguments['currency'] ?? null,
            'notes' => $arguments['notes'] ?? null,
            'created_by' => $context->userId,
        ], static fn (mixed $v): bool => $v !== null), $items);

        return [
            'id' => $invoice->id,
            'number' => $invoice->invoice_number,
            'type' => $invoice->invoice_type,
            'status' => $invoice->status,
            'total_net' => (string) $invoice->total_net,
            'total_tax' => (string) $invoice->total_tax,
            'total_gross' => (string) $invoice->total_gross,
            'currency' => $invoice->currency,
            'sent_to_sdi' => false,
            'note' => 'Created as a draft. Review and issue it in the application; nothing was sent to SDI.',
        ];
    }
}
