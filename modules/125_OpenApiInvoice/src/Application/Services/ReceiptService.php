<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Application\Services;

use Modules\OpenApiInvoice\Application\Dto\ReceiptRecord;
use Modules\OpenApiInvoice\Domain\Enums\ReceiptKind;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiInvoiceException;
use Modules\OpenApiInvoice\Domain\Exceptions\OpenApiNotFoundException;
use Modules\OpenApiInvoice\Domain\Support\PayloadRedactor;
use Modules\OpenApiInvoice\Domain\Support\ReceiptQueueWindow;
use Modules\OpenApiInvoice\Models\OaiReceipt;

/**
 * Italian electronic receipts (IT-receipts) and e-receipts (IT-e-receipts): issue, list/sync, read, partial or total return
 * (PATCH), cancellation (DELETE) and the returnable items of an e-receipt. The answer of every call is mirrored in oai_receipts.
 */
final class ReceiptService
{
    public function __construct(private readonly SettingsService $settings) {}

    /**
     * @param  array<string, mixed>  $payload
     */
    public function create(ReceiptKind $kind, array $payload): OaiReceipt
    {
        $response = $this->settings->gateway()->createReceipt($kind, $payload);
        $receipt = $this->upsert(ReceiptRecord::fromApi($this->withDefaults($response->record(), $payload), $kind), ['request_payload' => PayloadRedactor::redact($payload)]);

        if (ReceiptQueueWindow::isActive()) {
            $receipt->forceFill(['queued_window_notice_at' => now()])->save();
        }

        return $receipt;
    }

    public function refresh(OaiReceipt $receipt): OaiReceipt
    {
        $kind = ReceiptKind::from($receipt->kind);
        $response = $this->settings->gateway()->getReceipt($kind, $this->remoteId($receipt));

        return $this->upsert(ReceiptRecord::fromApi($this->withDefaults($response->record(), ['fiscal_id' => $receipt->fiscal_id]), $kind));
    }

    /**
     * Partial or total return of the products of a sale. The API answers with the document it created or updated; the sale is read again.
     *
     * @param  list<array{id: string|int, quantity: string|int|float}>  $items
     * @param  array<string, mixed>  $extra  e-receipts: cashier_id, store_id, cr_id
     */
    public function returnItems(OaiReceipt $receipt, array $items, array $extra = []): OaiReceipt
    {
        $kind = ReceiptKind::from($receipt->kind);
        $remoteId = $this->remoteId($receipt);
        $payload = ['items' => $kind === ReceiptKind::Receipt ? array_map(static fn (array $item): array => ['id' => (string) $item['id'], 'quantity' => (float) $item['quantity']], $items) : array_map(static fn (array $item): array => ['id' => (int) $item['id'], 'quantity' => (string) $item['quantity']], $items)];

        if ($kind === ReceiptKind::EReceipt) {
            $payload += array_filter(array_intersect_key($extra, array_flip(['cashier_id', 'store_id', 'cr_id'])), static fn (mixed $value): bool => $value !== null && $value !== '');
        }

        $response = $this->settings->gateway()->updateReceipt($kind, $remoteId, $payload);
        $result = $this->upsert(ReceiptRecord::fromApi($this->withDefaults($response->record(), ['fiscal_id' => $receipt->fiscal_id]), $kind));

        return $result->remote_id === $receipt->remote_id ? $result : $this->safeRefresh($receipt, $result);
    }

    /**
     * Cancellation (void) of a receipt.
     */
    public function void(OaiReceipt $receipt): OaiReceipt
    {
        $kind = ReceiptKind::from($receipt->kind);
        $remoteId = $this->remoteId($receipt);
        $response = $this->settings->gateway()->deleteReceipt($kind, $remoteId);
        $answer = $this->withDefaults($response->record(), ['fiscal_id' => $receipt->fiscal_id, 'id' => $remoteId]);

        // The shape of a void answer differs per kind (a single `items` object for IT-receipts): only the documented scalars are kept.
        if (isset($answer['items']) && is_array($answer['items']) && ! array_is_list($answer['items'])) {
            $answer['items'] = [$answer['items']];
        }

        $voided = $this->upsert(ReceiptRecord::fromApi($answer, $kind));

        return $voided->remote_id === $receipt->remote_id ? $voided : $this->safeRefresh($receipt, $voided);
    }

