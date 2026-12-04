<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\BondedWarehouses\Models\BondedMrnLot;
use Modules\BondedWarehouses\Models\BondedMrnLotProposal;
use Modules\Customs\Enums\DeclarationStatus;
use Modules\Customs\Enums\DeclarationType;
use Modules\Customs\Events\CustomsImportDeclarationAccepted;
use Modules\Customs\Models\CustomsDeclaration;
use Modules\Customs\Models\CustomsDeclarationItem;

require_once __DIR__.'/BondedWarehousesSupport.php';

uses(RefreshDatabase::class);

/**
 * An accepted customs declaration of the tenant with one item.
 *
 * @param  array<string, mixed>  $declaration
 * @param  array<string, mixed>  $item
 */
function bwCustomsDeclaration(object $test, string $mrn = '26IT000000000000A1', array $declaration = [], array $item = []): CustomsDeclaration
{
    $record = new CustomsDeclaration($declaration + [
        'declaration_type' => DeclarationType::Import, 'status' => DeclarationStatus::Accepted, 'trader_declaration_number' => 'TD-'.random_int(1000, 9999),
        'mrn' => $mrn, 'mrn_version' => 1, 'accepted_at' => '2027-07-09 09:00:00', 'language' => 'it',
    ]);
    $record->tenant_id = $test->tenant->id;
    $record->save();

    $line = new CustomsDeclarationItem($item + [
        'declaration_id' => $record->id, 'line_number' => 1, 'product_id' => $test->product->id, 'description' => 'Coffee beans', 'commodity_code' => '0901110000',
        'gross_mass' => 105, 'net_mass' => 100, 'additional_unit' => 100, 'statistical_value' => 1000, 'duty_rate' => 10, 'origin_country' => 'BR',
    ]);
    $line->tenant_id = $test->tenant->id;
    $line->save();

    return $record;
}

function bwAccepted(CustomsDeclaration $declaration, string $trigger = 'declaration_accepted'): void
{
    event(new CustomsImportDeclarationAccepted((string) $declaration->tenant_id, (string) $declaration->id, (string) $declaration->mrn, $trigger));
}

test('Customs publishes the event and the bonded warehouses subscribe to it', function (): void {
    expect(Event::hasListeners(CustomsImportDeclarationAccepted::class))->toBeTrue();
});

test('an accepted import declaration becomes one pending proposal per item, once', function (): void {
    bwSetUp($this);
    $authorization = bwAuthorization($this);
    $declaration = bwCustomsDeclaration($this);

    bwAccepted($declaration);
    bwAccepted($declaration, 'assessment_decision');

    $proposals = BondedMrnLotProposal::query()->withoutGlobalScopes()->where('tenant_id', $this->tenant->id)->get();
    expect($proposals)->toHaveCount(1);
    $proposal = $proposals->first();
    expect($proposal->status)->toBe('pending')->and($proposal->mrn)->toBe('26IT000000000000A1')->and($proposal->taric_hs_code)->toBe('0901110000')
        ->and($proposal->suggested_authorization_id)->toBe((string) $authorization->id)->and($proposal->suggested_quantity)->toBe('100.0000')
        ->and($proposal->trigger)->toBe('declaration_accepted')->and($proposal->entry_date->toDateString())->toBe('2027-07-09');
    expect(BondedMrnLot::query()->count())->toBe(0);
});

test('nothing is proposed for an export, a non accepted declaration or a tenant without a customs warehouse', function (): void {
    bwSetUp($this);
    $export = bwCustomsDeclaration($this, '26IT000000000000B1', ['declaration_type' => DeclarationType::Export]);
    $draft = bwCustomsDeclaration($this, '26IT000000000000B2', ['status' => DeclarationStatus::Draft]);
    $import = bwCustomsDeclaration($this, '26IT000000000000B3');

    foreach ([$export, $draft, $import] as $declaration) {
        bwAccepted($declaration);
    }
    expect(BondedMrnLotProposal::query()->withoutGlobalScopes()->count())->toBe(0);

    bwAuthorization($this, ['regime_type' => 'VatDepot_Art50Bis']);
    bwAccepted($import);
    expect(BondedMrnLotProposal::query()->withoutGlobalScopes()->count())->toBe(0);
});

