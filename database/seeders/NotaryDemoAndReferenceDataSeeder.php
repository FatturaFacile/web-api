<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\NotaryVertical\Application\Services\DossierService;
use Modules\NotaryVertical\Application\Services\LedgerService;
use Modules\NotaryVertical\Application\Services\MuiService;
use Modules\NotaryVertical\Domain\Enums\DossierStatus;
use Modules\NotaryVertical\Models\DeedDossier;

/**
 * Demo data of the notary vertical (Mod 361), for every existing company that has no deed dossier yet: an Italian first-home sale that is stipulated,
 * entered in the repertory, liquidated for the MUI and paid in on the dedicated account (tax advances, price escrow and fees), and a Ticino sale still in
 * the drafting. The dictionary and the fee brackets come from NotaryVerticalDictionarySeeder. Idempotent. Not part of TestingSeeder.
 */
final class NotaryDemoAndReferenceDataSeeder extends Seeder
{
    public function run(): void
    {
        $this->call(NotaryVerticalDictionarySeeder::class);

        $context = app(TenantContext::class);

        foreach (Tenant::query()->get() as $tenant) {
            $context->runWithTenant($tenant, fn () => $this->seedTenant($tenant));
        }
    }

    private function seedTenant(Tenant $tenant): void
    {
        if (DeedDossier::query()->exists()) {
            return;
        }

        $tenantId = (string) $tenant->id;
        $client = Contact::query()->create(['tenant_id' => $tenantId, 'type' => 'customer', 'company_name' => 'Immobiliare Aurora Srl', 'country' => 'IT']);
        $dossiers = app(DossierService::class);

        $sale = $dossiers->create([
            'jurisdiction' => 'IT', 'category' => 'real_estate_conveyance', 'property_scenario' => 'prima_casa', 'notary_name' => 'Notaio Demo', 'notary_code' => 'NOT-DEMO',
            'client_contact_id' => (string) $client->id, 'client_is_withholding_agent' => true, 'declared_value' => 250000, 'mortgage_amount' => 150000, 'prezzo_valore' => true,
            'notes' => 'Demo dossier',
        ], null);
        $id = (string) $sale->id;
        $dossiers->replaceParties($id, [
            ['role' => 'seller', 'name' => 'Marco Bianchi', 'fiscal_code' => 'BNCMRC70A01H501X', 'marital_regime' => 'comunione'],
            ['role' => 'buyer', 'name' => 'Laura Verdi', 'fiscal_code' => 'VRDLRA85M41F205Z', 'marital_regime' => 'separazione'],
            ['role' => 'bank_representative', 'name' => 'Banca Demo SpA', 'is_company' => true],
        ]);
        $dossiers->replaceAssets($id, [
            ['asset_type' => 'real_estate', 'description' => 'Apartment, via Roma 1', 'foglio' => '12', 'particella' => '345', 'subalterno' => '6', 'cadastral_category' => 'A/2', 'cadastral_income' => 800, 'declared_price' => 240000],
            ['asset_type' => 'real_estate', 'description' => 'Garage', 'foglio' => '12', 'particella' => '345', 'subalterno' => '9', 'cadastral_category' => 'C/6', 'cadastral_income' => 50, 'is_appurtenance' => true, 'declared_price' => 10000],
        ]);
        $dossiers->replaceChecklist($id, array_merge(
            array_map(static fn (string $type): array => ['item_type' => $type, 'status' => 'verified', 'reference' => 'DEMO-'.strtoupper($type)], (array) config('notary_vertical.ledger.checklist_items_real_estate')),
            [['item_type' => 'payment_trace', 'status' => 'received', 'instrument_kind' => 'assegno_circolare', 'serial_number' => '0123456789', 'bank_name' => 'Banca Demo SpA', 'amount' => 100000]],
        ));
        $dossiers->assessAml($id, ['identity_verified' => true, 'beneficial_owners' => [['name' => 'Laura Verdi', 'fiscal_code' => 'VRDLRA85M41F205Z', 'ownership_percentage' => 100]]]);
        $dossiers->transition($id, DossierStatus::DUE_DILIGENCE);
        $dossiers->transition($id, DossierStatus::READY_FOR_DEED);
        $dossiers->stipulate($id, null, true);
        $mui = app(MuiService::class)->generate($id);

        app(LedgerService::class)->registerIncomingPayment([
            'dossier_id' => $id,
            'amount' => (float) $mui->total_taxes + 100000 + 4000,
            'tax_advance' => (float) $mui->total_taxes,
            'price_escrow' => 100000,
            'fees' => 4000,
            'value_date' => now()->toDateString(),
            'bank_reference' => 'DEMO-WIRE-1',
            'counterparty' => $client->company_name,
            'escrow_beneficiary' => 'Marco Bianchi',
        ], null);

        $swiss = $dossiers->create([
            'jurisdiction' => 'CH', 'canton' => 'TI', 'category' => 'real_estate_conveyance', 'notary_name' => 'Notaio Demo TI', 'notary_code' => 'NOT-DEMO-TI',
            'declared_value' => 850000, 'acquisition_price' => 500000, 'investments' => 40000, 'holding_years' => 12,
        ], null);
        $dossiers->replaceParties((string) $swiss->id, [
            ['role' => 'seller', 'name' => 'Giulia Rossi'],
            ['role' => 'buyer', 'name' => 'Immobiliare Lugano SA', 'is_company' => true, 'uid' => 'CHE-123.456.789'],
        ]);
        $dossiers->replaceAssets((string) $swiss->id, [
            ['asset_type' => 'real_estate', 'description' => 'Villa, Lugano', 'egrid' => 'CH123456789012', 'grundbuch_folio' => 'LUG-4521', 'declared_price' => 850000],
        ]);
    }
}
