<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;
use Modules\ReturnableTransportItems\Models\RtiPickupRequest;
use Modules\ReturnableTransportItems\Models\RtiPortalLink;
use Modules\ReturnableTransportItems\Notifications\RtiCustodyStatementNotification;
use Modules\ReturnableTransportItems\Notifications\RtiPickupRequestedNotification;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    $this->klt = rtiKltType($this);
    $this->ibc = rtiIbcType($this);
    rtiUnit($this, $this->ibc['id'], 'IBC-000001');
    $this->customer->update(['email' => 'cliente.alfa@example.com']);

    // 100 KLT out since 1 May (45 days: 35 beyond the free days), 50 since 10 June, one IBC since 1 June.
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 50]], [], '2026-06-10')->assertCreated();
    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-06-01')->assertCreated();
});

/** Sends the statement and returns the token of the portal link. */
function rtiPortalToken(object $test): string
{
    Notification::fake();
    $url = (string) $test->postJson(RTI_API.'/statements/customer/'.$test->customer->id.'/send')->assertOk()->json('data.portal_url');

    return basename($url);
}

/** Calls the public portal as an anonymous visitor: the context of another company is active, only the token may select the company. */
function rtiAsVisitor(object $test): void
{
    $other = Tenant::create(['name' => 'Altra Azienda', 'legal_name' => 'Altra Azienda SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    app(TenantContext::class)->setTenant($other);
}

test('the statement lists what the customer holds with the free days left, the aging and the demurrage accrued', function (): void {
    $statement = $this->getJson(RTI_API.'/statements/customer/'.$this->customer->id)->assertOk()->json('data');
    $lines = collect($statement['lines']);

    expect($statement['counterparty']['name'])->toBe('Cliente Alfa')
        ->and($statement['as_of'])->toBe('2026-06-15')
        ->and($lines)->toHaveCount(3)
        ->and($lines->first()['container_type_code'])->toBe('KLT4328')
        ->and($lines->first()['days_held'])->toBe(45)
        ->and($lines->first()['overdue_days'])->toBe(35)
        ->and($lines->first()['is_overdue'])->toBeTrue()
        ->and($lines->first()['accrued'])->toEqual(1750)
        ->and($lines->firstWhere('serial_number', 'IBC-000001')['days_remaining'])->toBe(16)
        ->and($lines->firstWhere('serial_number', 'IBC-000001')['is_overdue'])->toBeFalse()
        ->and($statement['aging']['within_free'])->toEqual(51)
        ->and($statement['aging']['overdue_31_60'])->toEqual(100)
        ->and($statement['totals']['quantity'])->toEqual(151)
        ->and($statement['totals']['overdue_quantity'])->toEqual(100)
        ->and($statement['totals']['accrued']['EUR'])->toEqual(1750)
        ->and($statement['summary'])->toHaveCount(2);
});

test('the statement can be read as of another day', function (): void {
    $statement = $this->getJson(RTI_API.'/statements/customer/'.$this->customer->id.'?as_of=2026-05-20')->assertOk()->json('data');

    expect($statement['lines'])->toHaveCount(1)->and($statement['lines'][0]['days_held'])->toBe(19)->and($statement['lines'][0]['overdue_days'])->toBe(9);
});

test('the statement of a customer without items is empty', function (): void {
    $this->getJson(RTI_API.'/statements/customer/'.$this->secondCustomer->id)->assertOk()->assertJsonPath('data.lines', [])->assertJsonPath('data.totals.quantity', 0);
});

test('the statement is served as a PDF', function (): void {
    $this->mock(PdfGenerator::class, fn ($mock) => $mock->shouldReceive('render')->once()->withArgs(fn (string $view, array $data): bool => $view === 'rti::statement' && isset($data['statement'], $data['phrases']))->andReturn('%PDF-1.4 statement'));

    $response = $this->get(RTI_API.'/statements/customer/'.$this->customer->id.'?format=pdf');

    $response->assertOk()->assertHeader('Content-Type', 'application/pdf');
    expect($response->getContent())->toStartWith('%PDF');
});

test('sending the statement mails the PDF and the portal link and remembers the dispatch', function (): void {
    Notification::fake();
    $this->mock(PdfGenerator::class, fn ($mock) => $mock->shouldReceive('render')->andReturn('%PDF-1.4 statement'));

    $data = $this->postJson(RTI_API.'/statements/customer/'.$this->customer->id.'/send')->assertOk()->json('data');

    expect($data['sent'])->toBeTrue()->and($data['email'])->toBe('cliente.alfa@example.com')->and($data['portal_url'])->toContain('/rti-portal/');
    Notification::assertSentOnDemand(RtiCustodyStatementNotification::class, fn ($notification, array $channels, $notifiable): bool => $notifiable->routes['mail'] === 'cliente.alfa@example.com' && str_starts_with($notification->pdf, '%PDF'));
    expect(RtiPortalLink::query()->count())->toBe(1)
        ->and(RtiCustodyBalance::query()->where('counterparty_id', $this->customer->id)->whereNotNull('last_statement_sent_at')->count())->toBe(2);
});

test('a counterparty without an e-mail address cannot be sent the statement', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 5]], ['counterparty_id' => (string) $this->secondCustomer->id])->assertCreated();

    $this->postJson(RTI_API.'/statements/customer/'.$this->secondCustomer->id.'/send')->assertStatus(422)->assertJsonPath('code', 'COUNTERPARTY_HAS_NO_EMAIL');
});