test('the keeper confirms a proposal into the MRN ledger and cannot confirm it twice', function (): void {
    bwSetUp($this);
    $authorization = bwAuthorization($this);
    bwAccepted(bwCustomsDeclaration($this));
    $proposal = BondedMrnLotProposal::query()->withoutGlobalScopes()->firstOrFail();

    $list = $this->getJson(BW_API.'/mrn-proposals?status=pending')->assertOk()->json('data');
    expect($list)->toHaveCount(1)->and($list[0]['id'])->toBe((string) $proposal->id);

    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/confirm", [])->assertUnprocessable();
    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/confirm", ['authorization_id' => $authorization->id, 'vat_rate_percent' => 22])->assertCreated();

    $lot = BondedMrnLot::query()->firstOrFail();
    expect($lot->mrn_number)->toBe('26IT000000000000A1')->and($lot->declaration_type->value)->toBe('IM7')->and((float) $lot->initial_quantity)->toBe(100.0)
        ->and((float) $lot->suspended_duty_amount)->toBe(100.0)->and((float) $lot->suspended_vat_amount)->toBe(242.0);
    expect($proposal->refresh()->status)->toBe('registered')->and($proposal->bonded_mrn_lot_id)->toBe((string) $lot->id);

    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/confirm", ['authorization_id' => $authorization->id, 'vat_rate_percent' => 22])->assertStatus(409);
    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/reject", [])->assertStatus(409);
    expect(BondedMrnLot::query()->count())->toBe(1);
});

test('a proposal without a quantity needs one and a rejected proposal registers nothing', function (): void {
    bwSetUp($this);
    $authorization = bwAuthorization($this);
    bwAccepted(bwCustomsDeclaration($this, '26IT000000000000C1', [], ['additional_unit' => null]));
    $proposal = BondedMrnLotProposal::query()->withoutGlobalScopes()->firstOrFail();
    expect($proposal->suggested_quantity)->toBeNull();

    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/confirm", ['authorization_id' => $authorization->id, 'vat_rate_percent' => 22])->assertUnprocessable();
    expect($proposal->refresh()->status)->toBe('pending');
    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/confirm", ['authorization_id' => $authorization->id, 'vat_rate_percent' => 22, 'quantity' => 50])->assertCreated();

    bwAccepted(bwCustomsDeclaration($this, '26IT000000000000C2'));
    $second = BondedMrnLotProposal::query()->withoutGlobalScopes()->where('mrn', '26IT000000000000C2')->firstOrFail();
    $this->postJson(BW_API."/mrn-proposals/{$second->id}/reject", ['reason' => 'Free circulation'])->assertOk()->assertJsonPath('data.status', 'rejected');
    expect(BondedMrnLot::query()->count())->toBe(1);
});

test('another company never sees or confirms the proposals of this one', function (): void {
    bwSetUp($this);
    $authorization = bwAuthorization($this);
    bwAccepted(bwCustomsDeclaration($this));
    $proposal = BondedMrnLotProposal::query()->withoutGlobalScopes()->firstOrFail();

    $this->actor = treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(BW_API.'/mrn-proposals')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/confirm", ['authorization_id' => $authorization->id, 'vat_rate_percent' => 22])->assertStatus(422);
    $this->postJson(BW_API."/mrn-proposals/{$proposal->id}/reject", [])->assertNotFound();
    expect($proposal->refresh()->status)->toBe('pending');
});

test('with the opt-in an unambiguous proposal is registered at once', function (): void {
    bwSetUp($this);
    config(['bonded_warehouses.auto_register_from_customs' => true, 'bonded_warehouses.auto_register_vat_rate_percent' => 22.0]);
    bwAuthorization($this);

    bwAccepted(bwCustomsDeclaration($this));

    $proposal = BondedMrnLotProposal::query()->withoutGlobalScopes()->firstOrFail();
    expect($proposal->status)->toBe('registered')->and(BondedMrnLot::query()->withoutGlobalScopes()->count())->toBe(1);

    config(['bonded_warehouses.auto_register_vat_rate_percent' => null]);
    bwAccepted(bwCustomsDeclaration($this, '26IT000000000000D1'));
    expect(BondedMrnLotProposal::query()->withoutGlobalScopes()->where('mrn', '26IT000000000000D1')->value('status'))->toBe('pending');
});
