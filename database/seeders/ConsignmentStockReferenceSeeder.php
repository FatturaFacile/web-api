<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\LookupCategory;
use App\Models\LookupItem;
use App\Models\LookupItemTranslation;

/**
 * Reference data of the consignment stock module (Mod 186): the non-translative delivery note causals (conto deposito attivo and passivo, conto visione / prova,
 * reso da conto deposito, call-off stock UE) added to the lookup category of the DDT transport reasons. The metadata names the transport reason code of the
 * logistics module that the causal maps to. Idempotent.
 */
final class ConsignmentStockReferenceSeeder extends GlobalDataSeeder
{
    private const int FIRST_SORT_ORDER = 100;

    protected function seedGlobalData(): void
    {
        $category = LookupCategory::updateOrCreate(
            ['code' => 'ddt_reason'],
            ['name' => 'Causali di Trasporto DDT / Delivery Note Reasons', 'description' => 'Transport reasons for legal delivery documents', 'is_system' => true],
        );

        foreach ($this->causals() as $offset => $causal) {
            $item = LookupItem::updateOrCreate(
                ['tenant_id' => null, 'category_id' => $category->id, 'code' => $causal['code']],
                ['metadata' => $causal['metadata'], 'sort_order' => self::FIRST_SORT_ORDER + $offset, 'is_active' => true, 'is_default' => false, 'is_system' => true],
            );

            foreach ($causal['translations'] as $locale => $translation) {
                LookupItemTranslation::updateOrCreate(
                    ['tenant_id' => null, 'lookup_item_id' => $item->id, 'locale' => $locale],
                    ['label' => $translation['label'], 'short_label' => $translation['short_label'], 'description' => $translation['description'] ?? null],
                );
            }
        }
    }

    /**
     * @return list<array{code: string, metadata: array<string, mixed>, translations: array<string, array{label: string, short_label: string, description?: string}>}>
     */
    private function causals(): array
    {
        return [
            [
                'code' => 'CONSIGNMENT_ACTIVE',
                'metadata' => ['transport_reason_code' => 'consignment_delivery', 'transfers_ownership' => false, 'module' => 'consignment_stock'],
                'translations' => [
                    'it' => ['label' => 'Conto Deposito Attivo', 'short_label' => 'CDA', 'description' => 'Merce nostra presso il cliente: nessun trasferimento di proprietà'],
                    'en' => ['label' => 'Active Consignment Stock', 'short_label' => 'CONS-A', 'description' => 'Our goods at the customer: no transfer of ownership'],
                    'de' => ['label' => 'Aktives Konsignationslager', 'short_label' => 'KONS-A', 'description' => 'Unsere Ware beim Kunden: kein Eigentumsübergang'],
                    'fr' => ['label' => 'Dépôt actif', 'short_label' => 'DEP-A', 'description' => 'Nos marchandises chez le client : pas de transfert de propriété'],
                ],
            ],
            [
                'code' => 'CONSIGNMENT_PASSIVE',
                'metadata' => ['transport_reason_code' => 'consignment', 'transfers_ownership' => false, 'module' => 'consignment_stock'],
                'translations' => [
                    'it' => ['label' => 'Conto Deposito Passivo', 'short_label' => 'CDP', 'description' => 'Merce del fornitore presso di noi: di proprietà del fornitore fino al prelievo'],
                    'en' => ['label' => 'Passive Consignment Stock', 'short_label' => 'CONS-P', 'description' => 'Supplier goods at our premises: owned by the supplier until withdrawn'],
                    'de' => ['label' => 'Passives Konsignationslager', 'short_label' => 'KONS-P', 'description' => 'Lieferantenware bei uns: Eigentum des Lieferanten bis zur Entnahme'],
                    'fr' => ['label' => 'Dépôt passif', 'short_label' => 'DEP-P', 'description' => 'Marchandises du fournisseur chez nous : propriété du fournisseur jusqu’au prélèvement'],
                ],
            ],
            [
                'code' => 'ON_APPROVAL',
                'metadata' => ['transport_reason_code' => 'on_approval', 'transfers_ownership' => false, 'module' => 'consignment_stock'],
                'translations' => [
                    'it' => ['label' => 'Conto Visione / Prova', 'short_label' => 'VIS', 'description' => 'Merce in visione o in prova: nessuna fattura fino all’accettazione'],
                    'en' => ['label' => 'Goods on Approval / Trial', 'short_label' => 'APPR', 'description' => 'Goods on approval or trial: no invoice until accepted'],
                    'de' => ['label' => 'Ansichtsware / Probe', 'short_label' => 'ANS', 'description' => 'Ansichts- oder Probeware: keine Rechnung bis zur Annahme'],
                    'fr' => ['label' => 'À l’essai / Vue', 'short_label' => 'ESS', 'description' => 'Marchandises à l’essai : pas de facture avant acceptation'],
                ],
            ],
            [
                'code' => 'CONSIGNMENT_RETURN',
                'metadata' => ['transport_reason_code' => 'consignment_return', 'transfers_ownership' => false, 'module' => 'consignment_stock'],
                'translations' => [
                    'it' => ['label' => 'Reso da Conto Deposito', 'short_label' => 'RCD', 'description' => 'Reso dell’invenduto dal conto deposito'],
                    'en' => ['label' => 'Return from Consignment Stock', 'short_label' => 'RET-C', 'description' => 'Return of the unsold goods from the consignment stock'],
                    'de' => ['label' => 'Rückgabe aus Konsignationslager', 'short_label' => 'RÜK-K', 'description' => 'Rückgabe der unverkauften Ware aus dem Konsignationslager'],
                    'fr' => ['label' => 'Retour de dépôt', 'short_label' => 'RET-D', 'description' => 'Retour des invendus du dépôt'],
                ],
            ],
            [
                'code' => 'CALL_OFF_STOCK_EU',
                'metadata' => ['transport_reason_code' => 'consignment_delivery', 'transfers_ownership' => false, 'module' => 'consignment_stock', 'regime' => 'art_41_bis_dl_331_1993'],
                'translations' => [
                    'it' => ['label' => 'Call-Off Stock UE', 'short_label' => 'COS', 'description' => 'Call-off stock intracomunitario (art. 41-bis DL 331/93)'],
                    'en' => ['label' => 'EU Call-Off Stock', 'short_label' => 'COS', 'description' => 'Intra-EU call-off stock (Art. 41-bis DL 331/93)'],
                    'de' => ['label' => 'EU-Abrufbestand', 'short_label' => 'COS', 'description' => 'Innergemeinschaftlicher Abrufbestand (Art. 41-bis DL 331/93)'],
                    'fr' => ['label' => 'Stock d’appel UE', 'short_label' => 'COS', 'description' => 'Stock d’appel intracommunautaire (art. 41-bis DL 331/93)'],
                ],
            ],
        ];
    }
}