test('the command sends the statements of the counterparties that hold items, only the overdue ones on request', function (): void {
    Notification::fake();
    $this->mock(PdfGenerator::class, fn ($mock) => $mock->shouldReceive('render')->andReturn('%PDF-1.4 statement'));
    $this->secondCustomer->update(['email' => 'beta@example.com']);
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 5]], ['counterparty_id' => (string) $this->secondCustomer->id], '2026-06-14')->assertCreated();

    $this->artisan('rti:send-custody-statements', ['--overdue-only' => true, '--tenant' => (string) $this->tenant->id])->assertSuccessful();
    Notification::assertSentOnDemandTimes(RtiCustodyStatementNotification::class, 1);

    $this->artisan('rti:send-custody-statements', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();
    Notification::assertSentOnDemandTimes(RtiCustodyStatementNotification::class, 3);
});

test('the portal shows the statement of the counterparty behind the link, whatever company is active', function (): void {
    $token = rtiPortalToken($this);
    rtiAsVisitor($this);

    $statement = $this->getJson('/api/v1/public/rti-portal/'.$token)->assertOk()->json('data');

    expect($statement['counterparty']['name'])->toBe('Cliente Alfa')->and($statement['lines'])->toHaveCount(3);
});

test('the portal refuses an unknown token and an expired link', function (): void {
    $token = rtiPortalToken($this);
    rtiAsVisitor($this);

    $this->getJson('/api/v1/public/rti-portal/'.str_repeat('x', 48))->assertNotFound()->assertJsonPath('code', 'PORTAL_LINK_INVALID');

    $this->travelTo('2026-07-20 09:00:00');
    $this->getJson('/api/v1/public/rti-portal/'.$token)->assertStatus(410)->assertJsonPath('code', 'PORTAL_LINK_EXPIRED');
});

test('the portal serves its texts in the language of the request', function (): void {
    $this->getJson('/api/v1/public/rti-portal/dictionary', ['Accept-Language' => 'de'])->assertOk()->assertJsonPath('data.REQUEST_BUTTON', 'Abholung anfordern');
});

test('the customer asks for a pickup of the empties from the portal and logistics is notified', function (): void {
    $token = rtiPortalToken($this);
    Notification::fake();
    rtiAsVisitor($this);

    $response = $this->postJson('/api/v1/public/rti-portal/'.$token.'/pickup-requests', [
        'requested_pickup_date' => '2026-06-18', 'preferred_time_window' => '08:00-12:00', 'notes' => 'Cancello sul retro',
        'items' => [['container_type_id' => $this->klt['id'], 'quantity' => 60], ['container_type_id' => $this->ibc['id'], 'serials' => ['IBC-000001']]],
    ])->assertCreated();

    $pickup = $response->json('data');
    expect($pickup['status'])->toBe('pending')->and($pickup['request_number'])->toStartWith('RTI-PUR-2026-')->and($pickup['requested_via'])->toBe('portal')
        ->and($pickup['items'])->toHaveCount(2)->and($pickup['items'][1]['quantity'])->toEqual(1)->and(strlen($pickup['public_token']))->toBe(48);

    Notification::assertSentTo($this->actor, RtiPickupRequestedNotification::class, fn ($notification): bool => $notification->requestNumber === $pickup['request_number'] && $notification->quantity === 61.0);

    $this->getJson('/api/v1/public/rti-portal/'.$token.'/pickup-requests')->assertOk()->assertJsonCount(1, 'data');
    expect(RtiPickupRequest::withoutGlobalScopes()->count())->toBe(1);
});

