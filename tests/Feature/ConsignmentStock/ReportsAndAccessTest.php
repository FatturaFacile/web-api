<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;
use Modules\ConsignmentStock\Models\ConsignmentStockLotPosition;

require_once __DIR__.'/ConsignmentStockSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => csSetUp($this));

test('the dashboard splits our goods at customers from the supplier goods at our premises', function (): void {
    $out = csAgreement($this);
    csDispatch($this, $out, 20, now()->subDays(40)->toDateString());
    csSetDeadline($out, now()->addDays(20)->toDateString());

    $supplier = csSupplier($this);
    $in = csAgreement($this, $supplier, ['direction' => 'inbound_from_supplier']);
    csDispatch($this, $in, 10, now()->toDateString(), ['supplier_ddt_number' => 'FORN-1', 'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 10, 'unit_price' => 12]]]);

    $this->getJson(CS_API.'/dashboard')->assertOk()
        ->assertJsonPath('data.currency', 'EUR')
        // 20 pieces at the cost of 10
        ->assertJsonPath('data.our_stock_at_third_parties_value', 200)
        ->assertJsonPath('data.balance_sheet_value', 200)
        // 10 pieces at the agreed price of 12
        ->assertJsonPath('data.third_party_stock_at_our_premises_value', 120)
        ->assertJsonPath('data.insurance_only_value', 120)
        ->assertJsonPath('data.expiring_soon_count', 1)
        ->assertJsonPath('data.expiring_soon_value', 200)
        ->assertJsonPath('data.overdue_count', 0)
        ->assertJsonPath('data.open_lots_count', 2)
        ->assertJsonCount(2, 'data.by_agreement');
});

test('the valuation keeps the own goods on the balance sheet and the supplier goods insurance only', function (): void {
    $out = csAgreement($this);
    csDispatch($this, $out, 20, now()->toDateString());
    $supplier = csSupplier($this);
    $in = csAgreement($this, $supplier, ['direction' => 'inbound_from_supplier']);
    csDispatch($this, $in, 10, now()->toDateString(), ['supplier_ddt_number' => 'FORN-1', 'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 10, 'unit_price' => 12]]]);

    $response = $this->getJson(CS_API.'/valuation')->assertOk()
        ->assertJsonPath('data.balance_sheet.our_stock_at_third_parties_value', 200)
        ->assertJsonPath('data.insurance_only.third_party_stock_at_our_premises_value', 120)
        ->assertJsonPath('data.legal_basis_note_key', 'CONSIGNMENT.LEGAL.IT_EU.VALUATION')
        ->assertJsonCount(2, 'data.lines');

    $treatments = collect($response->json('data.lines'))->pluck('treatment', 'direction')->all();
    expect($treatments)->toBe(['outbound_at_customer' => 'balance_sheet', 'inbound_from_supplier' => 'insurance_only']);
});

test('the lots carry the traffic light and the days left and can be filtered by it', function (): void {
    $green = csAgreement($this);
    csDispatch($this, $green, 1, now()->toDateString());
    $amber = csAgreement($this);
    csDispatch($this, $amber, 1, now()->toDateString());
    csSetDeadline($amber, now()->addDays(20)->toDateString());
    $red = csAgreement($this);
    csDispatch($this, $red, 1, now()->toDateString());
    csSetDeadline($red, now()->addDays(3)->toDateString());
    $overdue = csAgreement($this);
    csDispatch($this, $overdue, 1, now()->toDateString());
    csSetDeadline($overdue, now()->subDays(4)->toDateString());

    $all = $this->getJson(CS_API.'/lots')->assertOk()->assertJsonCount(4, 'data');
    expect(collect($all->json('data'))->pluck('traffic_light')->all())->toBe(['red', 'red', 'amber', 'green'])
        ->and($all->json('data.0.days_remaining'))->toBe(-4)
        ->and($all->json('data.3.days_remaining'))->toBe(365);

    $this->getJson(CS_API.'/lots?traffic_light=red')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(CS_API.'/lots?traffic_light=amber')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.days_remaining', 20);
    $this->getJson(CS_API.'/lots?traffic_light=green')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CS_API.'/lots?agreement_id='.$green)->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CS_API.'/lots?direction=inbound_from_supplier')->assertOk()->assertJsonCount(0, 'data');
});

test('the register lists the movements in order with the INTRASTAT flag of a cross-border EU call-off stock', function (): void {
    $partner = tfrCustomer((string) $this->tenant->id, 'Kunde GmbH');
    $partner->forceFill(['country' => 'DE', 'vat_number' => 'DE123456789'])->save();

    $agreement = csAgreement($this, $partner);
    $dispatch = csDispatch($this, $agreement, 10, now()->toDateString());
    $this->postJson(CS_API.'/agreements/'.$agreement.'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 4]],
    ])->assertCreated();

    $response = $this->getJson(CS_API.'/register')->assertOk()->assertJsonCount(2, 'data');
    expect($response->json('data.0.entry_number'))->toBe(1)
        ->and($response->json('data.0.movement_type'))->toBe('dispatch')
        ->and($response->json('data.0.intrastat_section'))->toBe('intra_1_sexies')
        ->and($response->json('data.0.partner_country'))->toBe('DE')
        ->and($response->json('data.0.ddt_number'))->toBe($dispatch['ddt_number'])
        ->and($response->json('data.1.movement_type'))->toBe('consumption')
        ->and($response->json('data.1.entry_number'))->toBe(2)
        ->and($response->json('data.0.fiscal_note'))->toContain('41-bis');

    $this->getJson(CS_API.'/register?intrastat_section=intra_1_sexies')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson(CS_API.'/register?movement_type=consumption')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(CS_API.'/register?from='.now()->addDay()->toDateString())->assertOk()->assertJsonCount(0, 'data');
});

test('a domestic movement carries no INTRASTAT flag and a passive cross-border receipt is section 2-quinquies', function (): void {
    $domestic = csAgreement($this);
    csDispatch($this, $domestic, 1, now()->toDateString());
    expect(ConsignmentRegisterEntry::query()->firstOrFail()->intrastat_section)->toBeNull();

    $supplier = tfrCustomer((string) $this->tenant->id, 'Lieferant GmbH');
    $supplier->forceFill(['country' => 'DE', 'type' => 'supplier'])->save();
    $in = csAgreement($this, $supplier, ['direction' => 'inbound_from_supplier']);
    csDispatch($this, $in, 3, now()->toDateString(), ['supplier_ddt_number' => 'DE-77']);

    expect(ConsignmentRegisterEntry::query()->where('agreement_id', $in)->firstOrFail()->intrastat_section->value)->toBe('intra_2_quinquies');
});

test('the register exports as CSV and as PDF', function (): void {
    $agreement = csAgreement($this);
    $dispatch = csDispatch($this, $agreement, 10, now()->toDateString());

    $csv = $this->get(CS_API.'/register/export?format=csv')->assertOk();
    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->getContent())->toContain('entry_number;entry_date')->toContain($dispatch['ddt_number']);

    $this->mock(PdfGenerator::class, function ($mock): void {
        $mock->shouldReceive('render')->once()->withArgs(fn (string $view, array $data): bool => $view === 'consignment-stock::register' && count($data['rows']) === 1)->andReturn('%PDF-1.7');
    });

    $pdf = $this->get(CS_API.'/register/export?format=pdf')->assertOk();
    expect($pdf->headers->get('Content-Type'))->toContain('application/pdf')->and($pdf->getContent())->toStartWith('%PDF');
});

