<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\PluginMarketplace\Domain\Services\PluginPackageSigner;
use Modules\PluginMarketplace\Domain\ValueObjects\PluginIdentity;
use Modules\PluginMarketplace\Models\MarketplacePluginManifest;

/**
 * Sample marketplace catalog (Mod 106): verified plugins for Swiss and Italian companies and one unverified community plugin, each with a signed manifest,
 * a configuration JSON schema and a localization bundle (it-CH, it-IT, de-CH, fr-CH, en). The manifests are signed with two DEMO Ed25519 keys derived from
 * public seed strings, so the catalog works out of the box in development and in tests; a production marketplace publishes manifests signed with the secret
 * keys of the real publishers, which never enter the repository. Idempotent: the rows are updated by plugin id.
 */
final class PluginMarketplaceCatalogSeeder extends GlobalDataSeeder
{
    public const string DEMO_PUBLISHER_SEED = 'fatturafacile-demo-catalog-publisher';

    public const string DEMO_COMMUNITY_SEED = 'fatturafacile-demo-catalog-community';

    protected function seedGlobalData(): void
    {
        $signer = new PluginPackageSigner;
        $publisher = $signer->keyPair(self::DEMO_PUBLISHER_SEED);
        $community = $signer->keyPair(self::DEMO_COMMUNITY_SEED);

        foreach ($this->plugins() as $plugin) {
            $verified = (bool) $plugin['is_verified'];
            $readme = (string) $plugin['readme'];
            unset($plugin['is_verified'], $plugin['readme']);

            $row = $plugin + $signer->sign($plugin, $verified ? $publisher['secret'] : $community['secret']);

            MarketplacePluginManifest::query()->updateOrCreate(
                ['plugin_id' => $plugin['plugin_id']],
                [
                    'name' => $plugin['name'],
                    'description' => $plugin['description'],
                    'version' => $plugin['version'],
                    'author' => $plugin['author'],
                    'license' => $plugin['license'],
                    'min_core_version' => $plugin['min_core_version'],
                    'max_core_version' => $plugin['max_core_version'],
                    'required_permissions' => $plugin['required_permissions'],
                    'allowed_outbound_domains' => $plugin['allowed_outbound_domains'],
                    'entry_points_json' => $plugin['entry_points'],
                    'config_schema_json' => $plugin['config_schema'],
                    'package_sha256' => $row['package_sha256'],
                    'signature_public_key' => $row['signature_public_key'],
                    'package_signature' => $row['package_signature'],
                    'is_verified' => $verified,
                    'category' => $plugin['category'],
                    'readme' => $readme,
                ],
            );
        }
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function plugins(): array
    {
        return [$this->postfinance(), $this->swissPost(), $this->swissdec(), $this->sdi(), $this->communityWidgets()];
    }

    /**
     * @return array<string, mixed>
     */
    private function postfinance(): array
    {
        $id = 'ch.fatturafacile.postfinance-ebill';

        return [
            'plugin_id' => $id,
            'name' => 'PostFinance eBill',
            'description' => 'Delivers issued invoices to the eBill inbox of Swiss customers and reads the payment confirmations of PostFinance.',
            'version' => '1.2.0',
            'author' => 'FatturaFacile Integrations',
            'license' => 'MIT',
            'min_core_version' => '1.0.0',
            'max_core_version' => null,
            'category' => 'banking',
            'required_permissions' => ['ReadInvoices', 'ReadBankTransactions', 'OutboundHttpDomains'],
            'allowed_outbound_domains' => ['ebill.postfinance.ch', 'api.postfinance.ch'],
            'entry_points' => [
                'hooks' => [['event' => 'invoice.issued', 'handler' => 'ebill-dispatch']],
                'extension_points' => [['point' => 'bank_connector', 'handler' => 'postfinance-connector']],
                'migrations' => [[
                    'key' => 'create_ebill_submissions',
                    'version' => '1.0.0',
                    'operations' => [[
                        'op' => 'create_table',
                        'table' => PluginIdentity::tablePrefix($id).'ebill_submissions',
                        'columns' => [
                            ['name' => 'invoice_id', 'type' => 'uuid', 'index' => true],
                            ['name' => 'status', 'type' => 'string', 'length' => 30],
                            ['name' => 'submitted_at', 'type' => 'dateTime', 'nullable' => true],
                        ],
                    ]],
                ]],
                'localization' => $this->bundle([
                    'field_biller_id' => ['ID fatturatore eBill', 'eBill biller ID', 'eBill-Rechnungssteller-ID', 'ID facturier eBill'],
                    'field_api_key' => ['Chiave API PostFinance', 'PostFinance API key', 'PostFinance-API-Schlüssel', 'Clé API PostFinance'],
                    'field_environment' => ['Ambiente', 'Environment', 'Umgebung', 'Environnement'],
                    'field_reminders' => ['Invia solleciti tramite eBill', 'Send reminders through eBill', 'Mahnungen über eBill senden', 'Envoyer les rappels via eBill'],
                ]),
            ],
            'config_schema' => [
                'type' => 'object',
                'required' => ['biller_id', 'api_key'],
                'properties' => [
                    'biller_id' => ['type' => 'string', 'title' => 'field_biller_id', 'pattern' => '^[0-9]{17}$'],
                    'api_key' => ['type' => 'string', 'title' => 'field_api_key', 'minLength' => 16, 'x-secret' => true],
                    'environment' => ['type' => 'string', 'title' => 'field_environment', 'enum' => ['test', 'production'], 'default' => 'test'],
                    'send_reminders' => ['type' => 'boolean', 'title' => 'field_reminders', 'default' => true],
                ],
            ],
            'is_verified' => true,
            'readme' => "PostFinance eBill\n\nSends every issued invoice to the eBill inbox of the customer when the customer is enrolled, and imports the payment confirmations.\n\nRequires a PostFinance eBill biller contract. Data leaves the ERP only towards ebill.postfinance.ch and api.postfinance.ch.",
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function swissPost(): array
    {
        return [
            'plugin_id' => 'ch.fatturafacile.swisspost-logistics',
            'name' => 'Swiss Post Logistics',
            'description' => 'Creates Swiss Post parcels and labels from the shipments of the ERP and keeps their tracking status up to date.',
            'version' => '1.0.3',
            'author' => 'FatturaFacile Integrations',
            'license' => 'Apache-2.0',
            'min_core_version' => '1.0.0',
            'max_core_version' => null,
            'category' => 'logistics',
            'required_permissions' => ['ReadShipments', 'WriteShipments', 'OutboundHttpDomains'],
            'allowed_outbound_domains' => ['dcapi.apis.post.ch', 'api.post.ch'],
            'entry_points' => [
                'hooks' => [['event' => 'shipment.created', 'handler' => 'label-sync']],
                'extension_points' => [['point' => 'carrier_adapter', 'handler' => 'swisspost-carrier']],
                'localization' => $this->bundle([
                    'field_client_id' => ['ID cliente API', 'API client ID', 'API-Client-ID', 'ID client API'],
                    'field_client_secret' => ['Segreto cliente API', 'API client secret', 'API-Client-Secret', 'Secret client API'],
                    'field_franking' => ['Licenza di affrancatura', 'Franking license', 'Frankierlizenz', 'Licence d\'affranchissement'],
                    'field_label_format' => ['Formato etichetta', 'Label format', 'Etikettenformat', 'Format d\'étiquette'],
                ]),
            ],
            'config_schema' => [
                'type' => 'object',
                'required' => ['client_id', 'client_secret', 'franking_license'],
                'properties' => [
                    'client_id' => ['type' => 'string', 'title' => 'field_client_id', 'minLength' => 8],
                    'client_secret' => ['type' => 'string', 'title' => 'field_client_secret', 'minLength' => 8, 'x-secret' => true],
                    'franking_license' => ['type' => 'string', 'title' => 'field_franking', 'pattern' => '^[0-9]{8}$'],
                    'label_format' => ['type' => 'string', 'title' => 'field_label_format', 'enum' => ['A5', 'A6', 'A7'], 'default' => 'A6'],
                ],
            ],
            'is_verified' => true,
            'readme' => "Swiss Post Logistics\n\nBook parcels, print A5, A6 or A7 labels and follow the tracking events from the shipment screen.\n\nRequires a Swiss Post business account with a franking license.",
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function swissdec(): array
    {
        return [
            'plugin_id' => 'ch.fatturafacile.swissdec-payroll',
            'name' => 'Swissdec Payroll Export',
            'description' => 'Exports closed payroll runs as certified Swissdec declarations for AVS, LPP, accident insurance and withholding tax.',
            'version' => '2.1.0',
            'author' => 'FatturaFacile Payroll Team',
            'license' => 'Proprietary',
            'min_core_version' => '1.0.0',
            'max_core_version' => null,
            'category' => 'payroll',
            'required_permissions' => ['ReadPayroll', 'OutboundHttpDomains'],
            'allowed_outbound_domains' => ['www.swissdec.ch'],
            'entry_points' => [
                'hooks' => [['event' => 'payroll.run.closed', 'handler' => 'swissdec-archive']],
                'extension_points' => [['point' => 'payroll_export', 'handler' => 'swissdec-export']],
                'localization' => $this->bundle([
                    'field_uid' => ['Numero IDI dell\'azienda', 'Company UID (IDI)', 'UID der Firma (IDI)', 'IDE de l\'entreprise (IDI)'],
                    'field_certificate_password' => ['Password del certificato', 'Certificate password', 'Zertifikatspasswort', 'Mot de passe du certificat'],
                    'field_year' => ['Anno di dichiarazione', 'Declaration year', 'Deklarationsjahr', 'Année de déclaration'],
                ]),
            ],
            'config_schema' => [
                'type' => 'object',
                'required' => ['company_uid', 'certificate_password'],
                'properties' => [
                    'company_uid' => ['type' => 'string', 'title' => 'field_uid', 'pattern' => '^CHE-[0-9]{3}\.[0-9]{3}\.[0-9]{3}$'],
                    'certificate_password' => ['type' => 'string', 'title' => 'field_certificate_password', 'minLength' => 8, 'x-secret' => true],
                    'declaration_year' => ['type' => 'integer', 'title' => 'field_year', 'minimum' => 2020, 'maximum' => 2100, 'default' => 2027],
                ],
            ],
            'is_verified' => true,
            'readme' => "Swissdec Payroll Export\n\nProduces the Swissdec declaration of a closed payroll run and archives it with the payroll run.\n\nPayroll data is sensitive: the plugin only talks to www.swissdec.ch.",
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function sdi(): array
    {
        return [
            'plugin_id' => 'it.fatturafacile.sdi-connector',
            'name' => 'SDI Connector',
            'description' => 'Transmits electronic invoices to the Italian Sistema di Interscambio and records the delivery notifications.',
            'version' => '3.0.0',
            'author' => 'FatturaFacile Italia',
            'license' => 'MIT',
            'min_core_version' => '1.0.0',
            'max_core_version' => null,
            'category' => 'fiscal',
            'required_permissions' => ['ReadInvoices', 'WriteInvoices', 'OutboundHttpDomains'],
            'allowed_outbound_domains' => ['ivaservizi.agenziaentrate.gov.it'],
            'entry_points' => [
                'hooks' => [
                    ['event' => 'invoice.issued', 'handler' => 'sdi-transmit'],
                    ['event' => 'invoice.paid', 'handler' => 'sdi-paid'],
                ],
                'extension_points' => [['point' => 'fiscal_regime', 'handler' => 'sdi-regime']],
                'localization' => $this->bundle([
                    'field_recipient_code' => ['Codice destinatario', 'Recipient code', 'Empfängercode', 'Code destinataire'],
                    'field_pec' => ['Indirizzo PEC', 'PEC address', 'PEC-Adresse', 'Adresse PEC'],
                    'field_channel' => ['Canale di trasmissione', 'Transmission channel', 'Übertragungskanal', 'Canal de transmission'],
                ]),
            ],
            'config_schema' => [
                'type' => 'object',
                'required' => ['recipient_code', 'channel'],
                'properties' => [
                    'recipient_code' => ['type' => 'string', 'title' => 'field_recipient_code', 'pattern' => '^[A-Z0-9]{6,7}$'],
                    'pec_address' => ['type' => 'string', 'title' => 'field_pec', 'format' => 'email'],
                    'channel' => ['type' => 'string', 'title' => 'field_channel', 'enum' => ['sdicoop', 'sdift', 'pec'], 'default' => 'sdicoop'],
                ],
            ],
            'is_verified' => true,
            'readme' => "SDI Connector\n\nSigns off issued invoices to the SDI through the chosen channel (SDICoop, SDIFtp or PEC) and stores the notifications of delivery, rejection and outcome.\n\nThe transmission only reaches ivaservizi.agenziaentrate.gov.it.",
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function communityWidgets(): array
    {
        return [
            'plugin_id' => 'community.fatturafacile.revenue-widgets',
            'name' => 'Revenue Widgets',
            'description' => 'Community plugin that adds revenue and open-invoice cards to the dashboard. It makes no outbound calls.',
            'version' => '0.9.0',
            'author' => 'Community contributors',
            'license' => 'MIT',
            'min_core_version' => '1.0.0',
            'max_core_version' => null,
            'category' => 'analytics',
            'required_permissions' => ['ReadInvoices', 'RenderDashboardWidgets'],
            'allowed_outbound_domains' => [],
            'entry_points' => [
                'ui_slots' => [['slot' => 'dashboard.widgets', 'handler' => 'revenue-widgets']],
                'extension_points' => [['point' => 'dashboard_widget', 'handler' => 'revenue-widgets']],
                'localization' => $this->bundle([
                    'widget_revenue' => ['Fatturato del mese', 'Revenue this month', 'Umsatz des Monats', 'Chiffre d\'affaires du mois'],
                    'widget_open' => ['Fatture aperte', 'Open invoices', 'Offene Rechnungen', 'Factures ouvertes'],
                    'field_currency' => ['Valuta dei widget', 'Widget currency', 'Währung der Widgets', 'Devise des widgets'],
                ]),
            ],
            'config_schema' => [
                'type' => 'object',
                'properties' => [
                    'currency' => ['type' => 'string', 'title' => 'field_currency', 'enum' => ['CHF', 'EUR'], 'default' => 'CHF'],
                ],
            ],
            'is_verified' => false,
            'readme' => "Revenue Widgets\n\nTwo dashboard cards: revenue of the month and number of open invoices. Unverified community plugin: review its permissions before installing.",
        ];
    }

    /**
     * The same Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
     *
     * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $texts  [it, en, de, fr]
     * @return array<string, array<string, string>>
     */
    private function bundle(array $texts): array
    {
        $bundle = ['it-CH' => [], 'it-IT' => [], 'de-CH' => [], 'fr-CH' => [], 'en' => []];

        foreach ($texts as $key => [$it, $en, $de, $fr]) {
            $bundle['it-CH'][$key] = $it;
            $bundle['it-IT'][$key] = $it;
            $bundle['de-CH'][$key] = $de;
            $bundle['fr-CH'][$key] = $fr;
            $bundle['en'][$key] = $en;
        }

        return $bundle;
    }
}
