<?php

declare(strict_types=1);

namespace Modules\Inventory\Services\Shipping;

use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Inventory\Contracts\CancelsCarrierShipments;
use Modules\Inventory\Contracts\QuotesCarrierRates;
use Modules\Inventory\Contracts\ShippingCarrierDriver;
use Modules\Inventory\Contracts\TestsCarrierConnection;
use Modules\Inventory\DTOs\CarrierRate;
use Modules\Inventory\DTOs\CarrierTrackingEvent;
use Modules\Inventory\Exceptions\StockRuleViolation;
use Modules\Inventory\Models\Shipment;
use Modules\Inventory\Models\ShipmentTrackingEvent;
use Modules\Inventory\Models\ShippingCarrier;
use Modules\Inventory\Models\StockPackingList;
use Modules\Inventory\Services\Shipping\Carriers\AbstractCarrierDriver;
use Modules\Inventory\Services\Shipping\Carriers\BrtDriver;
use Modules\Inventory\Services\Shipping\Carriers\DhlExpressDriver;
use Modules\Inventory\Services\Shipping\Carriers\FedexDriver;
use Modules\Inventory\Services\Shipping\Carriers\GlsDriver;
use Modules\Inventory\Services\Shipping\Carriers\SdaDriver;
use Modules\Inventory\Services\Shipping\Carriers\SwissPostDriver;
use Modules\Inventory\Services\Shipping\Carriers\UpsDriver;

/**
 * Books shipments through the driver of each carrier and keeps their tracking history. A carrier never moves a
 * delivered shipment back: statuses arriving late are stored but leave the shipment delivered.
 */
final class ShippingManager
{
    /** @var array<string, class-string<ShippingCarrierDriver>> */
    private const array DRIVERS = [
        'local' => LocalCarrierDriver::class,
        'dpd_ch' => DpdSwitzerlandDriver::class,
        'swiss_post' => SwissPostDriver::class,
        'dhl' => DhlExpressDriver::class,
        'ups' => UpsDriver::class,
        'fedex' => FedexDriver::class,
        'brt' => BrtDriver::class,
        'gls' => GlsDriver::class,
        'sda' => SdaDriver::class,
    ];

    public const array STATUSES = ['booked', 'picked_up', 'in_transit', 'out_for_delivery', 'delivered', 'failed', 'returned', 'cancelled'];

    /** A shipment in one of these statuses is final: late carrier news does not move it. */
    private const array FINAL_STATUSES = ['delivered', 'cancelled'];

    /**
     * @return list<string>
     */
    public static function driverNames(): array
    {
        return array_keys(self::DRIVERS);
    }

    /**
     * What each driver needs and can do, for the carrier settings screen and the validation of the credentials.
     * Credential keys are listed by name only, values are never exposed.
     *
     * @return list<array{driver: string, name: string, fields: list<array{key: string, type: string, required: bool, options?: list<string>}>, sender: bool, capabilities: array{rates: bool, cancel: bool, label_formats: list<string>}}>
     */
    public static function definitions(): array
    {
        $definitions = [];

        foreach (self::DRIVERS as $driver => $class) {
            $definitions[] = ['driver' => $driver] + self::definitionOf($driver, $class);
        }

        return $definitions;
    }

    /**
     * The credential keys a driver accepts, or null when it takes any (the `local` driver keeps free-form notes).
     *
     * @return list<string>|null
     */
    public static function credentialKeys(string $driver): ?array
    {
        $class = self::DRIVERS[$driver] ?? null;

        if ($class === null || $driver === 'local') {
            return null;
        }

        $definition = self::definitionOf($driver, $class);

        return [...array_column($definition['fields'], 'key'), ...($definition['sender'] ? ['sender'] : [])];
    }

