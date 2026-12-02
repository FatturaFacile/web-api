<?php

declare(strict_types=1);

namespace Database\Seeders\TaxEngine;

/**
 * The decision matrix of the international tax engine (Mod 184): the prioritised rules, evaluated in ascending order, and the names and explanation
 * templates of the rule families in it / en / de / fr. Country scopes: "*" any, "EU" an EU Member State other than the seller's country, "NON_EU" a
 * country outside the EU-27 and not Switzerland, otherwise the ISO code. Rate resolution: "fixed" the rate of the code of the rule, "seller_country" /
 * "ship_to_country" the rate of that country by the category of the product group.
 */
final class DecisionMatrixData
{
    private const string B2B = 'B2B_ValidViesOrUid';

    private const string B2C = 'B2C_PrivateConsumer';

    private const string PA = 'PublicAdmin_SplitPayment';

    private const string EXPORTER = 'HabitualExporter_LetteraIntento';

    /** @var list<string> */
    private const array GOODS = ['StandardGoods', 'FoodBooks_Reduced'];

    /** @var list<string> */
    private const array SERVICES = ['DigitalServices_TBE', 'ConstructionSubcontract', 'ExemptServices', 'HotelAccommodation'];

    /**
     * @return list<array<string, mixed>> rules in evaluation order with their family
     */
    public static function rules(): array
    {
        $rules = [];

        /**
         * @param  array<string, mixed>  $extra
         */
        $add = static function (string $family, string $seller, string $to, ?string $buyer, ?string $group, array $extra) use (&$rules): void {
            $parts = [$family];

            if (in_array($to, ['EU', 'NON_EU'], true) && str_starts_with($family, 'ch_')) {
                $parts[] = strtolower($to);
            }

            if ($group !== null) {
                $parts[] = strtolower(str_replace('_', '', $group));
            }

            $rules[] = $extra + [
                'key' => implode('.', $parts),
                'family' => $family,
                'seller' => $seller,
                'from' => '*',
                'to' => $to,
                'buyer' => $buyer,
                'group' => $group,
                'oss' => null,
                'ch' => null,
                'vies' => null,
                'max' => null,
                'code' => null,
                'resolution' => 'fixed',
                'regime' => null,
                'flags' => [],
            ];
        };

        // --- Italy, domestic ---
        $add('it_pa_split', 'IT', 'IT', self::PA, null, ['resolution' => 'seller_country', 'flags' => ['split_payment']]);
        $add('it_habitual_exporter', 'IT', 'IT', self::EXPORTER, null, ['code' => 'IT-N3.5', 'flags' => ['declaration_of_intent']]);
        $add('it_construction_rc', 'IT', 'IT', self::B2B, 'ConstructionSubcontract', ['code' => 'IT-N6.7', 'flags' => ['reverse_charge']]);
        $add('it_exempt_services', 'IT', 'IT', null, 'ExemptServices', ['code' => 'IT-N4']);
        $add('it_domestic', 'IT', 'IT', null, null, ['resolution' => 'seller_country']);

        // --- Italy to countries outside the EU and Switzerland ---
        foreach (self::GOODS as $group) {
            $add('it_export_goods', 'IT', 'NON_EU', null, $group, ['code' => 'IT-N3.1']);
        }

        foreach (self::SERVICES as $group) {
            $add('it_export_services', 'IT', 'NON_EU', null, $group, ['code' => 'IT-N2.1']);
        }

        // --- Italy to Switzerland: mail-order regime above CHF 100,000 (or by option), export otherwise ---
        foreach (self::GOODS as $group) {
            $add('it_ch_mail_order', 'IT', 'CH', self::B2C, $group, ['ch' => true, 'code' => 'CH-MO', 'resolution' => 'ship_to_country', 'regime' => 'ch_mail_order', 'flags' => ['mail_order']]);
        }

        foreach (self::GOODS as $group) {
            $add('it_ch_export_goods', 'IT', 'CH', null, $group, ['code' => 'IT-N3.1']);
        }

        foreach (self::SERVICES as $group) {
            $add('it_ch_services', 'IT', 'CH', null, $group, ['code' => 'IT-N2.1']);
        }

        // --- Italy to the EU: B2B with a valid VIES number, B2B without, B2C under OSS or at origin ---
        foreach (self::GOODS as $group) {
            $add('it_eu_b2b_goods', 'IT', 'EU', self::B2B, $group, ['vies' => true, 'code' => 'IT-N3.2', 'flags' => ['intrastat']]);
        }

        foreach (self::SERVICES as $group) {
            $add('it_eu_b2b_services', 'IT', 'EU', self::B2B, $group, ['vies' => true, 'code' => 'IT-N2.1']);
        }

        $add('it_eu_b2b_no_vies', 'IT', 'EU', self::B2B, null, ['vies' => false, 'resolution' => 'seller_country']);

        foreach ([...self::GOODS, 'DigitalServices_TBE'] as $group) {
            $add('it_eu_b2c_oss', 'IT', 'EU', self::B2C, $group, ['oss' => true, 'code' => 'IT-N7-OSS', 'resolution' => 'ship_to_country', 'regime' => 'oss_union', 'flags' => ['oss', 'lipe_excluded']]);
        }

        foreach ([...self::GOODS, 'DigitalServices_TBE'] as $group) {
            $add('it_eu_b2c_origin', 'IT', 'EU', self::B2C, $group, ['oss' => false, 'resolution' => 'seller_country']);
        }

        $add('it_eu_other', 'IT', 'EU', null, null, ['resolution' => 'seller_country']);

        // --- Switzerland ---
        $add('ch_exempt_services', 'CH', 'CH', null, 'ExemptServices', ['code' => 'CH-EXEMPT']);
        $add('ch_domestic', 'CH', 'CH', null, null, ['resolution' => 'seller_country']);

        foreach (self::GOODS as $group) {
            $add('ch_ioss', 'CH', 'EU', self::B2C, $group, ['max' => '150.00', 'code' => 'CH-IOSS', 'resolution' => 'ship_to_country', 'regime' => 'ioss', 'flags' => ['ioss']]);
        }

        foreach (['EU', 'NON_EU'] as $scope) {
            foreach (self::GOODS as $group) {
                $add('ch_export', 'CH', $scope, null, $group, ['code' => 'CH-EXP']);
            }
        }

        foreach (['EU', 'NON_EU'] as $scope) {
            foreach (self::SERVICES as $group) {
                $add('ch_services_abroad', 'CH', $scope, self::B2B, $group, ['code' => 'CH-FOREIGN']);
            }
        }

        $add('ch_b2c_abroad', 'CH', '*', self::B2C, null, ['resolution' => 'seller_country']);
        $add('ch_other', 'CH', '*', null, null, ['resolution' => 'seller_country']);

        // --- Any other seller: the VAT of the seller's country ---
        $add('generic_origin', '*', '*', null, null, ['resolution' => 'seller_country']);

        foreach ($rules as $index => $rule) {
            $rules[$index]['priority'] = ($index + 1) * 10;
        }

        return $rules;
    }

