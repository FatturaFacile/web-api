<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Application\Commands\ConvertWorkOrderToInvoiceCommand;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Application\Services\WorkOrderService;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Contracts\WorkOrderInvoiceGateway;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\TireCategory;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\Services\InvoiceCalculator;
use Modules\WorkshopTireShop\Domain\Strategies\RegulatoryStrategyResolver;
use Modules\WorkshopTireShop\Domain\ValueObjects\TireLine;
use Modules\WorkshopTireShop\Models\ServiceHistoryEntry;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Turns a completed work order into an invoice of the invoicing engine, in one transaction: labour and part lines plus the regulatory lines of the new
 * tires (PFU in Italy, vRG in Switzerland) from the strategy of the country, a service book entry and the mileage of the vehicle. The preview mode builds the
 * same lines and totals without writing anything. Idempotent: a work order that already has an invoice returns that invoice and writes nothing.
 */
final readonly class ConvertWorkOrderToInvoiceHandler
{
    public function __construct(
        private WorkOrderService $orders,
        private RegulatoryStrategyResolver $resolver,
        private WorkOrderInvoiceGateway $invoicing,
        private CompanyContext $company,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{preview: bool, already_invoiced: bool, order: WorkOrder, invoice: array{id: string, number: string|null}|null, currency: string, jurisdiction: string, lines: list<array<string, mixed>>, totals: array{net: string, vat: string, gross: string}}
     */
    public function handle(ConvertWorkOrderToInvoiceCommand $command): array
    {
        $order = $this->orders->find($command->workOrderId);

        if ($order->invoice_id !== null) {
            return $this->alreadyInvoiced($order, $command);
        }

        if (in_array($order->status, [WorkOrderStatus::DRAFT, WorkOrderStatus::CANCELLED], true)) {
            throw WorkshopTireShopException::because('work_order_not_invoiceable', ['status' => $order->status->value], 409);
        }

        if ($command->preview) {
            return ['preview' => true, 'already_invoiced' => false, 'order' => $order, 'invoice' => null] + $this->build($order, $command->locale);
        }

        if ($order->status !== WorkOrderStatus::COMPLETED) {
            throw WorkshopTireShopException::because('work_order_not_completed', ['status' => $order->status->value], 409);
        }

        if ($order->customer_id === null) {
            throw WorkshopTireShopException::because('customer_required');
        }

        $existing = null;
        $built = [];
        $invoice = ['id' => '', 'number' => null];

        DB::transaction(function () use ($command, &$existing, &$built, &$invoice): void {
            $locked = WorkOrder::query()->lockForUpdate()->findOrFail($command->workOrderId);

            if ($locked->invoice_id !== null) {
                $existing = $locked;

                return;
            }

            $order = $this->orders->find($command->workOrderId);
            $built = $this->build($order, $command->locale);

            $invoice = $this->invoicing->createInvoice([
                'tenant_id' => $this->company->tenantId(),
                'contact_id' => (string) $order->customer_id,
                'invoice_type' => 'standard',
                'date' => $command->invoiceDate ?? $this->clock->today()->toDateString(),
                'currency' => $built['currency'],
                'notes' => $order->order_number,
                'created_by' => $command->userId,
            ], $built['items']);

            $locked->invoice_id = $invoice['id'];
            $locked->invoice_number = $invoice['number'];
            $locked->invoiced_at = $this->clock->now();
            $locked->status = WorkOrderStatus::INVOICED;
            $locked->save();

            $this->appendServiceHistory($order, $command->userId);
        });

        if ($existing instanceof WorkOrder) {
            return $this->alreadyInvoiced($this->orders->find((string) $existing->id), $command);
        }

        return [
            'preview' => false, 'already_invoiced' => false, 'order' => $this->orders->find($command->workOrderId), 'invoice' => $invoice,
            'currency' => $built['currency'], 'jurisdiction' => $built['jurisdiction'], 'lines' => $built['lines'], 'totals' => $built['totals'],
        ];
    }

    /**
     * @return array{preview: bool, already_invoiced: bool, order: WorkOrder, invoice: array{id: string, number: string|null}, currency: string, jurisdiction: string, lines: list<array<string, mixed>>, totals: array{net: string, vat: string, gross: string}}
     */
    private function alreadyInvoiced(WorkOrder $order, ConvertWorkOrderToInvoiceCommand $command): array
    {
        $built = $this->build($order, $command->locale);

        return [
            'preview' => $command->preview, 'already_invoiced' => true, 'order' => $order,
            'invoice' => ['id' => (string) $order->invoice_id, 'number' => $order->invoice_number],
            'currency' => $built['currency'], 'jurisdiction' => $built['jurisdiction'], 'lines' => $built['lines'], 'totals' => $built['totals'],
        ];
    }

    /**
     * The invoice lines of the work order: labour, parts and the regulatory lines, with the totals.
     *
     * @return array{currency: string, jurisdiction: string, lines: list<array<string, mixed>>, items: list<array<string, mixed>>, totals: array{net: string, vat: string, gross: string}}
     */
    private function build(WorkOrder $order, ?string $locale): array
    {
        $language = $this->company->language($locale);
        $lines = [];

        foreach ($order->laborLines as $labor) {
            $lines[] = [
                'kind' => 'labor', 'code' => $labor->labor_guide_code, 'description' => trim(($labor->labor_guide_code !== null ? '['.$labor->labor_guide_code.'] ' : '').$labor->description),
                'quantity' => (string) $labor->hours, 'unit_price' => (string) $labor->hourly_rate, 'vat_rate' => (string) $labor->vat_rate, 'product_id' => null,
            ];
        }

        $tireLines = [];

        foreach ($order->partLines as $part) {
            $lines[] = [
                'kind' => 'part', 'code' => $part->sku, 'description' => $part->description,
                'quantity' => (string) $part->quantity, 'unit_price' => (string) $part->unit_price, 'vat_rate' => (string) $part->vat_rate, 'product_id' => $part->product_id,
            ];

            if ($part->is_tire && $part->tire_category !== null) {
                $tireLines[] = new TireLine((int) round((float) $part->quantity), (float) $part->tire_weight_kg, $part->tire_category, $part->is_new_tire, $part->description);
            }
        }

        $country = (string) $order->country_code;
        $strategy = $this->resolver->forCountry($country, $this->company->country());

        foreach ($strategy->invoiceLines($tireLines) as $regulatory) {
            $params = $regulatory->descriptionParams;

            if (isset($params['category'])) {
                $params['category'] = (string) __('workshop_tire_shop.tire_category.'.TireCategory::from((string) $params['category'])->value, [], $language);
            }

            $lines[] = [
                'kind' => 'regulatory', 'code' => $regulatory->code, 'description' => (string) __('workshop_tire_shop.'.$regulatory->descriptionKey, $params, $language),
                'quantity' => (string) $regulatory->quantity, 'unit_price' => $regulatory->unitPrice, 'vat_rate' => $regulatory->vatRate, 'product_id' => null,
            ];
        }

        $totals = InvoiceCalculator::totals(array_map(static fn (array $line): array => ['quantity' => $line['quantity'], 'unit_price' => $line['unit_price'], 'vat_rate' => $line['vat_rate']], $lines));
        $items = [];

        foreach ($lines as $index => $line) {
            $lines[$index] += $totals['lines'][$index];
            $items[] = [
                'description' => $line['description'], 'quantity' => (float) $line['quantity'], 'unit_price' => (float) $line['unit_price'], 'tax_rate' => (float) $line['vat_rate'],
            ] + ($line['product_id'] !== null ? ['product_id' => (string) $line['product_id']] : []);
        }

        return [
            'currency' => (string) $order->currency, 'jurisdiction' => $country, 'lines' => $lines, 'items' => $items,
            'totals' => ['net' => $totals['net'], 'vat' => $totals['vat'], 'gross' => $totals['gross']],
        ];
    }

    private function appendServiceHistory(WorkOrder $order, ?string $userId): void
    {
        $vehicle = Vehicle::query()->lockForUpdate()->findOrFail((string) $order->vehicle_id);
        $mileage = $order->intake_mileage_km ?? $vehicle->current_mileage_km;

        $entry = new ServiceHistoryEntry;
        $entry->fill([
            'vehicle_id' => (string) $vehicle->id,
            'entry_date' => $this->clock->today()->toDateString(),
            'mileage_km' => $mileage,
            'entry_type' => $order->service_kind === BayType::TIRE_CHANGE ? 'tire_change' : 'service',
            'work_order_id' => (string) $order->id,
            'parts_json' => $order->partLines->map(static fn ($part): array => [
                'description' => $part->description, 'sku' => $part->sku, 'quantity' => (string) $part->quantity, 'product_id' => $part->product_id,
            ])->values()->all(),
            'batch_lots_json' => $order->partLines->filter(static fn ($part): bool => $part->batch_lot !== null)->map(static fn ($part): array => [
                'description' => $part->description, 'batch_lot' => $part->batch_lot,
            ])->values()->all(),
            'technician_notes' => $order->notes,
            'next_deadlines_json' => ['next_inspection_due_date' => $vehicle->next_inspection_due_date?->toDateString(), 'next_inspection_rule' => $vehicle->next_inspection_rule],
            'created_by' => $userId,
        ]);
        $entry->save();

        if ($mileage !== null && $mileage > (int) $vehicle->current_mileage_km) {
            $vehicle->current_mileage_km = $mileage;
            $vehicle->save();
        }
    }
}
