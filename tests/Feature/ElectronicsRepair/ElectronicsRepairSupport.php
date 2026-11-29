<?php

declare(strict_types=1);

use App\Models\Tenant;
use Database\Seeders\ElectronicsRepairReferenceSeeder;
use Modules\ElectronicsRepair\Domain\ValueObjects\DiagnosticPoints;
use Modules\ElectronicsRepair\Domain\ValueObjects\ImeiNumber;
use Modules\ElectronicsRepair\Models\PartVariant;
use Modules\ElectronicsRepair\Models\RepairTicket;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const ER_API = '/api/v1/erepair';
const ER_PUBLIC = '/api/v1/erepair/public';
const ER_SIGNATURE = 'data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNkYPhfDwAChwGA60e6kgAAAABJRU5ErkJggg==';

/**
 * Builders of the repair shop tests (Mod 396): an Italian company, a member signed in with a role, the sample TAC catalogue and tickets /
 * parts created through the API. The clock stands on Tuesday 1 February 2028, 09:00.
 */
function erSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2028-02-01 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Repair Lab '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Repair Lab Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Other Lab', 'legal_name' => 'Other Lab Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new ElectronicsRepairReferenceSeeder)->run();
    $test->actor = treasuryActor($test, $role);
}

/** A 15 digit IMEI of a TAC with the right Luhn check digit. */
function erImei(string $tac = '35332510', string $serial = '123456'): string
{
    $body = $tac.$serial;

    for ($check = 0; $check <= 9; $check++) {
        if (ImeiNumber::luhn($body.$check)) {
            return $body.$check;
        }
    }

    throw new RuntimeException('No check digit found.');
}

/**
 * @return array<string, string>
 */
function erChecklist(string $result = 'ok'): array
{
    return array_fill_keys(DiagnosticPoints::KEYS, $result);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function erIntakePayload(array $overrides = []): array
{
    return array_merge([
        'customer_name' => 'Marta Rossi', 'customer_phone' => '+393331112222', 'customer_locale' => 'it', 'notify_channel' => 'sms',
        'device_type' => 'SMARTPHONE', 'imei_or_serial' => erImei(), 'fmi_status' => 'OFF', 'damage_type' => 'SCREEN',
        'passcode' => '4821', 'pattern' => [0, 3, 6, 7], 'auto_wipe_on_pickup' => true,
        'signature_image' => ER_SIGNATURE, 'quoted_amount' => 120, 'checklist' => erChecklist(),
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function erTicket(object $test, array $overrides = []): RepairTicket
{
    $id = (string) $test->postJson(ER_API.'/tickets', erIntakePayload($overrides))->assertCreated()->json('data.ticket.id');

    return RepairTicket::query()->findOrFail($id);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function erVariant(object $test, array $overrides = []): PartVariant
{
    $id = (string) $test->postJson(ER_API.'/parts', array_merge([
        'sku' => 'OLED-IP13', 'barcode' => '8001234567890', 'part_name' => 'Display iPhone 13 Soft OLED', 'device_model' => 'iPhone 13',
        'quality_tier' => 'SoftOLED', 'drawer_bin' => 'A2', 'stock_quantity' => 3, 'reorder_level' => 1, 'retail_price' => 89, 'b2b_price' => 70,
        'supplier_warranty_months' => 12, 'supplier_name' => 'Parts Srl',
    ], $overrides))->assertCreated()->json('data.id');

    return PartVariant::query()->findOrFail($id);
}

/** A ticket that went through the bench: in repair, then completed and ready for pickup. */
function erReadyTicket(object $test, array $overrides = []): RepairTicket
{
    $ticket = erTicket($test, $overrides);
    $test->postJson(ER_API.'/tickets/'.$ticket->id.'/move', ['status' => 'in_progress'])->assertOk();
    $test->postJson(ER_API.'/tickets/'.$ticket->id.'/complete', ['results' => erChecklist()])->assertOk();

    return $ticket->refresh();
}