    /**
     * GET /IT-e-receipts/{id}/returnable-items
     *
     * @return list<array<string, mixed>>
     */
    public function returnableItems(OaiReceipt $receipt): array
    {
        if ($receipt->kind !== ReceiptKind::EReceipt->value) {
            throw new OpenApiInvoiceException('returnable_items_e_receipt_only', 'Returnable items are listed for e-receipts only.', 422);
        }

        return $this->settings->gateway()->getReturnableItems($this->remoteId($receipt))->records();
    }

    /**
     * Mirrors the remote list (GET /IT-receipts, /IT-e-receipts) page by page.
     *
     * @param  array<string, mixed>  $filters
     * @return array{created: int, updated: int, pages: int}
     */
    public function sync(ReceiptKind $kind, array $filters = []): array
    {
        $gateway = $this->settings->gateway();
        $limit = max(1, min(100, (int) config('openapi_invoice.sync_page_size', 100)));
        $created = 0;
        $updated = 0;
        $pages = 0;

        for ($page = 0; $page < max(1, (int) config('openapi_invoice.sync_max_pages', 20)); $page++) {
            $rows = $gateway->listReceipts($kind, $filters + ['skip' => $page * $limit, 'limit' => $limit])->records();
            $pages++;

            foreach ($rows as $row) {
                $record = ReceiptRecord::fromApi($row, $kind);

                if ($record->remoteId === null) {
                    continue;
                }

                $exists = OaiReceipt::query()->where('kind', $kind->value)->where('remote_id', $record->remoteId)->exists();
                $this->upsert($record);
                $exists ? $updated++ : $created++;
            }

            if (count($rows) < $limit) {
                break;
            }
        }

        return ['created' => $created, 'updated' => $updated, 'pages' => $pages];
    }

    /**
     * @param  array<string, mixed>  $extra
     */
    public function upsert(ReceiptRecord $record, array $extra = []): OaiReceipt
    {
        $receipt = $record->remoteId === null ? null : OaiReceipt::query()->where('kind', $record->kind->value)->where('remote_id', $record->remoteId)->first();
        $receipt ??= new OaiReceipt(['kind' => $record->kind->value]);

        $attributes = $record->toAttributes();

        // A list row carries no `payload` of the full document: it never replaces one already stored.
        if ($receipt->exists && ! empty($receipt->payload) && count($record->payload) < count((array) $receipt->payload)) {
            $attributes['payload'] = array_merge((array) $receipt->payload, $record->payload);
        }

        $receipt->fill($extra + $attributes)->forceFill(['last_synced_at' => now()])->save();

        return $receipt->refresh();
    }

    public function find(string $id): OaiReceipt
    {
        return OaiReceipt::query()->find($id) ?? throw new OpenApiNotFoundException('receipt_not_found');
    }

    private function remoteId(OaiReceipt $receipt): string
    {
        return $receipt->remote_id ?? throw new OpenApiInvoiceException('receipt_not_transmitted', 'The receipt has no identifier at the API yet.', 409);
    }

    private function safeRefresh(OaiReceipt $receipt, OaiReceipt $fallback): OaiReceipt
    {
        try {
            return $this->refresh($receipt);
        } catch (OpenApiInvoiceException) {
            return $fallback;
        }
    }

    /**
     * @param  array<string, mixed>  $answer
     * @param  array<string, mixed>  $known
     * @return array<string, mixed>
     */
    private function withDefaults(array $answer, array $known): array
    {
        foreach (['fiscal_id', 'id'] as $key) {
            if (empty($answer[$key]) && ! empty($known[$key])) {
                $answer[$key] = $known[$key];
            }
        }

        return $answer;
    }
}