test('a pickup request cannot exceed what the customer holds nor name serials it does not have', function (): void {
    $token = rtiPortalToken($this);
    rtiAsVisitor($this);

    $this->postJson('/api/v1/public/rti-portal/'.$token.'/pickup-requests', ['requested_pickup_date' => '2026-06-18', 'items' => [['container_type_id' => $this->klt['id'], 'quantity' => 151]]])
        ->assertStatus(422)->assertJsonPath('code', 'PICKUP_EXCEEDS_CUSTODY');
    $this->postJson('/api/v1/public/rti-portal/'.$token.'/pickup-requests', ['requested_pickup_date' => '2026-06-18', 'items' => [['container_type_id' => $this->ibc['id'], 'serials' => ['IBC-999999']]]])
        ->assertStatus(422)->assertJsonPath('code', 'PICKUP_SERIAL_NOT_HELD');
});

test('a pickup request in the past is refused', function (): void {
    $token = rtiPortalToken($this);

    $this->postJson('/api/v1/public/rti-portal/'.$token.'/pickup-requests', ['requested_pickup_date' => '2026-06-01', 'items' => [['container_type_id' => $this->klt['id'], 'quantity' => 1]]])
        ->assertStatus(422)->assertJsonValidationErrors(['requested_pickup_date']);
});

test('logistics works the pickup queue: schedule on a route, complete or cancel', function (): void {
    $created = $this->postJson(RTI_API.'/pickup-requests', [
        'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'requested_pickup_date' => '2026-06-17',
        'items' => [['container_type_id' => $this->klt['id'], 'quantity' => 20]],
    ])->assertCreated()->json('data');

    expect($created['requested_via'])->toBe('internal')->and($created['counterparty_name'])->toBe('Cliente Alfa');
    $this->getJson(RTI_API.'/pickup-requests?open_only=1')->assertOk()->assertJsonCount(1, 'data');

    $this->postJson(RTI_API.'/pickup-requests/'.$created['id'].'/schedule', ['scheduled_for' => '2026-06-17', 'route_reference' => 'GIRO-MI-12'])->assertOk()
        ->assertJsonPath('data.status', 'scheduled_on_route')->assertJsonPath('data.route_reference', 'GIRO-MI-12')->assertJsonPath('data.scheduled_for', '2026-06-17');
    $this->postJson(RTI_API.'/pickup-requests/'.$created['id'].'/complete')->assertOk()->assertJsonPath('data.status', 'completed');

    $this->postJson(RTI_API.'/pickup-requests/'.$created['id'].'/cancel')->assertStatus(422)->assertJsonPath('code', 'PICKUP_NOT_OPEN');
    $this->getJson(RTI_API.'/pickup-requests?open_only=1')->assertOk()->assertJsonCount(0, 'data');
});

test('the dashboard summarizes the assets, the custody and the demurrage', function (): void {
    $dashboard = $this->getJson(RTI_API.'/dashboard')->assertOk()->json('data');

    expect($dashboard['units']['total'])->toBe(1)
        ->and($dashboard['units']['at_customers'])->toBe(1)
        ->and($dashboard['custody']['quantity_out'])->toEqual(151)
        ->and($dashboard['custody']['pool_quantity_out'])->toEqual(150)
        ->and($dashboard['custody']['overdue_quantity'])->toEqual(100)
        ->and($dashboard['custody']['overdue_units'])->toBe(0)
        ->and($dashboard['custody']['counterparties'])->toBe(1)
        ->and($dashboard['demurrage']['accrued_unbilled']['EUR'])->toEqual(1750)
        ->and($dashboard['top_holders'][0]['counterparty_name'])->toBe('Cliente Alfa');
});

test('a member reads the queue and the statement but cannot dispatch', function (): void {
    logisticsUser($this->tenant, 'member');

    $this->getJson(RTI_API.'/pickup-requests')->assertOk();
    $this->getJson(RTI_API.'/statements/customer/'.$this->customer->id)->assertOk();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 1]])->assertForbidden();
});
