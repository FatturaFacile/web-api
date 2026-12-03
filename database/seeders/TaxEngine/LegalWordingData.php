<?php

declare(strict_types=1);

namespace Database\Seeders\TaxEngine;

/**
 * Names and mandatory invoice wordings of the VAT codes without a rate (SDI Natura, Swiss export, exempt and mail-order codes), each [it, en, de, fr].
 * Legal and regulatory acronyms (SDI, PEC, AVS, LPP, QR-IBAN, P/IVA, CF, UID, IDI, OSS, IOSS, VIES, MWST, LIVA) stay untranslated. The wordings are the
 * citations the document must carry; a company may add its own text in its translation rows.
 */
final class LegalWordingData
{
    /**
     * Official description of the FatturaPA Natura codes: natura => [it, en, de, fr].
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function naturaNames(): array
    {
        return [
            'N1' => ['Escluse ex art. 15 DPR 633/72', 'Excluded under art. 15 DPR 633/72', 'Ausgeschlossen gemäß Art. 15 DPR 633/72', 'Exclues selon l\'art. 15 DPR 633/72'],
            'N2.1' => ['Non soggette ad IVA ai sensi degli artt. da 7 a 7-septies del DPR 633/72', 'Outside the scope of VAT under arts. 7 to 7-septies DPR 633/72', 'Nicht der MwSt unterliegend gemäß Art. 7 bis 7-septies DPR 633/72', 'Hors champ de la TVA selon les art. 7 à 7-septies DPR 633/72'],
            'N2.2' => ['Non soggette - altri casi', 'Outside the scope of VAT - other cases', 'Nicht steuerbar - sonstige Fälle', 'Hors champ - autres cas'],
            'N3.1' => ['Non imponibili - esportazioni', 'Not taxable - exports', 'Nicht steuerbar - Ausfuhren', 'Non imposables - exportations'],
            'N3.2' => ['Non imponibili - cessioni intracomunitarie', 'Not taxable - intra-Community supplies', 'Nicht steuerbar - innergemeinschaftliche Lieferungen', 'Non imposables - livraisons intracommunautaires'],
            'N3.3' => ['Non imponibili - cessioni verso San Marino', 'Not taxable - supplies to San Marino', 'Nicht steuerbar - Lieferungen nach San Marino', 'Non imposables - livraisons vers Saint-Marin'],
            'N3.4' => ['Non imponibili - operazioni assimilate alle cessioni all\'esportazione', 'Not taxable - operations treated as exports', 'Nicht steuerbar - den Ausfuhren gleichgestellte Umsätze', 'Non imposables - opérations assimilées aux exportations'],
            'N3.5' => ['Non imponibili - a seguito di dichiarazioni d\'intento', 'Not taxable - under declarations of intent', 'Nicht steuerbar - aufgrund von Absichtserklärungen', 'Non imposables - suite à des déclarations d\'intention'],
            'N3.6' => ['Non imponibili - altre operazioni che non concorrono alla formazione del plafond', 'Not taxable - other operations that do not build the plafond', 'Nicht steuerbar - sonstige Umsätze ohne Plafond-Bildung', 'Non imposables - autres opérations hors plafond'],
            'N4' => ['Esenti', 'Exempt', 'Befreit', 'Exonérées'],
            'N5' => ['Regime del margine / IVA non esposta in fattura', 'Margin scheme / VAT not shown on the invoice', 'Margenregelung / MwSt nicht ausgewiesen', 'Régime de la marge / TVA non apparente'],
            'N6.1' => ['Inversione contabile - cessione di rottami e altri materiali di recupero', 'Reverse charge - scrap and recovered materials', 'Reverse Charge - Schrott und Altmaterial', 'Autoliquidation - ferrailles et matériaux de récupération'],
            'N6.2' => ['Inversione contabile - cessione di oro e argento ai sensi della L. 7/2000 nonché di oreficeria usata', 'Reverse charge - gold and silver, used jewellery', 'Reverse Charge - Gold und Silber, gebrauchter Schmuck', 'Autoliquidation - or et argent, bijouterie d\'occasion'],
            'N6.3' => ['Inversione contabile - subappalto nel settore edile', 'Reverse charge - construction subcontracting', 'Reverse Charge - Bau-Subunternehmen', 'Autoliquidation - sous-traitance dans le bâtiment'],
            'N6.4' => ['Inversione contabile - cessione di fabbricati', 'Reverse charge - supply of buildings', 'Reverse Charge - Lieferung von Gebäuden', 'Autoliquidation - cession de bâtiments'],
            'N6.5' => ['Inversione contabile - cessione di telefoni cellulari', 'Reverse charge - mobile phones', 'Reverse Charge - Mobiltelefone', 'Autoliquidation - téléphones mobiles'],
            'N6.6' => ['Inversione contabile - cessione di prodotti elettronici', 'Reverse charge - electronic products', 'Reverse Charge - elektronische Produkte', 'Autoliquidation - produits électroniques'],
            'N6.7' => ['Inversione contabile - prestazioni comparto edile e settori connessi', 'Reverse charge - construction and related sectors', 'Reverse Charge - Bauwesen und verwandte Branchen', 'Autoliquidation - bâtiment et secteurs connexes'],
            'N6.8' => ['Inversione contabile - operazioni settore energetico', 'Reverse charge - energy sector', 'Reverse Charge - Energiesektor', 'Autoliquidation - secteur de l\'énergie'],
            'N6.9' => ['Inversione contabile - altri casi', 'Reverse charge - other cases', 'Reverse Charge - sonstige Fälle', 'Autoliquidation - autres cas'],
            'N7' => ['IVA assolta in altro stato UE (OSS / IOSS, vendite a distanza)', 'VAT paid in another EU State (OSS / IOSS distance sales)', 'MwSt in anderem EU-Staat entrichtet (OSS / IOSS, Fernverkäufe)', 'TVA acquittée dans un autre État UE (OSS / IOSS, ventes à distance)'],
        ];
    }

    /**
     * Mandatory invoice wording by Natura code: natura => [it, en, de, fr]. Codes not listed have no mandatory citation beyond the Natura code.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function naturaWordings(): array
    {
        return [
            'N1' => ['Operazione esclusa dal campo IVA ai sensi dell\'art. 15 DPR 633/72', 'Operation excluded from VAT under art. 15 DPR 633/72', 'Vom MwSt-Bereich ausgeschlossener Umsatz gemäß Art. 15 DPR 633/72', 'Opération exclue de la TVA selon l\'art. 15 DPR 633/72'],
            'N2.1' => ['Operazione non soggetta ad IVA ai sensi degli artt. da 7 a 7-septies del DPR 633/72', 'Operation outside the scope of VAT under arts. 7 to 7-septies DPR 633/72 (place of supply outside Italy)', 'Nicht der MwSt unterliegender Umsatz gemäß Art. 7 bis 7-septies DPR 633/72 (Leistungsort außerhalb Italiens)', 'Opération hors champ de la TVA selon les art. 7 à 7-septies DPR 633/72 (lieu de prestation hors d\'Italie)'],
            'N3.1' => ['Operazione non imponibile - esportazione ai sensi dell\'art. 8, comma 1, lett. a) e b), DPR 633/72', 'Not taxable - export under art. 8 para. 1 lit. a) and b) DPR 633/72', 'Nicht steuerbare Ausfuhr gemäß Art. 8 Abs. 1 Bst. a) und b) DPR 633/72', 'Non imposable - exportation selon l\'art. 8 al. 1 let. a) et b) DPR 633/72'],
            'N3.2' => ['Cessione intracomunitaria non imponibile ai sensi dell\'art. 41 DL 331/93', 'Intra-Community supply not taxable under art. 41 DL 331/93', 'Nicht steuerbare innergemeinschaftliche Lieferung gemäß Art. 41 DL 331/93', 'Livraison intracommunautaire non imposable selon l\'art. 41 DL 331/93'],
            'N3.5' => ['Operazione non imponibile ai sensi dell\'art. 8, comma 1, lett. c), DPR 633/72 a seguito di dichiarazione d\'intento (n. e data da indicare)', 'Not taxable under art. 8 para. 1 lit. c) DPR 633/72 following a declaration of intent (state number and date)', 'Nicht steuerbar gemäß Art. 8 Abs. 1 Bst. c) DPR 633/72 aufgrund einer Absichtserklärung (Nummer und Datum angeben)', 'Non imposable selon l\'art. 8 al. 1 let. c) DPR 633/72 suite à une déclaration d\'intention (indiquer numéro et date)'],
            'N4' => ['Operazione esente da IVA ai sensi dell\'art. 10 DPR 633/72', 'VAT-exempt operation under art. 10 DPR 633/72', 'MwSt-befreiter Umsatz gemäß Art. 10 DPR 633/72', 'Opération exonérée de TVA selon l\'art. 10 DPR 633/72'],
            'N6.3' => ['Inversione contabile - art. 17, comma 6, lett. a), DPR 633/72', 'Reverse charge - art. 17 para. 6 lit. a) DPR 633/72', 'Reverse Charge - Art. 17 Abs. 6 Bst. a) DPR 633/72', 'Autoliquidation - art. 17 al. 6 let. a) DPR 633/72'],
            'N6.7' => ['Inversione contabile - art. 17, comma 6, lett. a-ter), DPR 633/72', 'Reverse charge - art. 17 para. 6 lit. a-ter) DPR 633/72', 'Reverse Charge - Art. 17 Abs. 6 Bst. a-ter) DPR 633/72', 'Autoliquidation - art. 17 al. 6 let. a-ter) DPR 633/72'],
            'N6.9' => ['Inversione contabile - art. 17 DPR 633/72', 'Reverse charge - art. 17 DPR 633/72', 'Reverse Charge - Art. 17 DPR 633/72', 'Autoliquidation - art. 17 DPR 633/72'],
            'N7' => ['IVA assolta nello Stato membro di consumo con il regime OSS (art. 7-octies DPR 633/72 e artt. 41 e 58 DL 331/93)', 'VAT accounted for in the Member State of consumption under the OSS scheme (art. 7-octies DPR 633/72 and arts. 41 and 58 DL 331/93)', 'MwSt im Verbrauchsmitgliedstaat im OSS-Verfahren entrichtet (Art. 7-octies DPR 633/72 und Art. 41 und 58 DL 331/93)', 'TVA acquittée dans l\'État membre de consommation selon le régime OSS (art. 7-octies DPR 633/72 et art. 41 et 58 DL 331/93)'],
        ];
    }

    /**
     * Swiss codes without a rate: code => [names [it, en, de, fr], wording [it, en, de, fr]].
     *
     * @return array<string, array{0: array{0: string, 1: string, 2: string, 3: string}, 1: array{0: string, 1: string, 2: string, 3: string}}>
     */
    public static function swissNames(): array
    {
        return [
            'CH-EXP' => [
                ['Svizzera - Esportazione esente', 'Switzerland - Exempt export', 'Schweiz - Von der Steuer befreite Ausfuhr', 'Suisse - Exportation exonérée'],
                ['Esportazione esente da imposta (art. 23 LIVA)', 'Export exempt from tax (art. 23 MWSTG)', 'Von der Steuer befreite Ausfuhr (Art. 23 MWSTG)', 'Exportation exonérée de l\'impôt (art. 23 LTVA)'],
            ],
            'CH-FOREIGN' => [
                ['Svizzera - Prestazione all\'estero', 'Switzerland - Supply abroad', 'Schweiz - Leistung im Ausland', 'Suisse - Prestation à l\'étranger'],
                ['Prestazione di servizi fornita all\'estero, non soggetta all\'imposta (art. 8 cpv. 1 LIVA)', 'Service supplied abroad, not subject to tax (art. 8 para. 1 MWSTG)', 'Im Ausland erbrachte Dienstleistung, nicht steuerbar (Art. 8 Abs. 1 MWSTG)', 'Prestation de services fournie à l\'étranger, non imposable (art. 8 al. 1 LTVA)'],
            ],
            'CH-EXEMPT' => [
                ['Svizzera - Prestazione esclusa dall\'imposta', 'Switzerland - Supply excluded from tax', 'Schweiz - Von der Steuer ausgenommene Leistung', 'Suisse - Prestation exclue du champ de l\'impôt'],
                ['Prestazione esclusa dall\'imposta senza opzione (art. 21 LIVA)', 'Supply excluded from tax without option (art. 21 MWSTG)', 'Von der Steuer ausgenommene Leistung ohne Option (Art. 21 MWSTG)', 'Prestation exclue du champ de l\'impôt sans option (art. 21 LTVA)'],
            ],
            'CH-MO' => [
                ['Svizzera - Vendita per corrispondenza (regime)', 'Switzerland - Mail-order regime', 'Schweiz - Versandhandelsregelung', 'Suisse - Régime de la vente par correspondance'],
                ['Vendita per corrispondenza: fornitura nel territorio svizzero, IVA svizzera applicata (art. 7 cpv. 3 lett. b LIVA); dichiarazione d\'impegno AFC', 'Mail-order supply: supply in Switzerland, Swiss VAT charged (art. 7 para. 3 lit. b MWSTG); AFC declaration of commitment', 'Versandhandel: Lieferung im Inland, Schweizer MWST verrechnet (Art. 7 Abs. 3 Bst. b MWSTG); Verpflichtungserklärung ESTV', 'Vente par correspondance: livraison sur le territoire suisse, TVA suisse facturée (art. 7 al. 3 let. b LTVA); déclaration d\'engagement AFC'],
            ],
            'CH-IOSS' => [
                ['Svizzera - Vendita a distanza con IOSS', 'Switzerland - Distance sale under IOSS', 'Schweiz - Fernverkauf mit IOSS', 'Suisse - Vente à distance avec IOSS'],
                ['Spedizione fino a 150 EUR: IVA del Paese di destinazione assolta tramite IOSS (direttiva 2006/112/CE, art. 369l)', 'Consignment up to EUR 150: VAT of the destination country accounted for under IOSS (directive 2006/112/EC, art. 369l)', 'Sendung bis 150 EUR: MwSt des Bestimmungslandes über IOSS entrichtet (Richtlinie 2006/112/EG, Art. 369l)', 'Envoi jusqu\'à 150 EUR: TVA du pays de destination acquittée via l\'IOSS (directive 2006/112/CE, art. 369l)'],
            ],
        ];
    }

    /**
     * Name of a rated code: "<country> - <category>", in the four languages.
     *
     * @param  array{0: string, 1: string, 2: string, 3: string}  $country
     * @param  array{0: string, 1: string, 2: string, 3: string}  $category
     * @return array{0: string, 1: string, 2: string, 3: string}
     */
    public static function ratedName(array $country, array $category): array
    {
        return [$country[0].' - '.$category[0], $country[1].' - '.$category[1], $country[2].' - '.$category[2], $country[3].' - '.$category[3]];
    }
}