    /**
     * @param  class-string<ShippingCarrierDriver>  $class
     * @return array{name: string, fields: list<array{key: string, type: string, required: bool, options?: list<string>}>, sender: bool, capabilities: array{rates: bool, cancel: bool, label_formats: list<string>}}
     */
    private static function definitionOf(string $driver, string $class): array
    {
        if (is_subclass_of($class, AbstractCarrierDriver::class)) {
            $definition = $class::definition();

            return ['name' => $definition['name'], 'fields' => $definition['fields'], 'sender' => true, 'capabilities' => $definition['capabilities']];
        }

        if ($driver === 'dpd_ch') {
            return [
                'name' => 'DPD Switzerland',
                'fields' => [
                    ['key' => 'username', 'type' => 'text', 'required' => true],
                    ['key' => 'password', 'type' => 'secret', 'required' => true],
                    ['key' => 'service_code', 'type' => 'text', 'required' => false],
                    ['key' => 'base_url', 'type' => 'url', 'required' => false],
                ],
                'sender' => true,
                'capabilities' => ['rates' => false, 'cancel' => false, 'label_formats' => ['pdf']],
            ];
        }

        return ['name' => 'Own transport', 'fields' => [], 'sender' => false, 'capabilities' => ['rates' => false, 'cancel' => false, 'label_formats' => ['html']]];
    }

