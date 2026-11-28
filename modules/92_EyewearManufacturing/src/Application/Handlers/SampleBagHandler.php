<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Application\Handlers;

use App\Models\Contact;
use Illuminate\Support\Facades\DB;
use Modules\EyewearManufacturing\Application\Commands\AssignAgentSampleBagCommand;
use Modules\EyewearManufacturing\Application\Commands\ReconcileAgentSampleBagReturnCommand;
use Modules\EyewearManufacturing\Application\Services\NumberSequence;
use Modules\EyewearManufacturing\Domain\Enums\BagItemStatus;
use Modules\EyewearManufacturing\Domain\Enums\BagStatus;
use Modules\EyewearManufacturing\Domain\Enums\MissingResolution;
use Modules\EyewearManufacturing\Domain\Exceptions\EyewearException;
use Modules\EyewearManufacturing\Domain\Services\SampleBagReconciler;
use Modules\EyewearManufacturing\Events\SampleBagReconciled;
use Modules\EyewearManufacturing\Models\SampleBag;
use Modules\EyewearManufacturing\Models\SampleBagItem;
use Modules\EyewearManufacturing\Models\Variant;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;

/**
 * Sample bags and trolleys of the sales agents: the consignment ("conto visione") tray by tray with a barcode on every piece, and the end
 * of season reconciliation. Returned frames go back to the shelf or to the outlet / second choice stock, the frames sold to an optician or
 * given away are closed, and the frames that are not accounted for are invoiced (FatturaPA in Italy, QR-bill in Switzerland) or deducted
 * from the commissions of the agent.
 */
final class SampleBagHandler
{
    public function __construct(
        private readonly NumberSequence $numbers,
        private readonly SampleBagReconciler $reconciler,
        private readonly InvoicingServiceInterface $invoicing,
    ) {}

    /**
     * @throws EyewearException variant_not_found, insufficient_stock, bag_empty
     */
    public function assign(AssignAgentSampleBagCommand $command): SampleBag
    {
        if ($command->items === []) {
            throw EyewearException::because('bag_empty');
        }

        return DB::transaction(function () use ($command): SampleBag {
            $bag = new SampleBag([
                'agent_contact_id' => $command->agentContactId,
                'reference' => $this->numbers->next(SampleBag::class, 'reference', 'BAG'),
                'agent_name' => $command->agentName,
                'campaign' => $command->campaign,
                'campaign_year' => $command->campaignYear,
                'status' => BagStatus::OPEN->value,
                'assigned_at' => now(),
                'created_by' => $command->userId,
            ]);
            $bag->save();

            foreach ($command->items as $line) {
                $variant = Variant::query()->whereKey((string) $line['variant_id'])->lockForUpdate()->first() ?? throw EyewearException::because('variant_not_found', [], 404);
                $quantity = max(1, (int) ($line['quantity'] ?? 1));

                if ($variant->stock_on_hand < $quantity) {
                    throw EyewearException::because('insufficient_stock', ['sku' => $variant->sku, 'available' => $variant->stock_on_hand, 'requested' => $quantity]);
                }

                $variant->decrement('stock_on_hand', $quantity);
                $already = SampleBagItem::query()->where('bag_id', $bag->id)->where('variant_id', $variant->id)->count();

                for ($piece = 1; $piece <= $quantity; $piece++) {
                    (new SampleBagItem([
                        'bag_id' => $bag->id,
                        'variant_id' => $variant->id,
                        'tray_number' => max(1, (int) ($line['tray_number'] ?? 1)),
                        'barcode' => (string) $variant->hangtag_barcode.'-'.sprintf('%02d', $already + $piece),
                        'status' => BagItemStatus::IN_CONSIGNMENT->value,
                        'unit_price' => $variant->unit_price,
                    ]))->save();
                }
            }

            return $bag->refresh();
        });
    }

