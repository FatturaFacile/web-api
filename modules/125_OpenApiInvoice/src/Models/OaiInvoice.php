<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Support\Carbon;
use Modules\OpenApiInvoice\Domain\Enums\InvoiceState;

/**
 * An electronic invoice exchanged through OpenAPI.com (outgoing to SDI / PEPPOL / PDP, or incoming from the supplier flow).
 *
 * @property string $country
 * @property string|null $remote_id
 * @property string $direction
 * @property InvoiceState $state
 * @property string|null $external_status SDI status (IT) or platform status (FR)
 * @property string|null $fiscal_id
 * @property string|null $document_type
 * @property string|null $document_number
 * @property Carbon|null $issue_date
 * @property string $currency
 * @property string|null $total_amount_excluding_tax
 * @property string|null $total_tax_amount
 * @property string|null $total_amount_including_tax
 * @property string|null $transmission_id
 * @property array<string, mixed>|null $sender
 * @property array<string, mixed>|null $recipient
 * @property array<string, mixed>|null $details
 * @property list<array<string, mixed>>|null $attachments
 * @property array<string, mixed>|null $request_payload
 * @property string|null $xml_payload
 * @property string|null $local_invoice_id
 * @property bool $simulated
 * @property int $attempts
 * @property string|null $error_code
 * @property string|null $error_message
 * @property Carbon|null $transmitted_at
 * @property Carbon|null $last_synced_at
 */
final class OaiInvoice extends BaseEnterpriseModel
{
    protected $table = 'oai_invoices';

    /**
     * The stored XML is served by the download endpoint, not inlined in every response.
     *
     * @var list<string>
     */
    protected $hidden = ['xml_payload'];

    protected function casts(): array
    {
        return [
            'state' => InvoiceState::class,
            'issue_date' => 'date',
            'total_amount_excluding_tax' => 'decimal:2',
            'total_tax_amount' => 'decimal:2',
            'total_amount_including_tax' => 'decimal:2',
            'sender' => 'array',
            'recipient' => 'array',
            'details' => 'array',
            'attachments' => 'array',
            'request_payload' => 'array',
            'simulated' => 'boolean',
            'attempts' => 'integer',
            'transmitted_at' => 'datetime',
            'last_synced_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<OaiInvoiceEvent, $this>
     */
    public function events(): HasMany
    {
        return $this->hasMany(OaiInvoiceEvent::class, 'invoice_id')->orderBy('occurred_at')->orderBy('created_at');
    }
}