    /**
     * Name and explanation of each rule family: family => [names [it, en, de, fr], explanations [it, en, de, fr]]. Placeholders: {seller}, {ship_from},
     * {ship_to}, {code}, {rate}, {natura}, {estv}.
     *
     * @return array<string, array{0: array{0: string, 1: string, 2: string, 3: string}, 1: array{0: string, 1: string, 2: string, 3: string}}>
     */
    public static function families(): array
    {
        return [
            'it_pa_split' => [
                ['Italia - Pubblica Amministrazione (split payment)', 'Italy - Public administration (split payment)', 'Italien - Öffentliche Verwaltung (Split Payment)', 'Italie - Administration publique (split payment)'],
                ['Venditore {seller} verso ente pubblico in {ship_to}: IVA {rate}% ({code}) esposta in fattura e versata dal cessionario (scissione dei pagamenti, art. 17-ter DPR 633/72).', 'Seller {seller} to a public body in {ship_to}: VAT {rate}% ({code}) shown on the invoice and paid by the buyer (split payment, art. 17-ter DPR 633/72).', 'Verkäufer {seller} an eine öffentliche Stelle in {ship_to}: MwSt {rate}% ({code}) ausgewiesen und vom Erwerber abgeführt (Split Payment, Art. 17-ter DPR 633/72).', 'Vendeur {seller} vers un organisme public en {ship_to}: TVA {rate}% ({code}) facturée et versée par l\'acquéreur (split payment, art. 17-ter DPR 633/72).'],
            ],
            'it_habitual_exporter' => [
                ['Italia - Esportatore abituale (lettera d\'intento)', 'Italy - Habitual exporter (declaration of intent)', 'Italien - Gewohnheitsmäßiger Exporteur (Absichtserklärung)', 'Italie - Exportateur habituel (déclaration d\'intention)'],
                ['Il cessionario è esportatore abituale con lettera d\'intento valida: operazione non imponibile, Natura {natura} ({code}).', 'The buyer is a habitual exporter with a valid declaration of intent: not taxable, Natura {natura} ({code}).', 'Der Erwerber ist gewohnheitsmäßiger Exporteur mit gültiger Absichtserklärung: nicht steuerbar, Natura {natura} ({code}).', 'L\'acquéreur est un exportateur habituel avec une déclaration d\'intention valide: non imposable, Natura {natura} ({code}).'],
            ],
            'it_construction_rc' => [
                ['Italia - Inversione contabile edilizia', 'Italy - Construction reverse charge', 'Italien - Reverse Charge Bau', 'Italie - Autoliquidation bâtiment'],
                ['Prestazione edile tra soggetti passivi in {ship_to}: l\'IVA è dovuta dal committente (art. 17 DPR 633/72), Natura {natura} ({code}).', 'Construction service between taxable persons in {ship_to}: VAT is due by the customer (art. 17 DPR 633/72), Natura {natura} ({code}).', 'Bauleistung zwischen Steuerpflichtigen in {ship_to}: Die MwSt schuldet der Auftraggeber (Art. 17 DPR 633/72), Natura {natura} ({code}).', 'Prestation de construction entre assujettis en {ship_to}: la TVA est due par le preneur (art. 17 DPR 633/72), Natura {natura} ({code}).'],
            ],
            'it_exempt_services' => [
                ['Italia - Prestazione esente art. 10', 'Italy - Exempt service (art. 10)', 'Italien - Befreite Leistung (Art. 10)', 'Italie - Prestation exonérée (art. 10)'],
                ['Prestazione esente in {ship_to}: Natura {natura} ({code}), nessuna IVA.', 'Exempt service in {ship_to}: Natura {natura} ({code}), no VAT.', 'Befreite Leistung in {ship_to}: Natura {natura} ({code}), keine MwSt.', 'Prestation exonérée en {ship_to}: Natura {natura} ({code}), pas de TVA.'],
            ],
            'it_domestic' => [
                ['Italia - Operazione interna', 'Italy - Domestic supply', 'Italien - Inlandslieferung', 'Italie - Opération interne'],
                ['Operazione interna {seller} -> {ship_to}: si applica l\'aliquota IVA {rate}% ({code}) in vigore alla data della prestazione.', 'Domestic supply {seller} -> {ship_to}: the VAT rate {rate}% ({code}) valid on the date of the supply applies.', 'Inlandslieferung {seller} -> {ship_to}: Es gilt der am Leistungsdatum gültige MwSt-Satz {rate}% ({code}).', 'Opération interne {seller} -> {ship_to}: le taux de TVA {rate}% ({code}) en vigueur à la date de la prestation s\'applique.'],
            ],
            'it_export_goods' => [
                ['Italia - Esportazione di beni extra-UE', 'Italy - Export of goods outside the EU', 'Italien - Ausfuhr von Waren ausserhalb der EU', 'Italie - Exportation de biens hors UE'],
                ['Cessione di beni da {seller} a {ship_to} (paese terzo): esportazione non imponibile, Natura {natura} ({code}).', 'Goods supplied from {seller} to {ship_to} (third country): not taxable export, Natura {natura} ({code}).', 'Warenlieferung von {seller} nach {ship_to} (Drittland): nicht steuerbare Ausfuhr, Natura {natura} ({code}).', 'Livraison de biens de {seller} vers {ship_to} (pays tiers): exportation non imposable, Natura {natura} ({code}).'],
            ],
            'it_export_services' => [
                ['Italia - Servizi verso paesi extra-UE', 'Italy - Services to countries outside the EU', 'Italien - Dienstleistungen in Drittländer', 'Italie - Services vers des pays tiers'],
                ['Prestazione da {seller} a {ship_to} (paese terzo): luogo della prestazione fuori dall\'Italia, non soggetta, Natura {natura} ({code}).', 'Service from {seller} to {ship_to} (third country): place of supply outside Italy, outside the scope, Natura {natura} ({code}).', 'Leistung von {seller} nach {ship_to} (Drittland): Leistungsort ausserhalb Italiens, nicht steuerbar, Natura {natura} ({code}).', 'Prestation de {seller} vers {ship_to} (pays tiers): lieu de prestation hors d\'Italie, hors champ, Natura {natura} ({code}).'],
            ],
            'it_ch_mail_order' => [
                ['Italia -> Svizzera - Vendita per corrispondenza oltre CHF 100\'000', 'Italy -> Switzerland - Mail order above CHF 100,000', 'Italien -> Schweiz - Versandhandel über CHF 100\'000', 'Italie -> Suisse - Vente par correspondance au-dessus de CHF 100\'000'],
                ['Vendita a consumatori in Svizzera di invii di scarso valore da {seller}: soglia di CHF 100\'000 superata (o opzione): fornitura in Svizzera, IVA svizzera {rate}% ({code}), cifra AFC {estv}.', 'Low-value consignments from {seller} to consumers in Switzerland: CHF 100,000 threshold exceeded (or option): supply in Switzerland, Swiss VAT {rate}% ({code}), AFC cipher {estv}.', 'Kleinsendungen von {seller} an Konsumenten in der Schweiz: Schwelle von CHF 100\'000 überschritten (oder Option): Lieferung im Inland, Schweizer MWST {rate}% ({code}), ESTV-Ziffer {estv}.', 'Envois de faible valeur de {seller} à des consommateurs en Suisse: seuil de CHF 100\'000 dépassé (ou option): livraison en Suisse, TVA suisse {rate}% ({code}), chiffre AFC {estv}.'],
            ],
            'it_ch_export_goods' => [
                ['Italia -> Svizzera - Esportazione', 'Italy -> Switzerland - Export', 'Italien -> Schweiz - Ausfuhr', 'Italie -> Suisse - Exportation'],
                ['Cessione di beni da {seller} alla Svizzera, soglia della vendita per corrispondenza non applicabile: esportazione non imponibile, Natura {natura} ({code}).', 'Goods supplied from {seller} to Switzerland, mail-order regime not applicable: not taxable export, Natura {natura} ({code}).', 'Warenlieferung von {seller} in die Schweiz, Versandhandelsregelung nicht anwendbar: nicht steuerbare Ausfuhr, Natura {natura} ({code}).', 'Livraison de biens de {seller} vers la Suisse, régime de la vente par correspondance non applicable: exportation non imposable, Natura {natura} ({code}).'],
            ],
            'it_ch_services' => [
                ['Italia -> Svizzera - Servizi', 'Italy -> Switzerland - Services', 'Italien -> Schweiz - Dienstleistungen', 'Italie -> Suisse - Services'],
                ['Prestazione da {seller} alla Svizzera: luogo della prestazione fuori dall\'Italia, non soggetta, Natura {natura} ({code}).', 'Service from {seller} to Switzerland: place of supply outside Italy, outside the scope, Natura {natura} ({code}).', 'Leistung von {seller} in die Schweiz: Leistungsort ausserhalb Italiens, nicht steuerbar, Natura {natura} ({code}).', 'Prestation de {seller} vers la Suisse: lieu de prestation hors d\'Italie, hors champ, Natura {natura} ({code}).'],
            ],
            'it_eu_b2b_goods' => [
                ['Italia -> UE - Cessione intracomunitaria B2B', 'Italy -> EU - B2B intra-Community supply', 'Italien -> EU - B2B innergemeinschaftliche Lieferung', 'Italie -> UE - Livraison intracommunautaire B2B'],
                ['Cessione di beni a un soggetto passivo in {ship_to} con partita IVA valida in VIES alla data dell\'operazione: cessione intracomunitaria non imponibile (art. 41 DL 331/93), Natura {natura} ({code}); da includere negli elenchi Intrastat.', 'Goods supplied to a taxable person in {ship_to} with a VAT number valid in VIES on the date of the transaction: not taxable intra-Community supply (art. 41 DL 331/93), Natura {natura} ({code}); to be included in the Intrastat returns.', 'Warenlieferung an einen Steuerpflichtigen in {ship_to} mit am Tag des Umsatzes in VIES gültiger USt-IdNr.: nicht steuerbare innergemeinschaftliche Lieferung (Art. 41 DL 331/93), Natura {natura} ({code}); in die Intrastat-Meldung aufzunehmen.', 'Livraison de biens à un assujetti en {ship_to} avec un numéro de TVA valide dans le VIES à la date de l\'opération: livraison intracommunautaire non imposable (art. 41 DL 331/93), Natura {natura} ({code}); à inclure dans les états Intrastat.'],
            ],
            'it_eu_b2b_services' => [
                ['Italia -> UE - Servizi B2B', 'Italy -> EU - B2B services', 'Italien -> EU - B2B-Dienstleistungen', 'Italie -> UE - Services B2B'],
                ['Prestazione a un soggetto passivo in {ship_to} con partita IVA valida in VIES: luogo della prestazione nel Paese del committente (art. 7-ter DPR 633/72), non soggetta, Natura {natura} ({code}).', 'Service to a taxable person in {ship_to} with a valid VIES number: place of supply in the customer\'s country (art. 7-ter DPR 633/72), outside the scope, Natura {natura} ({code}).', 'Leistung an einen Steuerpflichtigen in {ship_to} mit gültiger VIES-Nummer: Leistungsort im Land des Auftraggebers (Art. 7-ter DPR 633/72), nicht steuerbar, Natura {natura} ({code}).', 'Prestation à un assujetti en {ship_to} avec un numéro VIES valide: lieu de prestation dans le pays du preneur (art. 7-ter DPR 633/72), hors champ, Natura {natura} ({code}).'],
            ],
            'it_eu_b2b_no_vies' => [
                ['Italia -> UE - B2B senza VIES valido', 'Italy -> EU - B2B without a valid VIES number', 'Italien -> EU - B2B ohne gültige VIES-Nummer', 'Italie -> UE - B2B sans numéro VIES valide'],
                ['Il numero di partita IVA dell\'acquirente in {ship_to} non risulta valido in VIES: la qualità di soggetto passivo non è provata, si applica l\'IVA italiana {rate}% ({code}).', 'The buyer\'s VAT number in {ship_to} is not valid in VIES: the status as a taxable person is not proven, Italian VAT {rate}% ({code}) applies.', 'Die USt-IdNr. des Käufers in {ship_to} ist in VIES nicht gültig: Die Unternehmereigenschaft ist nicht nachgewiesen, es gilt die italienische MwSt {rate}% ({code}).', 'Le numéro de TVA de l\'acheteur en {ship_to} n\'est pas valide dans le VIES: la qualité d\'assujetti n\'est pas prouvée, la TVA italienne {rate}% ({code}) s\'applique.'],
            ],
            'it_eu_b2c_oss' => [
                ['Italia -> UE - Vendite a distanza B2C sopra EUR 10\'000 (OSS)', 'Italy -> EU - B2C distance sales above EUR 10,000 (OSS)', 'Italien -> EU - B2C-Fernverkäufe über EUR 10\'000 (OSS)', 'Italie -> UE - Ventes à distance B2C au-dessus de EUR 10\'000 (OSS)'],
                ['Vendita a distanza o servizio TBE a un consumatore in {ship_to}: soglia UE di EUR 10\'000 superata (o opzione OSS): IVA dello Stato di consumo {ship_to} al {rate}% alla data della prestazione, Natura {natura} ({code}), esclusa dalla liquidazione IVA interna (LIPE).', 'Distance sale or TBE service to a consumer in {ship_to}: EU threshold of EUR 10,000 exceeded (or OSS option): VAT of the Member State of consumption {ship_to} at {rate}% on the date of the supply, Natura {natura} ({code}), excluded from the domestic VAT settlement (LIPE).', 'Fernverkauf oder TBE-Leistung an einen Verbraucher in {ship_to}: EU-Schwelle von EUR 10\'000 überschritten (oder OSS-Option): MwSt des Verbrauchsmitgliedstaats {ship_to} zu {rate}% am Tag der Leistung, Natura {natura} ({code}), von der inländischen MwSt-Abrechnung (LIPE) ausgenommen.', 'Vente à distance ou service TBE à un consommateur en {ship_to}: seuil UE de EUR 10\'000 dépassé (ou option OSS): TVA de l\'État membre de consommation {ship_to} à {rate}% à la date de la prestation, Natura {natura} ({code}), exclue de la liquidation de TVA interne (LIPE).'],
            ],
            'it_eu_b2c_origin' => [
                ['Italia -> UE - B2C sotto EUR 10\'000 (IVA d\'origine)', 'Italy -> EU - B2C below EUR 10,000 (origin VAT)', 'Italien -> EU - B2C unter EUR 10\'000 (Ursprungsland-MwSt)', 'Italie -> UE - B2C sous EUR 10\'000 (TVA d\'origine)'],
                ['Vendita a un consumatore in {ship_to}: soglia UE di EUR 10\'000 non superata e nessuna opzione OSS, si applica l\'IVA del Paese d\'origine {seller} al {rate}% ({code}).', 'Sale to a consumer in {ship_to}: EU threshold of EUR 10,000 not exceeded and no OSS option, the VAT of the country of origin {seller} at {rate}% ({code}) applies.', 'Verkauf an einen Verbraucher in {ship_to}: EU-Schwelle von EUR 10\'000 nicht überschritten und keine OSS-Option, es gilt die MwSt des Ursprungslandes {seller} zu {rate}% ({code}).', 'Vente à un consommateur en {ship_to}: seuil UE de EUR 10\'000 non dépassé et pas d\'option OSS, la TVA du pays d\'origine {seller} à {rate}% ({code}) s\'applique.'],
            ],
            'it_eu_other' => [
                ['Italia -> UE - Altri casi', 'Italy -> EU - Other cases', 'Italien -> EU - Sonstige Fälle', 'Italie -> UE - Autres cas'],
                ['Operazione verso {ship_to} non coperta da regole speciali: IVA del Paese d\'origine {seller} al {rate}% ({code}).', 'Supply to {ship_to} not covered by a special rule: VAT of the country of origin {seller} at {rate}% ({code}).', 'Lieferung nach {ship_to} ohne Sonderregel: MwSt des Ursprungslandes {seller} zu {rate}% ({code}).', 'Opération vers {ship_to} non couverte par une règle spéciale: TVA du pays d\'origine {seller} à {rate}% ({code}).'],
            ],
            'ch_exempt_services' => [
                ['Svizzera - Prestazione esclusa dall\'imposta', 'Switzerland - Supply excluded from tax', 'Schweiz - Von der Steuer ausgenommene Leistung', 'Suisse - Prestation exclue de l\'impôt'],
                ['Prestazione in Svizzera esclusa dall\'imposta (art. 21 LIVA): cifra AFC {estv} ({code}).', 'Supply in Switzerland excluded from tax (art. 21 MWSTG): AFC cipher {estv} ({code}).', 'Leistung im Inland von der Steuer ausgenommen (Art. 21 MWSTG): ESTV-Ziffer {estv} ({code}).', 'Prestation en Suisse exclue de l\'impôt (art. 21 LTVA): chiffre AFC {estv} ({code}).'],
            ],
            'ch_domestic' => [
                ['Svizzera - Operazione interna', 'Switzerland - Domestic supply', 'Schweiz - Inlandumsatz', 'Suisse - Opération intérieure'],
                ['Operazione in Svizzera: l\'aliquota si determina dal periodo della prestazione, non dalla data della fattura (art. 115 LIVA): {rate}% ({code}), cifra AFC {estv}.', 'Supply in Switzerland: the rate follows the service period, not the invoice date (art. 115 MWSTG): {rate}% ({code}), AFC cipher {estv}.', 'Umsatz im Inland: Der Steuersatz richtet sich nach dem Leistungszeitraum, nicht nach dem Rechnungsdatum (Art. 115 MWSTG): {rate}% ({code}), ESTV-Ziffer {estv}.', 'Opération en Suisse: le taux dépend de la période de la prestation et non de la date de la facture (art. 115 LTVA): {rate}% ({code}), chiffre AFC {estv}.'],
            ],
            'ch_ioss' => [
                ['Svizzera -> UE - Invii fino a EUR 150 (IOSS)', 'Switzerland -> EU - Consignments up to EUR 150 (IOSS)', 'Schweiz -> EU - Sendungen bis EUR 150 (IOSS)', 'Suisse -> UE - Envois jusqu\'à EUR 150 (IOSS)'],
                ['Vendita a un consumatore in {ship_to} di un invio fino a EUR 150: IVA del Paese di destinazione al {rate}% assolta tramite IOSS ({code}).', 'Sale to a consumer in {ship_to} of a consignment up to EUR 150: VAT of the destination country at {rate}% accounted for under IOSS ({code}).', 'Verkauf an einen Verbraucher in {ship_to} einer Sendung bis EUR 150: MwSt des Bestimmungslandes zu {rate}% über IOSS entrichtet ({code}).', 'Vente à un consommateur en {ship_to} d\'un envoi jusqu\'à EUR 150: TVA du pays de destination à {rate}% acquittée via l\'IOSS ({code}).'],
            ],
            'ch_export' => [
                ['Svizzera - Esportazione', 'Switzerland - Export', 'Schweiz - Ausfuhr', 'Suisse - Exportation'],
                ['Cessione di beni da {seller} a {ship_to}: esportazione esente da imposta (art. 23 LIVA), cifra AFC {estv} ({code}).', 'Goods supplied from {seller} to {ship_to}: export exempt from tax (art. 23 MWSTG), AFC cipher {estv} ({code}).', 'Warenlieferung von {seller} nach {ship_to}: von der Steuer befreite Ausfuhr (Art. 23 MWSTG), ESTV-Ziffer {estv} ({code}).', 'Livraison de biens de {seller} vers {ship_to}: exportation exonérée de l\'impôt (art. 23 LTVA), chiffre AFC {estv} ({code}).'],
            ],
            'ch_services_abroad' => [
                ['Svizzera - Prestazione a un\'impresa all\'estero', 'Switzerland - Service to a business abroad', 'Schweiz - Dienstleistung an ein Unternehmen im Ausland', 'Suisse - Prestation à une entreprise à l\'étranger'],
                ['Prestazione a un\'impresa in {ship_to}: luogo della prestazione all\'estero (art. 8 cpv. 1 LIVA), cifra AFC {estv} ({code}).', 'Service to a business in {ship_to}: place of supply abroad (art. 8 para. 1 MWSTG), AFC cipher {estv} ({code}).', 'Dienstleistung an ein Unternehmen in {ship_to}: Leistungsort im Ausland (Art. 8 Abs. 1 MWSTG), ESTV-Ziffer {estv} ({code}).', 'Prestation à une entreprise en {ship_to}: lieu de la prestation à l\'étranger (art. 8 al. 1 LTVA), chiffre AFC {estv} ({code}).'],
            ],
            'ch_b2c_abroad' => [
                ['Svizzera - Prestazione a un consumatore all\'estero', 'Switzerland - Service to a consumer abroad', 'Schweiz - Dienstleistung an einen Konsumenten im Ausland', 'Suisse - Prestation à un consommateur à l\'étranger'],
                ['Prestazione a un consumatore in {ship_to}: il luogo della prestazione resta la sede del prestatore ({seller}), IVA svizzera {rate}% ({code}).', 'Service to a consumer in {ship_to}: the place of supply stays the supplier\'s seat ({seller}), Swiss VAT {rate}% ({code}).', 'Dienstleistung an einen Konsumenten in {ship_to}: Leistungsort bleibt der Sitz des Leistungserbringers ({seller}), Schweizer MWST {rate}% ({code}).', 'Prestation à un consommateur en {ship_to}: le lieu de la prestation reste le siège du prestataire ({seller}), TVA suisse {rate}% ({code}).'],
            ],
            'ch_other' => [
                ['Svizzera - Altri casi', 'Switzerland - Other cases', 'Schweiz - Sonstige Fälle', 'Suisse - Autres cas'],
                ['Operazione da {seller} a {ship_to} senza regola speciale: IVA svizzera {rate}% ({code}), cifra AFC {estv}.', 'Supply from {seller} to {ship_to} without a special rule: Swiss VAT {rate}% ({code}), AFC cipher {estv}.', 'Umsatz von {seller} nach {ship_to} ohne Sonderregel: Schweizer MWST {rate}% ({code}), ESTV-Ziffer {estv}.', 'Opération de {seller} vers {ship_to} sans règle spéciale: TVA suisse {rate}% ({code}), chiffre AFC {estv}.'],
            ],
            'generic_origin' => [
                ['Altri venditori - IVA del Paese d\'origine', 'Other sellers - VAT of the country of origin', 'Andere Verkäufer - MwSt des Ursprungslandes', 'Autres vendeurs - TVA du pays d\'origine'],
                ['Nessuna regola specifica per il venditore in {seller}: IVA del Paese del venditore al {rate}% ({code}).', 'No specific rule for a seller in {seller}: VAT of the seller\'s country at {rate}% ({code}).', 'Keine spezifische Regel für einen Verkäufer in {seller}: MwSt des Verkäuferlandes zu {rate}% ({code}).', 'Pas de règle spécifique pour un vendeur en {seller}: TVA du pays du vendeur à {rate}% ({code}).'],
            ],
        ];
    }
}
