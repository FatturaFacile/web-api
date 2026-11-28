<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Artisan;
use Modules\Communication\Models\DeliveryLog;
use Modules\ElectronicsRepair\Models\BuybackRecord;
use Modules\ElectronicsRepair\Models\DealerOrder;
use Modules\ElectronicsRepair\Models\UnclaimedReminder;

require_once __DIR__.'/ElectronicsRepairSupport.php';

uses(RefreshDatabase::class);

function erDealer(object $test, array $overrides = []): string
{
    return (string) $test->postJson(ER_API.'/dealers', array_merge(['name' => 'Phone Point', 'vat_number' => 'IT09876543210', 'price_tier' => 'SILVER', 'discount_percent' => 2.5], $overrides))
        ->assertCreated()->json('data.id');
}

test('a dealer order is priced from the B2B list of the tier plus the agreed discount', function (): void {
    erSetUp($this);
    $dealerId = erDealer($this);

    $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'CPU_REBALLING', 'device_label' => 'iPhone 11 logic board', 'serial_or_imei' => 'F2LXK3'])
        ->assertCreated()
        ->assertJsonPath('data.order_number', 'DO-2028-000001')
        ->assertJsonPath('data.list_price', '120.00')
        ->assertJsonPath('data.price', '108.00')
        ->assertJsonPath('data.status', 'SUBMITTED');
    $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'NAND_DATA_RECOVERY', 'device_label' => 'iPhone 8'])
        ->assertCreated()->assertJsonPath('data.price', '162.00');
    $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'SOLDER', 'device_label' => 'x'])->assertUnprocessable()->assertJsonValidationErrors(['service_type']);

    $this->getJson(ER_API.'/dealers')->assertOk()->assertJsonPath('data.0.orders_count', 2)->assertJsonPath('data.0.price_tier', 'SILVER');
    $this->getJson(ER_API.'/dealer-orders?dealer_id='.$dealerId)->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.dealer_name', 'Phone Point');
});

test('the completed orders of a month are exported per dealer and closed after the cumulative invoice', function (): void {
    erSetUp($this);
    $dealerId = erDealer($this);
    $first = (string) $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'CPU_REBALLING', 'device_label' => 'board 1'])->json('data.id');
    $second = (string) $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'TRISTAR_HYDRA_IC', 'device_label' => 'board 2'])->json('data.id');
    $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'OTHER', 'device_label' => 'still open'])->assertCreated();
    $this->putJson(ER_API.'/dealer-orders/'.$first.'/status', ['status' => 'COMPLETED'])->assertOk();
    $this->putJson(ER_API.'/dealer-orders/'.$second.'/status', ['status' => 'COMPLETED'])->assertOk();
    $this->putJson(ER_API.'/dealer-orders/'.$second.'/status', ['status' => 'BILLED'])->assertUnprocessable()->assertJsonPath('code', 'status_change_refused');

    $this->getJson(ER_API.'/dealer-billing?month=2028-02')->assertOk()
        ->assertJsonCount(1, 'data.dealers')
        ->assertJsonPath('data.dealers.0.dealer_name', 'Phone Point')
        ->assertJsonPath('data.dealers.0.order_count', 2)
        ->assertJsonPath('data.dealers.0.total', '180.00')
        ->assertJsonPath('data.dealers.0.vat_number', 'IT09876543210');
    $this->getJson(ER_API.'/dealer-billing?month=2028-03')->assertOk()->assertJsonCount(0, 'data.dealers');
    $this->getJson(ER_API.'/dealer-billing?month=feb')->assertUnprocessable();

    $this->postJson(ER_API.'/dealer-billing/close', ['dealer_id' => $dealerId, 'month' => '2028-02'])->assertOk()->assertJsonPath('data.closed', 2);
    expect(DealerOrder::query()->where('status', 'BILLED')->count())->toBe(2);
    $this->putJson(ER_API.'/dealer-orders/'.$first.'/status', ['status' => 'IN_PROGRESS'])->assertUnprocessable()->assertJsonPath('code', 'order_billed');
    $this->getJson(ER_API.'/dealer-billing?month=2028-02')->assertJsonCount(0, 'data.dealers');
});

test('a dealer with unbilled orders is kept and an inactive dealer takes no order', function (): void {
    erSetUp($this);
    $dealerId = erDealer($this);
    $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'OTHER', 'device_label' => 'board'])->assertCreated();

    $this->deleteJson(ER_API.'/dealers/'.$dealerId)->assertUnprocessable()->assertJsonPath('code', 'dealer_has_open_orders');

    $this->putJson(ER_API.'/dealers/'.$dealerId, ['name' => 'Phone Point', 'is_active' => false])->assertOk();
    $this->postJson(ER_API.'/dealers/'.$dealerId.'/orders', ['service_type' => 'OTHER', 'device_label' => 'board'])->assertUnprocessable()->assertJsonPath('code', 'dealer_inactive');
    $this->postJson(ER_API.'/dealers', ['name' => 'Phone Point'])->assertUnprocessable()->assertJsonValidationErrors(['name']);
});