test('a row of the register is never changed or deleted', function (): void {
    $agreement = csAgreement($this);
    csDispatch($this, $agreement, 1, now()->toDateString());
    $entry = ConsignmentRegisterEntry::query()->firstOrFail();

    expect(fn () => $entry->forceFill(['quantity_loaded' => 99])->save())->toThrow(LogicException::class)
        ->and(fn () => $entry->delete())->toThrow(LogicException::class);
});

test('the data of another company is invisible', function (): void {
    $other = Tenant::create(['name' => 'Altra Srl', 'legal_name' => 'Altra Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $context = app(TenantContext::class);
    $context->setTenant($other);
    $foreign = ConsignmentAndApprovalStockAgreement::create([
        'partner_id' => (string) Str::uuid7(), 'agreement_number' => 'CSA-X-1', 'direction' => 'outbound_at_customer',
        'agreement_type' => 'consignment_call_off_stock', 'fiscal_jurisdiction' => 'IT_EU', 'status' => 'active',
    ]);
    $context->setTenant($this->tenant);

    $this->getJson(CS_API.'/agreements/'.$foreign->id)->assertNotFound();
    $this->getJson(CS_API.'/agreements')->assertOk()->assertJsonCount(0, 'data');
    expect(ConsignmentStockLotPosition::query()->count())->toBe(0);
});

test('a member of the company reads but cannot write', function (): void {
    $agreement = csAgreement($this);
    logisticsUser($this->tenant, 'member');

    $this->getJson(CS_API.'/agreements')->assertOk();
    $this->postJson(CS_API.'/agreements', ['partner_id' => (string) $this->customer->id, 'direction' => 'outbound_at_customer', 'agreement_type' => 'loan_for_use'])->assertForbidden();
    $this->postJson(CS_API.'/agreements/'.$agreement.'/dispatch', ['lines' => [['product_id' => (string) $this->product->id, 'quantity' => 1]]])->assertForbidden();
});

test('the errors are returned in the language of the user', function (): void {
    $agreement = csAgreement($this);

    $this->actor->forceFill(['locale' => 'de'])->save();
    $this->postJson(CS_API.'/agreements/'.$agreement.'/dispatch', [
        'origin_warehouse_id' => (string) $this->main->id, 'lines' => [['product_id' => (string) $this->product->id, 'quantity' => 5000]],
    ])->assertStatus(422)->assertJsonPath('code', 'DISPATCH_REFUSED');

    $this->postJson(CS_API.'/agreements/'.$agreement.'/consumption', [
        'mode' => 'direct', 'lines' => [['product_id' => (string) $this->product->id, 'consumed_qty' => 1]],
    ])->assertStatus(422)->assertJsonPath('detail', 'Zu wenig offene Menge beim Partner: 1 angefordert, 0 verfügbar.');
});
