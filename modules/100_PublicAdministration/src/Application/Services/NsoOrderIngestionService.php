<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\SalesOrderServiceInterface;
use Modules\Invoicing\Models\SalesOrder as ModuleSalesOrder;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Enums\NsoDocumentKind;
use Modules\PublicAdministration\Domain\Enums\NsoMatchStatus;
use Modules\PublicAdministration\Domain\Enums\NsoOrderStatus;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Domain\Services\NsoUblOrderParser;
use Modules\PublicAdministration\Domain\ValueObjects\NsoParsedOrder;
use Modules\PublicAdministration\Models\NsoOrder;
use Throwable;

/**
 * Receives the UBL documents of the NSO (through the PEPPOL webhook, the polling adapter or the manual import) and keeps the orders of the company:
 * an Order is stored once (the same document received again is returned, not duplicated), matched to the customers and catalogue and turned into a sales
 * order when the customer is known; an OrderChange replaces the lines of the order it refers to; an OrderCancellation cancels it (and its draft sales
 * order) unless it is already invoiced.
 */
final class NsoOrderIngestionService
{
    public function __construct(
        private readonly NsoUblOrderParser $parser,
        private readonly NsoOrderMatcher $matcher,
        private readonly NsoSalesOrderConverter $converter,
        private readonly NsoOrderEvents $events,
        private readonly SalesOrderServiceInterface $salesOrders,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @throws NsoOrderException when the document cannot be read or breaks a rule of the cycle
     */
    public function ingest(string $xml, string $via = 'manual_import', ?NsoCycle $cycle = null, ?string $userId = null): NsoOrder
    {
        $parsed = $this->parser->parse($xml, $cycle);
        $this->assertAddressedToCompany($parsed);

        return DB::transaction(fn (): NsoOrder => match ($parsed->kind) {
            NsoDocumentKind::Order => $this->receiveOrder($parsed, $xml, $via, $userId),
            NsoDocumentKind::OrderChange => $this->receiveChange($parsed, $xml, $via, $userId),
            NsoDocumentKind::OrderCancellation => $this->receiveCancellation($parsed, $xml, $via, $userId),
            NsoDocumentKind::OrderResponse => $this->receiveResponse($parsed, $xml, $via, $userId),
        });
    }

    private function assertAddressedToCompany(NsoParsedOrder $parsed): void
    {
        $tenant = $this->tenantContext->getTenant();
        $vat = $this->digits($tenant instanceof Tenant ? $tenant->vat_number : null);

        if ($parsed->supplierVat !== null && $vat !== '' && $this->digits($parsed->supplierVat) !== $vat) {
            throw new NsoOrderException('supplier_mismatch', ['vat' => (string) $parsed->supplierVat]);
        }
    }

    private function receiveOrder(NsoParsedOrder $parsed, string $xml, string $via, ?string $userId): NsoOrder
    {
        // An order that names no endpoint of the buyer is still identified by its number (a NULL never equals a NULL in SQL).
        $existing = NsoOrder::query()
            ->where('order_id', $parsed->orderId)
            ->when(
                $parsed->buyer['endpoint_id'] === null,
                static fn ($query) => $query->whereNull('buyer_endpoint_id'),
                static fn ($query) => $query->where('buyer_endpoint_id', $parsed->buyer['endpoint_id']),
            )
            ->where('document_kind', NsoDocumentKind::Order->value)
            ->first();

        if ($existing !== null) {
            if (hash('sha256', (string) $existing->xml_content) === hash('sha256', $xml)) {
                return $existing->load('lines');
            }

            throw new NsoOrderException('duplicate_order', ['order' => $parsed->orderId]);
        }

        $order = $this->store($parsed, $xml, $via, NsoOrderStatus::Received);
        $this->events->record($order, 'received', null, NsoOrderStatus::Received->value, $userId, ['via' => $via, 'cycle' => $parsed->cycle->value]);
        $this->matchAndConvert($order, $userId);

        return $order->refresh()->load('lines');
    }

    private function receiveChange(NsoParsedOrder $parsed, string $xml, string $via, ?string $userId): NsoOrder
    {
        $original = $this->original($parsed);

        if ($original->status === NsoOrderStatus::Invoiced->value || $original->status === NsoOrderStatus::Cancelled->value) {
            throw new NsoOrderException('order_closed', ['order' => $original->order_id]);
        }

        $change = $this->store($parsed, $xml, $via, NsoOrderStatus::Received, $original->id);
        $from = $original->status;

        if ($parsed->lines !== []) {
            $original->lines()->get()->each->delete();
            $this->storeLines($original, $parsed);
            $original->forceFill([
                'total_net' => $parsed->totalNet,
                'total_gross' => $parsed->totalGross,
                'cig' => $parsed->cig ?? $original->cig,
                'cup' => $parsed->cup ?? $original->cup,
            ]);
        }

        $original->forceFill(['status' => NsoOrderStatus::Modified->value, 'match_status' => NsoMatchStatus::Unmatched->value])->save();
        $this->events->record($original, 'changed', $from, NsoOrderStatus::Modified->value, $userId, ['change_id' => $change->id, 'via' => $via, 'sales_order_review' => $original->sales_order_id !== null]);
        $this->matcher->match($original);

        return $original->refresh()->load('lines');
    }

    private function receiveCancellation(NsoParsedOrder $parsed, string $xml, string $via, ?string $userId): NsoOrder
    {
        $original = $this->original($parsed);

        if ($original->status === NsoOrderStatus::Invoiced->value) {
            throw new NsoOrderException('order_invoiced', ['order' => $original->order_id]);
        }

        $cancellation = $this->store($parsed, $xml, $via, NsoOrderStatus::Cancelled, $original->id);
        $from = $original->status;
        $original->forceFill(['status' => NsoOrderStatus::Cancelled->value, 'response_note' => $parsed->note ?? $original->response_note])->save();
        $this->cancelSalesOrder($original, $userId);
        $this->events->record($original, 'cancelled', $from, NsoOrderStatus::Cancelled->value, $userId, ['cancellation_id' => $cancellation->id, 'via' => $via]);

        return $original->refresh()->load('lines');
    }

    private function receiveResponse(NsoParsedOrder $parsed, string $xml, string $via, ?string $userId): NsoOrder
    {
        $original = $this->original($parsed);
        $response = $this->store($parsed, $xml, $via, NsoOrderStatus::Received, $original->id);
        $this->events->record($original, 'response_received', $original->status, $original->status, $userId, ['response_id' => $response->id, 'via' => $via]);

        return $original->load('lines');
    }

    private function original(NsoParsedOrder $parsed): NsoOrder
    {
        $original = NsoOrder::query()
            ->where('order_id', (string) $parsed->relatedOrderId)
            ->where('document_kind', NsoDocumentKind::Order->value)
            ->first();

        if ($original === null) {
            throw new NsoOrderException('original_not_found', ['order' => (string) $parsed->relatedOrderId]);
        }

        return $original;
    }

    private function store(NsoParsedOrder $parsed, string $xml, string $via, NsoOrderStatus $status, ?string $relatedId = null): NsoOrder
    {
        $triplet = $parsed->triplet();
        $delivery = $parsed->delivery;
        $order = NsoOrder::query()->create([
            'tenant_id' => $this->tenantContext->getTenantId(),
            'related_order_id' => $relatedId,
            'document_kind' => $parsed->kind->value,
            'cycle' => $parsed->cycle->value,
            'status' => $status->value,
            'match_status' => NsoMatchStatus::Unmatched->value,
            'order_id' => $parsed->orderId,
            'issue_date' => $parsed->issueDate,
            'buyer_endpoint_id' => $parsed->buyer['endpoint_id'],
            'supplier_endpoint_id' => $parsed->supplierEndpointId,
            'agreement_code' => $parsed->commessa,
            'triplet' => $triplet->toString(),
            'cig' => $parsed->cig,
            'cup' => $parsed->cup,
            'buyer_name' => $parsed->buyer['name'],
            'buyer_vat' => $parsed->buyer['vat'],
            'buyer_fiscal_code' => $parsed->buyer['fiscal_code'],
            'buyer_ipa_code' => $parsed->buyer['ipa_code'],
            'delivery_name' => $delivery['name'],
            'delivery_street' => $delivery['street'],
            'delivery_postal_code' => $delivery['postal_code'],
            'delivery_city' => $delivery['city'],
            'delivery_country' => $delivery['country'] !== null ? strtoupper(substr($delivery['country'], 0, 2)) : null,
            'requested_delivery_date' => $delivery['requested_date'],
            'currency' => $parsed->currency,
            'total_net' => $parsed->totalNet,
            'total_gross' => $parsed->totalGross,
            'note' => $parsed->note,
            'received_via' => $via,
            'xml_content' => $xml,
        ]);

        $this->storeLines($order, $parsed);

        return $order;
    }

    private function storeLines(NsoOrder $order, NsoParsedOrder $parsed): void
    {
        foreach ($parsed->lines as $position => $line) {
            $order->lines()->create([
                'tenant_id' => $order->tenant_id,
                'line_id' => $line['line_id'],
                'position' => $position + 1,
                'description' => $line['description'],
                'item_name' => $line['item_name'],
                'quantity' => $line['quantity'],
                'unit_code' => $line['unit_code'],
                'unit_price' => $line['unit_price'],
                'line_total' => $line['line_total'],
                'vat_rate' => $line['vat_rate'],
                'aic_code' => $line['aic_code'],
                'dm_code' => $line['dm_code'],
                'cpv_code' => $line['cpv_code'],
                'gtin' => $line['gtin'],
                'supplier_item_code' => $line['supplier_item_code'],
                'buyer_item_code' => $line['buyer_item_code'],
                'cig' => $line['cig'],
                'cup' => $line['cup'],
                'match_status' => NsoMatchStatus::Unmatched->value,
            ]);
        }
    }

    /**
     * Matches the order and, when the customer is known, creates its sales order. A failure of the conversion never loses the order: it stays received and
     * unmatched for the user to resolve, with the reason in its history.
     */
    private function matchAndConvert(NsoOrder $order, ?string $userId): void
    {
        $this->matcher->match($order);
        $this->events->record($order, 'matched', null, null, $userId, ['match_status' => $order->match_status, 'reasons' => $order->unmatched_reasons]);

        if ($order->contact_id === null) {
            return;
        }

        try {
            $this->converter->convert($order, $userId);
        } catch (Throwable $e) {
            report($e);
            $this->events->record($order, 'sales_order_failed', null, null, $userId, ['error' => mb_substr($e->getMessage(), 0, 500)]);
        }
    }

    private function cancelSalesOrder(NsoOrder $order, ?string $userId): void
    {
        if ($order->sales_order_id === null) {
            return;
        }

        try {
            $salesOrder = ModuleSalesOrder::query()->find($order->sales_order_id);

            if ($salesOrder !== null) {
                $this->salesOrders->cancelOrder($salesOrder, 'NSO cancellation '.$order->order_id, $userId ?? 'system');
            }
        } catch (Throwable $e) {
            $this->events->record($order, 'sales_order_cancel_failed', null, null, $userId, ['error' => mb_substr($e->getMessage(), 0, 500)]);
        }
    }

    private function digits(?string $value): string
    {
        return (string) preg_replace('/\D/', '', (string) $value);
    }
}
