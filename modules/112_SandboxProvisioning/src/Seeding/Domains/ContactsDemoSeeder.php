<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\Identifiers;

/**
 * Customers and suppliers of the demo company with addresses, contact persons and bank accounts (contacts, contact_addresses, contact_persons) and the
 * procurement supplier master (suppliers). All names, VAT numbers and IBANs are fictitious but carry valid check digits. The bag receives the party lists
 * (keys "customers" and "suppliers") for the document seeders.
 *
 * The IBAN of a contact is stored in clear text: the encrypted field cast reads legacy plain values as they are, and a ciphertext bound to row and tenant ids
 * could not survive the tenant cloner.
 */
final class ContactsDemoSeeder implements DemoDomainSeeder
{
    /**
     * name, street, zip, city, province or canton, country, language, document currency, type tag
     *
     * @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string, 6: string, 7: string, 8: string}>
     */
    private const array CH_CUSTOMERS = [
        ['Officine Ceresio SA', 'Via Industria 12', '6850', 'Mendrisio', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Bernasconi Automation SA', 'Via Cantonale 48', '6830', 'Chiasso', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Alpina Medtech AG', 'Technoparkstrasse 4', '8005', 'Zürich', 'ZH', 'CH', 'de', 'CHF', 'industry'],
        ['Helvetia Robotik AG', 'Zürcherstrasse 120', '8400', 'Winterthur', 'ZH', 'CH', 'de', 'CHF', 'industry'],
        ['Verbano Orologeria SA', 'Via Rielle 7', '6600', 'Locarno', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Swiss Aerotech SA', 'Via Tatti 5', '6500', 'Bellinzona', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Gotthard Components AG', 'Gotthardstrasse 31', '6460', 'Altdorf', 'UR', 'CH', 'de', 'CHF', 'industry'],
        ['Ticino Energia Impianti SA', 'Via Pian Scairolo 22', '6915', 'Lugano', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Pedrazzini Dentale SA', 'Via Ressiga 3', '6512', 'Giubiasco', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Romandie Lasers SA', 'Avenue de Sévelin 36', '1004', 'Lausanne', 'VD', 'CH', 'fr', 'CHF', 'industry'],
        ['Luganese Elettromeccanica SA', 'Via Cantonale 19', '6928', 'Manno', 'TI', 'CH', 'it', 'CHF', 'industry'],
        ['Lario Packaging S.r.l.', 'Via Milano 114', '22100', 'Como', 'CO', 'IT', 'it', 'EUR', 'export'],
        ['Brianza Stampi S.p.A.', 'Via dell\'Industria 9', '23900', 'Lecco', 'LC', 'IT', 'it', 'EUR', 'export'],
        ['Valtellina Valvole S.r.l.', 'Via Stelvio 70', '23100', 'Sondrio', 'SO', 'IT', 'it', 'EUR', 'export'],
    ];

    /** @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string, 6: string, 7: string, 8: string}> */
    private const array CH_SUPPLIERS = [
        ['Acciaierie Ceresio SA', 'Via Industria 40', '6814', 'Lamone', 'TI', 'CH', 'it', 'CHF', 'steel'],
        ['Metalli Prealpini S.r.l.', 'Via dei Mille 15', '21100', 'Varese', 'VA', 'IT', 'it', 'EUR', 'steel'],
        ['Utensili Svizzera AG', 'Industriestrasse 8', '5000', 'Aarau', 'AG', 'CH', 'de', 'CHF', 'tools'],
        ['Lubrificanti Ticino SA', 'Via Laveggio 5', '6855', 'Stabio', 'TI', 'CH', 'it', 'CHF', 'consumables'],
        ['Immobiliare Gandria SA', 'Via Nassa 21', '6900', 'Lugano', 'TI', 'CH', 'it', 'CHF', 'rent'],
        ['Energia Ceresio SA', 'Via Industria 2', '6934', 'Bioggio', 'TI', 'CH', 'it', 'CHF', 'energy'],
        ['Assicurazioni Alpina SA', 'Piazza Riforma 3', '6900', 'Lugano', 'TI', 'CH', 'it', 'CHF', 'insurance'],
        ['Informatica Sottoceneri SA', 'Via Pioda 14', '6900', 'Lugano', 'TI', 'CH', 'it', 'CHF', 'services'],
        ['Trasporti Gottardo SA', 'Via Cantonale 70', '6805', 'Mezzovico', 'TI', 'CH', 'it', 'CHF', 'transport'],
        ['Fiduciaria Rossi & Partner SA', 'Via Canova 9', '6900', 'Lugano', 'TI', 'CH', 'it', 'CHF', 'professional'],
    ];

