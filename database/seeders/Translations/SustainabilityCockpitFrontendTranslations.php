<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the ESG and carbon cockpit (Mod 100) and the texts its API produces itself (disclosure PDFs). The web client reads
 * `ESG_COCKPIT.*`, `NAV.SUSTAINABILITY_COCKPIT`, `PAGE_TITLE.SUSTAINABILITY_COCKPIT` and the period status keys; the API reads the
 * `esgApi.*` keys (scopes, GHG categories, metrics, disclosure sections) and the web client reuses them for the same labels. Each entry
 * is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Placeholders are
 * written {name}. Legal and regulatory acronyms (CSRD, ESRS, VSME, TCFD, GHG, OCR, POD, PDR, FTE) stay untranslated.
 */
final class SustainabilityCockpitFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            ...self::navigation(),
            ...self::cockpit(),
            ...self::ledger(),
            ...self::socialGovernance(),
            ...self::library(),
            ...self::dynamicLabels(),
            ...self::api(),
            ...self::apiDisclosures(),
        ];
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
            default => 1,
        };

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.SUSTAINABILITY_COCKPIT' => ['Cockpit ESG e carbonio', 'ESG and carbon cockpit', 'ESG- und CO2-Cockpit', 'Cockpit ESG et carbone'],
            'PAGE_TITLE.SUSTAINABILITY_COCKPIT' => ['Cockpit ESG e impronta di carbonio', 'ESG and carbon footprint cockpit', 'ESG- und CO2-Fussabdruck-Cockpit', 'Cockpit ESG et empreinte carbone'],
            'SUSTAINABILITY.PERIOD_VERIFIED' => ['Verificato', 'Verified', 'Verifiziert', 'Vérifié'],
            'SUSTAINABILITY.PERIOD_PUBLISHED' => ['Pubblicato', 'Published', 'Veröffentlicht', 'Publié'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cockpit(): array
    {
        return [
            'ESG_COCKPIT.TITLE' => ['Cockpit ESG e impronta di carbonio', 'ESG and carbon footprint cockpit', 'ESG- und CO2-Fussabdruck-Cockpit', 'Cockpit ESG et empreinte carbone'],
            'ESG_COCKPIT.SUBTITLE' => ['Emissioni GHG Scope 1, 2 e 3 e rendicontazione di sostenibilità (EFRAG VSME, CSRD / ESRS, Art. 964a CO)', 'GHG emissions Scope 1, 2 and 3 and sustainability reporting (EFRAG VSME, CSRD / ESRS, Art. 964a CO)', 'THG-Emissionen Scope 1, 2 und 3 und Nachhaltigkeitsberichterstattung (EFRAG VSME, CSRD / ESRS, Art. 964a OR)', 'Émissions GES Scope 1, 2 et 3 et reporting de durabilité (EFRAG VSME, CSRD / ESRS, Art. 964a CO)'],
            'ESG_COCKPIT.ALL_ENTITIES' => ['Tutte le entità giuridiche', 'All legal entities', 'Alle juristischen Einheiten', 'Toutes les entités juridiques'],
            'ESG_COCKPIT.SELECT_PERIOD' => ['Periodo di rendicontazione', 'Reporting period', 'Berichtszeitraum', 'Période de reporting'],
            'ESG_COCKPIT.STANDARD_EFRAG_VSME' => ['EFRAG VSME', 'EFRAG VSME', 'EFRAG VSME', 'EFRAG VSME'],
            'ESG_COCKPIT.STANDARD_EU_CSRD_ESRS' => ['UE CSRD / ESRS', 'EU CSRD / ESRS', 'EU CSRD / ESRS', 'UE CSRD / ESRS'],
            'ESG_COCKPIT.STANDARD_CH_CO_964A_TCFD' => ['Art. 964a CO svizzero (TCFD)', 'Swiss Art. 964a CO (TCFD)', 'Schweizer Art. 964a OR (TCFD)', 'Art. 964a CO suisse (TCFD)'],
            'ESG_COCKPIT.STATUS_OPEN' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'ESG_COCKPIT.STATUS_VERIFIED' => ['Verificato', 'Verified', 'Verifiziert', 'Vérifié'],
            'ESG_COCKPIT.STATUS_PUBLISHED' => ['Pubblicato', 'Published', 'Veröffentlicht', 'Publié'],
            'ESG_COCKPIT.STATUS_CLOSED' => ['Chiuso', 'Closed', 'Geschlossen', 'Clos'],
            'ESG_COCKPIT.AUTO_CALCULATE' => ['Calcola GHG automaticamente', 'Auto-calculate GHG', 'THG automatisch berechnen', 'Calculer les GES automatiquement'],
            'ESG_COCKPIT.IMPORT_BILL' => ['Importa bolletta OCR', 'Import OCR utility bill', 'OCR-Energierechnung importieren', 'Importer une facture d’énergie OCR'],
            'ESG_COCKPIT.EXPORT' => ['Esporta report (PDF / XBRL)', 'Export report (PDF / XBRL)', 'Bericht exportieren (PDF / XBRL)', 'Exporter le rapport (PDF / XBRL)'],
            'ESG_COCKPIT.VERIFY_PERIOD' => ['Verifica periodo', 'Verify period', 'Zeitraum verifizieren', 'Vérifier la période'],
            'ESG_COCKPIT.VERIFY_CONFIRM' => ['Verificare il periodo? Il ricalcolo automatico verrà bloccato.', 'Verify the period? Automatic recalculation will be blocked.', 'Zeitraum verifizieren? Die automatische Neuberechnung wird gesperrt.', 'Vérifier la période ? Le recalcul automatique sera bloqué.'],
            'ESG_COCKPIT.VERIFIED_DONE' => ['Periodo verificato.', 'Period verified.', 'Zeitraum verifiziert.', 'Période vérifiée.'],
            'ESG_COCKPIT.PUBLISH_PERIOD' => ['Pubblica periodo', 'Publish period', 'Zeitraum veröffentlichen', 'Publier la période'],
            'ESG_COCKPIT.PUBLISH_CONFIRM' => ['Pubblicare il periodo? Dopo la pubblicazione i dati sono bloccati.', 'Publish the period? The data is locked after publication.', 'Zeitraum veröffentlichen? Nach der Veröffentlichung sind die Daten gesperrt.', 'Publier la période ? Les données sont verrouillées après la publication.'],
            'ESG_COCKPIT.PUBLISHED_DONE' => ['Periodo pubblicato.', 'Period published.', 'Zeitraum veröffentlicht.', 'Période publiée.'],
            'ESG_COCKPIT.CALC_DONE' => ['Calcolo completato: {created} create, {updated} aggiornate, {removed} rimosse.', 'Calculation completed: {created} created, {updated} updated, {removed} removed.', 'Berechnung abgeschlossen: {created} erstellt, {updated} aktualisiert, {removed} entfernt.', 'Calcul terminé : {created} créées, {updated} mises à jour, {removed} supprimées.'],
            'ESG_COCKPIT.CALC_SKIPPED' => ['{count} righe sorgente non convertibili in emissioni (fattore, unità o distanza mancante).', '{count} source rows could not be turned into emissions (missing factor, unit or distance).', '{count} Quellzeilen konnten nicht in Emissionen umgerechnet werden (Faktor, Einheit oder Distanz fehlt).', '{count} lignes source n’ont pas pu être converties en émissions (facteur, unité ou distance manquant).'],
            'ESG_COCKPIT.KPI_TOTAL' => ['Impronta totale (tCO2e)', 'Total footprint (tCO2e)', 'Gesamtfussabdruck (tCO2e)', 'Empreinte totale (tCO2e)'],
            'ESG_COCKPIT.KPI_SCOPE_1' => ['Scope 1 (tCO2e)', 'Scope 1 (tCO2e)', 'Scope 1 (tCO2e)', 'Scope 1 (tCO2e)'],
            'ESG_COCKPIT.KPI_SCOPE_2' => ['Scope 2 (tCO2e)', 'Scope 2 (tCO2e)', 'Scope 2 (tCO2e)', 'Scope 2 (tCO2e)'],
            'ESG_COCKPIT.KPI_SCOPE_3' => ['Scope 3 (tCO2e)', 'Scope 3 (tCO2e)', 'Scope 3 (tCO2e)', 'Scope 3 (tCO2e)'],
            'ESG_COCKPIT.KPI_INTENSITY_REVENUE' => ['Intensità di carbonio sul fatturato', 'Revenue carbon intensity', 'CO2-Intensität pro Umsatz', 'Intensité carbone du chiffre d’affaires'],
            'ESG_COCKPIT.KPI_INTENSITY_FTE' => ['Intensità di carbonio per FTE (tCO2e / FTE)', 'Workforce carbon intensity (tCO2e / FTE)', 'CO2-Intensität pro FTE (tCO2e / FTE)', 'Intensité carbone par ETP (tCO2e / FTE)'],
            'ESG_COCKPIT.PER_MILLION' => ['per milione di', 'per million of', 'pro Million', 'par million de'],
            'ESG_COCKPIT.VS' => ['rispetto a', 'vs', 'gegenüber', 'par rapport à'],
            'ESG_COCKPIT.BASIS_LOCATION' => ['Location-based', 'Location-based', 'Standortbasiert', 'Location-based'],
            'ESG_COCKPIT.BASIS_MARKET' => ['Market-based', 'Market-based', 'Marktbasiert', 'Market-based'],
            'ESG_COCKPIT.SCOPE2_DUAL' => ['Scope 2: {location} tCO2e location-based, {market} tCO2e market-based.', 'Scope 2: {location} tCO2e location-based, {market} tCO2e market-based.', 'Scope 2: {location} tCO2e standortbasiert, {market} tCO2e marktbasiert.', 'Scope 2 : {location} tCO2e location-based, {market} tCO2e market-based.'],
            'ESG_COCKPIT.BREAKDOWN' => ['Ripartizione per scope e categoria GHG', 'Breakdown by scope and GHG category', 'Aufteilung nach Scope und THG-Kategorie', 'Répartition par scope et catégorie GES'],
            'ESG_COCKPIT.NO_DATA' => ['Nessuna emissione registrata nel periodo.', 'No emissions recorded in the period.', 'Keine Emissionen im Zeitraum erfasst.', 'Aucune émission enregistrée dans la période.'],
            'ESG_COCKPIT.NO_PERIOD' => ['Nessun periodo di rendicontazione: creane uno dall’inventario GHG.', 'No reporting period: create one from the GHG inventory.', 'Kein Berichtszeitraum: Legen Sie einen im THG-Inventar an.', 'Aucune période de reporting : créez-en une depuis l’inventaire GES.'],
            'ESG_COCKPIT.TAB_LEDGER' => ['Registro emissioni e audit', 'Emission ledger and audit trail', 'Emissionsregister und Audit-Trail', 'Registre des émissions et piste d’audit'],
            'ESG_COCKPIT.TAB_SOCIAL' => ['Sociale e governance', 'Social and governance', 'Soziales und Governance', 'Social et gouvernance'],
            'ESG_COCKPIT.TAB_FACTORS' => ['Libreria fattori di emissione', 'Emission factor library', 'Emissionsfaktoren-Bibliothek', 'Bibliothèque de facteurs d’émission'],
            'ESG_COCKPIT.ACTION_ERROR' => ['Operazione non riuscita. Riprova.', 'The action failed. Try again.', 'Aktion fehlgeschlagen. Bitte erneut versuchen.', 'L’action a échoué. Réessayez.'],
            'ESG_COCKPIT.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'ESG_COCKPIT.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'ESG_COCKPIT.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'ESG_COCKPIT.YES' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'ESG_COCKPIT.NO' => ['No', 'No', 'Nein', 'Non'],
            'ESG_COCKPIT.SCOPE_1' => ['Scope 1', 'Scope 1', 'Scope 1', 'Scope 1'],
            'ESG_COCKPIT.SCOPE_2' => ['Scope 2', 'Scope 2', 'Scope 2', 'Scope 2'],
            'ESG_COCKPIT.SCOPE_3' => ['Scope 3', 'Scope 3', 'Scope 3', 'Scope 3'],
            'ESG_COCKPIT.EXPORT_TITLE' => ['Generatore report di sostenibilità', 'Sustainability report generator', 'Nachhaltigkeitsbericht-Generator', 'Générateur de rapport de durabilité'],
            'ESG_COCKPIT.EXPORT_HINT' => ['Scegli lo standard e il formato: il pacchetto viene generato, scaricato e archiviato con il checksum SHA-256.', 'Choose the standard and the format: the package is generated, downloaded and archived with its SHA-256 checksum.', 'Wählen Sie Standard und Format: Das Paket wird erzeugt, heruntergeladen und mit SHA-256-Prüfsumme archiviert.', 'Choisissez la norme et le format : le paquet est généré, téléchargé et archivé avec sa somme de contrôle SHA-256.'],
            'ESG_COCKPIT.EXPORT_STANDARD' => ['Standard normativo', 'Regulatory standard', 'Regulatorischer Standard', 'Norme réglementaire'],
            'ESG_COCKPIT.EXPORT_FORMAT' => ['Formato', 'Format', 'Format', 'Format'],
            'ESG_COCKPIT.EXPORT_GENERATE' => ['Genera e scarica', 'Generate and download', 'Erzeugen und herunterladen', 'Générer et télécharger'],
            'ESG_COCKPIT.EXPORT_DONE' => ['Report generato.', 'Report generated.', 'Bericht erzeugt.', 'Rapport généré.'],
            'ESG_COCKPIT.EXPORT_ARCHIVE' => ['Archivio dei report generati', 'Archive of generated reports', 'Archiv der erzeugten Berichte', 'Archive des rapports générés'],
            'ESG_COCKPIT.EXPORT_ARCHIVE_EMPTY' => ['Nessun report generato per questo periodo.', 'No report generated for this period.', 'Für diesen Zeitraum wurde noch kein Bericht erzeugt.', 'Aucun rapport généré pour cette période.'],
            'ESG_COCKPIT.EXPORT_COL_GENERATED' => ['Generato il', 'Generated', 'Erzeugt am', 'Généré le'],
            'ESG_COCKPIT.EXPORT_COL_STANDARD' => ['Standard', 'Standard', 'Standard', 'Norme'],
            'ESG_COCKPIT.EXPORT_COL_FORMAT' => ['Formato', 'Format', 'Format', 'Format'],
            'ESG_COCKPIT.EXPORT_COL_CHECKSUM' => ['Checksum SHA-256', 'SHA-256 checksum', 'SHA-256-Prüfsumme', 'Somme de contrôle SHA-256'],
            'ESG_COCKPIT.EXPORT_DOWNLOAD' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'ESG_COCKPIT.FORMAT_PDF' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'ESG_COCKPIT.FORMAT_XBRL' => ['XBRL', 'XBRL', 'XBRL', 'XBRL'],
            'ESG_COCKPIT.FORMAT_JSON_AUDIT' => ['Pacchetto audit JSON', 'JSON audit package', 'JSON-Audit-Paket', 'Paquet d’audit JSON'],
            'ESG_COCKPIT.DATABASE_BAFU_FOEN_CH' => ['BAFU/UFAM (Svizzera)', 'BAFU/FOEN (Switzerland)', 'BAFU (Schweiz)', 'OFEV (Suisse)'],
            'ESG_COCKPIT.DATABASE_ISPRA_IT' => ['ISPRA (Italia)', 'ISPRA (Italy)', 'ISPRA (Italien)', 'ISPRA (Italie)'],
            'ESG_COCKPIT.DATABASE_DEFRA' => ['DEFRA', 'DEFRA', 'DEFRA', 'DEFRA'],
            'ESG_COCKPIT.DATABASE_ECOINVENT' => ['Ecoinvent', 'Ecoinvent', 'Ecoinvent', 'Ecoinvent'],
            'ESG_COCKPIT.BILL_TITLE' => ['Importa bolletta (metadati OCR)', 'Import utility bill (OCR metadata)', 'Energierechnung importieren (OCR-Metadaten)', 'Importer une facture d’énergie (métadonnées OCR)'],
            'ESG_COCKPIT.BILL_HINT' => ['La bolletta genera una voce di emissione tracciabile, datata alla fine del periodo di fatturazione. Reimportarla sostituisce la voce non verificata.', 'The bill creates a traceable emission entry dated at the end of the billing period. Importing it again replaces the unverified entry.', 'Die Rechnung erzeugt einen nachvollziehbaren Emissionseintrag zum Ende der Abrechnungsperiode. Ein erneuter Import ersetzt den nicht verifizierten Eintrag.', 'La facture crée une écriture d’émission traçable datée de la fin de la période de facturation. Un nouvel import remplace l’écriture non vérifiée.'],
            'ESG_COCKPIT.BILL_SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'ESG_COCKPIT.BILL_NUMBER' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro de document'],
            'ESG_COCKPIT.BILL_ENERGY' => ['Tipo di energia', 'Energy type', 'Energieart', 'Type d’énergie'],
            'ESG_COCKPIT.BILL_POD' => ['POD (punto di prelievo)', 'POD (delivery point)', 'POD (Lieferpunkt)', 'POD (point de livraison)'],
            'ESG_COCKPIT.BILL_PDR' => ['PDR (punto di riconsegna)', 'PDR (redelivery point)', 'PDR (Übergabepunkt)', 'PDR (point de livraison gaz)'],
            'ESG_COCKPIT.BILL_METER' => ['Codice contatore', 'Meter code', 'Zählercode', 'Code du compteur'],
            'ESG_COCKPIT.BILL_PERIOD_START' => ['Inizio fatturazione', 'Billing period start', 'Beginn Abrechnungsperiode', 'Début de la période de facturation'],
            'ESG_COCKPIT.BILL_PERIOD_END' => ['Fine fatturazione', 'Billing period end', 'Ende Abrechnungsperiode', 'Fin de la période de facturation'],
            'ESG_COCKPIT.BILL_QUANTITY' => ['Consumo', 'Consumption', 'Verbrauch', 'Consommation'],
            'ESG_COCKPIT.BILL_UNIT' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'ESG_COCKPIT.BILL_OCR_CONFIDENCE' => ['Affidabilità OCR (%)', 'OCR confidence (%)', 'OCR-Konfidenz (%)', 'Fiabilité OCR (%)'],
            'ESG_COCKPIT.BILL_SUPPLIER_FACTOR' => ['Fattore specifico del fornitore (kgCO2e/kWh)', 'Supplier-specific factor (kgCO2e/kWh)', 'Lieferantenspezifischer Faktor (kgCO2e/kWh)', 'Facteur spécifique au fournisseur (kgCO2e/kWh)'],
            'ESG_COCKPIT.BILL_GREEN_TARIFF' => ['Tariffa verde', 'Green tariff', 'Ökotarif', 'Tarif vert'],
            'ESG_COCKPIT.BILL_GUARANTEE_OF_ORIGIN' => ['Garanzia di origine (GO)', 'Guarantee of origin (GO)', 'Herkunftsnachweis (HKN)', 'Garantie d’origine (GO)'],
            'ESG_COCKPIT.BILL_IMPORT' => ['Importa', 'Import', 'Importieren', 'Importer'],
            'ESG_COCKPIT.BILL_IMPORTED' => ['Bolletta importata.', 'Bill imported.', 'Rechnung importiert.', 'Facture importée.'],
            'ESG_COCKPIT.ENTRY_TITLE' => ['Aggiungi voce di emissione manuale', 'Add manual emission entry', 'Manuellen Emissionseintrag hinzufügen', 'Ajouter une écriture d’émission manuelle'],
            'ESG_COCKPIT.ENTRY_ACTIVITY' => ['Attività', 'Activity', 'Aktivität', 'Activité'],
            'ESG_COCKPIT.ENTRY_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'ESG_COCKPIT.ENTRY_QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'ESG_COCKPIT.ENTRY_UNIT' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'ESG_COCKPIT.ENTRY_REGION' => ['Regione del fattore', 'Factor region', 'Faktorregion', 'Région du facteur'],
            'ESG_COCKPIT.ENTRY_METHOD' => ['Metodo di calcolo', 'Calculation method', 'Berechnungsmethode', 'Méthode de calcul'],
            'ESG_COCKPIT.ENTRY_DOCUMENT' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro de document'],
            'ESG_COCKPIT.ENTRY_SITE' => ['Sito', 'Site', 'Standort', 'Site'],
            'ESG_COCKPIT.ENTRY_MARKET_FACTOR' => ['Fattore market-based (kgCO2e/kWh)', 'Market-based factor (kgCO2e/kWh)', 'Marktbasierter Faktor (kgCO2e/kWh)', 'Facteur market-based (kgCO2e/kWh)'],
            'ESG_COCKPIT.ENTRY_RENEWABLE' => ['Certificato rinnovabile / GO', 'Renewable certificate / GO', 'Ökostrom-Zertifikat / HKN', 'Certificat renouvelable / GO'],
            'ESG_COCKPIT.ENTRY_NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'ESG_COCKPIT.ENTRY_SAVED' => ['Voce aggiunta.', 'Entry added.', 'Eintrag hinzugefügt.', 'Écriture ajoutée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ledger(): array
    {
        return [
            'ESG_COCKPIT.FILTER_SCOPE' => ['Scope', 'Scope', 'Scope', 'Scope'],
            'ESG_COCKPIT.FILTER_CATEGORY' => ['Categoria GHG', 'GHG category', 'THG-Kategorie', 'Catégorie GES'],
            'ESG_COCKPIT.FILTER_ORIGIN' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'ESG_COCKPIT.FILTER_VERIFIED' => ['Verifica', 'Verification', 'Verifizierung', 'Vérification'],
            'ESG_COCKPIT.FILTER_SEARCH' => ['Cerca (documento, fattore, sito)…', 'Search (document, factor, site)…', 'Suchen (Beleg, Faktor, Standort)…', 'Rechercher (document, facteur, site)…'],
            'ESG_COCKPIT.ADD_ENTRY' => ['Aggiungi voce manuale', 'Add manual entry', 'Manuellen Eintrag hinzufügen', 'Ajouter une écriture manuelle'],
            'ESG_COCKPIT.VERIFIED' => ['Verificata', 'Verified', 'Verifiziert', 'Vérifiée'],
            'ESG_COCKPIT.NOT_VERIFIED' => ['Non verificata', 'Not verified', 'Nicht verifiziert', 'Non vérifiée'],
            'ESG_COCKPIT.COL_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'ESG_COCKPIT.COL_SCOPE' => ['Scope', 'Scope', 'Scope', 'Scope'],
            'ESG_COCKPIT.COL_CATEGORY' => ['Categoria GHG', 'GHG category', 'THG-Kategorie', 'Catégorie GES'],
            'ESG_COCKPIT.COL_SOURCE' => ['Documento sorgente', 'Source document', 'Quellbeleg', 'Document source'],
            'ESG_COCKPIT.COL_QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'ESG_COCKPIT.COL_FACTOR' => ['Fattore', 'Factor', 'Faktor', 'Facteur'],
            'ESG_COCKPIT.COL_CO2E' => ['kgCO2e', 'kgCO2e', 'kgCO2e', 'kgCO2e'],
            'ESG_COCKPIT.COL_MARKET' => ['kgCO2e market-based', 'kgCO2e market-based', 'kgCO2e marktbasiert', 'kgCO2e market-based'],
            'ESG_COCKPIT.COL_ORIGIN' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'ESG_COCKPIT.COL_VERIFIED' => ['Verifica', 'Verification', 'Verifizierung', 'Vérification'],
            'ESG_COCKPIT.COL_QUALITY' => ['Qualità del dato', 'Data quality', 'Datenqualität', 'Qualité des données'],
            'ESG_COCKPIT.COL_SHARE' => ['Quota', 'Share', 'Anteil', 'Part'],
            'ESG_COCKPIT.COL_RECORDS' => ['Registrazioni', 'Records', 'Einträge', 'Enregistrements'],
            'ESG_COCKPIT.COL_REGION' => ['Regione', 'Region', 'Region', 'Région'],
            'ESG_COCKPIT.COL_UNIT' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'ESG_COCKPIT.COL_YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'ESG_COCKPIT.DRAWER_TITLE' => ['Tracciabilità della voce di emissione', 'Emission entry audit trail', 'Audit-Trail des Emissionseintrags', 'Piste d’audit de l’écriture d’émission'],
            'ESG_COCKPIT.DRAWER_FORMULA' => ['Formula di calcolo (quantità × fattore = CO2e)', 'Calculation formula (quantity × factor = CO2e)', 'Berechnungsformel (Menge × Faktor = CO2e)', 'Formule de calcul (quantité × facteur = CO2e)'],
            'ESG_COCKPIT.DRAWER_LOCATION_BASED' => ['Location-based', 'Location-based', 'Standortbasiert', 'Location-based'],
            'ESG_COCKPIT.DRAWER_MARKET_BASED' => ['Market-based', 'Market-based', 'Marktbasiert', 'Market-based'],
            'ESG_COCKPIT.DRAWER_ENTRY' => ['Voce', 'Entry', 'Eintrag', 'Écriture'],
            'ESG_COCKPIT.DRAWER_SOURCE' => ['Documento sorgente', 'Source document', 'Quellbeleg', 'Document source'],
            'ESG_COCKPIT.DRAWER_SOURCE_TYPE' => ['Origine del dato', 'Data source', 'Datenquelle', 'Source des données'],
            'ESG_COCKPIT.DRAWER_OPEN_SOURCE' => ['Apri il modulo', 'Open the module', 'Modul öffnen', 'Ouvrir le module'],
            'ESG_COCKPIT.DRAWER_SOURCE_NUMBER' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro de document'],
            'ESG_COCKPIT.DRAWER_SOURCE_DATE' => ['Data documento', 'Document date', 'Belegdatum', 'Date du document'],
            'ESG_COCKPIT.DRAWER_FACTOR' => ['Fattore di emissione ufficiale', 'Official emission factor', 'Offizieller Emissionsfaktor', 'Facteur d’émission officiel'],
            'ESG_COCKPIT.DRAWER_FACTOR_CODE' => ['Codice e versione', 'Code and version', 'Code und Version', 'Code et version'],
            'ESG_COCKPIT.DRAWER_FACTOR_VALUE' => ['Valore applicato', 'Applied value', 'Angewandter Wert', 'Valeur appliquée'],
            'ESG_COCKPIT.DRAWER_FACTOR_DATABASE' => ['Banca dati', 'Database', 'Datenbank', 'Base de données'],
            'ESG_COCKPIT.DRAWER_RESIDUAL_MIX' => ['Residual mix (market-based)', 'Residual mix (market-based)', 'Residualmix (marktbasiert)', 'Mix résiduel (market-based)'],
            'ESG_COCKPIT.DRAWER_FACTOR_REFERENCE' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'ESG_COCKPIT.DRAWER_FACTOR_SOURCE' => ['Fonte', 'Source', 'Quelle', 'Source'],
            'ESG_COCKPIT.DRAWER_VERIFY' => ['Verifica di audit', 'Audit verification', 'Audit-Verifizierung', 'Vérification d’audit'],
            'ESG_COCKPIT.DRAWER_VERIFIED_AT' => ['Verificata il', 'Verified on', 'Verifiziert am', 'Vérifiée le'],
            'ESG_COCKPIT.DRAWER_LOCKED' => ['Il periodo non è più aperto: la verifica non può cambiare.', 'The period is no longer open: the verification cannot change.', 'Der Zeitraum ist nicht mehr offen: Die Verifizierung kann nicht geändert werden.', 'La période n’est plus ouverte : la vérification ne peut plus changer.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function socialGovernance(): array
    {
        return [
            'ESG_COCKPIT.SG_SNAPSHOT_DATE' => ['Istantanea del', 'Snapshot of', 'Momentaufnahme vom', 'Instantané du'],
            'ESG_COCKPIT.SG_OVERRIDE' => ['Correzione manuale', 'Manual override', 'Manuelle Korrektur', 'Correction manuelle'],
            'ESG_COCKPIT.SG_OVERRIDE_ACTION' => ['Correggi manualmente', 'Override manually', 'Manuell korrigieren', 'Corriger manuellement'],
            'ESG_COCKPIT.SG_OVERRIDE_TITLE' => ['Correzione manuale delle metriche S e G', 'Manual override of the S and G metrics', 'Manuelle Korrektur der S- und G-Kennzahlen', 'Correction manuelle des indicateurs S et G'],
            'ESG_COCKPIT.SG_OVERRIDE_REASON' => ['Motivo della correzione', 'Reason for the correction', 'Grund der Korrektur', 'Motif de la correction'],
            'ESG_COCKPIT.SG_SYNC' => ['Sincronizza dati HR e compliance', 'Sync HR and compliance data', 'HR- und Compliance-Daten synchronisieren', 'Synchroniser les données RH et conformité'],
            'ESG_COCKPIT.SG_SYNCED' => ['Metriche sincronizzate.', 'Metrics synced.', 'Kennzahlen synchronisiert.', 'Indicateurs synchronisés.'],
            'ESG_COCKPIT.SG_OVERRIDDEN' => ['Correzione registrata.', 'Override recorded.', 'Korrektur erfasst.', 'Correction enregistrée.'],
            'ESG_COCKPIT.SG_EMPTY' => ['Nessuna istantanea: sincronizza i dati HR e compliance.', 'No snapshot yet: sync the HR and compliance data.', 'Noch keine Momentaufnahme: HR- und Compliance-Daten synchronisieren.', 'Aucun instantané : synchronisez les données RH et conformité.'],
            'ESG_COCKPIT.SG_SOCIAL' => ['Sociale (S)', 'Social (S)', 'Soziales (S)', 'Social (S)'],
            'ESG_COCKPIT.SG_SAFETY' => ['Salute e sicurezza', 'Health and safety', 'Gesundheit und Sicherheit', 'Santé et sécurité'],
            'ESG_COCKPIT.SG_GOVERNANCE' => ['Governance (G)', 'Governance (G)', 'Governance (G)', 'Gouvernance (G)'],
            'ESG_COCKPIT.SG_HEADCOUNT' => ['Organico (persone)', 'Headcount', 'Mitarbeitende (Köpfe)', 'Effectif (personnes)'],
            'ESG_COCKPIT.SG_FTE' => ['FTE', 'FTE', 'FTE', 'ETP (FTE)'],
            'ESG_COCKPIT.SG_GENDER' => ['Quota femminile', 'Female share', 'Frauenanteil', 'Part de femmes'],
            'ESG_COCKPIT.SG_FEMALE' => ['Donne', 'Women', 'Frauen', 'Femmes'],
            'ESG_COCKPIT.SG_MALE' => ['Uomini', 'Men', 'Männer', 'Hommes'],
            'ESG_COCKPIT.SG_OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
            'ESG_COCKPIT.SG_PAY_GAP' => ['Divario retributivo di genere', 'Gender pay gap', 'Geschlechtsspezifische Lohnlücke', 'Écart de rémunération entre femmes et hommes'],
            'ESG_COCKPIT.SG_PAY_GAP_ADJUSTED' => ['Divario retributivo corretto', 'Adjusted gender pay gap', 'Bereinigte Lohnlücke', 'Écart de rémunération ajusté'],
            'ESG_COCKPIT.SG_TURNOVER' => ['Turnover', 'Turnover', 'Fluktuation', 'Rotation du personnel'],
            'ESG_COCKPIT.SG_TRAINING' => ['Ore di formazione per dipendente', 'Training hours per employee', 'Weiterbildungsstunden pro Mitarbeitenden', 'Heures de formation par employé'],
            'ESG_COCKPIT.SG_LTIFR' => ['Indice di frequenza infortuni (LTIFR)', 'Injury frequency rate (LTIFR)', 'Unfallhäufigkeitsrate (LTIFR)', 'Taux de fréquence des accidents (LTIFR)'],
            'ESG_COCKPIT.SG_SEVERITY' => ['Indice di gravità', 'Severity rate', 'Schweregrad-Rate', 'Taux de gravité'],
            'ESG_COCKPIT.SG_INJURIES' => ['Infortuni registrabili', 'Recordable injuries', 'Meldepflichtige Unfälle', 'Accidents à déclarer'],
            'ESG_COCKPIT.SG_LOST_DAYS' => ['giorni persi', 'lost days', 'Ausfalltage', 'jours perdus'],
            'ESG_COCKPIT.SG_HOURS' => ['ore lavorate', 'hours worked', 'Arbeitsstunden', 'heures travaillées'],
            'ESG_COCKPIT.SG_MODEL_231' => ['Conformità Modello 231 / SCI', 'Model 231 / ICS compliance', 'Konformität Modell 231 / IKS', 'Conformité Modèle 231 / SCI'],
            'ESG_COCKPIT.SG_WHISTLEBLOWING' => ['Whistleblowing', 'Whistleblowing', 'Whistleblowing', 'Lanceurs d’alerte'],
            'ESG_COCKPIT.SG_WB_NOT_AVAILABLE' => ['Non disponibile', 'Not available', 'Nicht verfügbar', 'Non disponible'],
            'ESG_COCKPIT.SG_WB_NOT_AUDITED' => ['Non verificato', 'Not audited', 'Nicht geprüft', 'Non audité'],
            'ESG_COCKPIT.SG_WB_COMPLIANT' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'ESG_COCKPIT.SG_WB_FINDINGS_OPEN' => ['Rilievi aperti', 'Open findings', 'Offene Feststellungen', 'Constats ouverts'],
            'ESG_COCKPIT.SG_BOARD' => ['Diversità di genere nel CdA (% donne)', 'Board gender diversity (% women)', 'Geschlechterdiversität im Verwaltungsrat (% Frauen)', 'Diversité de genre au conseil (% de femmes)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function library(): array
    {
        return [
            'ESG_COCKPIT.LIB_DATABASE' => ['Banca dati', 'Database', 'Datenbank', 'Base de données'],
            'ESG_COCKPIT.LIB_VALUE' => ['kgCO2e per unità', 'kgCO2e per unit', 'kgCO2e pro Einheit', 'kgCO2e par unité'],
            'ESG_COCKPIT.LIB_MARKET' => ['Residual mix', 'Residual mix', 'Residualmix', 'Mix résiduel'],
            'ESG_COCKPIT.LIB_INSTALL' => ['Installa libreria ufficiale', 'Install official library', 'Offizielle Bibliothek installieren', 'Installer la bibliothèque officielle'],
            'ESG_COCKPIT.LIB_INSTALLED' => ['{count} fattori installati.', '{count} factors installed.', '{count} Faktoren installiert.', '{count} facteurs installés.'],
        ];
    }

    /**
     * Labels the client composes from a code: energy types, activities, methods, origins, quality, data sources and audit metadata.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dynamicLabels(): array
    {
        $labels = [
            'ENERGY_ELECTRICITY' => ['Energia elettrica', 'Electricity', 'Strom', 'Électricité'],
            'ENERGY_NATURAL_GAS' => ['Gas naturale', 'Natural gas', 'Erdgas', 'Gaz naturel'],
            'ENERGY_DISTRICT_HEATING' => ['Teleriscaldamento', 'District heating', 'Fernwärme', 'Chauffage à distance'],
            'ENERGY_HEATING_OIL' => ['Olio combustibile', 'Heating oil', 'Heizöl', 'Mazout'],
            'ENERGY_LPG' => ['GPL', 'LPG', 'Flüssiggas', 'GPL'],
            'ACTIVITY_NATURAL_GAS' => ['Gas naturale', 'Natural gas', 'Erdgas', 'Gaz naturel'],
            'ACTIVITY_HEATING_OIL' => ['Olio combustibile da riscaldamento', 'Heating oil', 'Heizöl', 'Mazout de chauffage'],
            'ACTIVITY_LPG_HEATING' => ['GPL da riscaldamento', 'LPG for heating', 'Flüssiggas zum Heizen', 'GPL de chauffage'],
            'ACTIVITY_FUEL_DIESEL' => ['Gasolio (flotta)', 'Diesel (fleet)', 'Diesel (Flotte)', 'Diesel (flotte)'],
            'ACTIVITY_FUEL_PETROL' => ['Benzina (flotta)', 'Petrol (fleet)', 'Benzin (Flotte)', 'Essence (flotte)'],
            'ACTIVITY_FUEL_LPG' => ['GPL (flotta)', 'LPG (fleet)', 'Flüssiggas (Flotte)', 'GPL (flotte)'],
            'ACTIVITY_FUEL_CNG' => ['Metano CNG (flotta)', 'CNG (fleet)', 'CNG (Flotte)', 'GNC (flotte)'],
            'ACTIVITY_FUEL_BIOFUEL' => ['Biocarburante (flotta)', 'Biofuel (fleet)', 'Biotreibstoff (Flotte)', 'Biocarburant (flotte)'],
            'ACTIVITY_ELECTRICITY_GRID' => ['Energia elettrica acquistata', 'Purchased electricity', 'Eingekaufter Strom', 'Électricité achetée'],
            'ACTIVITY_DISTRICT_HEATING' => ['Teleriscaldamento', 'District heating', 'Fernwärme', 'Chauffage à distance'],
            'ACTIVITY_PURCHASED_GOODS' => ['Beni e servizi acquistati', 'Purchased goods and services', 'Eingekaufte Waren und Dienstleistungen', 'Biens et services achetés'],
            'ACTIVITY_FREIGHT_ROAD' => ['Trasporto merci su strada', 'Road freight', 'Strassengüterverkehr', 'Fret routier'],
            'ACTIVITY_BUSINESS_TRAVEL_CAR' => ['Trasferta in auto', 'Business travel by car', 'Geschäftsreise mit dem Auto', 'Déplacement professionnel en voiture'],
            'ACTIVITY_BUSINESS_TRAVEL_AIR' => ['Trasferta in aereo (corto e medio raggio)', 'Business travel by air (short and medium haul)', 'Geschäftsreise per Flug (Kurz- und Mittelstrecke)', 'Déplacement en avion (court et moyen courrier)'],
            'ACTIVITY_BUSINESS_TRAVEL_AIR_LONG' => ['Trasferta in aereo (lungo raggio)', 'Business travel by air (long haul)', 'Geschäftsreise per Flug (Langstrecke)', 'Déplacement en avion (long courrier)'],
            'ACTIVITY_BUSINESS_TRAVEL_RAIL' => ['Trasferta in treno', 'Business travel by rail', 'Geschäftsreise mit der Bahn', 'Déplacement en train'],
            'ACTIVITY_BUSINESS_TRAVEL_HOTEL' => ['Pernottamento in hotel', 'Hotel stay', 'Hotelübernachtung', 'Nuitée d’hôtel'],
            'ACTIVITY_EMPLOYEE_COMMUTING_CAR' => ['Pendolarismo dipendenti in auto', 'Employee commuting by car', 'Pendeln der Mitarbeitenden mit dem Auto', 'Trajets domicile-travail en voiture'],
            'ACTIVITY_EMPLOYEE_COMMUTING_TRANSIT' => ['Pendolarismo dipendenti con mezzi pubblici', 'Employee commuting by public transport', 'Pendeln der Mitarbeitenden mit dem ÖV', 'Trajets domicile-travail en transports publics'],
            'METHOD_ACTIVITYBASED' => ['Basato sull’attività', 'Activity-based', 'Aktivitätsbasiert', 'Basé sur l’activité'],
            'METHOD_LOCATIONBASED' => ['Location-based', 'Location-based', 'Standortbasiert', 'Location-based'],
            'METHOD_MARKETBASED' => ['Market-based', 'Market-based', 'Marktbasiert', 'Market-based'],
            'METHOD_SPENDBASED' => ['Basato sulla spesa', 'Spend-based', 'Ausgabenbasiert', 'Basé sur les dépenses'],
            'METHOD_DISTANCEBASED' => ['Basato sulla distanza', 'Distance-based', 'Distanzbasiert', 'Basé sur la distance'],
            'ORIGIN_MANUAL' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'ORIGIN_AUTO' => ['Automatica', 'Automatic', 'Automatisch', 'Automatique'],
            'ORIGIN_OCR' => ['OCR bolletta', 'OCR bill', 'OCR-Rechnung', 'Facture OCR'],
            'QUALITY_MEASURED' => ['Misurato', 'Measured', 'Gemessen', 'Mesuré'],
            'QUALITY_ESTIMATED' => ['Stimato', 'Estimated', 'Geschätzt', 'Estimé'],
            'SOURCE_FLEET_FUEL_ENTRY' => ['Rifornimento flotta (Mod 110)', 'Fleet fuel entry (Mod 110)', 'Flotten-Tankeintrag (Mod 110)', 'Plein de la flotte (Mod 110)'],
            'SOURCE_FACILITY_METER_READING' => ['Lettura contatore (Facility)', 'Meter reading (Facility)', 'Zählerablesung (Facility)', 'Relevé de compteur (Facility)'],
            'SOURCE_UTILITY_BILL' => ['Bolletta utenza OCR (Mod 092)', 'OCR utility bill (Mod 092)', 'OCR-Energierechnung (Mod 092)', 'Facture d’énergie OCR (Mod 092)'],
            'SOURCE_TRAVEL_MILEAGE_CLAIM' => ['Rimborso chilometrico trasferta (Mod 075)', 'Travel mileage claim (Mod 075)', 'Kilometerspesen Reise (Mod 075)', 'Indemnité kilométrique voyage (Mod 075)'],
            'SOURCE_TRAVEL_LEG' => ['Tratta di viaggio (Mod 075)', 'Travel leg (Mod 075)', 'Reiseabschnitt (Mod 075)', 'Étape de voyage (Mod 075)'],
            'SOURCE_EXPENSE_MILEAGE_CLAIM' => ['Rimborso chilometrico nota spese (Mod 075)', 'Expense mileage claim (Mod 075)', 'Kilometerspesen Spesenabrechnung (Mod 075)', 'Indemnité kilométrique note de frais (Mod 075)'],
            'SOURCE_TMS_TRANSPORT_ORDER' => ['Ordine di trasporto (Mod 057)', 'Transport order (Mod 057)', 'Transportauftrag (Mod 057)', 'Ordre de transport (Mod 057)'],
            'SOURCE_PASSIVE_INVOICE_LINE' => ['Riga fattura fornitore (Mod 048)', 'Supplier invoice line (Mod 048)', 'Lieferantenrechnungszeile (Mod 048)', 'Ligne de facture fournisseur (Mod 048)'],
            'SOURCE_HR_COMMUTING_PROFILE' => ['Profilo pendolarismo HR (Mod 068)', 'HR commuting profile (Mod 068)', 'HR-Pendlerprofil (Mod 068)', 'Profil de trajets RH (Mod 068)'],
            'SOURCE_MANUAL_ADJUSTMENT' => ['Rettifica manuale', 'Manual adjustment', 'Manuelle Anpassung', 'Ajustement manuel'],
            'META_SOURCE_MODULE' => ['Modulo sorgente', 'Source module', 'Quellmodul', 'Module source'],
            'META_SUPPLIER_NAME' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'META_DOCUMENT_NUMBER' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro de document'],
            'META_METER_ID' => ['Contatore', 'Meter', 'Zähler', 'Compteur'],
            'META_METER_TYPE' => ['Tipo punto di fornitura (POD / PDR)', 'Supply point type (POD / PDR)', 'Art des Lieferpunkts (POD / PDR)', 'Type de point de livraison (POD / PDR)'],
            'META_METER_CODE' => ['Codice contatore', 'Meter code', 'Zählercode', 'Code du compteur'],
            'META_METER_KIND' => ['Tipo contatore', 'Meter kind', 'Zählerart', 'Type de compteur'],
            'META_ENERGY_TYPE' => ['Tipo di energia', 'Energy type', 'Energieart', 'Type d’énergie'],
            'META_BILLING_PERIOD_START' => ['Inizio fatturazione', 'Billing period start', 'Beginn Abrechnungsperiode', 'Début de facturation'],
            'META_BILLING_PERIOD_END' => ['Fine fatturazione', 'Billing period end', 'Ende Abrechnungsperiode', 'Fin de facturation'],
            'META_BILLED_QUANTITY' => ['Consumo fatturato', 'Billed consumption', 'Abgerechneter Verbrauch', 'Consommation facturée'],
            'META_BILLED_UNIT' => ['Unità fatturata', 'Billed unit', 'Abgerechnete Einheit', 'Unité facturée'],
            'META_GREEN_TARIFF' => ['Tariffa verde', 'Green tariff', 'Ökotarif', 'Tarif vert'],
            'META_GUARANTEE_OF_ORIGIN' => ['Garanzia di origine', 'Guarantee of origin', 'Herkunftsnachweis', 'Garantie d’origine'],
            'META_RENEWABLE_CERTIFICATE' => ['Certificato rinnovabile', 'Renewable certificate', 'Ökostrom-Zertifikat', 'Certificat renouvelable'],
            'META_MARKET_FACTOR' => ['Fattore market-based', 'Market-based factor', 'Marktbasierter Faktor', 'Facteur market-based'],
            'META_OCR_CONFIDENCE' => ['Affidabilità OCR (%)', 'OCR confidence (%)', 'OCR-Konfidenz (%)', 'Fiabilité OCR (%)'],
            'META_FUEL_TYPE' => ['Carburante', 'Fuel type', 'Treibstoffart', 'Type de carburant'],
            'META_ASSUMED_FUEL' => ['Carburante assunto', 'Assumed fuel', 'Angenommener Treibstoff', 'Carburant supposé'],
            'META_VEHICLE_PLATE' => ['Targa', 'License plate', 'Kennzeichen', 'Plaque'],
            'META_VEHICLE' => ['Veicolo', 'Vehicle', 'Fahrzeug', 'Véhicule'],
            'META_ROUND_TRIP' => ['Andata e ritorno', 'Round trip', 'Hin- und Rückfahrt', 'Aller-retour'],
            'META_LEG_TYPE' => ['Tipo di tratta', 'Leg type', 'Abschnittsart', 'Type d’étape'],
            'META_PROVIDER' => ['Fornitore del servizio', 'Provider', 'Anbieter', 'Prestataire'],
            'META_ESTIMATION_METHOD' => ['Metodo di stima', 'Estimation method', 'Schätzmethode', 'Méthode d’estimation'],
            'META_BOOKED_COST' => ['Costo prenotato', 'Booked cost', 'Gebuchte Kosten', 'Coût réservé'],
            'META_CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'META_CARRIER' => ['Vettore', 'Carrier', 'Frachtführer', 'Transporteur'],
            'META_CARRIER_MODE' => ['Modalità di trasporto', 'Transport mode', 'Transportmodus', 'Mode de transport'],
            'META_DISTANCE_KM' => ['Distanza (km)', 'Distance (km)', 'Distanz (km)', 'Distance (km)'],
            'META_WEIGHT_KG' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'META_FTE_DAYS' => ['Giorni-FTE nel periodo', 'FTE days in the period', 'FTE-Tage im Zeitraum', 'Jours-ETP de la période'],
            'META_WORKING_DAYS_PER_YEAR' => ['Giorni lavorativi annui', 'Working days per year', 'Arbeitstage pro Jahr', 'Jours ouvrés par an'],
            'META_AVERAGE_ONE_WAY_KM' => ['Distanza media casa-lavoro (km)', 'Average one-way commute (km)', 'Durchschnittlicher Arbeitsweg (km)', 'Trajet moyen aller (km)'],
            'META_MODE_SHARE' => ['Quota del mezzo', 'Mode share', 'Anteil des Verkehrsmittels', 'Part du mode de transport'],
            'META_EXTRACTOR' => ['Estrattore automatico', 'Automatic extractor', 'Automatischer Extraktor', 'Extracteur automatique'],
        ];

        $rows = [];

        foreach ($labels as $key => $texts) {
            $rows['ESG_COCKPIT.'.$key] = $texts;
        }

        return $rows;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function api(): array
    {
        $ghg = [
            'StationaryCombustion' => ['Combustione stazionaria', 'Stationary combustion', 'Stationäre Verbrennung', 'Combustion stationnaire'],
            'MobileFleet' => ['Flotta aziendale (combustione mobile)', 'Company fleet (mobile combustion)', 'Firmenflotte (mobile Verbrennung)', 'Flotte d’entreprise (combustion mobile)'],
            'PurchasedElectricity' => ['Energia elettrica e calore acquistati', 'Purchased electricity and heat', 'Eingekaufter Strom und Wärme', 'Électricité et chaleur achetées'],
            'PurchasedGoodsCat1' => ['Beni e servizi acquistati (cat. 1)', 'Purchased goods and services (cat. 1)', 'Eingekaufte Waren und Dienstleistungen (Kat. 1)', 'Biens et services achetés (cat. 1)'],
            'CapitalGoods' => ['Beni strumentali (cat. 2)', 'Capital goods (cat. 2)', 'Investitionsgüter (Kat. 2)', 'Biens d’équipement (cat. 2)'],
            'FuelEnergyRelated' => ['Attività legate a combustibili ed energia (cat. 3)', 'Fuel- and energy-related activities (cat. 3)', 'Brennstoff- und energiebezogene Tätigkeiten (Kat. 3)', 'Activités liées aux combustibles et à l’énergie (cat. 3)'],
            'FreightTransportCat4' => ['Trasporto e distribuzione a monte (cat. 4)', 'Upstream transport and distribution (cat. 4)', 'Vorgelagerter Transport und Vertrieb (Kat. 4)', 'Transport et distribution en amont (cat. 4)'],
            'WasteGenerated' => ['Rifiuti prodotti (cat. 5)', 'Waste generated (cat. 5)', 'Anfallende Abfälle (Kat. 5)', 'Déchets générés (cat. 5)'],
            'WaterSupplyTreatment' => ['Approvvigionamento e trattamento acqua', 'Water supply and treatment', 'Wasserversorgung und -aufbereitung', 'Approvisionnement et traitement de l’eau'],
            'BusinessTravelCat6' => ['Viaggi di lavoro (cat. 6)', 'Business travel (cat. 6)', 'Geschäftsreisen (Kat. 6)', 'Déplacements professionnels (cat. 6)'],
            'EmployeeCommutingCat7' => ['Pendolarismo dei dipendenti (cat. 7)', 'Employee commuting (cat. 7)', 'Pendeln der Mitarbeitenden (Kat. 7)', 'Trajets domicile-travail (cat. 7)'],
            'UpstreamLeasedAssets' => ['Beni in leasing a monte (cat. 8)', 'Upstream leased assets (cat. 8)', 'Vorgelagerte geleaste Güter (Kat. 8)', 'Actifs loués en amont (cat. 8)'],
            'DownstreamTransport' => ['Trasporto e distribuzione a valle (cat. 9)', 'Downstream transport and distribution (cat. 9)', 'Nachgelagerter Transport und Vertrieb (Kat. 9)', 'Transport et distribution en aval (cat. 9)'],
            'ProcessingSoldProducts' => ['Trasformazione dei prodotti venduti (cat. 10)', 'Processing of sold products (cat. 10)', 'Verarbeitung verkaufter Produkte (Kat. 10)', 'Transformation des produits vendus (cat. 10)'],
            'UseOfSoldProducts' => ['Uso dei prodotti venduti (cat. 11)', 'Use of sold products (cat. 11)', 'Nutzung verkaufter Produkte (Kat. 11)', 'Utilisation des produits vendus (cat. 11)'],
            'EndOfLifeSoldProducts' => ['Fine vita dei prodotti venduti (cat. 12)', 'End-of-life treatment of sold products (cat. 12)', 'Entsorgung verkaufter Produkte (Kat. 12)', 'Fin de vie des produits vendus (cat. 12)'],
            'DownstreamLeasedAssets' => ['Beni in leasing a valle (cat. 13)', 'Downstream leased assets (cat. 13)', 'Nachgelagerte geleaste Güter (Kat. 13)', 'Actifs loués en aval (cat. 13)'],
            'Franchises' => ['Franchising (cat. 14)', 'Franchises (cat. 14)', 'Franchises (Kat. 14)', 'Franchises (cat. 14)'],
            'Investments' => ['Investimenti (cat. 15)', 'Investments (cat. 15)', 'Investitionen (Kat. 15)', 'Investissements (cat. 15)'],
        ];

        $rows = [
            'esgApi.scope.Scope1_Direct' => ['Scope 1 – emissioni dirette', 'Scope 1 – direct emissions', 'Scope 1 – direkte Emissionen', 'Scope 1 – émissions directes'],
            'esgApi.scope.Scope2_IndirectEnergy' => ['Scope 2 – energia indiretta', 'Scope 2 – indirect energy', 'Scope 2 – indirekte Energie', 'Scope 2 – énergie indirecte'],
            'esgApi.scope.Scope3_ValueChain' => ['Scope 3 – catena del valore', 'Scope 3 – value chain', 'Scope 3 – Wertschöpfungskette', 'Scope 3 – chaîne de valeur'],
            'esgApi.status.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'esgApi.status.verified' => ['Verificato', 'Verified', 'Verifiziert', 'Vérifié'],
            'esgApi.status.published' => ['Pubblicato', 'Published', 'Veröffentlicht', 'Publié'],
            'esgApi.status.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clos'],
            'esgApi.sg.whistleblowing.not_available' => ['Non disponibile', 'Not available', 'Nicht verfügbar', 'Non disponible'],
            'esgApi.sg.whistleblowing.not_audited' => ['Non verificato', 'Not audited', 'Nicht geprüft', 'Non audité'],
            'esgApi.sg.whistleblowing.compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'esgApi.sg.whistleblowing.findings_open' => ['Rilievi aperti', 'Open findings', 'Offene Feststellungen', 'Constats ouverts'],
            'esgApi.report.title.EFRAG_VSME' => ['Rapporto di sostenibilità – EFRAG VSME', 'Sustainability report – EFRAG VSME', 'Nachhaltigkeitsbericht – EFRAG VSME', 'Rapport de durabilité – EFRAG VSME'],
            'esgApi.report.title.EU_CSRD_ESRS' => ['Rendicontazione di sostenibilità – UE CSRD / ESRS', 'Sustainability statement – EU CSRD / ESRS', 'Nachhaltigkeitserklärung – EU CSRD / ESRS', 'Déclaration de durabilité – UE CSRD / ESRS'],
            'esgApi.report.title.CH_CO_964a_TCFD' => ['Rapporto su questioni non finanziarie e climatiche – Art. 964a–964c CO (TCFD)', 'Report on non-financial and climate matters – Art. 964a–964c CO (TCFD)', 'Bericht über nichtfinanzielle Belange und Klimabelange – Art. 964a–964c OR (TCFD)', 'Rapport sur les questions non financières et climatiques – Art. 964a–964c CO (TCFD)'],
            'esgApi.report.subtitle' => ['Esercizio {year}', 'Financial year {year}', 'Geschäftsjahr {year}', 'Exercice {year}'],
            'esgApi.report.company' => ['Società', 'Company', 'Gesellschaft', 'Société'],
            'esgApi.report.period' => ['Periodo di rendicontazione', 'Reporting period', 'Berichtszeitraum', 'Période de reporting'],
            'esgApi.report.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'esgApi.report.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'esgApi.report.generated_at' => ['Generato il', 'Generated on', 'Erzeugt am', 'Généré le'],
            'esgApi.report.section.summary' => ['1. Emissioni GHG per scope (tCO2e)', '1. GHG emissions by scope (tCO2e)', '1. THG-Emissionen nach Scope (tCO2e)', '1. Émissions GES par scope (tCO2e)'],
            'esgApi.report.section.categories' => ['2. Emissioni per categoria GHG', '2. Emissions by GHG category', '2. Emissionen nach THG-Kategorie', '2. Émissions par catégorie GES'],
            'esgApi.report.section.disclosures' => ['3. Informativa secondo lo standard', '3. Disclosures under the standard', '3. Angaben gemäss Standard', '3. Informations selon la norme'],
            'esgApi.report.section.audit' => ['4. Appendice di audit', '4. Audit appendix', '4. Prüfungsanhang', '4. Annexe d’audit'],
            'esgApi.report.col.scope' => ['Scope', 'Scope', 'Scope', 'Scope'],
            'esgApi.report.col.tco2e' => ['tCO2e', 'tCO2e', 'tCO2e', 'tCO2e'],
            'esgApi.report.col.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'esgApi.report.col.share' => ['Quota', 'Share', 'Anteil', 'Part'],
            'esgApi.report.col.records' => ['Registrazioni', 'Records', 'Einträge', 'Enregistrements'],
            'esgApi.report.col.metric' => ['Indicatore', 'Metric', 'Kennzahl', 'Indicateur'],
            'esgApi.report.col.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'esgApi.report.col.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'esgApi.report.col.factor' => ['Fattore di emissione', 'Emission factor', 'Emissionsfaktor', 'Facteur d’émission'],
            'esgApi.report.col.version' => ['Versione', 'Version', 'Version', 'Version'],
            'esgApi.report.col.source' => ['Fonte', 'Source', 'Quelle', 'Source'],
            'esgApi.report.location_based' => ['location-based', 'location-based', 'standortbasiert', 'location-based'],
            'esgApi.report.market_based' => ['market-based', 'market-based', 'marktbasiert', 'market-based'],
            'esgApi.report.total' => ['Totale', 'Total', 'Total', 'Total'],
            'esgApi.report.scope2_note' => ['Il totale usa lo Scope 2 location-based; lo Scope 2 market-based è riportato a parte (GHG Protocol, doppia rendicontazione).', 'The total uses location-based Scope 2; market-based Scope 2 is reported separately (GHG Protocol dual reporting).', 'Das Total verwendet Scope 2 standortbasiert; Scope 2 marktbasiert wird separat ausgewiesen (GHG-Protokoll, duale Berichterstattung).', 'Le total utilise le Scope 2 location-based ; le Scope 2 market-based est présenté séparément (GHG Protocol, double reporting).'],
            'esgApi.report.coverage_note' => ['Sono riportati gli indicatori che l’ERP rileva; quelli non disponibili sono indicati come tali, non come zero.', 'The metrics the ERP holds are reported; unavailable ones are shown as such, not as zero.', 'Ausgewiesen werden die im ERP vorhandenen Kennzahlen; nicht verfügbare werden als solche angezeigt, nicht als null.', 'Les indicateurs détenus par l’ERP sont présentés ; ceux qui manquent sont signalés comme tels, et non comme zéro.'],
            'esgApi.report.not_available' => ['Non disponibile', 'Not available', 'Nicht verfügbar', 'Non disponible'],
            'esgApi.report.audit_intro' => ['{verified} voci di emissione su {records} sono verificate dall’audit. Fattori di emissione utilizzati:', '{verified} of {records} emission entries are audit-verified. Emission factors used:', '{verified} von {records} Emissionseinträgen sind auditverifiziert. Verwendete Emissionsfaktoren:', '{verified} écritures d’émission sur {records} sont vérifiées par l’audit. Facteurs d’émission utilisés :'],
            'esgApi.report.checksum_note' => ['Il checksum SHA-256 del file è registrato nell’archivio dei report e ne permette la verifica.', 'The SHA-256 checksum of the file is recorded in the report archive and allows its verification.', 'Die SHA-256-Prüfsumme der Datei ist im Berichtsarchiv hinterlegt und ermöglicht ihre Überprüfung.', 'La somme de contrôle SHA-256 du fichier est enregistrée dans l’archive des rapports et permet de le vérifier.'],
            'esgApi.report.signature.preparer' => ['Redatto da', 'Prepared by', 'Erstellt von', 'Établi par'],
            'esgApi.report.signature.approver' => ['Approvato da', 'Approved by', 'Genehmigt von', 'Approuvé par'],
        ];

        foreach ($ghg as $code => $texts) {
            $rows['esgApi.ghg.'.$code] = $texts;
        }

        return $rows;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function apiDisclosures(): array
    {
        return [
            'esgApi.dp.vsme.B3' => ['Energia ed emissioni di gas serra', 'Energy and greenhouse gas emissions', 'Energie und Treibhausgasemissionen', 'Énergie et émissions de gaz à effet de serre'],
            'esgApi.dp.vsme.B8' => ['Caratteristiche della forza lavoro', 'Workforce – general characteristics', 'Belegschaft – allgemeine Merkmale', 'Effectifs – caractéristiques générales'],
            'esgApi.dp.vsme.B9' => ['Forza lavoro – salute e sicurezza', 'Workforce – health and safety', 'Belegschaft – Gesundheit und Sicherheit', 'Effectifs – santé et sécurité'],
            'esgApi.dp.vsme.B10' => ['Forza lavoro – retribuzione e formazione', 'Workforce – remuneration and training', 'Belegschaft – Vergütung und Weiterbildung', 'Effectifs – rémunération et formation'],
            'esgApi.dp.vsme.B11' => ['Condanne e sanzioni per corruzione', 'Convictions and fines for corruption', 'Verurteilungen und Strafen wegen Korruption', 'Condamnations et amendes pour corruption'],
            'esgApi.dp.vsme.C2' => ['Strategia: obiettivi di riduzione', 'Strategy: reduction targets', 'Strategie: Reduktionsziele', 'Stratégie : objectifs de réduction'],
            'esgApi.dp.vsme.C3' => ['Obiettivi di riduzione GHG e transizione climatica', 'GHG reduction targets and climate transition', 'THG-Reduktionsziele und Klimawandel-Übergang', 'Objectifs de réduction des GES et transition climatique'],
            'esgApi.dp.vsme.C5' => ['Forza lavoro – ulteriori caratteristiche', 'Workforce – additional characteristics', 'Belegschaft – weitere Merkmale', 'Effectifs – caractéristiques supplémentaires'],
            'esgApi.dp.vsme.C9' => ['Rapporto di genere negli organi di governo', 'Gender ratio in governance bodies', 'Geschlechterverhältnis in den Leitungsorganen', 'Ratio de genre dans les organes de gouvernance'],
            'esgApi.dp.esrs.E1-4' => ['ESRS E1-4 Obiettivi legati al cambiamento climatico', 'ESRS E1-4 Climate change targets', 'ESRS E1-4 Klimaziele', 'ESRS E1-4 Objectifs climatiques'],
            'esgApi.dp.esrs.E1-6' => ['ESRS E1-6 Emissioni lorde di GHG Scope 1, 2, 3 e totali', 'ESRS E1-6 Gross Scopes 1, 2, 3 and total GHG emissions', 'ESRS E1-6 Brutto-THG-Emissionen Scope 1, 2, 3 und gesamt', 'ESRS E1-6 Émissions brutes de GES Scopes 1, 2, 3 et totales'],
            'esgApi.dp.esrs.S1-6' => ['ESRS S1-6 Caratteristiche dei dipendenti', 'ESRS S1-6 Characteristics of employees', 'ESRS S1-6 Merkmale der Beschäftigten', 'ESRS S1-6 Caractéristiques des salariés'],
            'esgApi.dp.esrs.S1-9' => ['ESRS S1-9 Metriche sulla diversità', 'ESRS S1-9 Diversity metrics', 'ESRS S1-9 Diversitätskennzahlen', 'ESRS S1-9 Indicateurs de diversité'],
            'esgApi.dp.esrs.S1-13' => ['ESRS S1-13 Formazione e sviluppo delle competenze', 'ESRS S1-13 Training and skills development', 'ESRS S1-13 Aus- und Weiterbildung', 'ESRS S1-13 Formation et développement des compétences'],
            'esgApi.dp.esrs.S1-14' => ['ESRS S1-14 Salute e sicurezza', 'ESRS S1-14 Health and safety', 'ESRS S1-14 Gesundheit und Sicherheit', 'ESRS S1-14 Santé et sécurité'],
            'esgApi.dp.esrs.S1-16' => ['ESRS S1-16 Metriche retributive (divario di genere)', 'ESRS S1-16 Remuneration metrics (gender pay gap)', 'ESRS S1-16 Vergütungskennzahlen (Lohnlücke)', 'ESRS S1-16 Indicateurs de rémunération (écart entre femmes et hommes)'],
            'esgApi.dp.esrs.G1-1' => ['ESRS G1-1 Cultura d’impresa e controlli di conformità', 'ESRS G1-1 Corporate culture and compliance controls', 'ESRS G1-1 Unternehmenskultur und Compliance-Kontrollen', 'ESRS G1-1 Culture d’entreprise et contrôles de conformité'],
            'esgApi.dp.esrs.G1-3' => ['ESRS G1-3 Prevenzione della corruzione e segnalazioni', 'ESRS G1-3 Anti-corruption and reporting channels', 'ESRS G1-3 Korruptionsprävention und Meldekanäle', 'ESRS G1-3 Prévention de la corruption et canaux de signalement'],
            'esgApi.dp.ch.GOV' => ['Governance', 'Governance', 'Governance', 'Gouvernance'],
            'esgApi.dp.ch.STR' => ['Strategia e obiettivi di riduzione', 'Strategy and reduction targets', 'Strategie und Reduktionsziele', 'Stratégie et objectifs de réduction'],
            'esgApi.dp.ch.RSK' => ['Gestione del rischio e qualità dei dati', 'Risk management and data quality', 'Risikomanagement und Datenqualität', 'Gestion des risques et qualité des données'],
            'esgApi.dp.ch.MET' => ['Metriche e obiettivi', 'Metrics and targets', 'Kennzahlen und Ziele', 'Indicateurs et objectifs'],
            'esgApi.metric.scope1_tco2e' => ['Emissioni lorde Scope 1', 'Gross Scope 1 emissions', 'Brutto-Emissionen Scope 1', 'Émissions brutes Scope 1'],
            'esgApi.metric.scope2_location_tco2e' => ['Emissioni lorde Scope 2 (location-based)', 'Gross Scope 2 emissions (location-based)', 'Brutto-Emissionen Scope 2 (standortbasiert)', 'Émissions brutes Scope 2 (location-based)'],
            'esgApi.metric.scope2_market_tco2e' => ['Emissioni lorde Scope 2 (market-based)', 'Gross Scope 2 emissions (market-based)', 'Brutto-Emissionen Scope 2 (marktbasiert)', 'Émissions brutes Scope 2 (market-based)'],
            'esgApi.metric.scope3_tco2e' => ['Emissioni lorde Scope 3', 'Gross Scope 3 emissions', 'Brutto-Emissionen Scope 3', 'Émissions brutes Scope 3'],
            'esgApi.metric.total_tco2e' => ['Emissioni GHG totali', 'Total GHG emissions', 'THG-Emissionen gesamt', 'Émissions de GES totales'],
            'esgApi.metric.intensity_per_million_revenue' => ['Intensità di GHG per milione di ricavi netti', 'GHG intensity per million of net revenue', 'THG-Intensität pro Million Nettoumsatz', 'Intensité de GES par million de chiffre d’affaires net'],
            'esgApi.metric.intensity_per_fte' => ['Intensità di GHG per FTE', 'GHG intensity per FTE', 'THG-Intensität pro FTE', 'Intensité de GES par ETP'],
            'esgApi.metric.verified_share_percent' => ['Quota di dati verificati dall’audit', 'Share of audit-verified data', 'Anteil auditverifizierter Daten', 'Part des données vérifiées par l’audit'],
            'esgApi.metric.estimated_share_percent' => ['Quota di dati stimati', 'Share of estimated data', 'Anteil geschätzter Daten', 'Part des données estimées'],
            'esgApi.metric.reduction_targets' => ['Obiettivi di riduzione delle emissioni', 'Emission reduction targets', 'Emissionsreduktionsziele', 'Objectifs de réduction des émissions'],
            'esgApi.metric.headcount' => ['Organico (persone)', 'Headcount', 'Mitarbeitende (Köpfe)', 'Effectif (personnes)'],
            'esgApi.metric.fte' => ['Equivalenti a tempo pieno (FTE)', 'Full-time equivalents (FTE)', 'Vollzeitäquivalente (FTE)', 'Équivalents temps plein (ETP)'],
            'esgApi.metric.female_share_percent' => ['Quota di donne', 'Share of women', 'Frauenanteil', 'Part de femmes'],
            'esgApi.metric.male_share_percent' => ['Quota di uomini', 'Share of men', 'Männeranteil', 'Part d’hommes'],
            'esgApi.metric.gender_pay_gap_unadjusted' => ['Divario retributivo di genere', 'Gender pay gap', 'Geschlechtsspezifische Lohnlücke', 'Écart de rémunération entre femmes et hommes'],
            'esgApi.metric.gender_pay_gap_adjusted' => ['Divario retributivo corretto', 'Adjusted gender pay gap', 'Bereinigte Lohnlücke', 'Écart de rémunération ajusté'],
            'esgApi.metric.turnover_rate' => ['Tasso di turnover', 'Employee turnover rate', 'Fluktuationsrate', 'Taux de rotation du personnel'],
            'esgApi.metric.training_hours_per_employee' => ['Ore di formazione per dipendente', 'Training hours per employee', 'Weiterbildungsstunden pro Mitarbeitenden', 'Heures de formation par employé'],
            'esgApi.metric.ltifr' => ['Indice di frequenza infortuni (LTIFR)', 'Injury frequency rate (LTIFR)', 'Unfallhäufigkeitsrate (LTIFR)', 'Taux de fréquence des accidents (LTIFR)'],
            'esgApi.metric.severity_rate' => ['Indice di gravità infortuni', 'Injury severity rate', 'Unfallschweregrad-Rate', 'Taux de gravité des accidents'],
            'esgApi.metric.recordable_injuries' => ['Infortuni registrabili', 'Recordable injuries', 'Meldepflichtige Unfälle', 'Accidents à déclarer'],
            'esgApi.metric.model_231_score' => ['Conformità Modello 231 / sistema di controllo interno', 'Model 231 / internal control system compliance', 'Konformität Modell 231 / internes Kontrollsystem', 'Conformité Modèle 231 / système de contrôle interne'],
            'esgApi.metric.whistleblowing_status' => ['Stato della verifica del canale whistleblowing', 'Whistleblowing channel review status', 'Status der Prüfung des Whistleblowing-Kanals', 'Statut de la revue du canal d’alerte'],
            'esgApi.metric.board_female_percent' => ['Diversità di genere nell’organo di governo (% donne)', 'Gender diversity of the governance body (% women)', 'Geschlechterdiversität im Leitungsorgan (% Frauen)', 'Diversité de genre de l’organe de gouvernance (% de femmes)'],
            'esgApi.unit.tco2e' => ['tCO2e', 'tCO2e', 'tCO2e', 'tCO2e'],
            'esgApi.unit.tco2e_per_million' => ['tCO2e / milione', 'tCO2e / million', 'tCO2e / Million', 'tCO2e / million'],
            'esgApi.unit.tco2e_per_fte' => ['tCO2e / FTE', 'tCO2e / FTE', 'tCO2e / FTE', 'tCO2e / ETP'],
            'esgApi.unit.percent' => ['%', '%', '%', '%'],
            'esgApi.unit.number' => ['n.', 'no.', 'Anz.', 'nb'],
            'esgApi.unit.hours' => ['ore', 'hours', 'Stunden', 'heures'],
            'esgApi.unit.rate' => ['per milione di ore', 'per million hours', 'pro Million Stunden', 'par million d’heures'],
            'esgApi.unit.text' => ['testo', 'text', 'Text', 'texte'],
        ];
    }
}
