<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the Angular screens of the packaging, returnable container and environmental contribution module (Mod 151, issue 397): navigation and page
 * titles, the product packaging tab, the partner environmental profile, the packaging panels of the delivery note and the invoice, the returnable packaging
 * dashboard with the partner statement and the reconciliation, the periodic declarations, the tariff tables and the container master.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (SDI, CONAI, SWICO, SENS, INOBAT, VetroSwiss, vRG, TAR, EPAL, LIVA, AFC, IVA) stay untranslated. Placeholders are written {name}.
 * The enumeration labels (PKG.V.*), the tariff code labels (PKG.TARIFF.*), the API messages (PKG.MSG.*) and errors (PKG.ERR.*) are in
 * PackagingComplianceTranslations and are not repeated here.
 */
final class PackagingComplianceUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::columns(),
            self::fields(),
            self::product(),
            self::documents(),
            self::returnables(),
            self::declarations(),
            self::tariffs(),
            self::containers(),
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
            'NAV.PACKAGING' => ['Imballaggi e ambiente', 'Packaging & environment', 'Verpackung und Umwelt', 'Emballages et environnement'],
            'NAV.PACKAGING_RETURNABLES' => ['Imballaggi a rendere', 'Returnable packaging', 'Mehrwegverpackungen', 'Emballages consignés'],
            'NAV.PACKAGING_DECLARATIONS' => ['Dichiarazioni periodiche', 'Periodic declarations', 'Periodische Deklarationen', 'Déclarations périodiques'],
            'NAV.PACKAGING_TARIFFS' => ['Tabelle tariffarie', 'Tariff tables', 'Tariftabellen', 'Tableaux tarifaires'],
            'NAV.PACKAGING_CONTAINERS' => ['Anagrafica contenitori', 'Container master', 'Behälterstamm', 'Fichier des contenants'],
            'PAGE_TITLE.PACKAGING_RETURNABLES' => ['Imballaggi a rendere e cauzioni', 'Returnable packaging and deposits', 'Mehrwegverpackungen und Pfand', 'Emballages consignés et consignes'],
            'PAGE_TITLE.PACKAGING_DECLARATIONS' => ['Dichiarazioni CONAI e vRG', 'CONAI and vRG declarations', 'CONAI- und vRG-Deklarationen', 'Déclarations CONAI et vRG'],
            'PAGE_TITLE.PACKAGING_TARIFFS' => ['Tabelle tariffarie dei contributi ambientali', 'Environmental contribution tariff tables', 'Tariftabellen der Umweltbeiträge', 'Tableaux tarifaires des contributions environnementales'],
            'PAGE_TITLE.PACKAGING_CONTAINERS' => ['Anagrafica dei contenitori a rendere', 'Returnable container master', 'Stammdaten der Mehrwegbehälter', 'Fichier des contenants consignés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'PKG.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'PKG.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PKG.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'PKG.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'PKG.UI.delete_confirm' => ['Eliminare questa riga? L\'operazione non si può annullare.', 'Delete this row? This cannot be undone.', 'Diese Zeile löschen? Dies kann nicht rückgängig gemacht werden.', 'Supprimer cette ligne ? Cette opération est irréversible.'],
            'PKG.UI.deleted' => ['Riga eliminata.', 'Row deleted.', 'Zeile gelöscht.', 'Ligne supprimée.'],
            'PKG.UI.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'PKG.UI.save_error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
            'PKG.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'PKG.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'PKG.UI.reset_filters' => ['Azzera i filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'PKG.UI.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'PKG.UI.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'PKG.UI.global_badge' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'PKG.UI.from' => ['Dal', 'From', 'Von', 'Du'],
            'PKG.UI.to' => ['Al', 'To', 'Bis', 'Au'],
            'PKG.UI.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'PKG.UI.total_gross' => ['Contributo lordo', 'Gross contribution', 'Bruttobeitrag', 'Contribution brute'],
            'PKG.UI.total_exempt' => ['Esente', 'Exempt', 'Befreit', 'Exonéré'],
            'PKG.UI.total_net' => ['Contributo netto', 'Net contribution', 'Nettobeitrag', 'Contribution nette'],
            'PKG.UI.total_amount' => ['Importo dovuto', 'Amount due', 'Geschuldeter Betrag', 'Montant dû'],
            'PKG.UI.total_weight_kg' => ['Peso totale (kg)', 'Total weight (kg)', 'Gesamtgewicht (kg)', 'Poids total (kg)'],
            'PKG.UI.total_units' => ['Unità', 'Units', 'Einheiten', 'Unités'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'PKG.UI.col_level' => ['Livello', 'Level', 'Stufe', 'Niveau'],
            'PKG.UI.col_packages' => ['Imballi', 'Packages', 'Verpackungen', 'Emballages'],
            'PKG.UI.col_weight_kg' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'PKG.UI.col_weight_tons' => ['Peso (t)', 'Weight (t)', 'Gewicht (t)', 'Poids (t)'],
            'PKG.UI.col_scheme' => ['Schema', 'Scheme', 'System', 'Système'],
            'PKG.UI.col_tariff_code' => ['Codice tariffa', 'Tariff code', 'Tarifcode', 'Code tarifaire'],
            'PKG.UI.col_gross' => ['Lordo', 'Gross', 'Brutto', 'Brut'],
            'PKG.UI.col_exempt' => ['Esente', 'Exempt', 'Befreit', 'Exonéré'],
            'PKG.UI.col_net' => ['Netto', 'Net', 'Netto', 'Net'],
            'PKG.UI.col_gross_total' => ['Totale lordo', 'Gross total', 'Bruttototal', 'Total brut'],
            'PKG.UI.col_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'PKG.UI.col_unit_price' => ['Prezzo unitario', 'Unit price', 'Einzelpreis', 'Prix unitaire'],
            'PKG.UI.col_line_total' => ['Totale riga', 'Line total', 'Zeilentotal', 'Total de la ligne'],
            'PKG.UI.col_vat_nature' => ['Natura IVA', 'VAT nature', 'MWST-Natur', 'Nature TVA'],
            'PKG.UI.col_regime' => ['Regime', 'Regime', 'Regime', 'Régime'],
            'PKG.UI.col_delivered' => ['Consegnati', 'Delivered', 'Geliefert', 'Livrés'],
            'PKG.UI.col_returned' => ['Resi', 'Returned', 'Zurückgegeben', 'Retournés'],
            'PKG.UI.col_billed' => ['Fatturati', 'Billed', 'Verrechnet', 'Facturés'],
            'PKG.UI.col_open' => ['Aperti', 'Open', 'Offen', 'Ouverts'],
            'PKG.UI.col_open_balance' => ['Saldo aperto', 'Open balance', 'Offener Saldo', 'Solde ouvert'],
            'PKG.UI.col_deposit_held' => ['Cauzione trattenuta (IVA esclusa)', 'Deposit value held (VAT excluded)', 'Gehaltenes Pfand (exkl. MWST)', 'Consigne détenue (hors TVA)'],
            'PKG.UI.col_overdue_qty' => ['Scaduti', 'Overdue', 'Überfällig', 'En retard'],
            'PKG.UI.col_oldest_due' => ['Scadenza più vecchia', 'Oldest due date', 'Ältester Fälligkeitstermin', 'Échéance la plus ancienne'],
            'PKG.UI.col_due_date' => ['Reso entro il', 'Return due', 'Rückgabe bis', 'Retour avant le'],
            'PKG.UI.col_billing' => ['Fatturazione', 'Billing', 'Verrechnung', 'Facturation'],
            'PKG.UI.col_invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'PKG.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'PKG.UI.col_contribution' => ['Contributo', 'Contribution', 'Beitrag', 'Contribution'],
            'PKG.UI.col_exempt_weight' => ['Peso esente (kg)', 'Exempt weight (kg)', 'Befreites Gewicht (kg)', 'Poids exonéré (kg)'],
            'PKG.UI.col_net_weight' => ['Peso netto (kg)', 'Net weight (kg)', 'Nettogewicht (kg)', 'Poids net (kg)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'PKG.UI.f_material' => ['Materiale', 'Material', 'Material', 'Matériau'],
            'PKG.UI.f_units_per_package' => ['Unità per imballo', 'Units per package', 'Einheiten pro Verpackung', 'Unités par emballage'],
            'PKG.UI.f_unit_weight_kg' => ['Peso unitario (kg)', 'Unit weight (kg)', 'Stückgewicht (kg)', 'Poids unitaire (kg)'],
            'PKG.UI.f_returnable_container' => ['Contenitore a rendere', 'Returnable container', 'Mehrwegbehälter', 'Contenant consigné'],
            'PKG.UI.f_conai_paid_upstream' => ['CONAI assolto a monte', 'CONAI paid upstream', 'CONAI vorgelagert entrichtet', 'CONAI acquittée en amont'],
            'PKG.UI.f_swico_sens_code' => ['Codice tariffa SWICO / SENS', 'SWICO / SENS tariff code', 'SWICO-/SENS-Tarifcode', 'Code tarifaire SWICO / SENS'],
            'PKG.UI.f_inobat_category' => ['Categoria batterie INOBAT', 'INOBAT battery category', 'INOBAT-Batteriekategorie', 'Catégorie de batteries INOBAT'],
            'PKG.UI.f_vetroswiss_code' => ['Codice VetroSwiss / PRS', 'VetroSwiss / PRS code', 'VetroSwiss-/PRS-Code', 'Code VetroSwiss / PRS'],
            'PKG.UI.f_battery_weight_kg' => ['Peso batteria (kg)', 'Battery weight (kg)', 'Batteriegewicht (kg)', 'Poids de la batterie (kg)'],
            'PKG.UI.f_units_subject_to_vrg' => ['Unità soggette a vRG', 'Units subject to vRG', 'Der vRG unterliegende Einheiten', 'Unités soumises à la vRG'],
            'PKG.UI.f_conai_status' => ['Stato CONAI', 'CONAI status', 'CONAI-Status', 'Statut CONAI'],
            'PKG.UI.f_display_mode' => ['Esposizione in fattura', 'Display on documents', 'Darstellung auf Belegen', 'Affichage sur les documents'],
            'PKG.UI.f_plafond' => ['Plafond di esenzione (%)', 'Exemption plafond (%)', 'Befreiungsplafond (%)', 'Plafond d\'exonération (%)'],
            'PKG.UI.f_protocol' => ['Protocollo di riferimento', 'Protocol reference', 'Protokollreferenz', 'Référence du protocole'],
            'PKG.UI.f_valid_until' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu\'au'],
            'PKG.UI.f_partner' => ['Partner', 'Partner', 'Partner', 'Partenaire'],
            'PKG.UI.f_partner_role' => ['Ruolo del partner', 'Partner role', 'Partnerrolle', 'Rôle du partenaire'],
            'PKG.UI.f_partner_search' => ['Cerca partner', 'Search partner', 'Partner suchen', 'Rechercher un partenaire'],
            'PKG.UI.f_container' => ['Contenitore', 'Container', 'Behälter', 'Contenant'],
            'PKG.UI.f_container_kind' => ['Tipo di contenitore', 'Container kind', 'Behälterart', 'Type de contenant'],
            'PKG.UI.f_movement_type' => ['Tipo di movimento', 'Movement type', 'Bewegungsart', 'Type de mouvement'],
            'PKG.UI.f_quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'PKG.UI.f_document_date' => ['Data documento', 'Document date', 'Belegdatum', 'Date du document'],
            'PKG.UI.f_notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'PKG.UI.f_overdue_only' => ['Solo scaduti', 'Overdue only', 'Nur überfällige', 'En retard uniquement'],
            'PKG.UI.f_country' => ['Paese', 'Country', 'Land', 'Pays'],
            'PKG.UI.f_scheme' => ['Schema', 'Scheme', 'System', 'Système'],
            'PKG.UI.f_form' => ['Modulo', 'Form', 'Formular', 'Formulaire'],
            'PKG.UI.f_period_type' => ['Tipo di periodo', 'Period type', 'Periodentyp', 'Type de période'],
            'PKG.UI.f_period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'PKG.UI.f_year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'PKG.UI.f_search' => ['Cerca', 'Search', 'Suche', 'Recherche'],
            'PKG.UI.f_valid_on' => ['Valida alla data', 'Valid on', 'Gültig am', 'Valable le'],
            'PKG.UI.f_valid_from' => ['Valida dal', 'Valid from', 'Gültig ab', 'Valable à partir du'],
            'PKG.UI.f_valid_to' => ['Valida fino al', 'Valid to', 'Gültig bis', 'Valable jusqu\'au'],
            'PKG.UI.f_basis' => ['Base di calcolo', 'Calculation basis', 'Berechnungsbasis', 'Base de calcul'],
            'PKG.UI.f_rate_per_ton' => ['Aliquota per tonnellata', 'Rate per ton', 'Satz pro Tonne', 'Taux par tonne'],
            'PKG.UI.f_rate_per_kg' => ['Aliquota per kg', 'Rate per kg', 'Satz pro kg', 'Taux par kg'],
            'PKG.UI.f_rate_per_unit' => ['Aliquota per unità', 'Rate per unit', 'Satz pro Einheit', 'Taux par unité'],
            'PKG.UI.f_currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'PKG.UI.f_custom_label' => ['Descrizione personalizzata', 'Custom label', 'Eigene Bezeichnung', 'Libellé personnalisé'],
            'PKG.UI.f_code' => ['Codice', 'Code', 'Code', 'Code'],
            'PKG.UI.f_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'PKG.UI.f_billable_product' => ['Articolo fatturabile', 'Billable product', 'Verrechenbarer Artikel', 'Article facturable'],
            'PKG.UI.f_deposit_value' => ['Valore cauzionale unitario', 'Deposit value per unit', 'Pfandwert pro Einheit', 'Valeur de consigne unitaire'],
            'PKG.UI.f_max_return_days' => ['Giorni massimi per il reso', 'Maximum days to return', 'Maximale Rückgabefrist (Tage)', 'Délai maximal de retour (jours)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function product(): array
    {
        return [
            'PKG.UI.product_tab_title' => ['Pesi ambientali e imballaggi', 'Environmental & packaging weights', 'Umwelt- und Verpackungsgewichte', 'Poids environnementaux et emballages'],
            'PKG.UI.spec_hint' => [
                'Indica per ogni livello di imballaggio (primario, secondario, terziario) il materiale, le unità contenute e il peso unitario: servono per il contributo CONAI e per la vRG svizzera.',
                'For each packaging level (primary, secondary, tertiary) enter the material, the units it holds and the unit weight: they drive the CONAI contribution and the Swiss vRG.',
                'Erfassen Sie pro Verpackungsstufe (primär, sekundär, tertiär) das Material, die enthaltenen Einheiten und das Stückgewicht: Sie bestimmen den CONAI-Beitrag und die schweizerische vRG.',
                'Indiquez pour chaque niveau d\'emballage (primaire, secondaire, tertiaire) le matériau, les unités contenues et le poids unitaire : ils déterminent la contribution CONAI et la vRG suisse.',
            ],
            'PKG.UI.material_none' => ['Livello non usato', 'Level not used', 'Stufe nicht verwendet', 'Niveau non utilisé'],
            'PKG.UI.container_none' => ['Nessun contenitore a rendere', 'No returnable container', 'Kein Mehrwegbehälter', 'Aucun contenant consigné'],
            'PKG.UI.swiss_title' => ['Dati svizzeri (vRG)', 'Swiss data (vRG)', 'Schweizer Angaben (vRG)', 'Données suisses (vRG)'],
            'PKG.UI.swiss_required_badge' => ['Obbligatori', 'Required', 'Obligatorisch', 'Obligatoires'],
            'PKG.UI.swiss_missing' => [
                'Manca il codice SWICO / SENS, INOBAT o VetroSwiss: senza codice la vRG non viene calcolata.',
                'The SWICO / SENS, INOBAT or VetroSwiss code is missing: without a code the vRG is not calculated.',
                'Der SWICO-/SENS-, INOBAT- oder VetroSwiss-Code fehlt: ohne Code wird die vRG nicht berechnet.',
                'Le code SWICO / SENS, INOBAT ou VetroSwiss manque : sans code la vRG n\'est pas calculée.',
            ],
            'PKG.UI.row_invalid' => [
                'Le unità per imballo devono essere maggiori di zero e il peso unitario non può essere negativo.',
                'The units per package must be greater than zero and the unit weight cannot be negative.',
                'Die Einheiten pro Verpackung müssen grösser als null sein und das Stückgewicht darf nicht negativ sein.',
                'Les unités par emballage doivent être supérieures à zéro et le poids unitaire ne peut pas être négatif.',
            ],
            'PKG.UI.estimate_title' => ['Stima del peso e del contributo', 'Weight and contribution estimate', 'Gewichts- und Beitragsschätzung', 'Estimation du poids et de la contribution'],
            'PKG.UI.f_estimate_quantity' => ['Quantità di prova (unità vendute)', 'Test quantity (units sold)', 'Testmenge (verkaufte Einheiten)', 'Quantité d\'essai (unités vendues)'],
            'PKG.UI.estimate_error' => ['Impossibile calcolare la stima.', 'The estimate could not be calculated.', 'Die Schätzung konnte nicht berechnet werden.', 'L\'estimation n\'a pas pu être calculée.'],
            'PKG.UI.empty_estimate' => ['Nessun livello di imballaggio configurato.', 'No packaging level configured.', 'Keine Verpackungsstufe konfiguriert.', 'Aucun niveau d\'emballage configuré.'],
            'PKG.UI.empty_contributions' => ['Nessun contributo da applicare.', 'No contribution to apply.', 'Kein Beitrag anzuwenden.', 'Aucune contribution à appliquer.'],
            'PKG.UI.partner_profile_title' => ['Profilo ambientale (CONAI)', 'Environmental profile (CONAI)', 'Umweltprofil (CONAI)', 'Profil environnemental (CONAI)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function documents(): array
    {
        return [
            'PKG.UI.ddt_title' => ['Imballaggi a rendere del DDT', 'Returnable packaging of the delivery note', 'Mehrwegverpackungen des Lieferscheins', 'Emballages consignés du bon de livraison'],
            'PKG.UI.invoice_title' => ['Imballaggi e contributi ambientali', 'Packaging and environmental contributions', 'Verpackungen und Umweltbeiträge', 'Emballages et contributions environnementales'],
            'PKG.UI.contributions_title' => ['Contributi ambientali (CONAI / vRG)', 'Environmental contributions (CONAI / vRG)', 'Umweltbeiträge (CONAI / vRG)', 'Contributions environnementales (CONAI / vRG)'],
            'PKG.UI.returnables_title' => ['Contenitori a rendere', 'Returnable containers', 'Mehrwegbehälter', 'Contenants consignés'],
            'PKG.UI.deposit_title' => ['Cauzioni (art. 15 DPR 633/72, natura N1 / art. 18 LIVA)', 'Deposits (art. 15 DPR 633/72, nature N1 / art. 18 LIVA)', 'Pfand (Art. 15 DPR 633/72, Natur N1 / Art. 18 LIVA)', 'Consignes (art. 15 DPR 633/72, nature N1 / art. 18 LIVA)'],
            'PKG.UI.deposit_total' => ['Totale cauzioni', 'Deposit total', 'Pfandtotal', 'Total des consignes'],
            'PKG.UI.empty_returnables' => ['Nessun movimento di contenitori registrato.', 'No container movement recorded.', 'Keine Behälterbewegung erfasst.', 'Aucun mouvement de contenants enregistré.'],
            'PKG.UI.empty_invoice' => ['Nessun contributo né cauzione su questa fattura.', 'No contribution or deposit on this invoice.', 'Kein Beitrag und kein Pfand auf dieser Rechnung.', 'Aucune contribution ni consigne sur cette facture.'],
            'PKG.UI.recalculate' => ['Ricalcola ambiente e imballaggi', 'Recalculate environmental & packaging', 'Umwelt und Verpackung neu berechnen', 'Recalculer environnement et emballages'],
            'PKG.UI.recalculate_confirm' => [
                'Ricalcolare i contributi ambientali e le cauzioni? Le righe generate in precedenza vengono sostituite.',
                'Recalculate the environmental contributions and deposits? The lines generated earlier are replaced.',
                'Umweltbeiträge und Pfand neu berechnen? Die zuvor erzeugten Zeilen werden ersetzt.',
                'Recalculer les contributions environnementales et les consignes ? Les lignes générées précédemment sont remplacées.',
            ],
            'PKG.UI.recalculate_locked' => [
                'Il ricalcolo è possibile solo sulle fatture in bozza.',
                'Recalculation is only possible on draft invoices.',
                'Die Neuberechnung ist nur bei Rechnungsentwürfen möglich.',
                'Le recalcul n\'est possible que sur les factures en brouillon.',
            ],
            'PKG.UI.recalculated' => ['Contributi e cauzioni ricalcolati.', 'Contributions and deposits recalculated.', 'Beiträge und Pfand neu berechnet.', 'Contributions et consignes recalculées.'],
            'PKG.UI.suggest_from_specs' => ['Suggerisci dalle specifiche', 'Suggest from packaging specs', 'Aus den Verpackungsangaben vorschlagen', 'Suggérer d\'après les spécifications'],
            'PKG.UI.suggestions_title' => ['Contenitori suggeriti dalle specifiche degli articoli', 'Containers suggested by the product packaging specs', 'Von den Artikelangaben vorgeschlagene Behälter', 'Contenants suggérés par les spécifications des articles'],
            'PKG.UI.use_suggestion' => ['Registra', 'Record', 'Erfassen', 'Enregistrer'],
            'PKG.UI.no_suggestions' => ['Le specifiche non prevedono contenitori a rendere per questo documento.', 'The specs include no returnable container for this document.', 'Die Angaben sehen für diesen Beleg keine Mehrwegbehälter vor.', 'Les spécifications ne prévoient aucun contenant consigné pour ce document.'],
            'PKG.UI.record_movement' => ['Registra movimento', 'Record movement', 'Bewegung erfassen', 'Enregistrer un mouvement'],
            'PKG.UI.movement_title' => ['Movimento di contenitori a rendere', 'Returnable container movement', 'Bewegung von Mehrwegbehältern', 'Mouvement de contenants consignés'],
            'PKG.UI.movement_recorded' => ['Movimento registrato.', 'Movement recorded.', 'Bewegung erfasst.', 'Mouvement enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function returnables(): array
    {
        return [
            'PKG.UI.returnables_page_title' => ['Imballaggi a rendere', 'Returnable packaging', 'Mehrwegverpackungen', 'Emballages consignés'],
            'PKG.UI.returnables_page_hint' => [
                'Saldo dei contenitori presso clienti, fornitori e vettori, con il valore cauzionale trattenuto e i resi scaduti.',
                'Container balance at customers, suppliers and carriers, with the deposit value held and the overdue returns.',
                'Behältersaldo bei Kunden, Lieferanten und Frachtführern mit gehaltenem Pfandwert und überfälligen Rückgaben.',
                'Solde des contenants chez les clients, fournisseurs et transporteurs, avec la valeur de consigne détenue et les retours échus.',
            ],
            'PKG.UI.carrier_transfer' => ['Consegna a un vettore', 'Transfer to a carrier', 'Übergabe an Frachtführer', 'Remise à un transporteur'],
            'PKG.UI.reconcile_all' => ['Riconcilia e fattura i contenitori scaduti', 'Reconcile & bill overdue containers', 'Überfällige Behälter abgleichen und verrechnen', 'Rapprocher et facturer les contenants échus'],
            'PKG.UI.reconcile_partner' => ['Fattura i scaduti', 'Bill overdue', 'Überfällige verrechnen', 'Facturer les échus'],
            'PKG.UI.reconcile_title' => ['Riconciliazione dei contenitori non resi', 'Reconciliation of unreturned containers', 'Abgleich nicht zurückgegebener Behälter', 'Rapprochement des contenants non retournés'],
            'PKG.UI.reconcile_confirm' => ['Riconcilia e fattura', 'Reconcile and bill', 'Abgleichen und verrechnen', 'Rapprocher et facturer'],
            'PKG.UI.reconcile_all_text' => [
                'I contenitori scaduti di tutti i partner verranno fatturati come vendita imponibile al valore cauzionale. Procedere?',
                'The overdue containers of every partner will be billed as a taxable sale at the deposit value. Proceed?',
                'Die überfälligen Behälter aller Partner werden als steuerbarer Verkauf zum Pfandwert verrechnet. Fortfahren?',
                'Les contenants échus de tous les partenaires seront facturés comme une vente imposable à la valeur de consigne. Continuer ?',
            ],
            'PKG.UI.reconcile_partner_text' => [
                'I contenitori scaduti di {partner} verranno fatturati come vendita imponibile al valore cauzionale. Procedere?',
                'The overdue containers of {partner} will be billed as a taxable sale at the deposit value. Proceed?',
                'Die überfälligen Behälter von {partner} werden als steuerbarer Verkauf zum Pfandwert verrechnet. Fortfahren?',
                'Les contenants échus de {partner} seront facturés comme une vente imposable à la valeur de consigne. Continuer ?',
            ],
            'PKG.UI.reconcile_emit' => ['Emetti subito le fatture', 'Issue the invoices right away', 'Rechnungen sofort ausstellen', 'Émettre les factures immédiatement'],
            'PKG.UI.reconcile_emit_hint' => ['Se non selezionato, le fatture restano in bozza per la verifica.', 'If left unchecked, the invoices stay in draft for review.', 'Ohne Auswahl bleiben die Rechnungen zur Prüfung im Entwurf.', 'Si la case n\'est pas cochée, les factures restent en brouillon pour vérification.'],
            'PKG.UI.reconcile_result_title' => ['Esito della riconciliazione', 'Reconciliation result', 'Ergebnis des Abgleichs', 'Résultat du rapprochement'],
            'PKG.UI.reconcile_result_summary' => [
                '{invoices} fatture generate per {partners} partner, {containers} contenitori fatturati.',
                '{invoices} invoices generated for {partners} partners, {containers} containers billed.',
                '{invoices} Rechnungen für {partners} Partner erzeugt, {containers} Behälter verrechnet.',
                '{invoices} factures générées pour {partners} partenaires, {containers} contenants facturés.',
            ],
            'PKG.UI.reconcile_nothing' => ['Nessun contenitore scaduto da fatturare.', 'No overdue container to bill.', 'Keine überfälligen Behälter zu verrechnen.', 'Aucun contenant échu à facturer.'],
            'PKG.UI.overdue_alert' => [
                '{partners} partner hanno contenitori scaduti, per un totale di {quantity} pezzi.',
                '{partners} partners hold overdue containers, {quantity} pieces in total.',
                '{partners} Partner halten überfällige Behälter, insgesamt {quantity} Stück.',
                '{partners} partenaires détiennent des contenants échus, {quantity} pièces au total.',
            ],
            'PKG.UI.total_open_qty' => ['Contenitori aperti', 'Open containers', 'Offene Behälter', 'Contenants ouverts'],
            'PKG.UI.total_deposit_held' => ['Cauzione trattenuta (IVA esclusa)', 'Deposit value held (VAT excluded)', 'Gehaltenes Pfand (exkl. MWST)', 'Consigne détenue (hors TVA)'],
            'PKG.UI.total_overdue_qty' => ['Contenitori scaduti', 'Overdue containers', 'Überfällige Behälter', 'Contenants échus'],
            'PKG.UI.total_overdue_partners' => ['Partner con scaduti', 'Partners with overdue', 'Partner mit Überfälligem', 'Partenaires en retard'],
            'PKG.UI.empty_balances' => ['Nessun saldo da mostrare.', 'No balance to show.', 'Kein Saldo anzuzeigen.', 'Aucun solde à afficher.'],
            'PKG.UI.statement' => ['Estratto', 'Statement', 'Kontoauszug', 'Relevé'],
            'PKG.UI.statement_title' => ['Estratto contenitori del partner', 'Partner container statement', 'Behälterauszug des Partners', 'Relevé des contenants du partenaire'],
            'PKG.UI.statement_balances' => ['Saldi per contenitore', 'Balances by container', 'Salden pro Behälter', 'Soldes par contenant'],
            'PKG.UI.statement_entries' => ['Movimenti', 'Movements', 'Bewegungen', 'Mouvements'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function declarations(): array
    {
        return [
            'PKG.UI.declarations_page_title' => ['Dichiarazioni periodiche', 'Periodic declarations', 'Periodische Deklarationen', 'Déclarations périodiques'],
            'PKG.UI.declarations_page_hint' => [
                'Dichiarazioni ai consorzi: moduli CONAI in Italia, rapporti SWICO, SENS, INOBAT e VetroSwiss in Svizzera.',
                'Declarations to the consortia: CONAI forms in Italy, SWICO, SENS, INOBAT and VetroSwiss reports in Switzerland.',
                'Deklarationen an die Konsortien: CONAI-Formulare in Italien, SWICO-, SENS-, INOBAT- und VetroSwiss-Berichte in der Schweiz.',
                'Déclarations aux consortiums : formulaires CONAI en Italie, rapports SWICO, SENS, INOBAT et VetroSwiss en Suisse.',
            ],
            'PKG.UI.preview_title' => ['Anteprima del periodo', 'Period preview', 'Vorschau der Periode', 'Aperçu de la période'],
            'PKG.UI.empty_preview' => ['Scegli modulo e periodo per vedere l\'anteprima.', 'Choose the form and the period to see the preview.', 'Wählen Sie Formular und Periode für die Vorschau.', 'Choisissez le formulaire et la période pour voir l\'aperçu.'],
            'PKG.UI.save_draft' => ['Salva bozza', 'Save draft', 'Entwurf speichern', 'Enregistrer le brouillon'],
            'PKG.UI.saved_declarations' => ['Dichiarazioni salvate', 'Saved declarations', 'Gespeicherte Deklarationen', 'Déclarations enregistrées'],
            'PKG.UI.empty_declarations' => ['Nessuna dichiarazione salvata.', 'No saved declaration.', 'Keine gespeicherte Deklaration.', 'Aucune déclaration enregistrée.'],
            'PKG.UI.finalize' => ['Finalizza', 'Finalize', 'Abschliessen', 'Finaliser'],
            'PKG.UI.finalize_confirm' => ['Finalizzare la dichiarazione? Dopo la finalizzazione non si può più modificare.', 'Finalize the declaration? It can no longer be changed afterwards.', 'Die Deklaration abschliessen? Danach kann sie nicht mehr geändert werden.', 'Finaliser la déclaration ? Elle ne pourra plus être modifiée.'],
            'PKG.UI.finalized' => ['Dichiarazione finalizzata.', 'Declaration finalized.', 'Deklaration abgeschlossen.', 'Déclaration finalisée.'],
            'PKG.UI.period_quarter' => ['Trimestre {n}', 'Quarter {n}', 'Quartal {n}', 'Trimestre {n}'],
            'PKG.UI.period_half' => ['Semestre {n}', 'Half-year {n}', 'Halbjahr {n}', 'Semestre {n}'],
            'PKG.UI.export_csv' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'PKG.UI.export_pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'PKG.UI.export_xml' => ['XML', 'XML', 'XML', 'XML'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tariffs(): array
    {
        return [
            'PKG.UI.tariffs_page_title' => ['Tabelle tariffarie', 'Tariff tables', 'Tariftabellen', 'Tableaux tarifaires'],
            'PKG.UI.tariffs_page_hint' => [
                'Le tariffe di riferimento della piattaforma sono in sola lettura: verificale sulle circolari del consorzio in vigore. Le tariffe dell\'azienda si possono modificare.',
                'The reference tariffs of the platform are read only: check them against the consortium circulars in force. The company tariffs can be edited.',
                'Die Referenztarife der Plattform sind schreibgeschützt: Prüfen Sie sie anhand der geltenden Rundschreiben des Konsortiums. Die Tarife des Unternehmens können bearbeitet werden.',
                'Les tarifs de référence de la plateforme sont en lecture seule : vérifiez-les d\'après les circulaires du consortium en vigueur. Les tarifs de l\'entreprise sont modifiables.',
            ],
            'PKG.UI.new_tariff' => ['Nuova tariffa', 'New tariff', 'Neuer Tarif', 'Nouveau tarif'],
            'PKG.UI.edit_tariff' => ['Modifica tariffa', 'Edit tariff', 'Tarif bearbeiten', 'Modifier le tarif'],
            'PKG.UI.empty_tariffs' => ['Nessuna tariffa trovata.', 'No tariff found.', 'Kein Tarif gefunden.', 'Aucun tarif trouvé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function containers(): array
    {
        return [
            'PKG.UI.containers_page_title' => ['Contenitori a rendere', 'Returnable containers', 'Mehrwegbehälter', 'Contenants consignés'],
            'PKG.UI.containers_page_hint' => [
                'Anagrafica di bancali EPAL, fusti, casse e cisterne con valore cauzionale, articolo da fatturare e tempo massimo di reso.',
                'Master data of EPAL pallets, kegs, crates and drums with the deposit value, the product to bill and the maximum return time.',
                'Stammdaten der EPAL-Paletten, Fässer, Harassen und Gebinde mit Pfandwert, zu verrechnendem Artikel und maximaler Rückgabefrist.',
                'Données de base des palettes EPAL, fûts, caisses et bidons avec la valeur de consigne, l\'article à facturer et le délai maximal de retour.',
            ],
            'PKG.UI.new_container' => ['Nuovo contenitore', 'New container', 'Neuer Behälter', 'Nouveau contenant'],
            'PKG.UI.edit_container' => ['Modifica contenitore', 'Edit container', 'Behälter bearbeiten', 'Modifier le contenant'],
            'PKG.UI.empty_containers' => ['Nessun contenitore definito.', 'No container defined.', 'Kein Behälter definiert.', 'Aucun contenant défini.'],
        ];
    }
}
