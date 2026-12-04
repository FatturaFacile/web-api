<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Application\Services;

use App\Support\Adr\AdrLoadGuard;
use App\Support\Database\TransactionLock;
use Carbon\CarbonImmutable;
use Illuminate\Pagination\LengthAwarePaginator;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Modules\DockScheduling\Domain\Enums\AppointmentStatus;
use Modules\DockScheduling\Domain\Enums\ReferenceType;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\LoadingDock;
use Modules\Invoicing\Models\SalesDeliveryNoteItem;
use Modules\Procurement\Models\PurchaseOrder;

/**
 * Carrier appointments on the docks. An appointment without a slot is `pending_carrier` and waits for the carrier to pick one from the booking link; with a
 * dock and a start it is `confirmed`. Every write of a slot runs in a transaction that holds the lock of the dock, so two requests cannot take the same slot.
 */
final class AppointmentService
{
    private const array EditableFields = [
        'direction', 'reference_type', 'reference_id', 'reference_number', 'pallet_count', 'parcel_count', 'cargo_notes', 'requires_cold_chain',
        'special_equipment_needed', 'adr_items', 'carrier_company_name', 'tractor_plate', 'trailer_plate', 'driver_name', 'driver_phone', 'driver_email', 'driver_language',
    ];

    public function __construct(
        private readonly AvailabilityService $availability,
        private readonly BookingLinkService $links,
        private readonly DockService $docks,
        private readonly AdrLoadGuard $adr,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  date_from, date_to, status, loading_dock_id, search
     * @return LengthAwarePaginator<int, DockAppointment>
     */
    public function paginate(array $filters, int $page, int $perPage): LengthAwarePaginator
    {
        $search = isset($filters['search']) ? trim((string) $filters['search']) : '';

        return DockAppointment::query()
            ->with(['dock:id,code,name', 'yardMovement'])
            ->when(! empty($filters['date_from']), static fn ($query) => $query->where(static fn ($inner) => $inner->whereDate('appointment_date', '>=', $filters['date_from'])->orWhereNull('appointment_date')))
            ->when(! empty($filters['date_to']), static fn ($query) => $query->where(static fn ($inner) => $inner->whereDate('appointment_date', '<=', $filters['date_to'])->orWhereNull('appointment_date')))
            ->when(! empty($filters['status']), static fn ($query) => $query->where('status', $filters['status']))
            ->when(! empty($filters['loading_dock_id']), static fn ($query) => $query->where('loading_dock_id', $filters['loading_dock_id']))
            ->when($search !== '', static function ($query) use ($search): void {
                $like = '%'.mb_strtolower($search).'%';
                $query->where(static fn ($inner) => $inner
                    ->whereRaw('LOWER(booking_reference) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(COALESCE(reference_number, \'\')) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(COALESCE(carrier_company_name, \'\')) LIKE ?', [$like])
                    ->orWhereRaw('LOWER(COALESCE(tractor_plate, \'\')) LIKE ?', [$like]));
            })
            ->orderBy('scheduled_start_at')
            ->orderBy('created_at')
            ->paginate($perPage, ['*'], 'page', $page);
    }

    public function find(string $id): DockAppointment
    {
        return DockAppointment::query()->with(['dock:id,code,name', 'yardMovement'])->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array{appointment: DockAppointment, booking_link: array{token: string, path: string, expires_at: string}}
     */
    public function create(array $data, ?string $userId): array
    {
        $dock = ! empty($data['loading_dock_id']) ? $this->docks->find((string) $data['loading_dock_id']) : null;
        $warehouseId = (string) ($dock !== null ? $dock->warehouse_id : ($data['warehouse_id'] ?? ''));

        if ($warehouseId === '') {
            throw DockSchedulingException::refuse('warehouse_required', 'A warehouse or a dock is required.', [], 422);
        }

        $start = ! empty($data['scheduled_start_at']) ? CarbonImmutable::parse((string) $data['scheduled_start_at'])->setTimezone((string) config('app.timezone')) : null;

        if ($start !== null && $dock === null) {
            throw DockSchedulingException::refuse('dock_required', 'A dock is required to book a slot.', [], 422);
        }

        return DB::transaction(function () use ($data, $dock, $warehouseId, $start, $userId): array {
            $appointment = new DockAppointment($this->fields($data) + [
                'warehouse_id' => $warehouseId,
                'booking_reference' => $this->links->newReference(),
                'status' => AppointmentStatus::PendingCarrier->value,
                'driver_language' => $data['driver_language'] ?? 'en',
                'direction' => $data['direction'] ?? 'inbound',
                'reference_type' => $data['reference_type'] ?? ReferenceType::Manual->value,
            ]);
            $appointment->created_by = $userId;
            $appointment->updated_by = $userId;
            $this->resolveReference($appointment);
            $this->assessAdr($appointment);

            $estimate = $this->availability->estimate($dock, (int) $appointment->pallet_count, (int) $appointment->parcel_count);
            $appointment->calculated_duration_minutes = $estimate['duration_minutes'];
            $appointment->save();

            if ($start !== null) {
                $this->assignSlot($appointment, $dock, $start);
            }

            $link = $this->links->issue($appointment);

            return ['appointment' => $this->find((string) $appointment->id), 'booking_link' => $link];
        });
    }

    /**
     * Creates the pending appointment of a purchase order and its carrier link (the supplier picks the slot).
     *
     * @param  array<string, mixed>  $data  warehouse_id, pallet_count, parcel_count, carrier / driver data
     * @return array{appointment: DockAppointment, booking_link: array{token: string, path: string, expires_at: string}}
     */
    public function createFromPurchaseOrder(string $purchaseOrderId, array $data, ?string $userId): array
    {
        $order = PurchaseOrder::query()->findOrFail($purchaseOrderId);

        return $this->create(array_merge($data, ['reference_type' => ReferenceType::PurchaseOrder->value, 'reference_id' => (string) $order->id, 'direction' => 'inbound']), $userId);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(DockAppointment $appointment, array $data, ?string $userId): DockAppointment
    {
        $this->assertEditable($appointment);

        return DB::transaction(function () use ($appointment, $data, $userId): DockAppointment {
            $appointment->fill($this->fields($data));
            $appointment->updated_by = $userId;
            $this->resolveReference($appointment);
            $this->assessAdr($appointment);

            $dock = $appointment->loading_dock_id !== null ? $this->docks->find((string) $appointment->loading_dock_id) : null;
            $before = (int) $appointment->calculated_duration_minutes;
            $after = $this->availability->estimate($dock, (int) $appointment->pallet_count, (int) $appointment->parcel_count)['duration_minutes'];
            $appointment->calculated_duration_minutes = $after;

            if ($dock !== null && $appointment->scheduled_start_at !== null && $after !== $before) {
                $this->assignSlot($appointment, $dock, CarbonImmutable::instance($appointment->scheduled_start_at));
            } else {
                $appointment->save();
            }

            return $this->find((string) $appointment->id);
        });
    }

    public function reschedule(DockAppointment $appointment, ?string $dockId, string $start, ?string $userId): DockAppointment
    {
        $this->assertEditable($appointment);
        $dock = $this->docks->find($dockId ?? (string) $appointment->loading_dock_id);

        return DB::transaction(function () use ($appointment, $dock, $start, $userId): DockAppointment {
            $appointment->updated_by = $userId;
            $this->assignSlot($appointment, $dock, CarbonImmutable::parse($start)->setTimezone((string) config('app.timezone')));

            return $this->find((string) $appointment->id);
        });
    }

    public function cancel(DockAppointment $appointment, ?string $reason, ?string $userId): DockAppointment
    {
        if (! in_array($appointment->status, [AppointmentStatus::PendingCarrier->value, AppointmentStatus::Confirmed->value], true)) {
            throw DockSchedulingException::refuse('cannot_cancel', 'Only an appointment that has not reached the gate can be cancelled.', ['status' => $appointment->status], 409);
        }

        $appointment->status = AppointmentStatus::Cancelled->value;
        $appointment->cancellation_reason = $reason;
        $appointment->booking_token = null;
        $appointment->updated_by = $userId;
        $appointment->save();

        return $this->find((string) $appointment->id);
    }

    /**
     * @return array{token: string, path: string, expires_at: string}
     */
    public function regenerateLink(DockAppointment $appointment): array
    {
        $this->assertEditable($appointment);

        return $this->links->issue($appointment);
    }

    /**
     * Puts the appointment on the dock at the start: the dock has to be compatible with the cargo, the slot inside the operating hours and free. Must run in
     * a transaction; the lock of the dock serialises the competing requests. Used by the operator and by the carrier of the booking link.
     */
    public function assignSlot(DockAppointment $appointment, LoadingDock $dock, CarbonImmutable $start): void
    {
        TransactionLock::acquire('dock-scheduling:'.$dock->id);

        if (! $this->availability->isCompatible($dock, (bool) $appointment->requires_cold_chain, array_values(array_map('strval', (array) ($appointment->special_equipment_needed ?? []))))) {
            throw DockSchedulingException::refuse('dock_incompatible', 'The dock cannot take this cargo (cold chain or equipment).', ['dock' => $dock->code], 422);
        }

        $duration = $this->availability->estimate($dock, (int) $appointment->pallet_count, (int) $appointment->parcel_count)['duration_minutes'];
        $end = $start->addMinutes($duration);
        $this->availability->assertFree($dock, $start, $end, (string) $appointment->id);

        $appointment->loading_dock_id = $dock->id;
        $appointment->warehouse_id = $dock->warehouse_id;
        $appointment->appointment_date = Carbon::instance($start)->startOfDay();
        $appointment->scheduled_start_at = Carbon::instance($start);
        $appointment->scheduled_end_at = Carbon::instance($end);
        $appointment->calculated_duration_minutes = $duration;

        if ($appointment->status === AppointmentStatus::PendingCarrier->value) {
            $appointment->status = AppointmentStatus::Confirmed->value;
        }

        if ($appointment->qr_access_code === null) {
            $appointment->qr_access_code = $this->links->qrCodeFor((string) $appointment->booking_reference);
        }

        $appointment->save();
    }

    /**
     * Fills the document number of a purchase order from the order itself.
     */
    private function resolveReference(DockAppointment $appointment): void
    {
        if ($appointment->reference_type === ReferenceType::PurchaseOrder->value && $appointment->reference_id !== null && blank($appointment->reference_number)) {
            $appointment->reference_number = PurchaseOrder::query()->whereKey($appointment->reference_id)->value('order_number');
        }
    }

    /**
     * ADR assessment of the cargo (1,000 point rule, mixed loading): the declared dangerous goods items, else the items of the delivery note the
     * appointment refers to. The flag, the points and the incompatible pairs are stored with the appointment and recomputed on every change.
     */
    private function assessAdr(DockAppointment $appointment): void
    {
        $items = array_map(
            static fn (array $item): array => ['product_id' => (string) $item['product_id'], 'quantity' => $item['quantity']],
            (array) ($appointment->adr_items ?? []),
        );

        if ($items === [] && $appointment->reference_type === ReferenceType::Ddt->value && $appointment->reference_id !== null) {
            $items = SalesDeliveryNoteItem::query()->where('delivery_note_id', $appointment->reference_id)->whereNotNull('product_id')->get()
                ->map(static fn (SalesDeliveryNoteItem $item): array => ['product_id' => (string) $item->product_id, 'quantity' => (float) $item->quantity])
                ->all();
        }

        $appointment->forceFill($this->adr->columns($items, 'dock_appointment'));
    }

    private function assertEditable(DockAppointment $appointment): void
    {
        if (! in_array($appointment->status, [AppointmentStatus::PendingCarrier->value, AppointmentStatus::Confirmed->value], true)) {
            throw DockSchedulingException::refuse('appointment_locked', 'The truck is already at the gate: the appointment cannot be changed.', ['status' => $appointment->status], 409);
        }
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function fields(array $data): array
    {
        $fields = array_intersect_key($data, array_flip(self::EditableFields));

        // Columns that are not nullable keep their default when the client sends null.
        foreach (['direction', 'reference_type', 'pallet_count', 'parcel_count', 'requires_cold_chain', 'driver_language'] as $required) {
            if (array_key_exists($required, $fields) && $fields[$required] === null) {
                unset($fields[$required]);
            }
        }

        return $fields;
    }
}
