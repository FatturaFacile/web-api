<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\Invoice;
use App\Models\Product;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\PublicAdministrationDictionarySeeder;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\PublicAdministration\Application\Services\NsoOrderIngestionService;
use Modules\PublicAdministration\Domain\Enums\NsoCycle;
use Modules\PublicAdministration\Domain\Exceptions\NsoOrderException;
use Modules\PublicAdministration\Models\IpaOffice;
use Modules\PublicAdministration\Models\NsoOrder;
use Modules\PublicAdministration\Models\NsoOrderEvent;
use Modules\PublicAdministration\Models\NsoOrderLine;

/*
|--------------------------------------------------------------------------
| Builders of the public administration tests (Issue #285)
|--------------------------------------------------------------------------
| An Italian company (VAT 00811720580) with an open 2027 fiscal calendar, a member signed in on the API, the global dictionary of the PA group seeded (the
| tests read its English texts) and the clock on 15 March 2027. The files are named after what they assert: the helpers here are shared through require_once.
*/

const PAX_CIG = 'Z1A2B3C4D5';
const PAX_CIG_2 = '8123456789';
const PAX_CUP = 'J12F20000230001';
const PAX_CUP_2 = 'B11A20000100001';
const PAX_API = '/api/v1/public-administration';

/** The open data file of the IPA registry: two offices and a row without a valid office code. */
const PAX_IPA_FILE = "Cod_uni_ou\tDes_ou\tcod_amm\tDes_amm\tCf\tComune\tProvincia\tSanitario\n"
    ."UFABCD\tServizio fatturazione\tc_h501\tASL Roma 1\t02438750586\tRoma\tRM\tSi\n"
    ."UFXYZ1\tUfficio acquisti\tc_h502\tComune di Milano\t01199250158\tMilano\tMI\tNo\n"
    ."BAD\tIgnored\tc_h503\tNo code\t\t\t\t\n";

/**
 * Writes the content in a temporary file with the extension and returns its path (the caller removes it).
 */
function paxIpaFile(string $content, string $extension = 'txt'): string
{
    $path = (string) tempnam(sys_get_temp_dir(), 'ipa');
    rename($path, $path.'.'.$extension);
    file_put_contents($path.'.'.$extension, $content);

    return $path.'.'.$extension;
}

/**
 * Creates the company and its member. The IPA remote service is off, so no test depends on the network.
 */
function paxSetUp(object $test, string $role = 'admin', bool $signIn = true): void
{
    $test->travelTo('2027-03-15 10:00:00');
    config(['public_administration.ipa.remote_enabled' => false, 'public_administration.require_cup' => true]);
    app()->setLocale('en');

    $test->tenant = paxTenant('Rossi Srl', '00811720580');
    $test->user = paxUser($test->tenant, $role);
    app(TenantContext::class)->setTenant($test->tenant);
    fiscalCalendar($test->tenant, 2027);
    $test->seed(PublicAdministrationDictionarySeeder::class);

    if ($signIn) {
        paxActAs($test, $test->user, $test->tenant);
    }
}

function paxTenant(string $name, string $vat): Tenant
{
    return Tenant::create([
        'name' => $name,
        'legal_name' => $name,
        'vat_number' => $vat,
        'fiscal_code' => $vat,
        'country' => 'IT',
        'default_currency' => 'EUR',
        'iban' => 'IT60X0542811101000000123456',
        'pec_email' => Str::slug($name).'@pec.example.it',
        'sdi_channel' => 'manual',
        'settings' => ['street' => 'Via Verdi 1', 'postal_code' => '20121', 'city' => 'Milano', 'province' => 'MI'],
    ]);
}

