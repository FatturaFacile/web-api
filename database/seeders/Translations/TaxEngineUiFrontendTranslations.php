<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use Database\Seeders\TaxEngine\LegalWordingData;
use Database\Seeders\TaxEngine\VatRateCatalogData;
use InvalidArgumentException;

/**
 * UI strings of the international tax rules engine (Mod 184): navigation and page titles, the cross-border dashboard with the OSS / IOSS returns and the
 * tile map, the tax rule simulator with its decision trace, the pro rata split wizard, the rate and decision matrix administration, the enumeration labels,
 * countries, SDI Natura and AFC / ESTV ciphers, the warnings and notes of the engine and the API error codes.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and regulatory acronyms (SDI, PEC, AVS, LPP, QR-IBAN, P/IVA, CF, UID, IDI, OSS, IOSS, VIES, LIPE, MWST) stay untranslated. Placeholders are written {name}.
 * Keys of the TAXENG group are served by GET /api/v1/tax-engine/dictionary; NAV and PAGE_TITLE keys by the global dictionary.
 */
final class TaxEngineUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::columns(),
            self::criteria(),
            self::simulator(),
            self::wizard(),
            self::dashboard(),
            self::returns(),
            self::rates(),
            self::feedback(),
            self::engineMessages(),
            self::errors(),
            self::enumerations(),
            self::countries(),
            self::naturaAndEstv(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.TAX_ENGINE' => ['Motore fiscale internazionale', 'International tax engine', 'Internationale Steuerengine', 'Moteur fiscal international'],
            'NAV.TAX_ENGINE_CROSS_BORDER' => ['Vendite transfrontaliere e OSS', 'Cross-border sales and OSS', 'Grenzüberschreitende Verkäufe und OSS', 'Ventes transfrontalières et OSS'],
            'NAV.TAX_ENGINE_SIMULATOR' => ['Simulatore regole fiscali', 'Tax rule simulator', 'Steuerregel-Simulator', 'Simulateur de règles fiscales'],
            'NAV.TAX_ENGINE_PRO_RATA' => ['Scorporo pro-rata', 'Pro rata split', 'Pro-rata-Aufteilung', 'Répartition pro rata'],
            'NAV.TAX_ENGINE_RATES' => ['Aliquote e matrice', 'Rates and matrix', 'Sätze und Matrix', 'Taux et matrice'],
            'PAGE_TITLE.TAX_ENGINE_CROSS_BORDER' => ['Vendite transfrontaliere, OSS / IOSS e vendita per corrispondenza CH', 'Cross-border sales, OSS / IOSS and CH mail order', 'Grenzüberschreitende Verkäufe, OSS / IOSS und Versandhandel CH', 'Ventes transfrontalières, OSS / IOSS et vente par correspondance CH'],
            'PAGE_TITLE.TAX_ENGINE_SIMULATOR' => ['Perché è stato applicato questo codice IVA?', 'Why was this VAT code applied?', 'Warum wurde dieser MwSt-Code angewendet?', 'Pourquoi ce code TVA a-t-il été appliqué ?'],
            'PAGE_TITLE.TAX_ENGINE_PRO_RATA' => ['Wizard di scorporo pro-rata per cambio aliquota', 'Pro rata split wizard for a rate change', 'Pro-rata-Assistent bei Satzänderung', 'Assistant de répartition pro rata lors d\'un changement de taux'],
            'PAGE_TITLE.TAX_ENGINE_RATES' => ['Aliquote IVA / MWST storicizzate e matrice decisionale', 'Time-versioned VAT / MWST rates and decision matrix', 'Historisierte MwSt-Sätze und Entscheidungsmatrix', 'Taux de TVA historisés et matrice de décision'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'TAXENG.COL.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'TAXENG.COL.code' => ['Codice', 'Code', 'Code', 'Code'],
            'TAXENG.COL.conditions' => ['Condizioni', 'Conditions', 'Bedingungen', 'Conditions'],
            'TAXENG.COL.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'TAXENG.COL.days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'TAXENG.COL.documents' => ['Documenti', 'Documents', 'Belege', 'Documents'],
            'TAXENG.COL.estv' => ['Cifra AFC', 'AFC cipher', 'ESTV-Ziffer', 'Chiffre AFC'],
            'TAXENG.COL.gross' => ['Lordo', 'Gross', 'Brutto', 'Brut'],
            'TAXENG.COL.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'TAXENG.COL.natura' => ['Natura SDI', 'SDI Natura', 'SDI-Natura', 'Natura SDI'],
            'TAXENG.COL.net' => ['Imponibile', 'Net', 'Netto', 'Net'],
            'TAXENG.COL.period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'TAXENG.COL.priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'TAXENG.COL.rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'TAXENG.COL.revenue' => ['Ricavi', 'Revenue', 'Umsatz', 'Chiffre d\'affaires'],
            'TAXENG.COL.rule' => ['Regola', 'Rule', 'Regel', 'Règle'],
            'TAXENG.COL.share' => ['Quota', 'Share', 'Anteil', 'Part'],
            'TAXENG.COL.transactions' => ['Operazioni', 'Transactions', 'Vorgänge', 'Opérations'],
            'TAXENG.COL.vat' => ['IVA', 'VAT', 'MwSt', 'TVA'],
            'TAXENG.COL.vatCollected' => ['IVA incassata', 'VAT collected', 'Vereinnahmte MwSt', 'TVA perçue'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function criteria(): array
    {
        return [
            'TAXENG.CRITERION.seller_fiscal_country' => ['Paese del venditore', 'Seller country', 'Land des Verkäufers', 'Pays du vendeur'],
            'TAXENG.CRITERION.ship_from_country' => ['Paese di partenza', 'Ship-from country', 'Abgangsland', 'Pays d\'expédition'],
            'TAXENG.CRITERION.ship_to_country' => ['Paese di destinazione', 'Ship-to country', 'Bestimmungsland', 'Pays de destination'],
            'TAXENG.CRITERION.buyer_type' => ['Tipo di acquirente', 'Buyer type', 'Käufertyp', 'Type d\'acheteur'],
            'TAXENG.CRITERION.product_tax_group' => ['Gruppo fiscale', 'Product tax group', 'Steuergruppe', 'Groupe fiscal'],
            'TAXENG.CRITERION.valid_vies' => ['VIES valido', 'Valid VIES', 'Gültiges VIES', 'VIES valide'],
            'TAXENG.CRITERION.oss_threshold_exceeded' => ['Soglia OSS superata', 'OSS threshold exceeded', 'OSS-Schwelle überschritten', 'Seuil OSS dépassé'],
            'TAXENG.CRITERION.ch_mail_order_threshold_exceeded' => ['Soglia vendita per corrispondenza superata', 'Mail-order threshold exceeded', 'Versandhandelsschwelle überschritten', 'Seuil de vente par correspondance dépassé'],
            'TAXENG.CRITERION.consignment_value_eur' => ['Valore dell\'invio (EUR)', 'Consignment value (EUR)', 'Sendungswert (EUR)', 'Valeur de l\'envoi (EUR)'],
            'TAXENG.CRITERION.consignment_tax_chf' => ['Imposta dell\'invio (CHF)', 'Consignment tax (CHF)', 'Steuer der Sendung (CHF)', 'Impôt de l\'envoi (CHF)'],
            'TAXENG.FLAG.split_payment' => ['Scissione dei pagamenti', 'Split payment', 'Split Payment', 'Split payment'],
            'TAXENG.FLAG.reverse_charge' => ['Inversione contabile', 'Reverse charge', 'Reverse Charge', 'Autoliquidation'],
            'TAXENG.FLAG.intrastat' => ['Da includere in Intrastat', 'Include in Intrastat', 'In Intrastat aufnehmen', 'À inclure dans l\'Intrastat'],
            'TAXENG.FLAG.lipe_excluded' => ['Esclusa dalla LIPE', 'Excluded from LIPE', 'Von der LIPE ausgenommen', 'Exclue de la LIPE'],
            'TAXENG.FLAG.mail_order' => ['Vendita per corrispondenza', 'Mail-order supply', 'Versandhandel', 'Vente par correspondance'],
            'TAXENG.FLAG.oss' => ['Regime OSS', 'OSS scheme', 'OSS-Verfahren', 'Régime OSS'],
            'TAXENG.FLAG.ioss' => ['Regime IOSS', 'IOSS scheme', 'IOSS-Verfahren', 'Régime IOSS'],
            'TAXENG.FLAG.declaration_of_intent' => ['Dichiarazione d\'intento', 'Declaration of intent', 'Absichtserklärung', 'Déclaration d\'intention'],
            'TAXENG.FLAG.vies_verified' => ['VIES verificato', 'VIES verified', 'VIES geprüft', 'VIES vérifié'],
            'TAXENG.FLAG.swiss_vat_settlement' => ['Da liquidare come IVA svizzera', 'Settle as Swiss VAT', 'Als Schweizer MWST abzurechnen', 'À décompter comme TVA suisse'],
            'TAXENG.FLAG.split_by_service_period' => ['Scorporata per periodo di prestazione', 'Split by service period', 'Nach Leistungszeitraum aufgeteilt', 'Répartie par période de prestation'],
            'TAXENG.LOCALE.it' => ['Italiano', 'Italian', 'Italienisch', 'Italien'],
            'TAXENG.LOCALE.de' => ['Tedesco', 'German', 'Deutsch', 'Allemand'],
            'TAXENG.LOCALE.fr' => ['Francese', 'French', 'Französisch', 'Français'],
            'TAXENG.LOCALE.en' => ['Inglese', 'English', 'Englisch', 'Anglais'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function simulator(): array
    {
        return [
            'TAXENG.SIM.subtitle' => ['Inserisci i fatti di una riga e vedi quale regola ha deciso il codice IVA, e perché le altre sono state scartate.', 'Enter the facts of a line and see which rule decided the VAT code, and why the others were skipped.', 'Erfassen Sie die Fakten einer Zeile und sehen Sie, welche Regel den MwSt-Code bestimmt hat und warum die anderen übersprungen wurden.', 'Saisissez les faits d\'une ligne et voyez quelle règle a déterminé le code TVA, et pourquoi les autres ont été écartées.'],
            'TAXENG.SIM.drawerTitle' => ['Perché è stato applicato questo codice IVA?', 'Why was this VAT code applied?', 'Warum wurde dieser MwSt-Code angewendet?', 'Pourquoi ce code TVA a-t-il été appliqué ?'],
            'TAXENG.SIM.facts' => ['Fatti dell\'operazione', 'Facts of the supply', 'Fakten des Umsatzes', 'Faits de l\'opération'],
            'TAXENG.SIM.seller' => ['Paese fiscale del venditore', 'Seller fiscal country', 'Steuerland des Verkäufers', 'Pays fiscal du vendeur'],
            'TAXENG.SIM.shipFrom' => ['Paese di partenza', 'Ship-from country', 'Abgangsland', 'Pays d\'expédition'],
            'TAXENG.SIM.shipTo' => ['Paese di destinazione', 'Ship-to country', 'Bestimmungsland', 'Pays de destination'],
            'TAXENG.SIM.buyer' => ['Tipo di acquirente', 'Buyer type', 'Käufertyp', 'Type d\'acheteur'],
            'TAXENG.SIM.product' => ['Gruppo fiscale del prodotto', 'Product tax group', 'Steuergruppe des Produkts', 'Groupe fiscal du produit'],
            'TAXENG.SIM.amount' => ['Imponibile', 'Net amount', 'Nettobetrag', 'Montant net'],
            'TAXENG.SIM.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'TAXENG.SIM.invoiceDate' => ['Data fattura', 'Invoice date', 'Rechnungsdatum', 'Date de facture'],
            'TAXENG.SIM.serviceStart' => ['Inizio prestazione', 'Service period start', 'Beginn der Leistung', 'Début de la prestation'],
            'TAXENG.SIM.serviceEnd' => ['Fine prestazione', 'Service period end', 'Ende der Leistung', 'Fin de la prestation'],
            'TAXENG.SIM.documentLanguage' => ['Lingua del documento', 'Document language', 'Dokumentsprache', 'Langue du document'],
            'TAXENG.SIM.viesValid' => ['Partita IVA valida in VIES / UID alla data dell\'operazione', 'VAT number valid in VIES / UID on the transaction date', 'USt-IdNr. am Tag des Umsatzes in VIES / UID gültig', 'Numéro de TVA valide dans le VIES / UID à la date de l\'opération'],
            'TAXENG.SIM.run' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'TAXENG.SIM.steps' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'TAXENG.SIM.stepFacts' => ['Fatti', 'Facts', 'Fakten', 'Faits'],
            'TAXENG.SIM.stepRule' => ['Regola applicata', 'Rule applied', 'Angewandte Regel', 'Règle appliquée'],
            'TAXENG.SIM.stepTreatment' => ['Trattamento fiscale', 'Tax treatment', 'Steuerliche Behandlung', 'Traitement fiscal'],
            'TAXENG.SIM.natura' => ['Natura', 'Natura', 'Natura', 'Natura'],
            'TAXENG.SIM.estv' => ['Cifra AFC', 'AFC cipher', 'ESTV-Ziffer', 'Chiffre AFC'],
            'TAXENG.SIM.ossVolume' => ['Volume UE B2C (soglia OSS)', 'EU B2C volume (OSS threshold)', 'EU-B2C-Volumen (OSS-Schwelle)', 'Volume UE B2C (seuil OSS)'],
            'TAXENG.SIM.mailOrderVolume' => ['Volume vendita per corrispondenza (soglia CH)', 'Mail-order volume (CH threshold)', 'Versandhandelsvolumen (Schwelle CH)', 'Volume de vente par correspondance (seuil CH)'],
            'TAXENG.SIM.exceeded' => ['Superata', 'Exceeded', 'Überschritten', 'Dépassé'],
            'TAXENG.SIM.below' => ['Non superata', 'Not exceeded', 'Nicht überschritten', 'Non dépassé'],
            'TAXENG.SIM.wording' => ['Dicitura obbligatoria in fattura', 'Mandatory invoice wording', 'Zwingender Rechnungshinweis', 'Mention obligatoire sur la facture'],
            'TAXENG.SIM.noWording' => ['Nessuna dicitura obbligatoria per questo codice.', 'No mandatory wording for this code.', 'Kein zwingender Hinweis für diesen Code.', 'Aucune mention obligatoire pour ce code.'],
            'TAXENG.SIM.lines' => ['Righe calcolate', 'Calculated lines', 'Berechnete Zeilen', 'Lignes calculées'],
            'TAXENG.SIM.openWizard' => ['Apri il wizard di scorporo pro-rata', 'Open the pro rata split wizard', 'Pro-rata-Assistent öffnen', 'Ouvrir l\'assistant de répartition pro rata'],
            'TAXENG.SIM.trace' => ['Traccia decisionale', 'Decision trace', 'Entscheidungsspur', 'Trace de décision'],
            'TAXENG.SIM.matched' => ['Applicata', 'Matched', 'Zutreffend', 'Appliquée'],
            'TAXENG.SIM.skipped' => ['Scartata', 'Skipped', 'Übersprungen', 'Écartée'],
            'TAXENG.SIM.expected' => ['atteso', 'expected', 'erwartet', 'attendu'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'TAXENG.WIZ.subtitle' => ['Dividi un importo tra le aliquote in vigore nel periodo della prestazione (art. 115 LIVA).', 'Split an amount between the rates in force in the service period (art. 115 MWSTG).', 'Teilen Sie einen Betrag auf die im Leistungszeitraum gültigen Sätze auf (Art. 115 MWSTG).', 'Répartissez un montant entre les taux en vigueur pendant la période de la prestation (art. 115 LTVA).'],
            'TAXENG.WIZ.stepSelect' => ['Riga e periodo', 'Line and period', 'Zeile und Zeitraum', 'Ligne et période'],
            'TAXENG.WIZ.stepPreview' => ['Anteprima dello scorporo', 'Split preview', 'Vorschau der Aufteilung', 'Aperçu de la répartition'],
            'TAXENG.WIZ.stepConfirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'TAXENG.WIZ.vatCode' => ['Codice IVA', 'VAT code', 'MwSt-Code', 'Code TVA'],
            'TAXENG.WIZ.periodStart' => ['Inizio del periodo', 'Period start', 'Beginn des Zeitraums', 'Début de la période'],
            'TAXENG.WIZ.periodEnd' => ['Fine del periodo', 'Period end', 'Ende des Zeitraums', 'Fin de la période'],
            'TAXENG.WIZ.amount' => ['Imponibile della riga', 'Net amount of the line', 'Nettobetrag der Zeile', 'Montant net de la ligne'],
            'TAXENG.WIZ.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'TAXENG.WIZ.method' => ['Metodo di ripartizione', 'Allocation method', 'Aufteilungsmethode', 'Méthode de répartition'],
            'TAXENG.WIZ.preview' => ['Calcola anteprima', 'Calculate preview', 'Vorschau berechnen', 'Calculer l\'aperçu'],
            'TAXENG.WIZ.noSplit' => ['Il periodo non attraversa un cambio di aliquota: la riga resta unica.', 'The period does not cross a rate change: the line stays whole.', 'Der Zeitraum überschreitet keine Satzänderung: Die Zeile bleibt unverändert.', 'La période ne traverse aucun changement de taux : la ligne reste unique.'],
            'TAXENG.WIZ.splitAt' => ['Il periodo attraversa un cambio di aliquota il {date}: la riga viene divisa in due parti.', 'The period crosses a rate change on {date}: the line is split in parts.', 'Der Zeitraum überschreitet am {date} eine Satzänderung: Die Zeile wird aufgeteilt.', 'La période traverse un changement de taux le {date} : la ligne est divisée en parties.'],
            'TAXENG.WIZ.singleRateVat' => ['IVA con aliquota unica', 'VAT at a single rate', 'MwSt zu einem Satz', 'TVA à un seul taux'],
            'TAXENG.WIZ.splitVat' => ['IVA dopo lo scorporo', 'VAT after the split', 'MwSt nach der Aufteilung', 'TVA après répartition'],
            'TAXENG.WIZ.difference' => ['Differenza', 'Difference', 'Differenz', 'Différence'],
            'TAXENG.WIZ.rounding' => ['Arrotondamento dell\'IVA (0.05 CHF per i franchi)', 'VAT rounding (0.05 CHF for francs)', 'Rundung der MwSt (0.05 CHF bei Franken)', 'Arrondi de la TVA (0.05 CHF pour les francs)'],
            'TAXENG.WIZ.totals' => ['Totali', 'Totals', 'Summen', 'Totaux'],
            'TAXENG.WIZ.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'TAXENG.WIZ.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'TAXENG.WIZ.confirm' => ['Conferma lo scorporo', 'Confirm the split', 'Aufteilung bestätigen', 'Confirmer la répartition'],
            'TAXENG.WIZ.confirmed' => ['Scorporo confermato: la riga viene sostituita dalle parti calcolate.', 'Split confirmed: the line is replaced by the calculated parts.', 'Aufteilung bestätigt: Die Zeile wird durch die berechneten Teile ersetzt.', 'Répartition confirmée : la ligne est remplacée par les parties calculées.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'TAXENG.DASH.subtitle' => ['Soglie OSS (EUR 10\'000) e vendita per corrispondenza svizzera (CHF 100\'000), ricavi per Paese e dichiarazioni trimestrali.', 'OSS (EUR 10,000) and Swiss mail-order (CHF 100,000) thresholds, revenue by country and quarterly returns.', 'Schwellen OSS (EUR 10\'000) und Schweizer Versandhandel (CHF 100\'000), Umsatz nach Land und Quartalsmeldungen.', 'Seuils OSS (EUR 10\'000) et vente par correspondance suisse (CHF 100\'000), chiffre d\'affaires par pays et déclarations trimestrielles.'],
            'TAXENG.DASH.wholeYear' => ['Tutto l\'anno', 'Whole year', 'Ganzes Jahr', 'Année entière'],
            'TAXENG.DASH.ossGauge' => ['Soglia OSS UE: EUR 10\'000', 'EU OSS threshold: EUR 10,000', 'EU-OSS-Schwelle: EUR 10\'000', 'Seuil OSS UE : EUR 10\'000'],
            'TAXENG.DASH.mailOrderGauge' => ['Soglia vendita per corrispondenza CH: CHF 100\'000', 'Swiss mail-order threshold: CHF 100,000', 'Schwelle Versandhandel CH: CHF 100\'000', 'Seuil de vente par correspondance CH : CHF 100\'000'],
            'TAXENG.DASH.regimeApplies' => ['Regime applicato', 'Regime applies', 'Regelung gilt', 'Régime applicable'],
            'TAXENG.DASH.originVat' => ['IVA del Paese d\'origine', 'Origin country VAT', 'MwSt des Ursprungslandes', 'TVA du pays d\'origine'],
            'TAXENG.DASH.exportExempt' => ['Esportazione non imponibile', 'Exempt export', 'Steuerbefreite Ausfuhr', 'Exportation exonérée'],
            'TAXENG.DASH.ossOptIn' => ['Applica volontariamente l\'OSS anche sotto soglia', 'Apply OSS voluntarily below the threshold', 'OSS freiwillig auch unter der Schwelle anwenden', 'Appliquer volontairement l\'OSS sous le seuil'],
            'TAXENG.DASH.iossRegistered' => ['Registrato all\'IOSS', 'Registered for IOSS', 'Für IOSS registriert', 'Enregistré à l\'IOSS'],
            'TAXENG.DASH.mailOrderOptIn' => ['Aderisci volontariamente alla vendita per corrispondenza (dichiarazione d\'impegno AFC)', 'Opt in to the mail-order regime voluntarily (AFC declaration of commitment)', 'Versandhandelsregelung freiwillig anwenden (Verpflichtungserklärung ESTV)', 'Adhérer volontairement à la vente par correspondance (déclaration d\'engagement AFC)'],
            'TAXENG.DASH.revenue' => ['Ricavi transfrontalieri', 'Cross-border revenue', 'Grenzüberschreitender Umsatz', 'Chiffre d\'affaires transfrontalier'],
            'TAXENG.DASH.b2c' => ['Consumatori (B2C)', 'Consumers (B2C)', 'Konsumenten (B2C)', 'Consommateurs (B2C)'],
            'TAXENG.DASH.b2b' => ['Imprese (B2B)', 'Businesses (B2B)', 'Unternehmen (B2B)', 'Entreprises (B2B)'],
            'TAXENG.DASH.vat' => ['IVA incassata', 'VAT collected', 'Vereinnahmte MwSt', 'TVA perçue'],
            'TAXENG.DASH.byCountry' => ['Ricavi per Paese di destinazione', 'Revenue by destination country', 'Umsatz nach Bestimmungsland', 'Chiffre d\'affaires par pays de destination'],
            'TAXENG.MAP.title' => ['Mappa dei ricavi in Europa', 'Revenue map of Europe', 'Umsatzkarte Europas', 'Carte du chiffre d\'affaires en Europe'],
            'TAXENG.MAP.details' => ['Dettaglio del Paese', 'Country detail', 'Länderdetail', 'Détail du pays'],
            'TAXENG.MAP.pick' => ['Seleziona un Paese sulla mappa o nella tabella.', 'Select a country on the map or in the table.', 'Wählen Sie ein Land auf der Karte oder in der Tabelle.', 'Sélectionnez un pays sur la carte ou dans le tableau.'],
            'TAXENG.MAP.low' => ['Meno', 'Less', 'Weniger', 'Moins'],
            'TAXENG.MAP.high' => ['Più', 'More', 'Mehr', 'Plus'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function returns(): array
    {
        return [
            'TAXENG.RET.title' => ['Dichiarazioni trimestrali OSS / IOSS', 'Quarterly OSS / IOSS returns', 'Quartalsmeldungen OSS / IOSS', 'Déclarations trimestrielles OSS / IOSS'],
            'TAXENG.RET.compile' => ['Compila il trimestre', 'Compile the quarter', 'Quartal erstellen', 'Établir le trimestre'],
            'TAXENG.RET.quarter' => ['Trimestre', 'Quarter', 'Quartal', 'Trimestre'],
            'TAXENG.RET.scheme' => ['Regime', 'Scheme', 'Verfahren', 'Régime'],
            'TAXENG.RET.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'TAXENG.RET.base' => ['Base imponibile EUR', 'Taxable base EUR', 'Steuerbemessungsgrundlage EUR', 'Base imposable EUR'],
            'TAXENG.RET.payable' => ['IVA OSS dovuta EUR', 'OSS VAT payable EUR', 'Geschuldete OSS-MwSt EUR', 'TVA OSS due EUR'],
            'TAXENG.RET.review' => ['Controlla', 'Review', 'Prüfen', 'Contrôler'],
            'TAXENG.RET.drawerTitle' => ['Dichiarazione', 'Return', 'Meldung', 'Déclaration'],
            'TAXENG.RET.memberState' => ['Stato membro di identificazione', 'Member State of identification', 'Mitgliedstaat der Identifizierung', 'État membre d\'identification'],
            'TAXENG.RET.lipeExcluded' => ['Esclusa dalla liquidazione IVA interna (LIPE)', 'Excluded from the domestic VAT settlement (LIPE)', 'Von der inländischen MwSt-Abrechnung (LIPE) ausgenommen', 'Exclue de la liquidation de TVA interne (LIPE)'],
            'TAXENG.RET.export' => ['Esporta XML', 'Export XML', 'XML exportieren', 'Exporter le XML'],
            'TAXENG.RET.download' => ['Scarica XML per il portale', 'Download XML for the portal', 'XML für das Portal herunterladen', 'Télécharger le XML pour le portail'],
            'TAXENG.RET.markSubmitted' => ['Segna come presentata', 'Mark as submitted', 'Als eingereicht markieren', 'Marquer comme déposée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rates(): array
    {
        return [
            'TAXENG.RATES.subtitle' => ['Codici IVA / MWST di Svizzera e UE-27 con lo storico delle aliquote e matrice decisionale in ordine di priorità.', 'VAT / MWST codes of Switzerland and the EU-27 with their rate history, and the decision matrix in priority order.', 'MwSt-Codes der Schweiz und der EU-27 mit Satzhistorie sowie die Entscheidungsmatrix nach Priorität.', 'Codes TVA / MWST de la Suisse et de l\'UE-27 avec l\'historique des taux, et matrice de décision par priorité.'],
            'TAXENG.RATES.tabRates' => ['Codici e aliquote', 'Codes and rates', 'Codes und Sätze', 'Codes et taux'],
            'TAXENG.RATES.tabMatrix' => ['Matrice decisionale', 'Decision matrix', 'Entscheidungsmatrix', 'Matrice de décision'],
            'TAXENG.RATES.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'TAXENG.RATES.eu27' => ['Tutta l\'UE-27', 'All EU-27', 'Gesamte EU-27', 'Toute l\'UE-27'],
            'TAXENG.RATES.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'TAXENG.RATES.onDate' => ['Aliquota alla data', 'Rate on date', 'Satz am Datum', 'Taux à la date'],
            'TAXENG.RATES.search' => ['Cerca codice o nome', 'Search code or name', 'Code oder Name suchen', 'Rechercher code ou nom'],
            'TAXENG.RATES.companyCopy' => ['Copia aziendale', 'Company copy', 'Firmenkopie', 'Copie de l\'entreprise'],
            'TAXENG.RATES.addInterval' => ['Nuovo intervallo', 'New interval', 'Neues Intervall', 'Nouvel intervalle'],
            'TAXENG.RATES.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'TAXENG.RATES.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'TAXENG.RATES.confirmDelete' => ['Eliminare questo intervallo?', 'Delete this interval?', 'Dieses Intervall löschen?', 'Supprimer cet intervalle ?'],
            'TAXENG.RATES.validFrom' => ['Valida dal', 'Valid from', 'Gültig ab', 'Valable dès le'],
            'TAXENG.RATES.validTo' => ['Valida fino al', 'Valid until', 'Gültig bis', 'Valable jusqu\'au'],
            'TAXENG.RATES.current' => ['In vigore', 'Current', 'Aktuell', 'En vigueur'],
            'TAXENG.RATES.intervalTitle' => ['Intervallo di validità dell\'aliquota', 'Rate validity interval', 'Gültigkeitsintervall des Satzes', 'Intervalle de validité du taux'],
            'TAXENG.RATES.forkHint' => ['Le aliquote globali sono di sola lettura: la modifica crea una copia aziendale del codice che lo sostituisce solo per questa azienda.', 'The global rates are read-only: saving creates a company copy of the code that replaces it for this company only.', 'Die globalen Sätze sind schreibgeschützt: Das Speichern erstellt eine Firmenkopie des Codes, die ihn nur für dieses Unternehmen ersetzt.', 'Les taux globaux sont en lecture seule : l\'enregistrement crée une copie du code propre à l\'entreprise, qui le remplace pour elle seule.'],
            'TAXENG.RATES.closePrevious' => ['Chiudi l\'intervallo ancora aperto il giorno prima', 'End the interval that is still open the day before', 'Noch offenes Intervall am Vortag beenden', 'Clôturer la veille l\'intervalle encore ouvert'],
            'TAXENG.RATES.overlap' => ['L\'intervallo si sovrappone a uno esistente.', 'The interval overlaps an existing one.', 'Das Intervall überschneidet sich mit einem bestehenden.', 'L\'intervalle chevauche un intervalle existant.'],
            'TAXENG.RATES.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'TAXENG.RATES.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'TAXENG.RATES.fixed' => ['Aliquota del codice', 'Rate of the code', 'Satz des Codes', 'Taux du code'],
            'TAXENG.RATES.seller_country' => ['Aliquota del Paese del venditore', 'Rate of the seller\'s country', 'Satz des Verkäuferlandes', 'Taux du pays du vendeur'],
            'TAXENG.RATES.ship_to_country' => ['Aliquota del Paese di destinazione', 'Rate of the destination country', 'Satz des Bestimmungslandes', 'Taux du pays de destination'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function feedback(): array
    {
        return [
            'TAXENG.FEEDBACK.unknown' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
            'TAXENG.FEEDBACK.settingsSaved' => ['Impostazioni salvate.', 'Settings saved.', 'Einstellungen gespeichert.', 'Paramètres enregistrés.'],
            'TAXENG.FEEDBACK.returnCompiled' => ['Dichiarazione compilata.', 'Return compiled.', 'Meldung erstellt.', 'Déclaration établie.'],
            'TAXENG.FEEDBACK.xmlExported' => ['File XML esportato e validato.', 'XML file exported and validated.', 'XML-Datei exportiert und validiert.', 'Fichier XML exporté et validé.'],
            'TAXENG.FEEDBACK.returnSubmitted' => ['Dichiarazione segnata come presentata.', 'Return marked as submitted.', 'Meldung als eingereicht markiert.', 'Déclaration marquée comme déposée.'],
            'TAXENG.FEEDBACK.intervalSaved' => ['Intervallo salvato.', 'Interval saved.', 'Intervall gespeichert.', 'Intervalle enregistré.'],
            'TAXENG.FEEDBACK.intervalDeleted' => ['Intervallo eliminato.', 'Interval deleted.', 'Intervall gelöscht.', 'Intervalle supprimé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function engineMessages(): array
    {
        return [
            'TAXENG.WARN.rate_by_invoice_date_differs' => ['L\'aliquota alla data della fattura è diversa da quella della prestazione: vale la data della prestazione.', 'The rate on the invoice date differs from the rate on the supply date: the supply date prevails.', 'Der Satz am Rechnungsdatum weicht vom Satz am Leistungsdatum ab: Massgebend ist das Leistungsdatum.', 'Le taux à la date de la facture diffère du taux à la date de la prestation : la date de la prestation prévaut.'],
            'TAXENG.WARN.ch_mail_order_registration_required' => ['Vendita per corrispondenza: serve la registrazione presso l\'AFC e la liquidazione dell\'IVA svizzera.', 'Mail-order regime: registration with the AFC and settlement of Swiss VAT are required.', 'Versandhandelsregelung: Registrierung bei der ESTV und Abrechnung der Schweizer MWST erforderlich.', 'Vente par correspondance : l\'enregistrement auprès de l\'AFC et le décompte de la TVA suisse sont requis.'],
            'TAXENG.WARN.vies_not_validated' => ['La partita IVA dell\'acquirente non risulta valida in VIES alla data dell\'operazione: senza prova la cessione non è non imponibile.', 'The buyer\'s VAT number is not valid in VIES on the transaction date: without proof the supply is not exempt.', 'Die USt-IdNr. des Käufers ist am Tag des Umsatzes in VIES nicht gültig: Ohne Nachweis ist die Lieferung nicht steuerfrei.', 'Le numéro de TVA de l\'acheteur n\'est pas valide dans le VIES à la date de l\'opération : sans preuve la livraison n\'est pas exonérée.'],
            'TAXENG.WARN.oss_threshold_near' => ['Il volume B2C verso la UE ha raggiunto l\'80% della soglia OSS di EUR 10\'000.', 'The EU B2C volume has reached 80% of the EUR 10,000 OSS threshold.', 'Das EU-B2C-Volumen hat 80% der OSS-Schwelle von EUR 10\'000 erreicht.', 'Le volume B2C vers l\'UE a atteint 80% du seuil OSS de EUR 10\'000.'],
            'TAXENG.WARN.oss_by_option' => ['Regime OSS applicato per opzione, sotto la soglia di EUR 10\'000.', 'OSS applied by option, below the EUR 10,000 threshold.', 'OSS auf Option angewendet, unter der Schwelle von EUR 10\'000.', 'OSS appliqué sur option, sous le seuil de EUR 10\'000.'],
            'TAXENG.NOTE.pro_rata_split' => ['Il periodo attraversa un cambio di aliquota: la riga è stata divisa pro rata temporis.', 'The period crosses a rate change: the line was split pro rata temporis.', 'Der Zeitraum überschreitet eine Satzänderung: Die Zeile wurde pro rata temporis aufgeteilt.', 'La période traverse un changement de taux : la ligne a été divisée pro rata temporis.'],
            'TAXENG.NOTE.category_fallback_standard' => ['Il Paese non ha l\'aliquota ridotta richiesta: si applica l\'aliquota ordinaria.', 'The country has no reduced rate for this product: the standard rate applies.', 'Das Land hat keinen ermässigten Satz für dieses Produkt: Es gilt der Normalsatz.', 'Le pays n\'a pas de taux réduit pour ce produit : le taux normal s\'applique.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'TAXENG.ERR.invalid_amount' => ['L\'importo non è valido.', 'The amount is not valid.', 'Der Betrag ist ungültig.', 'Le montant n\'est pas valide.'],
            'TAXENG.ERR.invalid_rate' => ['L\'aliquota non è valida.', 'The rate is not valid.', 'Der Satz ist ungültig.', 'Le taux n\'est pas valide.'],
            'TAXENG.ERR.invalid_period' => ['Il periodo non è valido.', 'The period is not valid.', 'Der Zeitraum ist ungültig.', 'La période n\'est pas valide.'],
            'TAXENG.ERR.no_rule_matched' => ['Nessuna regola della matrice corrisponde a questa operazione.', 'No rule of the matrix matches this supply.', 'Keine Regel der Matrix passt zu diesem Umsatz.', 'Aucune règle de la matrice ne correspond à cette opération.'],
            'TAXENG.ERR.no_strategy' => ['Nessuna strategia di conformità supporta questo venditore.', 'No compliance strategy supports this seller.', 'Keine Compliance-Strategie unterstützt diesen Verkäufer.', 'Aucune stratégie de conformité ne prend en charge ce vendeur.'],
            'TAXENG.ERR.decision_matrix_empty' => ['La matrice decisionale non ha regole attive.', 'The decision matrix has no active rule.', 'Die Entscheidungsmatrix hat keine aktive Regel.', 'La matrice de décision n\'a aucune règle active.'],
            'TAXENG.ERR.vat_code_not_found' => ['Il codice IVA {code} non esiste.', 'The VAT code {code} does not exist.', 'Der MwSt-Code {code} existiert nicht.', 'Le code TVA {code} n\'existe pas.'],
            'TAXENG.ERR.rule_without_vat_code' => ['La regola ha un\'aliquota fissa ma nessun codice IVA.', 'The rule has a fixed rate but no VAT code.', 'Die Regel hat einen festen Satz, aber keinen MwSt-Code.', 'La règle a un taux fixe mais aucun code TVA.'],
            'TAXENG.ERR.no_vat_code_for_country' => ['Nessun codice IVA di questa categoria per il Paese {country}.', 'No VAT code of this category for the country {country}.', 'Kein MwSt-Code dieser Kategorie für das Land {country}.', 'Aucun code TVA de cette catégorie pour le pays {country}.'],
            'TAXENG.ERR.no_rate_for_date' => ['Nessuna aliquota valida il {date}: lo storico ha un vuoto.', 'No rate is valid on {date}: the history has a gap.', 'Am {date} ist kein Satz gültig: Die Historie hat eine Lücke.', 'Aucun taux n\'est valable le {date} : l\'historique a une lacune.'],
            'TAXENG.ERR.exchange_rate_missing' => ['Manca il tasso BCE per {currency} alla data {date}.', 'The ECB rate for {currency} is missing on {date}.', 'Der EZB-Kurs für {currency} fehlt am {date}.', 'Le taux BCE pour {currency} manque au {date}.'],
            'TAXENG.ERR.not_cross_border' => ['La riga non è una cessione transfrontaliera.', 'The line is not a cross-border supply.', 'Die Zeile ist keine grenzüberschreitende Lieferung.', 'La ligne n\'est pas une livraison transfrontalière.'],
            'TAXENG.ERR.invalid_quarter' => ['Il trimestre non è valido.', 'The quarter is not valid.', 'Das Quartal ist ungültig.', 'Le trimestre n\'est pas valide.'],
            'TAXENG.ERR.return_locked' => ['La dichiarazione è già stata presentata e non si può compilare di nuovo.', 'The return was already submitted and cannot be compiled again.', 'Die Meldung wurde bereits eingereicht und kann nicht erneut erstellt werden.', 'La déclaration a déjà été déposée et ne peut plus être établie.'],
            'TAXENG.ERR.return_not_found' => ['Dichiarazione non trovata.', 'Return not found.', 'Meldung nicht gefunden.', 'Déclaration introuvable.'],
            'TAXENG.ERR.return_not_ready' => ['La dichiarazione non ha righe da esportare: compilarla prima.', 'The return has no lines to export: compile it first.', 'Die Meldung hat keine Zeilen zum Exportieren: Zuerst erstellen.', 'La déclaration n\'a aucune ligne à exporter : l\'établir d\'abord.'],
            'TAXENG.ERR.return_not_exported' => ['Esportare la dichiarazione prima di segnarla come presentata.', 'Export the return before marking it as submitted.', 'Exportieren Sie die Meldung, bevor Sie sie als eingereicht markieren.', 'Exportez la déclaration avant de la marquer comme déposée.'],
            'TAXENG.ERR.xml_not_exported' => ['Nessun file XML esportato per questa dichiarazione.', 'No XML file was exported for this return.', 'Für diese Meldung wurde keine XML-Datei exportiert.', 'Aucun fichier XML n\'a été exporté pour cette déclaration.'],
            'TAXENG.ERR.identification_number_missing' => ['Manca il numero di identificazione IVA dell\'azienda.', 'The VAT identification number of the company is missing.', 'Die MwSt-Identifikationsnummer des Unternehmens fehlt.', 'Le numéro d\'identification TVA de l\'entreprise est manquant.'],
            'TAXENG.ERR.xsd_missing' => ['Manca il file dello schema XML.', 'The XML schema file is missing.', 'Die XML-Schemadatei fehlt.', 'Le fichier de schéma XML est manquant.'],
            'TAXENG.ERR.oss_xml_invalid' => ['L\'XML non è conforme allo schema.', 'The XML does not match the schema.', 'Das XML entspricht nicht dem Schema.', 'Le XML n\'est pas conforme au schéma.'],
            'TAXENG.ERR.interval_not_found' => ['Intervallo non trovato.', 'Interval not found.', 'Intervall nicht gefunden.', 'Intervalle introuvable.'],
            'TAXENG.ERR.interval_overlap' => ['L\'intervallo si sovrappone a uno esistente.', 'The interval overlaps an existing one.', 'Das Intervall überschneidet sich mit einem bestehenden.', 'L\'intervalle chevauche un intervalle existant.'],
            'TAXENG.ERR.global_reference_read_only' => ['Le aliquote globali sono di sola lettura.', 'The global reference rates are read-only.', 'Die globalen Referenzsätze sind schreibgeschützt.', 'Les taux de référence globaux sont en lecture seule.'],
        ];
    }

    /**
     * Labels of the enumerations, by family and value.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        $labels = [
            'tax_category.standard' => ['Ordinaria', 'Standard', 'Normalsatz', 'Normal'],
            'tax_category.reduced' => ['Ridotta', 'Reduced', 'Reduziert', 'Réduit'],
            'tax_category.super_reduced' => ['Super ridotta', 'Super-reduced', 'Stark reduziert', 'Super réduit'],
            'tax_category.hotel_special' => ['Alloggio (aliquota speciale)', 'Accommodation (special rate)', 'Beherbergung (Sondersatz)', 'Hébergement (taux spécial)'],
            'tax_category.exempt' => ['Esente / non imponibile', 'Exempt / not taxable', 'Befreit / nicht steuerbar', 'Exonéré / non imposable'],
            'tax_category.reverse_charge' => ['Inversione contabile', 'Reverse charge', 'Reverse Charge', 'Autoliquidation'],
            'tax_category.out_of_scope' => ['Fuori campo', 'Out of scope', 'Nicht steuerbar', 'Hors champ'],
            'buyer_type.B2B_ValidViesOrUid' => ['Impresa con VIES / UID valido', 'Business with valid VIES / UID', 'Unternehmen mit gültiger VIES / UID', 'Entreprise avec VIES / UID valide'],
            'buyer_type.B2C_PrivateConsumer' => ['Consumatore privato', 'Private consumer', 'Privatkonsument', 'Consommateur privé'],
            'buyer_type.PublicAdmin_SplitPayment' => ['Pubblica Amministrazione (split payment)', 'Public administration (split payment)', 'Öffentliche Verwaltung (Split Payment)', 'Administration publique (split payment)'],
            'buyer_type.HabitualExporter_LetteraIntento' => ['Esportatore abituale (lettera d\'intento)', 'Habitual exporter (declaration of intent)', 'Gewohnheitsmässiger Exporteur (Absichtserklärung)', 'Exportateur habituel (déclaration d\'intention)'],
            'product_group.StandardGoods' => ['Beni (aliquota ordinaria)', 'Goods (standard rate)', 'Waren (Normalsatz)', 'Biens (taux normal)'],
            'product_group.FoodBooks_Reduced' => ['Alimentari e libri (aliquota ridotta)', 'Food and books (reduced rate)', 'Lebensmittel und Bücher (reduzierter Satz)', 'Alimentation et livres (taux réduit)'],
            'product_group.HotelAccommodation' => ['Alloggio alberghiero', 'Hotel accommodation', 'Hotelübernachtung', 'Hébergement hôtelier'],
            'product_group.DigitalServices_TBE' => ['Servizi digitali (TBE)', 'Digital services (TBE)', 'Digitale Dienstleistungen (TBE)', 'Services numériques (TBE)'],
            'product_group.ConstructionSubcontract' => ['Subappalto edile', 'Construction subcontracting', 'Bau-Subunternehmen', 'Sous-traitance dans le bâtiment'],
            'product_group.ExemptServices' => ['Servizi esenti', 'Exempt services', 'Befreite Dienstleistungen', 'Services exonérés'],
            'regime.none' => ['Nessun regime speciale', 'No special scheme', 'Keine Sonderregelung', 'Aucun régime spécial'],
            'regime.oss_union' => ['OSS (regime dell\'Unione)', 'OSS (Union scheme)', 'OSS (Unionsregelung)', 'OSS (régime de l\'Union)'],
            'regime.ioss' => ['IOSS (importazioni fino a EUR 150)', 'IOSS (imports up to EUR 150)', 'IOSS (Einfuhren bis EUR 150)', 'IOSS (importations jusqu\'à EUR 150)'],
            'regime.ch_mail_order' => ['Vendita per corrispondenza CH', 'Swiss mail-order regime', 'Versandhandelsregelung CH', 'Régime de la vente par correspondance CH'],
            'oss_regime.OSS_UNION' => ['OSS (regime dell\'Unione)', 'OSS (Union scheme)', 'OSS (Unionsregelung)', 'OSS (régime de l\'Union)'],
            'oss_regime.IOSS' => ['IOSS', 'IOSS', 'IOSS', 'IOSS'],
            'return_status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'return_status.validated' => ['Validata', 'Validated', 'Validiert', 'Validée'],
            'return_status.exported' => ['Esportata', 'Exported', 'Exportiert', 'Exportée'],
            'return_status.submitted' => ['Presentata', 'Submitted', 'Eingereicht', 'Déposée'],
            'allocation_method.day_count' => ['Giorni effettivi', 'Exact days', 'Effektive Tage', 'Jours exacts'],
            'allocation_method.month_30' => ['Mesi da 30 giorni (AFC Info 19)', '30-day months (AFC Info 19)', '30-Tage-Monate (ESTV Info 19)', 'Mois de 30 jours (AFC Info 19)'],
            'rate_resolution.fixed' => ['Aliquota del codice', 'Rate of the code', 'Satz des Codes', 'Taux du code'],
            'rate_resolution.seller_country' => ['Aliquota del Paese del venditore', 'Rate of the seller\'s country', 'Satz des Verkäuferlandes', 'Taux du pays du vendeur'],
            'rate_resolution.ship_to_country' => ['Aliquota del Paese di destinazione', 'Rate of the destination country', 'Satz des Bestimmungslandes', 'Taux du pays de destination'],
            'scope.*' => ['Qualsiasi', 'Any', 'Beliebig', 'Tous'],
            'scope.CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'scope.IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
            'scope.EU' => ['Altro Stato membro UE', 'Other EU Member State', 'Anderer EU-Mitgliedstaat', 'Autre État membre de l\'UE'],
            'scope.NON_EU' => ['Paese terzo (né UE né CH)', 'Third country (neither EU nor CH)', 'Drittland (weder EU noch CH)', 'Pays tiers (ni UE ni CH)'],
        ];

        $result = [];

        foreach ($labels as $key => $tuple) {
            $result['TAXENG.V.'.$key] = $tuple;
        }

        return $result;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function countries(): array
    {
        $result = [];

        foreach (VatRateCatalogData::countries() as $iso => $names) {
            $result['TAXENG.COUNTRY.'.$iso] = $names;
        }

        return $result;
    }

    /**
     * SDI Natura subcodes and AFC / ESTV form ciphers with their description.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function naturaAndEstv(): array
    {
        $result = [];

        foreach (LegalWordingData::naturaNames() as $code => $names) {
            $result['TAXENG.NATURA.'.$code] = [$code.' - '.$names[0], $code.' - '.$names[1], $code.' - '.$names[2], $code.' - '.$names[3]];
        }

        $rate = static fn (string $it, string $en, string $de, string $fr, string $rateText): array => [
            "{$it} {$rateText}", "{$en} {$rateText}", "{$de} {$rateText}", "{$fr} {$rateText}",
        ];

        $standard = ['Prestazioni all\'aliquota normale', 'Supplies at the standard rate', 'Leistungen zum Normalsatz', 'Prestations au taux normal'];
        $reduced = ['Prestazioni all\'aliquota ridotta', 'Supplies at the reduced rate', 'Leistungen zum reduzierten Satz', 'Prestations au taux réduit'];
        $hotel = ['Prestazioni di alloggio', 'Accommodation supplies', 'Beherbergungsleistungen', 'Prestations d\'hébergement'];

        $ciphers = [
            '200' => ['Totale del corrispettivo pattuito', 'Total agreed consideration', 'Total der vereinbarten Entgelte', 'Total de la contre-prestation convenue'],
            '220' => ['Prestazioni esenti dall\'imposta (art. 23 LIVA, es. esportazioni)', 'Supplies exempt from tax (art. 23 MWSTG, e.g. exports)', 'Von der Steuer befreite Leistungen (Art. 23 MWSTG, z. B. Ausfuhren)', 'Prestations exonérées de l\'impôt (art. 23 LTVA, p. ex. exportations)'],
            '221' => ['Prestazioni fornite all\'estero (art. 8 cpv. 1 LIVA)', 'Supplies abroad (art. 8 para. 1 MWSTG)', 'Leistungen im Ausland (Art. 8 Abs. 1 MWSTG)', 'Prestations à l\'étranger (art. 8 al. 1 LTVA)'],
            '230' => ['Prestazioni escluse dall\'imposta senza opzione (art. 21 LIVA)', 'Supplies excluded from tax without option (art. 21 MWSTG)', 'Von der Steuer ausgenommene Leistungen ohne Option (Art. 21 MWSTG)', 'Prestations exclues de l\'impôt sans option (art. 21 LTVA)'],
        ];

        foreach ($ciphers as $code => $names) {
            $result['TAXENG.ESTV.'.$code] = [$code.' - '.$names[0], $code.' - '.$names[1], $code.' - '.$names[2], $code.' - '.$names[3]];
        }

        $rated = [
            '301' => [$standard, '8.0% (-2017)'], '302' => [$standard, '7.7% (2018-2023)'], '303' => [$standard, '8.1% (2024-)'],
            '311' => [$reduced, '2.5% (-2017)'], '312' => [$reduced, '2.5% (2018-2023)'], '313' => [$reduced, '2.6% (2024-)'],
            '341' => [$hotel, '3.8% (-2017)'], '342' => [$hotel, '3.7% (2018-2023)'], '343' => [$hotel, '3.8% (2024-)'],
        ];

        foreach ($rated as $code => [$base, $text]) {
            $tuple = $rate($base[0], $base[1], $base[2], $base[3], $text);
            $result['TAXENG.ESTV.'.$code] = [$code.' - '.$tuple[0], $code.' - '.$tuple[1], $code.' - '.$tuple[2], $code.' - '.$tuple[3]];
        }

        return $result;
    }
}
