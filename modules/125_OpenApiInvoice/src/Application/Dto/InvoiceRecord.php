<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Dto;

use Illuminate\Support\Carbon;
use Modules\OpenApiInvoice\Domain\Enums\InvoiceState;
use Modules\OpenApiInvoice\Domain\Enums\OpenApiCountry;
use Throwable;

/**
 * An invoice as the API describes it (`InvoiceResponse`, `FR-Invoice`, `DE-Invoice`, `BE-Invoice`), normalised to the columns of oai_invoices.
 */
final readonly class InvoiceRecord
{
    /**
     * @param  array<string, mixed>|null  $sender
     * @param  array<string, mixed>|null  $recipient
     * @param  array<string, mixed>|null  $details
     * @param  list<array<string, mixed>>|null  $attachments
     */
    public function __construct(
        public OpenApiCountry $country,
        public ?string $remoteId,
        public ?InvoiceState $state,
        public ?string $direction,
        public ?string $externalStatus,
        public ?string $fiscalId,
        public ?string $documentType,
        public ?string $documentNumber,
        public ?string $issueDate,
        public ?string $currency,
        public ?float $totalExcludingTax,
        public ?float $totalTax,
        public ?float $totalIncludingTax,
        public ?string $transmissionId,
        public ?array $sender,
        public ?array $recipient,
        public ?array $details,
        public ?array $attachments,
        public bool $simulated,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromApi(array $data, OpenApiCountry $country): self
    {
        $details = is_array($data['details'] ?? null) ? $data['details'] : null;
        $attachments = is_array($data['attachments'] ?? null) ? array_values(array_filter($data['attachments'], 'is_array')) : null;
        $external = $details['sdi_status'] ?? $details['external_status'] ?? null;

        return new self(
            country: $country,
            remoteId: self::string($data['id'] ?? null),
            state: InvoiceState::fromApi(self::string($data['state'] ?? null)),
            direction: self::string($data['direction'] ?? null),
            externalStatus: self::string($external),
            fiscalId: self::string($data['fiscal_id'] ?? ($data['sender']['fiscal_id'] ?? null)),
            documentType: self::string($data['type'] ?? null),
            documentNumber: self::string($data['document_number'] ?? null),
            issueDate: self::date($data['issue_date'] ?? ($details['invoice_date'] ?? null)),
            currency: self::string($data['currency'] ?? null),
            totalExcludingTax: self::number($data['total_amount_excluding_tax'] ?? $data['amount_excluding_tax'] ?? null),
            totalTax: self::number($data['total_tax_amount'] ?? $data['tax_amount'] ?? null),
            totalIncludingTax: self::number($data['total_amount_including_tax'] ?? $data['amount_including_tax'] ?? null),
            transmissionId: self::string($data['transmission_id'] ?? null),
            sender: is_array($data['sender'] ?? null) ? $data['sender'] : null,
            recipient: is_array($data['recipient'] ?? null) ? $data['recipient'] : null,
            details: $details,
            attachments: $attachments,
            simulated: (bool) ($details['simulated'] ?? false),
        );
    }

    /**
     * Column values to merge into an OaiInvoice; null members of the payload never overwrite what is stored.
     *
     * @return array<string, mixed>
     */
    public function toAttributes(): array
    {
        return array_filter([
            'remote_id' => $this->remoteId,
            'state' => $this->state?->value,
            'direction' => $this->direction,
            'external_status' => $this->externalStatus,
            'fiscal_id' => $this->fiscalId,
            'document_type' => $this->documentType,
            'document_number' => $this->documentNumber,
            'issue_date' => $this->issueDate,
            'currency' => $this->currency,
            'total_amount_excluding_tax' => $this->totalExcludingTax,
            'total_tax_amount' => $this->totalTax,
            'total_amount_including_tax' => $this->totalIncludingTax,
            'transmission_id' => $this->transmissionId,
            'sender' => $this->sender,
            'recipient' => $this->recipient,
            'details' => $this->details,
            'attachments' => $this->attachments,
        ], static fn (mixed $value): bool => $value !== null) + ['simulated' => $this->simulated];
    }

    private static function string(mixed $value): ?string
    {
        return is_scalar($value) && $value !== '' ? (string) $value : null;
    }

    private static function number(mixed $value): ?float
    {
        return is_numeric($value) ? (float) $value : null;
    }

    private static function date(mixed $value): ?string
    {
        if (! is_string($value) || $value === '') {
            return null;
        }

        try {
            return Carbon::parse($value)->toDateString();
        } catch (Throwable) {
            return null;
        }
    }
}
