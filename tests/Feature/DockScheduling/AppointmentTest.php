<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\DockScheduling\Application\Services\DockNotificationService;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\Procurement\Models\PurchaseOrder;

require_once __DIR__.'/DockSchedulingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dockSetUp($this);
});

it('creates an appointment without a slot as pending the carrier, with a booking link whose token is stored hashed', function (): void {
    $data = dockAppointment($this)->assertCreated()
        ->assertJsonPath('data.status', 'pending_carrier')
        ->assertJsonPath('data.calculated_duration_minutes', 45)
        ->assertJsonPath('data.scheduled_start_at', null)
        ->assertJsonPath('data.loading_dock_id', null)
        ->json('data');

    expect($data['booking_reference'])->toMatch('/^DK-[A-Z2-9]{4}-[A-Z2-9]{4}$/')
        ->and($data['booking_link']['path'])->toBe('/public/dock-booking/'.$data['booking_link']['token'])
        ->and($data['qr_access_code'])->toBeNull();

    $row = DB::table('dock_appointments')->where('id', $data['id'])->first();
    expect($row->booking_token)->toBe(hash('sha256', $data['booking_link']['token']))
        ->and($row->booking_token)->not->toBe($data['booking_link']['token'])
        ->and($row->tenant_id)->toBe($this->tenant->id);
});

it('confirms an appointment booked on a dock and a start, with the end from the slot calculation and the signed QR code', function (): void {
    $data = dockConfirmed($this, '09:00');

    expect($data['status'])->toBe('confirmed')
        ->and($data['loading_dock_id'])->toBe($this->dockA)
        ->and($data['appointment_date'])->toBe('2026-06-16')
        ->and(substr($data['scheduled_start_at'], 11, 5))->toBe('09:00')
        ->and(substr($data['scheduled_end_at'], 11, 5))->toBe('09:45')
        ->and($data['qr_access_code'])->toStartWith($data['booking_reference'].'.')
        ->and($data['dock']['code'])->toBe('D1');
});

it('refuses a slot that overlaps another booking, is inside the buffer, outside the hours or on a dock that cannot take the cargo', function (): void {
    dockConfirmed($this, '09:00');

    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T09:30:00+00:00'])->assertStatus(409)->assertJsonPath('code', 'slot_unavailable');
    // Buffer of 5 minutes after 09:45.
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T09:47:00+00:00'])->assertStatus(409)->assertJsonPath('code', 'slot_unavailable');
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T10:00:00+00:00'])->assertCreated();
    // Lunch break and night.
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T11:45:00+00:00'])->assertStatus(422)->assertJsonPath('code', 'outside_operating_hours');
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T22:00:00+00:00'])->assertStatus(422)->assertJsonPath('code', 'outside_operating_hours');
    // Cold chain goods on a dry dock, equipment the dock does not have.
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T14:00:00+00:00', 'requires_cold_chain' => true])->assertStatus(422)->assertJsonPath('code', 'dock_incompatible');
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T14:00:00+00:00', 'special_equipment_needed' => ['forklift']])->assertStatus(422)->assertJsonPath('code', 'dock_incompatible');
    dockAppointment($this, ['loading_dock_id' => $this->dockCold, 'scheduled_start_at' => '2026-06-16T14:00:00+00:00', 'requires_cold_chain' => true, 'special_equipment_needed' => ['forklift']])->assertCreated();
});

it('takes a slot only once even when two requests ask for it', function (): void {
    $first = dockAppointment($this)->assertCreated()->json('data');
    $second = dockAppointment($this)->assertCreated()->json('data');
    $slot = ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T15:00:00+00:00'];

    $this->postJson(DOCK_API.'/appointments/'.$first['id'].'/reschedule', $slot)->assertOk()->assertJsonPath('data.status', 'confirmed');
    $this->postJson(DOCK_API.'/appointments/'.$second['id'].'/reschedule', $slot)->assertStatus(409)->assertJsonPath('code', 'slot_unavailable');

    expect(DB::table('dock_appointments')->where('loading_dock_id', $this->dockA)->where('scheduled_start_at', '2026-06-16 15:00:00')->count())->toBe(1);
});

it('reschedules an appointment to another dock and time and frees the old slot', function (): void {
    $data = dockConfirmed($this, '09:00');

    $this->postJson(DOCK_API.'/appointments/'.$data['id'].'/reschedule', ['scheduled_start_at' => '2026-06-17T08:00:00+00:00'])->assertOk()
        ->assertJsonPath('data.appointment_date', '2026-06-17')
        ->assertJsonPath('data.loading_dock_id', $this->dockA);

    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T09:00:00+00:00'])->assertCreated();
});

it('recalculates the duration when the cargo changes and keeps the slot free', function (): void {
    $data = dockConfirmed($this, '09:00');

    $this->putJson(DOCK_API.'/appointments/'.$data['id'], ['pallet_count' => 30, 'reference_type' => 'manual'])->assertOk()
        // 15 + 30 x 2 + 4 x 0.5 = 77 -> 90
        ->assertJsonPath('data.calculated_duration_minutes', 90)
        ->assertJsonPath('data.scheduled_end_at', '2026-06-16T10:30:00+00:00');
});