    /**
     * @return array{bag: SampleBag, summary: array<string, mixed>, invoice_id: string|null}
     *
     * @throws EyewearException bag_not_found, bag_closed, bag_item_not_found, bag_item_not_in_consignment, missing_resolution_required, customer_contact_required
     */
    public function reconcile(ReconcileAgentSampleBagReturnCommand $command): array
    {
        $result = DB::transaction(function () use ($command): array {
            $bag = SampleBag::query()->whereKey($command->bagId)->lockForUpdate()->first() ?? throw EyewearException::because('bag_not_found', [], 404);

            if ($bag->status === BagStatus::RECONCILED) {
                throw EyewearException::because('bag_closed');
            }

            foreach ($command->resolutions as $resolution) {
                $this->resolve($bag, (string) $resolution['barcode'], BagItemStatus::from((string) $resolution['status']));
            }

            if ($command->close) {
                SampleBagItem::query()->where('bag_id', $bag->id)->where('status', BagItemStatus::IN_CONSIGNMENT->value)->each(function (SampleBagItem $item): void {
                    $item->fill(['status' => BagItemStatus::MISSING_UNACCOUNTED->value, 'resolved_at' => now()])->save();
                });
            }

            $items = SampleBagItem::query()->where('bag_id', $bag->id)->get();
            $summary = $this->reconciler->summarize($items->map(static fn (SampleBagItem $item): array => ['status' => $item->status->value, 'unit_price' => $item->unit_price])->all());
            $invoiceId = null;

            if ($command->close && $summary['missing'] > 0) {
                $invoiceId = $this->chargeMissing($bag, $command, $summary['missing_cents']);
            }

            if ($command->close) {
                $bag->fill(['status' => BagStatus::RECONCILED->value, 'reconciled_at' => now(), 'outlet_warehouse_id' => $command->outletWarehouseId ?? $bag->outlet_warehouse_id]);
            } elseif ($command->outletWarehouseId !== null) {
                $bag->outlet_warehouse_id = $command->outletWarehouseId;
            }

            $bag->save();

            return ['bag' => $bag->refresh(), 'summary' => $summary, 'invoice_id' => $invoiceId];
        });

        event(new SampleBagReconciled((string) $result['bag']->id, (string) $result['bag']->reference, $result['summary']['returned'], $result['summary']['outlet'], $result['summary']['missing']));

        return $result;
    }

    /**
     * @throws EyewearException bag_item_not_found, bag_item_not_in_consignment
     */
    private function resolve(SampleBag $bag, string $barcode, BagItemStatus $target): void
    {
        $item = SampleBagItem::query()->where('bag_id', $bag->id)->where('barcode', $barcode)->first() ?? throw EyewearException::because('bag_item_not_found', ['barcode' => $barcode], 404);
        $this->reconciler->assertCanResolve($item->status, $target);
        $item->fill(['status' => $target->value, 'resolved_at' => now()])->save();

        if ($target === BagItemStatus::RETURNED_GOOD) {
            Variant::query()->whereKey($item->variant_id)->increment('stock_on_hand');
        } elseif ($target === BagItemStatus::RETURNED_OUTLET_SECOND_CHOICE) {
            Variant::query()->whereKey($item->variant_id)->increment('outlet_stock');
        }
    }

    /**
     * Invoices the frames that are not accounted for (one line per SKU) or records the deduction from the commissions of the agent.
     *
     * @throws EyewearException missing_resolution_required, customer_contact_required
     */
    private function chargeMissing(SampleBag $bag, ReconcileAgentSampleBagReturnCommand $command, int $missingCents): ?string
    {
        $resolution = MissingResolution::tryFrom((string) $command->missingResolution) ?? throw EyewearException::because('missing_resolution_required');
        $amount = round($missingCents / 100, 2);
        $bag->fill(['missing_resolution' => $resolution->value, 'missing_amount' => $amount]);

        if ($resolution === MissingResolution::COMMISSION_DEDUCTION) {
            $bag->fill(['commission_deduction' => $amount]);

            return null;
        }

        $contactId = $command->customerContactId ?? $bag->agent_contact_id ?? throw EyewearException::because('customer_contact_required');
        $contact = Contact::query()->find($contactId) ?? throw EyewearException::because('customer_contact_required');
        $jurisdiction = $command->jurisdiction === 'CH' ? 'CH' : 'IT';
        $lines = [];
        $missing = SampleBagItem::query()->with('variant')->where('bag_id', $bag->id)->where('status', BagItemStatus::MISSING_UNACCOUNTED->value)->get()->groupBy('variant_id');

        foreach ($missing as $items) {
            $first = $items->first();
            $lines[] = [
                'description' => __('eyewear.invoice.missing_line', ['sku' => (string) $first?->variant?->sku, 'bag' => $bag->reference]),
                'quantity' => $items->count(),
                'unit_price' => (float) $first?->unit_price,
                'tax_rate' => (float) config('eyewear.missing_invoice_vat.'.$jurisdiction),
            ];
        }

        $invoice = $this->invoicing->createInvoice([
            'tenant_id' => (string) $bag->tenant_id,
            'contact_id' => (string) $contact->id,
            'invoice_type' => 'standard',
            'document_type' => 'TD01',
            'date' => now()->toDateString(),
            'currency' => $jurisdiction === 'CH' ? 'CHF' : 'EUR',
            'jurisdiction' => $jurisdiction,
            'notes' => $bag->reference,
            'created_by' => $command->userId,
        ], $lines);
        $bag->invoice_id = (string) $invoice->id;

        return (string) $invoice->id;
    }
}