function paxUser(Tenant $tenant, string $role = 'admin'): User
{
    $user = User::create(['name' => 'Ada '.Str::random(4), 'email' => Str::uuid().'@example.com', 'password' => 'secret123', 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

/**
 * Signs the member in on the company for the next requests of the test.
 */
function paxActAs(object $test, User $user, Tenant $tenant): void
{
    Sanctum::actingAs($user);
    $test->withHeaders(['X-Tenant-Id' => (string) $tenant->id, 'X-Language-Code' => 'en']);
    app(TenantContext::class)->setTenant($tenant);
}

/**
 * A customer of the company with its billing address: a public administration with the office code UFABCD unless said otherwise.
 *
 * @param  array<string, mixed>  $attributes
 */
function paxContact(Tenant $tenant, array $attributes = []): Contact
{
    $contact = Contact::create(array_merge([
        'tenant_id' => $tenant->id,
        'country' => 'IT',
        'company_name' => 'ASL Roma 1',
        'vat_number' => '02438750586',
        'sdi_code' => 'UFABCD',
    ], $attributes));
    $contact->addresses()->create(['tenant_id' => $tenant->id, 'type' => 'billing', 'street' => 'Via Dante 2', 'postal_code' => '00100', 'city' => 'Roma', 'country' => 'IT']);

    return $contact;
}

/**
 * An office of the IPA registry, in the cache of the company.
 *
 * @param  array<string, mixed>  $attributes
 */
function paxOffice(array $attributes = []): IpaOffice
{
    return IpaOffice::query()->create(array_merge([
        'office_code' => 'UFABCD',
        'office_name' => 'Servizio fatturazione',
        'administration_code' => 'c_h501',
        'administration_name' => 'ASL Roma 1',
        'status' => 'active',
        'e_invoicing_active' => true,
        'is_healthcare' => false,
        'source' => 'import',
        'synced_at' => now(),
    ], $attributes));
}

/**
 * A product of the company's catalogue (the SKU and the barcode are what the lines of an NSO order are matched by).
 */
function paxProduct(string $sku, ?string $barcode = null): Product
{
    return Product::create([
        'tenant_id' => test()->tenant->id,
        'sku' => $sku,
        'barcode' => $barcode,
        'name' => 'Product '.$sku,
        'cost_price' => 10,
        'sale_price' => 25,
        'tax_rate' => 22,
    ]);
}

/**
 * An issued sales invoice written directly (the lines keep the order of their creation).
 *
 * @param  array<string, mixed>  $attributes
 * @param  list<array<string, mixed>>|null  $items
 */
function paxInvoice(Contact $contact, array $attributes = [], ?array $items = null): Invoice
{
    static $number = 0;
    $number++;

    $invoice = Invoice::create(array_merge([
        'tenant_id' => $contact->tenant_id,
        'contact_id' => $contact->id,
        'invoice_type' => 'sdi_electronic',
        'invoice_number' => sprintf('INV-2027-%04d', $number),
        'date' => '2027-03-01',
        'due_date' => '2027-03-31',
        'currency' => 'EUR',
        'total_net' => 100,
        'total_tax' => 22,
        'total_gross' => 122,
        'jurisdiction' => 'IT',
    ], $attributes));

    foreach ($items ?? [[]] as $item) {
        $invoice->items()->create(array_merge(['description' => 'Consulting', 'quantity' => 1, 'unit_price' => 100, 'tax_rate' => 22, 'line_total' => 100], $item));
    }

    return $invoice->load(['tenant', 'contact.addresses', 'items']);
}

/**
 * A UBL 2.1 order of the NSO addressed to the company (VAT 00811720580) by a healthcare entity.
 *
 * @param  array<string, mixed>  $options  root, id, date, related, note, profile,buyer_endpoint ([scheme, id]), buyer_vat, buyer_fiscal_code, buyer_name, supplier_vat, cig, cup, commessa, lines
 *                                         (each: id, qty, price, vat, sku, buyer_code, gtin, aic, dm, name, cig, cup)
 */
function paxOrderXml(array $options = []): string
{
    $o = $options + [
        'root' => 'Order',
        'id' => 'ORD-9001',
        'date' => '2027-03-10',
        'related' => null,
        'note' => null,
        'profile' => 'urn:fdc:peppol.eu:poacc:bis:ordering:3',
        'buyer_endpoint' => ['0201', 'UFABCD'],
        'buyer_vat' => 'IT02438750586',
        'buyer_fiscal_code' => null,
        'buyer_name' => 'ASL Roma 1',
        'supplier_vat' => 'IT00811720580',
        'cig' => null,
        'cup' => null,
        'commessa' => null,
        'lines' => [['id' => '1', 'qty' => '10', 'price' => '25.00', 'sku' => 'SKU-A']],
    ];

    $cbc = 'urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2';
    $cac = 'urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2';
    $references = '';

    foreach (['CIG' => $o['cig'], 'CUP' => $o['cup']] as $type => $code) {
        if ($code !== null) {
            $references .= '<cac:AdditionalDocumentReference><cbc:ID>'.$code.'</cbc:ID><cbc:DocumentTypeCode>'.$type.'</cbc:DocumentTypeCode></cac:AdditionalDocumentReference>';
        }
    }

    if ($o['commessa'] !== null) {
        $references .= '<cac:Contract><cbc:ID>'.$o['commessa'].'</cbc:ID></cac:Contract>';
    }

    if ($o['related'] !== null) {
        $references .= '<cac:OrderReference><cbc:ID>'.$o['related'].'</cbc:ID></cac:OrderReference>';
    }

    $buyer = '<cac:BuyerCustomerParty><cac:Party>'
        .($o['buyer_endpoint'] !== null ? '<cbc:EndpointID schemeID="'.$o['buyer_endpoint'][0].'">'.$o['buyer_endpoint'][1].'</cbc:EndpointID>' : '')
        .'<cac:PartyTaxScheme><cbc:CompanyID>'.$o['buyer_vat'].'</cbc:CompanyID></cac:PartyTaxScheme>'
        .'<cac:PartyLegalEntity><cbc:RegistrationName>'.$o['buyer_name'].'</cbc:RegistrationName>'
        .($o['buyer_fiscal_code'] !== null ? '<cbc:CompanyID>'.$o['buyer_fiscal_code'].'</cbc:CompanyID>' : '').'</cac:PartyLegalEntity>'
        .'</cac:Party></cac:BuyerCustomerParty>';
    $seller = '<cac:SellerSupplierParty><cac:Party><cbc:EndpointID schemeID="9906">'.preg_replace('/\D/', '', (string) $o['supplier_vat']).'</cbc:EndpointID>'
        .'<cac:PartyTaxScheme><cbc:CompanyID>'.$o['supplier_vat'].'</cbc:CompanyID></cac:PartyTaxScheme>'
        .'<cac:PartyLegalEntity><cbc:RegistrationName>Rossi Srl</cbc:RegistrationName></cac:PartyLegalEntity></cac:Party></cac:SellerSupplierParty>';

    $lines = '';

    foreach ($o['lines'] as $index => $line) {
        $quantity = (string) ($line['qty'] ?? '1');
        $price = (string) ($line['price'] ?? '0.00');
        $item = '<cbc:Name>'.($line['name'] ?? 'Item '.($index + 1)).'</cbc:Name>'
            .(isset($line['buyer_code']) ? '<cac:BuyersItemIdentification><cbc:ID>'.$line['buyer_code'].'</cbc:ID></cac:BuyersItemIdentification>' : '')
            .(isset($line['sku']) ? '<cac:SellersItemIdentification><cbc:ID>'.$line['sku'].'</cbc:ID></cac:SellersItemIdentification>' : '')
            .(isset($line['gtin']) ? '<cac:StandardItemIdentification><cbc:ID schemeID="0160">'.$line['gtin'].'</cbc:ID></cac:StandardItemIdentification>' : '')
            .'<cac:ClassifiedTaxCategory><cbc:Percent>'.($line['vat'] ?? '22').'</cbc:Percent></cac:ClassifiedTaxCategory>'
            .(isset($line['aic']) ? '<cac:AdditionalItemProperty><cbc:Name>AIC</cbc:Name><cbc:Value>'.$line['aic'].'</cbc:Value></cac:AdditionalItemProperty>' : '')
            .(isset($line['dm']) ? '<cac:AdditionalItemProperty><cbc:Name>DM</cbc:Name><cbc:Value>'.$line['dm'].'</cbc:Value></cac:AdditionalItemProperty>' : '')
            .(isset($line['cig']) ? '<cac:AdditionalItemProperty><cbc:Name>CIG</cbc:Name><cbc:Value>'.$line['cig'].'</cbc:Value></cac:AdditionalItemProperty>' : '')
            .(isset($line['cup']) ? '<cac:AdditionalItemProperty><cbc:Name>CUP</cbc:Name><cbc:Value>'.$line['cup'].'</cbc:Value></cac:AdditionalItemProperty>' : '');

        $lines .= '<cac:OrderLine><cac:LineItem><cbc:ID>'.($line['id'] ?? (string) ($index + 1)).'</cbc:ID>'
            .'<cbc:Quantity unitCode="C62">'.$quantity.'</cbc:Quantity>'
            .'<cbc:LineExtensionAmount currencyID="EUR">'.number_format((float) $quantity * (float) $price, 2, '.', '').'</cbc:LineExtensionAmount>'
            .'<cac:Price><cbc:PriceAmount currencyID="EUR">'.$price.'</cbc:PriceAmount></cac:Price>'
            .'<cac:Item>'.$item.'</cac:Item></cac:LineItem></cac:OrderLine>';
    }

    return '<?xml version="1.0" encoding="UTF-8"?>'
        .'<'.$o['root'].' xmlns="urn:oasis:names:specification:ubl:schema:xsd:'.$o['root'].'-2" xmlns:cac="'.$cac.'" xmlns:cbc="'.$cbc.'">'
        .'<cbc:UBLVersionID>2.1</cbc:UBLVersionID><cbc:ProfileID>'.$o['profile'].'</cbc:ProfileID>'
        .'<cbc:ID>'.$o['id'].'</cbc:ID><cbc:IssueDate>'.$o['date'].'</cbc:IssueDate><cbc:DocumentCurrencyCode>EUR</cbc:DocumentCurrencyCode>'
        .($o['note'] !== null ? '<cbc:Note>'.$o['note'].'</cbc:Note>' : '')
        .$references.$buyer.$seller.$lines
        .'</'.$o['root'].'>';
}

function paxIngest(string $xml, ?NsoCycle $cycle = null): NsoOrder
{
    return app(NsoOrderIngestionService::class)->ingest($xml, 'manual_import', $cycle);
}

/**
 * The code of the rule an ingestion breaks, or "none".
 */
function paxIngestError(string $xml): string
{
    try {
        paxIngest($xml);
    } catch (NsoOrderException $e) {
        return $e->errorCode;
    }

    return 'none';
}

/**
 * @return list<string> the types of the events of the history of an order
 */
function paxEventTypes(NsoOrder $order): array
{
    return NsoOrderEvent::query()->where('nso_order_id', $order->id)->pluck('type')->all();
}

/**
 * The healthcare entity of the tests, known by its NSO endpoint, and two products of the catalogue (SKU-A, and SKU-B with the barcode 8001234567890).
 */
function paxHealthcareSetUp(): Contact
{
    paxProduct('SKU-A');
    paxProduct('SKU-B', '8001234567890');

    return paxContact(test()->tenant, ['nso_endpoint_id' => '0201:UFABCD', 'is_public_administration' => true, 'is_healthcare_entity' => true]);
}

/**
 * An NSO order of the company written directly, with two lines (10 and 20), for the invoice file tests.
 *
 * @param  array<string, mixed>  $attributes
 * @return array{order: NsoOrder, lines: list<NsoOrderLine>}
 */
function paxNsoOrder(array $attributes = []): array
{
    $order = NsoOrder::query()->create(array_merge([
        'order_id' => 'ORD-9001',
        'issue_date' => '2027-03-10',
        'document_kind' => 'order',
        'cycle' => 'simple',
        'status' => 'accepted',
        'match_status' => 'matched',
        'buyer_endpoint_id' => '0201:UFABCD',
        'agreement_code' => 'COM-2027',
        'cig' => PAX_CIG,
        'cup' => PAX_CUP,
        'currency' => 'EUR',
        'received_via' => 'manual_import',
    ], $attributes));

    $lines = [];

    foreach (['10', '20'] as $position => $lineId) {
        $lines[] = $order->lines()->create(['line_id' => $lineId, 'position' => $position + 1, 'quantity' => 1, 'unit_price' => 100, 'line_total' => 100, 'vat_rate' => 22]);
    }

    return ['order' => $order, 'lines' => $lines];
}