it('cancels an appointment that has not reached the gate and invalidates its link', function (): void {
    $data = dockConfirmed($this, '09:00');
    $link = dockAppointment($this)->assertCreated()->json('data');

    $this->postJson(DOCK_API.'/appointments/'.$data['id'].'/cancel', ['reason' => 'Carrier asked'])->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson(DOCK_API.'/appointments/'.$data['id'].'/cancel')->assertStatus(409)->assertJsonPath('code', 'cannot_cancel');
    // The cancelled slot is free again.
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'scheduled_start_at' => '2026-06-16T09:00:00+00:00'])->assertCreated();

    $this->postJson(DOCK_API.'/appointments/'.$link['id'].'/cancel')->assertOk();
    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$link['booking_link']['token'])->assertNotFound();
});

it('creates a new booking link that replaces the previous one', function (): void {
    $data = dockAppointment($this)->assertCreated()->json('data');
    $old = $data['booking_link']['token'];

    $new = $this->postJson(DOCK_API.'/appointments/'.$data['id'].'/booking-link')->assertOk()->json('data');

    expect($new['token'])->not->toBe($old);
    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$old)->assertNotFound()->assertJsonPath('code', 'link_invalid');
    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$new['token'])->assertOk();
});

it('lists and filters the appointments of the company only', function (): void {
    dockConfirmed($this, '09:00');
    dockConfirmed($this, '10:00', ['carrier_company_name' => 'Spedizioni Verdi', 'tractor_plate' => 'ZZ999ZZ']);
    dockAppointment($this)->assertCreated();

    $this->getJson(DOCK_API.'/appointments?date_from=2026-06-16&date_to=2026-06-16&status=confirmed')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(DOCK_API.'/appointments?search=verdi')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(DOCK_API.'/appointments?search=zz999')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(DOCK_API.'/appointments?loading_dock_id='.$this->dockA)->assertOk()->assertJsonCount(2, 'data');

    billingActAs($this, billingActor($this, 'admin', $this->otherTenant), $this->otherTenant);
    $this->getJson(DOCK_API.'/appointments')->assertOk()->assertJsonCount(0, 'data');
});

it('links an appointment to a purchase order and fills its document number', function (): void {
    $order = billingInTenant($this->tenant, fn (): PurchaseOrder => PurchaseOrder::query()->create([
        'tenant_id' => $this->tenant->id, 'supplier_id' => $this->customer->id, 'order_number' => 'PO-2026-0042', 'date' => '2026-06-10', 'status' => 'sent',
    ]));

    $data = $this->postJson(DOCK_API.'/purchase-orders/'.$order->id.'/appointment', [
        'warehouse_id' => $this->warehouse->id, 'reference_type' => 'purchase_order', 'pallet_count' => 6, 'driver_language' => 'de',
    ])->assertCreated()
        ->assertJsonPath('data.reference_type', 'purchase_order')
        ->assertJsonPath('data.reference_id', $order->id)
        ->assertJsonPath('data.reference_number', 'PO-2026-0042')
        ->assertJsonPath('data.direction', 'inbound')
        ->assertJsonPath('data.status', 'pending_carrier')
        ->json('data');

    expect($data['booking_link']['token'])->not->toBe('');

    // The order route sets the reference itself: the Angular booking action does not send it.
    $this->postJson(DOCK_API.'/purchase-orders/'.$order->id.'/appointment', ['warehouse_id' => $this->warehouse->id, 'pallet_count' => 2])->assertCreated()
        ->assertJsonPath('data.reference_type', 'purchase_order')
        ->assertJsonPath('data.reference_number', 'PO-2026-0042');
    $this->postJson(DOCK_API.'/purchase-orders/'.fake()->uuid().'/appointment', ['warehouse_id' => $this->warehouse->id, 'reference_type' => 'purchase_order', 'pallet_count' => 1])->assertNotFound();
});

it('sends the booking link to the driver by e-mail, and reports the channels used', function (): void {
    $data = dockAppointment($this, ['driver_email' => 'autista@example.com', 'driver_language' => 'de', 'send_link' => true])->assertCreated()->json('data');
    $appointment = DockAppointment::query()->findOrFail($data['id']);

    $channels = app(DockNotificationService::class)->sendBookingLink($appointment, $data['booking_link']['path']);

    expect($channels)->toContain('email');

    $withoutEmail = DockAppointment::query()->findOrFail(dockAppointment($this, ['driver_phone' => null])->assertCreated()->json('data.id'));
    expect(app(DockNotificationService::class)->sendBookingLink($withoutEmail, '/public/dock-booking/x'))->toBe([]);
});

it('validates the appointment and keeps the read only roles out', function (): void {
    dockAppointment($this, ['pallet_count' => -1])->assertStatus(422);
    dockAppointment($this, ['driver_language' => 'xx'])->assertStatus(422);
    dockAppointment($this, ['reference_type' => 'invoice'])->assertStatus(422);
    dockAppointment($this, ['loading_dock_id' => $this->dockA, 'warehouse_id' => null, 'scheduled_start_at' => 'not-a-date'])->assertStatus(422);

    billingActAs($this, billingActor($this, 'accountant_readonly'));
    $this->getJson(DOCK_API.'/appointments')->assertOk();
    dockAppointment($this)->assertForbidden();
});