    /** @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string, 6: string, 7: string, 8: string}> */
    private const array IT_CUSTOMERS = [
        ['Officine Brianza S.p.A.', 'Via Lecco 55', '20900', 'Monza', 'MB', 'IT', 'it', 'EUR', 'industry'],
        ['Idrotermica Lombarda S.r.l.', 'Via Autostrada 8', '24126', 'Bergamo', 'BG', 'IT', 'it', 'EUR', 'industry'],
        ['Comune di Lodi', 'Piazza Broletto 1', '26900', 'Lodi', 'LO', 'IT', 'it', 'EUR', 'pa'],
        ['ASST Naviglio', 'Via dei Mille 3', '20081', 'Abbiategrasso', 'MI', 'IT', 'it', 'EUR', 'pa'],
        ['Università degli Studi del Seprio', 'Via Ravasi 2', '21100', 'Varese', 'VA', 'IT', 'it', 'EUR', 'pa'],
        ['Cartotecnica Padana S.p.A.', 'Via Mantova 101', '26100', 'Cremona', 'CR', 'IT', 'it', 'EUR', 'industry'],
        ['Autoricambi Insubria S.r.l.', 'Viale Borri 120', '21100', 'Varese', 'VA', 'IT', 'it', 'EUR', 'industry'],
        ['Fonderia Valtellina S.r.l.', 'Via Piani 6', '23100', 'Sondrio', 'SO', 'IT', 'it', 'EUR', 'industry'],
        ['Alimentare Lariana S.p.A.', 'Via Napoleona 60', '22100', 'Como', 'CO', 'IT', 'it', 'EUR', 'industry'],
        ['Edilnord Costruzioni S.r.l.', 'Via Orzinuovi 40', '25100', 'Brescia', 'BS', 'IT', 'it', 'EUR', 'builder'],
        ['Metalmeccanica Ticinese S.r.l.', 'Via Riviera 33', '27100', 'Pavia', 'PV', 'IT', 'it', 'EUR', 'industry'],
        ['Packaging Navigli S.r.l.', 'Via Ripamonti 88', '20141', 'Milano', 'MI', 'IT', 'it', 'EUR', 'industry'],
        ['Tessile Biellese S.p.A.', 'Via Torino 12', '13900', 'Biella', 'BI', 'IT', 'it', 'EUR', 'industry'],
        ['Hydro Service S.r.l.', 'Corso Milano 7', '28100', 'Novara', 'NO', 'IT', 'it', 'EUR', 'industry'],
        ['Roth Präzisionsteile GmbH', 'Hauptstrasse 41', '78224', 'Singen', 'DE', 'DE', 'de', 'EUR', 'eu'],
    ];

    /** @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string, 6: string, 7: string, 8: string}> */
    private const array IT_SUPPLIERS = [
        ['Acciaierie Padane S.p.A.', 'Via Brescia 200', '25128', 'Brescia', 'BS', 'IT', 'it', 'EUR', 'steel'],
        ['Utensili Lombardi S.r.l.', 'Via Giovanni da Udine 14', '20156', 'Milano', 'MI', 'IT', 'it', 'EUR', 'tools'],
        ['Energia Navigli S.p.A.', 'Via Ripa di Porta Ticinese 5', '20143', 'Milano', 'MI', 'IT', 'it', 'EUR', 'energy'],
        ['Assicurazioni Milanesi S.p.A.', 'Corso Buenos Aires 30', '20124', 'Milano', 'MI', 'IT', 'it', 'EUR', 'insurance'],
        ['Studio Commerciale Bianchi', 'Via Larga 11', '20122', 'Milano', 'MI', 'IT', 'it', 'EUR', 'professional'],
        ['Lubrificanti Insubria S.r.l.', 'Via Piave 18', '21052', 'Busto Arsizio', 'VA', 'IT', 'it', 'EUR', 'consumables'],
        ['Trasporti Adda S.r.l.', 'Via Cremona 9', '26900', 'Lodi', 'LO', 'IT', 'it', 'EUR', 'transport'],
        ['Immobiliare Corsico S.r.l.', 'Via Lombardia 4', '20094', 'Corsico', 'MI', 'IT', 'it', 'EUR', 'rent'],
        ['Informatica Meneghina S.r.l.', 'Via Tortona 27', '20144', 'Milano', 'MI', 'IT', 'it', 'EUR', 'services'],
        ['Sistemi Utensili GmbH', 'Werkstrasse 3', '70173', 'Stuttgart', 'DE', 'DE', 'de', 'EUR', 'tools'],
    ];