test('a bought-in device gets a deed number, the margin VAT regime of the country and the brand of its TAC', function (): void {
    erSetUp($this);

    $id = (string) $this->postJson(ER_API.'/buybacks', [
        'seller_name' => 'Anna Neri', 'seller_tax_code' => 'NRENNA85A41H501X', 'seller_document' => 'CI AB1234567', 'imei_or_serial' => erImei('35332510'),
        'condition' => 'BROKEN', 'purchase_price' => 90, 'purpose' => 'PARTS_HARVEST',
    ])->assertCreated()
        ->assertJsonPath('data.deed_number', 'BB-2028-000001')
        ->assertJsonPath('data.vat_regime', 'MARGIN_ART_36')
        ->assertJsonPath('data.device_brand', 'Apple')
        ->assertJsonPath('data.device_model', 'iPhone 13')
        ->assertJsonPath('data.purpose', 'PARTS_HARVEST')
        ->assertJsonPath('data.imei_valid', true)
        ->json('data.id');

    expect(BuybackRecord::query()->count())->toBe(1);
    $this->getJson(ER_API.'/buybacks')->assertOk()->assertJsonCount(1, 'data');
    $this->get(ER_API.'/buybacks/'.$id.'/deed?format=html', ['Accept' => 'text/html'])
        ->assertOk()->assertSee('BB-2028-000001')->assertSee('Anna Neri')->assertSee('art. 36');
});

test('a buyback is refused with a bad IMEI or without a price', function (): void {
    erSetUp($this);

    $this->postJson(ER_API.'/buybacks', ['seller_name' => 'A', 'imei_or_serial' => '490154203237519', 'purchase_price' => 50])->assertUnprocessable()->assertJsonPath('code', 'invalid_imei');
    $this->postJson(ER_API.'/buybacks', ['seller_name' => 'A', 'imei_or_serial' => erImei(), 'purchase_price' => 0])->assertUnprocessable()->assertJsonValidationErrors(['purchase_price']);
    expect(BuybackRecord::query()->count())->toBe(0);
});

test('the unclaimed ladder sends the latest step reached once per channel and the final one announces the disposal', function (): void {
    erSetUp($this);
    $ticket = erReadyTicket($this, ['customer_email' => 'marta@example.com']);

    Artisan::call('erepair:unclaimed-reminders');
    expect(UnclaimedReminder::query()->count())->toBe(0);

    $this->travelTo('2028-02-17 09:30:00');
    Artisan::call('erepair:unclaimed-reminders');
    expect(UnclaimedReminder::query()->orderBy('channel')->get()->map(fn ($r): string => $r->days_threshold.':'.$r->channel->value)->all())->toBe(['15:email', '15:sms']);
    expect(UnclaimedReminder::query()->where('channel', 'sms')->firstOrFail()->status->value)->toBe('SENT');
    expect(DeliveryLog::query()->where('document_id', $ticket->id)->where('subject', 'like', 'Promemoria%')->count())->toBe(2);

    Artisan::call('erepair:unclaimed-reminders');
    expect(UnclaimedReminder::query()->count())->toBe(2);

    $this->travelTo('2028-08-15 09:30:00');
    Artisan::call('erepair:unclaimed-reminders');
    expect(UnclaimedReminder::query()->where('days_threshold', 180)->count())->toBe(2);
    expect(DeliveryLog::query()->where('document_id', $ticket->id)->where('subject', 'like', '%Ultimo avviso%')->count())->toBe(2);
});

test('the unclaimed list shows the days waiting and the reminders, and the shop can close the device as abandoned', function (): void {
    erSetUp($this);
    $ticket = erReadyTicket($this);
    $this->travelTo('2028-03-05 09:00:00');
    $this->postJson(ER_API.'/unclaimed/reminders/run')->assertOk()->assertJsonPath('data.sent', 1);

    $this->getJson(ER_API.'/unclaimed')->assertOk()
        ->assertJsonPath('data.0.days_waiting', 33)
        ->assertJsonPath('data.0.next_step', 60)
        ->assertJsonPath('data.0.balance_due', '120.00')
        ->assertJsonPath('data.0.reminders.0.days_threshold', 30)
        ->assertJsonPath('data.0.reminders.0.status', 'SENT');

    $this->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'abandoned'])->assertOk()->assertJsonPath('data.credentials_held', false);
    $this->getJson(ER_API.'/unclaimed')->assertOk()->assertJsonCount(0, 'data');
});

test('the reminders only reach the tickets of their own company', function (): void {
    erSetUp($this);
    erReadyTicket($this);
    $this->travelTo('2028-03-05 09:00:00');

    Artisan::call('erepair:unclaimed-reminders', ['--tenant' => $this->otherTenant->id]);

    expect(UnclaimedReminder::withoutGlobalScopes()->count())->toBe(0);
});
