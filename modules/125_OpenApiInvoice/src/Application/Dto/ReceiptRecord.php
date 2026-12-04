<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Dto;

use Illuminate\Support\Carbon;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;
use Throwable;

/**
 * A receipt or e-receipt as the API describes it (`ResponseReceipts`, the e-receipt response), normalised to oai_receipts.
 */
final readonly class ReceiptRecord
{
    /**
     * @param  list<array<string, mixed>>|null  $items
     * @param  array<string, mixed>  $payload
     */
    public function __construct(
        public ReceiptKind $kind,
        public ?string $remoteId,
        public ?string $fiscalId,
        public ?string $type,
        public ?string $status,
        public ?string $documentNumber,
        public ?string $documentDate,
        public ?float $totalAmount,
        public ?string $parentReceiptId,
        public ?string $storeId,
        public ?string $crId,
        public ?string $cashierId,
        public ?bool $voidable,
        public ?bool $returnable,
        public ?array $items,
        public ?string $errorCode,
        public ?string $errorMessage,
        public array $payload,
    ) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromApi(array $data, ReceiptKind $kind): self
    {
        return new self(
            kind: $kind,
            remoteId: self::string($data['id'] ?? null),
            fiscalId: self::string($data['fiscal_id'] ?? null),
            type: self::string($data['type'] ?? null),
            status: self::string($data['status'] ?? null),
            documentNumber: self::string($data['document_number'] ?? null),
            documentDate: self::timestamp($data['document_date'] ?? null),
            totalAmount: is_numeric($data['total_amount'] ?? null) ? (float) $data['total_amount'] : null,
            parentReceiptId: self::string($data['parent_receipt_id'] ?? null),
            storeId: self::string($data['store_id'] ?? null),
            crId: self::string($data['cr_id'] ?? null),
            cashierId: self::string($data['cashier_id'] ?? null),
            voidable: isset($data['is_voidable']) ? (bool) $data['is_voidable'] : null,
            returnable: isset($data['is_returnable']) ? (bool) $data['is_returnable'] : null,
            items: is_array($data['items'] ?? null) ? array_values(array_filter($data['items'], 'is_array')) : null,
            errorCode: self::string($data['error_code'] ?? null),
            errorMessage: self::string($data['error_message'] ?? null),
            payload: $data,
        );
    }

    /**
     * @return array<string, mixed>
     */
    public function toAttributes(): array
    {
        return array_filter([
            'remote_id' => $this->remoteId,
            'fiscal_id' => $this->fiscalId,
            'type' => $this->type,
            'status' => $this->status,
            'document_number' => $this->documentNumber,
            'document_date' => $this->documentDate,
            'total_amount' => $this->totalAmount,
            'parent_receipt_id' => $this->parentReceiptId,
            'store_id' => $this->storeId,
            'cr_id' => $this->crId,
            'cashier_id' => $this->cashierId,
            'is_voidable' => $this->voidable,
            'is_returnable' => $this->returnable,
            'items' => $this->items,
        ], static fn (mixed $value): bool => $value !== null) + ['payload' => $this->payload, 'error_code' => $this->errorCode, 'error_message' => $this->errorMessage];
    }

    private static function string(mixed $value): ?string
    {
        return is_scalar($value) && $value !== '' ? (string) $value : null;
    }

    private static function timestamp(mixed $value): ?string
    {
        if (! is_string($value) || $value === '') {
            return null;
        }

        try {
            return Carbon::parse($value)->toDateTimeString();
        } catch (Throwable) {
            return null;
        }
    }
}