    private const array PERSON_FIRST = ['Marco', 'Giulia', 'Luca', 'Elena', 'Paolo', 'Chiara', 'Andrea', 'Sara', 'Matteo', 'Laura', 'Stefano', 'Francesca'];

    private const array PERSON_LAST = ['Rossi', 'Bianchi', 'Ferrari', 'Colombo', 'Ricci', 'Bernasconi', 'Pedrazzini', 'Cattaneo', 'Gerosa', 'Mazzola', 'Beretta', 'Crivelli'];

    public function code(): string
    {
        return 'contacts';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $ch = $context->isSwiss();
        $customers = $ch ? self::CH_CUSTOMERS : self::IT_CUSTOMERS;
        $suppliers = $ch ? self::CH_SUPPLIERS : self::IT_SUPPLIERS;

        $contacts = [];
        $addresses = [];
        $persons = [];
        $supplierRows = [];
        $customerBag = [];
        $supplierBag = [];

        $all = [];
        foreach ($customers as $i => $row) {
            $all[] = ['customer', $i, $row];
        }
        foreach ($suppliers as $i => $row) {
            $all[] = ['supplier', $i, $row];
        }

        foreach ($all as $n => [$kind, $i, [$name, $street, $zip, $city, $region, $country, $language, $currency, $tag]]) {
            $key = $kind.'-'.($i + 1);
            $id = $context->id('contact-'.$key);
            $seed = 7_000_000 + $n * 37_913;
            $terms = $this->paymentTerm($context, $kind, $tag);
            $isPa = $tag === 'pa';

            $vat = null;
            $uid = null;
            $fiscal = null;
            if ($country === 'IT') {
                $piva = Identifiers::partitaIva($seed, 100 + ($n % 90));
                $vat = 'IT'.$piva;
                $fiscal = $piva;
            } elseif ($country === 'CH') {
                $uid = Identifiers::swissUid($seed);
                $vat = $uid.' MWST';
            } elseif ($country === 'DE') {
                $vat = 'DE'.str_pad((string) ($seed % 1_000_000_000), 9, '1', STR_PAD_LEFT);
            }

            $iban = match ($country) {
                'CH' => Identifiers::swissIban(['00762', '00230', '08390', '00700'][$n % 4], (string) (100_000_000_000 + $seed)),
                'IT' => Identifiers::italianIban(['03069', '05034', '02008', '03032', '05696'][$n % 5], (string) (10_000 + ($seed % 80_000)), (string) (100_000_000_000 + $seed)),
                default => 'DE'.Identifiers::ibanCheckDigits('DE', '50010517'.str_pad((string) ($seed % 10_000_000_000), 10, '0', STR_PAD_LEFT)).'50010517'.str_pad((string) ($seed % 10_000_000_000), 10, '0', STR_PAD_LEFT),
            };

            $slug = $context->slug($name);
            $contacts[] = [
                'id' => $id,
                'tenant_id' => $context->tenantId(),
                'type' => $kind,
                'country' => $country,
                'company_name' => $name,
                'email' => 'amministrazione@'.$slug.'.sandbox.invalid',
                'phone' => $this->phone($country, $n),
                'vat_number' => $vat,
                'fiscal_code' => $fiscal,
                'uid_number' => $uid,
                'sdi_code' => $country === 'IT' ? ($isPa ? 'UF'.str_pad((string) (1000 + $n), 4, '0', STR_PAD_LEFT) : strtoupper(substr(md5($slug), 0, 7))) : null,
                'pec' => $country === 'IT' && ! $isPa ? $slug.'@pec.sandbox.invalid' : null,
                'iban' => $iban,
                'payment_terms_days' => $terms['days'],
                'payment_term_id' => $terms['id'],
                'document_language' => $language,
                'legal_type' => str_contains($name, 'S.p.A.') || str_contains($name, ' SA') || str_contains($name, ' AG') ? 'corporation' : (str_contains($name, 'Studio') ? 'professional' : 'company'),
                'ebill_status' => 'unknown',
                'is_public_administration' => $isPa,
                'ipa_office_name' => $isPa ? 'Ufficio Fatturazione Elettronica' : null,
                'ipa_administration_name' => $isPa ? $name : null,
                'ipa_status' => $isPa ? 'active' : null,
                'custom_fields' => null,
            ];

            $addresses[] = [
                'id' => $context->id('contact-address-'.$key.'-billing'),
                'tenant_id' => $context->tenantId(),
                'contact_id' => $id,
                'type' => 'billing',
                'street' => preg_replace('/\s+\d+\w*$/', '', $street),
                'house_number' => preg_match('/(\d+\w*)$/', $street, $m) ? $m[1] : null,
                'postal_code' => $zip,
                'city' => $city,
                'state_canton' => $region,
                'country' => $country,
                'recipient_name' => $name,
                'is_default' => true,
            ];
            if ($kind === 'customer' && $n % 3 === 0) {
                $addresses[] = [
                    'id' => $context->id('contact-address-'.$key.'-shipping'),
                    'tenant_id' => $context->tenantId(),
                    'contact_id' => $id,
                    'type' => 'shipping',
                    'label' => 'Stabilimento',
                    'street' => 'Via del Lavoro',
                    'house_number' => (string) (10 + $n),
                    'postal_code' => $zip,
                    'city' => $city,
                    'state_canton' => $region,
                    'country' => $country,
                    'recipient_name' => $name.' - Magazzino',
                    'is_default' => false,
                ];
            }

            $first = self::PERSON_FIRST[$n % count(self::PERSON_FIRST)];
            $last = self::PERSON_LAST[($n * 5 + 3) % count(self::PERSON_LAST)];
            $persons[] = [
                'id' => $context->id('contact-person-'.$key),
                'tenant_id' => $context->tenantId(),
                'contact_id' => $id,
                'first_name' => $first,
                'last_name' => $last,
                'job_title' => $kind === 'customer' ? 'Responsabile acquisti' : 'Ufficio commerciale',
                'role' => $kind === 'customer' ? 'purchasing' : 'sales',
                'email' => strtolower($first.'.'.$last).'@'.$slug.'.sandbox.invalid',
                'phone' => $this->phone($country, $n + 500),
                'language' => $language,
                'is_primary' => true,
            ];

            $entry = [
                'id' => $id,
                'key' => $key,
                'name' => $name,
                'country' => $country,
                'currency' => $currency,
                'tag' => $tag,
                'terms_days' => $terms['days'],
                'term_id' => $terms['id'],
                'term_code' => $terms['code'],
                'iban' => $iban,
                'vat_number' => $vat,
                'city' => $city,
                'zip' => $zip,
                'street' => $street,
                'is_pa' => $isPa,
                'language' => $language,
                'index' => $i,
            ];

            if ($kind === 'customer') {
                $customerBag[] = $entry;
            } else {
                $supplierBag[] = $entry;
                $supplierRows[] = [
                    'id' => $context->id('supplier-'.$key),
                    'tenant_id' => $context->tenantId(),
                    'contact_id' => $id,
                    'supplier_code' => 'F'.str_pad((string) ($i + 1), 4, '0', STR_PAD_LEFT),
                    'company_name' => $name,
                    'vat_number' => $vat,
                    'fiscal_code' => $fiscal,
                    'currency' => $currency,
                    'payment_terms_code' => $terms['code'],
                    'status' => 'active',
                    'is_approved_vendor' => true,
                    'credit_limit' => 0,
                    'rating' => ['A', 'A', 'B'][$i % 3],
                    'qualification_status' => 'qualified',
                    'qualified_at' => $context->historyStart()->toDateString(),
                    'metadata' => [],
                ];
            }
        }

        $context->put('customers', $customerBag);
        $context->put('suppliers', $supplierBag);

        return DemoDb::insert($context, 'contacts', $contacts)
            + DemoDb::insert($context, 'contact_addresses', $addresses)
            + DemoDb::insert($context, 'contact_persons', $persons)
            + DemoDb::insert($context, 'suppliers', $supplierRows);
    }

    /**
     * @return array{id: ?string, days: int, code: string}
     */
    private function paymentTerm(DemoSeedContext $context, string $kind, string $tag): array
    {
        $code = $context->isSwiss()
            ? ($kind === 'supplier' ? 'NET30' : ($tag === 'export' ? 'NET60' : ($tag === 'industry' ? 'NET30' : 'NET20')))
            : ($tag === 'pa' ? 'BB60' : ($kind === 'supplier' ? 'BB60' : ($tag === 'builder' ? 'RB60FM' : 'BB30FM')));
        $term = $context->get('payment_term.'.$code);

        return ['id' => $term['id'] ?? null, 'days' => (int) ($term['days'] ?? 30), 'code' => $code];
    }

    private function phone(string $country, int $n): string
    {
        $suffix = str_pad((string) (1_000_000 + $n * 7919 % 8_999_999), 7, '0', STR_PAD_LEFT);

        return match ($country) {
            'CH' => '+41 91 '.substr($suffix, 0, 3).' '.substr($suffix, 3, 2).' '.substr($suffix, 5, 2),
            'DE' => '+49 7731 '.$suffix,
            default => '+39 02 '.$suffix,
        };
    }
}