    public function driverFor(ShippingCarrier $carrier): ShippingCarrierDriver
    {
        $driver = self::DRIVERS[$carrier->driver] ?? null;

        if ($driver === null) {
            throw new StockRuleViolation("Carrier driver [{$carrier->driver}] is not available.");
        }

        return app($driver);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function book(ShippingCarrier $carrier, array $data, string $userId): Shipment
    {
        if (! $carrier->is_active) {
            throw new StockRuleViolation("Carrier [{$carrier->code}] is not active.");
        }

        $packingList = isset($data['stock_packing_list_id']) ? StockPackingList::query()->findOrFail($data['stock_packing_list_id']) : null;

        return DB::transaction(function () use ($carrier, $data, $userId, $packingList): Shipment {
            $shipment = $this->draft($carrier, $data, $packingList, 'SHP-'.now()->format('Ymd').'-'.strtoupper(Str::random(6)), $userId);

            $booking = $this->driverFor($carrier)->book($carrier, $shipment);

            $shipment->fill([
                'tracking_number' => $booking->trackingNumber,
                'carrier_reference' => $booking->carrierReference,
                'label_format' => $booking->labelFormat,
                'label_content' => $booking->labelContent,
            ]);
            $shipment->save();

            if ($packingList !== null) {
                $packingList->update(['shipping_carrier' => $carrier->name, 'tracking_number' => $booking->trackingNumber]);
            }

            $this->record($shipment, new CarrierTrackingEvent('booked', now()->toIso8601String()), 'system');

            return $shipment;
        });
    }

    /**
     * Prices the parcel with the carrier before it is booked.
     *
     * @param  array<string, mixed>  $data
     * @return list<CarrierRate>
     */
    public function rates(ShippingCarrier $carrier, array $data, string $userId): array
    {
        if (! $carrier->is_active) {
            throw new StockRuleViolation("Carrier [{$carrier->code}] is not active.");
        }

        $driver = $this->driverFor($carrier);

        if (! $driver instanceof QuotesCarrierRates) {
            throw new StockRuleViolation("Carrier [{$carrier->code}] does not offer rates.");
        }

        $packingList = isset($data['stock_packing_list_id']) ? StockPackingList::query()->findOrFail($data['stock_packing_list_id']) : null;

        return $driver->rates($carrier, $this->draft($carrier, $data, $packingList, 'QUOTE', $userId));
    }

    /**
     * Proves that the stored credentials of the carrier are accepted. A driver without API has nothing to prove.
     */
    public function testConnection(ShippingCarrier $carrier): void
    {
        $driver = $this->driverFor($carrier);

        if ($driver instanceof TestsCarrierConnection) {
            $driver->testConnection($carrier);
        }
    }

    /**
     * Voids a shipment. Where the carrier has an API for it the carrier is told; otherwise only a shipment that is
     * still booked (nothing picked up) is voided here, and the carrier is not notified.
     *
     * @return bool whether the carrier was notified
     */
    public function cancel(Shipment $shipment): bool
    {
        $shipment->loadMissing('carrier');

        if (in_array($shipment->status, [...self::FINAL_STATUSES, 'returned'], true)) {
            throw new StockRuleViolation("A {$shipment->status} shipment cannot be cancelled.");
        }

        $driver = $this->driverFor($shipment->carrier);
        $notified = $driver instanceof CancelsCarrierShipments;

        if ($driver instanceof CancelsCarrierShipments) {
            $driver->cancel($shipment->carrier, $shipment);
        } elseif ($shipment->status !== 'booked') {
            throw new StockRuleViolation("Carrier [{$shipment->carrier->code}] cannot cancel a shipment that has been picked up.");
        }

        DB::transaction(function () use ($shipment, $notified): void {
            $this->record($shipment, new CarrierTrackingEvent('cancelled', now()->toIso8601String(), $notified ? 'Cancelled with the carrier' : 'Cancelled in the application, the carrier was not notified'), $notified ? 'carrier' : 'system');

            if ($shipment->stock_packing_list_id !== null) {
                StockPackingList::query()
                    ->whereKey($shipment->stock_packing_list_id)
                    ->where('tracking_number', $shipment->tracking_number)
                    ->update(['tracking_number' => null]);
            }
        });

        return $notified;
    }

    /**
     * An unsaved shipment: packages and weight come from the packing list when the data does not give them.
     *
     * @param  array<string, mixed>  $data
     */
    private function draft(ShippingCarrier $carrier, array $data, ?StockPackingList $packingList, string $number, string $userId): Shipment
    {
        $shipment = new Shipment([
            'tenant_id' => $carrier->tenant_id,
            'shipping_carrier_id' => $carrier->id,
            'stock_packing_list_id' => $packingList?->id,
            'delivery_note_id' => $data['delivery_note_id'] ?? $packingList?->delivery_note_id,
            'shipment_number' => $number,
            'status' => 'booked',
            'recipient' => $data['recipient'],
            'packages_count' => $data['packages_count'] ?? $packingList?->total_packages ?? 1,
            'gross_weight_kg' => $data['gross_weight_kg'] ?? $packingList?->total_weight_kg,
            'created_by' => $userId,
        ]);
        $shipment->requestedLabelFormat = $data['label_format'] ?? null;
        $shipment->requestedServiceCode = $data['service_code'] ?? null;

        return $shipment;
    }

    /**
     * Asks the carrier for news and stores what is new.
     */
    public function refresh(Shipment $shipment): Shipment
    {
        if ($shipment->status === 'cancelled') {
            return $shipment;
        }

        foreach ($this->driverFor($shipment->carrier)->track($shipment->carrier, $shipment) as $event) {
            $this->record($shipment, $event, 'carrier');
        }

        return $shipment;
    }

    public function record(Shipment $shipment, CarrierTrackingEvent $event, string $source): ShipmentTrackingEvent
    {
        return DB::transaction(function () use ($shipment, $event, $source): ShipmentTrackingEvent {
            $locked = Shipment::query()->whereKey($shipment->id)->lockForUpdate()->firstOr(static fn (): Shipment => $shipment);

            $stored = ShipmentTrackingEvent::query()->firstOrCreate(
                ['shipment_id' => $shipment->id, 'status' => $event->status, 'occurred_at' => Carbon::parse($event->occurredAt)],
                ['tenant_id' => $shipment->tenant_id, 'description' => $event->description, 'location' => $event->location, 'source' => $source]
            );

            if (! in_array($locked->status, self::FINAL_STATUSES, true)) {
                $locked->update(['status' => $event->status, 'delivered_at' => $event->status === 'delivered' ? $event->occurredAt : null]);
            }

            $shipment->setRawAttributes($locked->getAttributes(), true);

            return $stored;
        });
    }
}
