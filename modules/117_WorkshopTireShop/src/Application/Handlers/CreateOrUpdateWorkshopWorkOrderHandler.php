<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Application\Handlers;

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\WorkshopTireShop\Application\Commands\CreateOrUpdateWorkshopWorkOrderCommand;
use Modules\WorkshopTireShop\Application\Services\CompanyContext;
use Modules\WorkshopTireShop\Application\Services\TireReadinessService;
use Modules\WorkshopTireShop\Application\Services\WorkOrderScheduling;
use Modules\WorkshopTireShop\Application\Services\WorkOrderService;
use Modules\WorkshopTireShop\Domain\Contracts\Clock;
use Modules\WorkshopTireShop\Domain\Enums\BayType;
use Modules\WorkshopTireShop\Domain\Enums\WorkOrderStatus;
use Modules\WorkshopTireShop\Domain\Exceptions\WorkshopTireShopException;
use Modules\WorkshopTireShop\Domain\Services\DepositCodeFormatter;
use Modules\WorkshopTireShop\Infrastructure\Persistence\SequenceGenerator;
use Modules\WorkshopTireShop\Models\TireDeposit;
use Modules\WorkshopTireShop\Models\Vehicle;
use Modules\WorkshopTireShop\Models\WorkOrder;

/**
 * Creates or changes a work order in one transaction: bay and courtesy car overlap checks, labour and part lines, the stock reservation of the part lines,
 * and, for a tire change booked for a vehicle with a set in the hotel, the picking request of the set and the tire readiness block of the answer.
 */
final readonly class CreateOrUpdateWorkshopWorkOrderHandler
{
    private const array SCALARS = ['intake_mileage_km', 'fuel_level_percentage', 'notes'];

    public function __construct(
        private WorkOrderScheduling $scheduling,
        private WorkOrderService $orders,
        private TireReadinessService $readiness,
        private CompanyContext $company,
        private SequenceGenerator $sequence,
        private Clock $clock,
    ) {
    }

    /**
     * @return array{order: WorkOrder, tire_readiness: array<string, mixed>, warnings: list<array<string, mixed>>}
     */
    public function handle(CreateOrUpdateWorkshopWorkOrderCommand $command): array
    {
        $data = $command->data;

        $orderId = DB::transaction(function () use ($command, $data): string {
            $order = $command->workOrderId !== null ? WorkOrder::query()->lockForUpdate()->findOrFail($command->workOrderId) : new WorkOrder;

            if ($order->exists && ! $order->status->isEditable()) {
                throw WorkshopTireShopException::because('work_order_locked', ['status' => $order->status->value], 409);
            }

            $vehicle = Vehicle::query()->findOrFail((string) ($data['vehicle_id'] ?? $order->vehicle_id));
            $customerId = $data['customer_id'] ?? $order->customer_id ?? $vehicle->customer_id;
            $customer = $customerId !== null ? Contact::query()->find((string) $customerId) : null;
            $country = $this->company->countryOf($customer);

            $start = $this->moment($data, 'scheduled_start', $order->scheduled_start);
            $end = $this->moment($data, 'scheduled_end', $order->scheduled_end);

            if (($start === null) !== ($end === null) || ($start !== null && $end !== null && $end->lessThanOrEqualTo($start))) {
                throw WorkshopTireShopException::because('schedule_invalid');
            }

            $bayId = array_key_exists('bay_id', $data) ? $data['bay_id'] : $order->bay_id;
            $courtesyId = array_key_exists('courtesy_car_vehicle_id', $data) ? $data['courtesy_car_vehicle_id'] : $order->courtesy_car_vehicle_id;
            $ignore = $order->exists ? (string) $order->id : null;

            $this->scheduling->assertBayAvailable($bayId, $start, $end, $ignore);
            $this->scheduling->assertCourtesyCarAvailable($courtesyId, (string) $vehicle->id, $start, $end, $ignore);

            if (isset($data['linked_tire_deposit_id'])) {
                TireDeposit::query()->where('vehicle_id', $vehicle->id)->findOrFail((string) $data['linked_tire_deposit_id']);
            }

            $order->fill([
                'vehicle_id' => (string) $vehicle->id,
                'customer_id' => $customerId,
                'bay_id' => $bayId,
                'service_kind' => $data['service_kind'] ?? $order->service_kind?->value ?? BayType::MECHANIC->value,
                'scheduled_start' => $start,
                'scheduled_end' => $end,
                'courtesy_car_vehicle_id' => $courtesyId,
                'country_code' => $country,
                'currency' => $this->company->currency($country),
            ]);

            foreach (self::SCALARS as $key) {
                if (array_key_exists($key, $data)) {
                    $order->{$key} = $data[$key];
                }
            }

            foreach (['walkaround_damage' => 'walkaround_damage_json', 'technician_time_logs' => 'technician_time_logs_json'] as $input => $column) {
                if (array_key_exists($input, $data)) {
                    $order->{$column} = $data[$input];
                }
            }

            if (array_key_exists('linked_tire_deposit_id', $data)) {
                $order->linked_tire_deposit_id = $data['linked_tire_deposit_id'];
            }

            if (! $order->exists) {
                $now = $this->clock->now();
                $order->order_number = DepositCodeFormatter::format('WO', $now->year, $this->sequence->next('work_order', $now->year));
                $order->status = ($bayId !== null && $start !== null) ? WorkOrderStatus::BOOKED : WorkOrderStatus::DRAFT;
                $order->created_by = $command->userId;
            }

            $order->save();

            $this->orders->replaceLines($order, $data);
            $this->orders->syncReservations($order);

            return (string) $order->id;
        });

        $order = WorkOrder::query()->findOrFail($orderId);
        $readiness = $this->readiness->describe($this->readiness->depositFor($order));

        if ($order->service_kind === BayType::TIRE_CHANGE && $order->status->holdsResources()) {
            $readiness = DB::transaction(fn (): array => $this->readiness->ensurePicking($order));
        }

        return ['order' => $this->orders->find($orderId), 'tire_readiness' => $readiness, 'warnings' => []];
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function moment(array $data, string $key, mixed $current): ?CarbonImmutable
    {
        $value = array_key_exists($key, $data) ? $data[$key] : $current;

        if ($value === null || $value === '') {
            return null;
        }

        return $value instanceof \DateTimeInterface
            ? CarbonImmutable::instance($value)
            : CarbonImmutable::parse((string) $value)->setTimezone((string) config('app.timezone', 'UTC'));
    }
}
