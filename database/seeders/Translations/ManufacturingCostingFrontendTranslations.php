<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the manufacturing costing module (Mod 067): navigation and page titles, the standard cost rollup explorer with its cost tree, the
 * production order cost sheet (planned against actual per bucket, WIP ledger, variance decomposition, co / by-product allocation, order settlement),
 * the statutory WIP valuation schedule and the production variance analysis (KPI cards, Pareto chart, waterfall).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * The Swiss terms (Herstellkosten, Kalkulation, Abweichung, Fremdbearbeitung) are the de-CH wording; legal and technical acronyms (OIC 13, TUIR, CO,
 * FER 17, WIP, BOM, CSV, PDF) stay untranslated. Placeholders are written {name}.
 */
final class ManufacturingCostingFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::enumerations(),
            self::charts(),
            self::rollup(),
            self::orders(),
            self::sheet(),
            self::ledgerAndAllocation(),
            self::settlement(),
            self::wip(),
            self::varianceAnalysis(),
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
            'NAV.MANUFACTURING_COSTING' => ['Costing di produzione', 'Manufacturing costing', 'Produktionskalkulation', 'Calcul des coûts de production'],
            'PAGE_TITLE.MANUFACTURING_COSTING' => ['Costing di produzione: costo standard, scheda costi dell’ordine, WIP e scostamenti', 'Manufacturing costing: standard cost, order cost sheet, WIP and variances', 'Produktionskalkulation: Standardkosten, Auftragskalkulation, WIP und Abweichungen', 'Calcul des coûts de production : coût standard, fiche de coûts de l’ordre, WIP et écarts'],
            'manufacturing.costing.nav.rollup' => ['Rollup costo standard', 'Standard cost rollup', 'Standardkosten-Rollup', 'Cumul du coût standard'],
            'manufacturing.costing.nav.orders' => ['Costi per ordine', 'Order costs', 'Auftragskosten', 'Coûts par ordre'],
            'manufacturing.costing.nav.sheet' => ['Scheda costi ordine', 'Order cost sheet', 'Auftragskalkulation', 'Fiche de coûts de l’ordre'],
            'manufacturing.costing.nav.wip' => ['Valutazione WIP', 'WIP valuation', 'WIP-Bewertung', 'Évaluation du WIP'],
            'manufacturing.costing.nav.variance' => ['Analisi scostamenti', 'Variance analysis', 'Abweichungsanalyse', 'Analyse des écarts'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'manufacturing.costing.error.generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
            'manufacturing.costing.error.circular_path' => ['BOM circolare, percorso degli articoli', 'Circular BOM, item path', 'Zirkuläre BOM, Artikelpfad', 'BOM circulaire, chemin des articles'],
            'manufacturing.costing.message.rolled_up' => ['Rollup del costo standard completato.', 'Standard cost rollup completed.', 'Standardkosten-Rollup abgeschlossen.', 'Cumul du coût standard terminé.'],
            'manufacturing.costing.message.frozen' => ['Versione congelata e attivata.', 'Version frozen and activated.', 'Version eingefroren und aktiviert.', 'Version gelée et activée.'],
            'manufacturing.costing.message.archived' => ['Versione archiviata.', 'Version archived.', 'Version archiviert.', 'Version archivée.'],
            'manufacturing.costing.message.deleted' => ['Elemento eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'manufacturing.costing.message.saved' => ['Dati salvati.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'manufacturing.costing.message.posted' => ['Movimento registrato nel ledger WIP.', 'Entry posted to the WIP ledger.', 'Buchung im WIP-Ledger erfasst.', 'Écriture enregistrée dans le grand livre WIP.'],
            'manufacturing.costing.message.settled' => ['Ordine consuntivato e chiuso.', 'Order settled and closed.', 'Auftrag abgerechnet und abgeschlossen.', 'Ordre décompté et clôturé.'],
            'manufacturing.costing.action.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'manufacturing.costing.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'manufacturing.costing.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'manufacturing.costing.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'manufacturing.costing.action.reset' => ['Azzera filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'manufacturing.costing.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'manufacturing.costing.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'manufacturing.costing.common.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'manufacturing.costing.common.no' => ['No', 'No', 'Nein', 'Non'],
            'manufacturing.costing.export.csv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'manufacturing.costing.export.xlsx' => ['Esporta Excel', 'Export Excel', 'Excel exportieren', 'Exporter en Excel'],
            'manufacturing.costing.export.pdf' => ['Esporta PDF', 'Export PDF', 'PDF exportieren', 'Exporter en PDF'],
            'manufacturing.costing.export.json' => ['Esporta JSON', 'Export JSON', 'JSON exportieren', 'Exporter en JSON'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'manufacturing.costing.enum.version_status.simulated' => ['Simulata', 'Simulated', 'Simuliert', 'Simulée'],
            'manufacturing.costing.enum.version_status.frozen_active' => ['Congelata e attiva', 'Frozen active', 'Eingefroren und aktiv', 'Gelée et active'],
            'manufacturing.costing.enum.version_status.archived' => ['Archiviata', 'Archived', 'Archiviert', 'Archivée'],
            'manufacturing.costing.enum.standard.swiss_co_fer17' => ['CH · CO / Swiss GAAP FER 17', 'CH · CO / Swiss GAAP FER 17', 'CH · CO / Swiss GAAP FER 17', 'CH · CO / Swiss GAAP FER 17'],
            'manufacturing.costing.enum.standard.italian_oic13_tuir' => ['IT · OIC 13 / TUIR', 'IT · OIC 13 / TUIR', 'IT · OIC 13 / TUIR', 'IT · OIC 13 / TUIR'],
            'manufacturing.costing.enum.valuation_method.actual_cost' => ['Costo effettivo', 'Actual cost', 'Istkosten', 'Coût réel'],
            'manufacturing.costing.enum.valuation_method.standard_cost' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],
            'manufacturing.costing.enum.ledger_status.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'manufacturing.costing.enum.ledger_status.wip_active' => ['WIP attivo', 'WIP active', 'WIP aktiv', 'WIP actif'],
            'manufacturing.costing.enum.ledger_status.settled_closed' => ['Consuntivato e chiuso', 'Settled and closed', 'Abgerechnet und abgeschlossen', 'Décompté et clôturé'],
            'manufacturing.costing.enum.entry_type.material_issue' => ['Prelievo materiali', 'Material issue', 'Materialentnahme', 'Sortie de matières'],
            'manufacturing.costing.enum.entry_type.material_return' => ['Reso materiali', 'Material return', 'Materialrückgabe', 'Retour de matières'],
            'manufacturing.costing.enum.entry_type.labor_time' => ['Tempo manodopera', 'Labor time', 'Arbeitszeit', 'Temps de main-d’œuvre'],
            'manufacturing.costing.enum.entry_type.machine_time' => ['Tempo macchina', 'Machine time', 'Maschinenzeit', 'Temps machine'],
            'manufacturing.costing.enum.entry_type.subcontracting_receipt' => ['Ricevimento lavorazione esterna', 'Subcontracting receipt', 'Wareneingang Fremdbearbeitung', 'Réception de sous-traitance'],
            'manufacturing.costing.enum.entry_type.overhead_absorption' => ['Assorbimento spese generali', 'Overhead absorption', 'Gemeinkostenverrechnung', 'Absorption des frais généraux'],
            'manufacturing.costing.enum.entry_type.by_product_recovery' => ['Recupero sottoprodotto', 'By-product recovery', 'Nebenproduktgutschrift', 'Récupération de sous-produit'],
            'manufacturing.costing.enum.entry_type.wip_settlement' => ['Consuntivazione WIP', 'WIP settlement', 'WIP-Abrechnung', 'Décompte du WIP'],
            'manufacturing.costing.enum.entry_type.variance_posting' => ['Registrazione scostamento', 'Variance posting', 'Abweichungsbuchung', 'Comptabilisation de l’écart'],
            'manufacturing.costing.enum.allocation_method.relative_sales_value' => ['Valore di vendita relativo', 'Relative sales value', 'Relativer Verkaufswert', 'Valeur de vente relative'],
            'manufacturing.costing.enum.allocation_method.net_realizable_value' => ['Valore netto di realizzo', 'Net realizable value', 'Netto-Realisationswert', 'Valeur nette de réalisation'],
            'manufacturing.costing.enum.allocation_method.physical_quantity' => ['Quantità fisica', 'Physical quantity', 'Physische Menge', 'Quantité physique'],
            'manufacturing.costing.enum.allocation_method.fixed_percentage' => ['Percentuale fissa', 'Fixed percentage', 'Fester Prozentsatz', 'Pourcentage fixe'],
            'manufacturing.costing.enum.product_type.main_product' => ['Prodotto principale', 'Main product', 'Hauptprodukt', 'Produit principal'],
            'manufacturing.costing.enum.product_type.co_product' => ['Coprodotto', 'Co-product', 'Koppelprodukt', 'Coproduit'],
            'manufacturing.costing.enum.product_type.by_product' => ['Sottoprodotto', 'By-product', 'Nebenprodukt', 'Sous-produit'],
            'manufacturing.costing.enum.node_type.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'manufacturing.costing.enum.node_type.operation' => ['Operazione', 'Operation', 'Arbeitsgang', 'Opération'],
            'manufacturing.costing.enum.order_status.planned' => ['Pianificato', 'Planned', 'Geplant', 'Planifié'],
            'manufacturing.costing.enum.order_status.released' => ['Rilasciato', 'Released', 'Freigegeben', 'Libéré'],
            'manufacturing.costing.enum.order_status.in_progress' => ['In corso', 'In progress', 'In Arbeit', 'En cours'],
            'manufacturing.costing.enum.order_status.completed' => ['Completato', 'Completed', 'Fertiggestellt', 'Terminé'],
            'manufacturing.costing.enum.order_status.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            'manufacturing.costing.enum.order_status.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'manufacturing.costing.bucket.material' => ['Materiali', 'Material', 'Material', 'Matières'],
            'manufacturing.costing.bucket.labor' => ['Manodopera diretta', 'Direct labor', 'Fertigungslohn', 'Main-d’œuvre directe'],
            'manufacturing.costing.bucket.machine' => ['Macchina', 'Machine', 'Maschine', 'Machine'],
            'manufacturing.costing.bucket.subcontracting' => ['Lavorazioni esterne', 'Subcontracting', 'Fremdbearbeitung', 'Sous-traitance'],
            'manufacturing.costing.bucket.overhead' => ['Spese generali di produzione', 'Manufacturing overhead', 'Fertigungsgemeinkosten', 'Frais généraux de production'],
            'manufacturing.costing.variance.material_usage_variance' => ['Scostamento di consumo materiali', 'Material usage variance', 'Materialverbrauchsabweichung', 'Écart de consommation de matières'],
            'manufacturing.costing.variance.material_price_variance' => ['Scostamento di prezzo materiali', 'Material price variance', 'Materialpreisabweichung', 'Écart de prix des matières'],
            'manufacturing.costing.variance.scrap_yield_variance' => ['Scostamento scarti e rese', 'Scrap and yield variance', 'Ausschuss- und Ausbeuteabweichung', 'Écart de rebut et de rendement'],
            'manufacturing.costing.variance.labor_efficiency_variance' => ['Scostamento di efficienza manodopera', 'Labor efficiency variance', 'Arbeitseffizienzabweichung', 'Écart d’efficience de la main-d’œuvre'],
            'manufacturing.costing.variance.labor_rate_variance' => ['Scostamento di tariffa manodopera', 'Labor rate variance', 'Lohnsatzabweichung', 'Écart de taux de main-d’œuvre'],
            'manufacturing.costing.variance.machine_efficiency_variance' => ['Scostamento di efficienza macchina', 'Machine efficiency variance', 'Maschineneffizienzabweichung', 'Écart d’efficience machine'],
            'manufacturing.costing.variance.machine_rate_variance' => ['Scostamento di tariffa macchina', 'Machine rate variance', 'Maschinensatzabweichung', 'Écart de taux machine'],
            'manufacturing.costing.variance.subcontracting_variance' => ['Scostamento lavorazioni esterne', 'Subcontracting variance', 'Fremdbearbeitungsabweichung', 'Écart de sous-traitance'],
            'manufacturing.costing.variance.overhead_absorption_variance' => ['Scostamento di assorbimento spese generali', 'Overhead absorption variance', 'Gemeinkostenverrechnungsabweichung', 'Écart d’absorption des frais généraux'],
            'manufacturing.costing.variance.total_variance' => ['Scostamento totale', 'Total variance', 'Gesamtabweichung', 'Écart total'],
            'manufacturing.costing.variance.standard' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],
            'manufacturing.costing.variance.actual' => ['Costo effettivo', 'Actual cost', 'Istkosten', 'Coût réel'],
            'manufacturing.costing.variance.order_row' => ['Totale ordine', 'Order total', 'Auftragstotal', 'Total de l’ordre'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function charts(): array
    {
        return [
            'manufacturing.costing.chart.total' => ['Totale', 'Total', 'Total', 'Total'],
            'manufacturing.costing.chart.favorable' => ['Favorevole (sotto lo standard)', 'Favorable (below standard)', 'Günstig (unter Standard)', 'Favorable (sous le standard)'],
            'manufacturing.costing.chart.unfavorable' => ['Sfavorevole (sopra lo standard)', 'Unfavorable (above standard)', 'Ungünstig (über Standard)', 'Défavorable (au-dessus du standard)'],
            'manufacturing.costing.chart.cumulative' => ['% cumulata', 'Cumulative %', 'Kumulierter Anteil', '% cumulé'],
            'manufacturing.costing.waterfall.standard_cost' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],
            'manufacturing.costing.waterfall.actual_cost' => ['Costo effettivo', 'Actual cost', 'Istkosten', 'Coût réel'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rollup(): array
    {
        return [
            'manufacturing.costing.rollup.title' => ['Rollup del costo standard', 'Standard cost rollup', 'Standardkosten-Rollup', 'Cumul du coût standard'],
            'manufacturing.costing.rollup.subtitle' => ['Costo standard multilivello di distinta base e ciclo di lavorazione: materiali, manodopera, macchina, lavorazioni esterne, spese generali e accrediti coprodotti.', 'Multi-level standard cost of the bill of materials and routing: material, labor, machine, subcontracting, overhead and co-product credits.', 'Mehrstufige Standardkosten aus Stückliste und Arbeitsplan: Material, Lohn, Maschine, Fremdbearbeitung, Gemeinkosten und Gutschriften für Koppelprodukte.', 'Coût standard multiniveau de la nomenclature et de la gamme : matières, main-d’œuvre, machine, sous-traitance, frais généraux et crédits de coproduits.'],
            'manufacturing.costing.rollup.version' => ['Versione del costo standard', 'Standard cost version', 'Standardkosten-Version', 'Version du coût standard'],
            'manufacturing.costing.rollup.noVersions' => ['Nessuna versione: esegui il primo rollup.', 'No version yet: run the first rollup.', 'Noch keine Version: Führen Sie den ersten Rollup aus.', 'Aucune version : lancez le premier cumul.'],
            'manufacturing.costing.rollup.run' => ['Esegui rollup', 'Run rollup', 'Rollup ausführen', 'Lancer le cumul'],
            'manufacturing.costing.rollup.recalculate' => ['Ricalcola versione selezionata', 'Recalculate selected version', 'Gewählte Version neu berechnen', 'Recalculer la version sélectionnée'],
            'manufacturing.costing.rollup.freeze' => ['Congela versione', 'Freeze version', 'Version einfrieren', 'Geler la version'],
            'manufacturing.costing.rollup.archive' => ['Archivia', 'Archive', 'Archivieren', 'Archiver'],
            'manufacturing.costing.rollup.delete' => ['Elimina versione', 'Delete version', 'Version löschen', 'Supprimer la version'],
            'manufacturing.costing.rollup.freezeConfirmTitle' => ['Congelare la versione?', 'Freeze this version?', 'Version einfrieren?', 'Geler cette version ?'],
            'manufacturing.costing.rollup.freezeConfirmText' => ['La versione congelata diventa il costo standard attivo e non può più essere ricalcolata. La versione attiva precedente viene archiviata.', 'The frozen version becomes the active standard cost and can no longer be recalculated. The previous active version is archived.', 'Die eingefrorene Version wird zu den aktiven Standardkosten und kann nicht mehr neu berechnet werden. Die bisher aktive Version wird archiviert.', 'La version gelée devient le coût standard actif et ne peut plus être recalculée. La version active précédente est archivée.'],
            'manufacturing.costing.rollup.archiveConfirmTitle' => ['Archiviare la versione?', 'Archive this version?', 'Version archivieren?', 'Archiver cette version ?'],
            'manufacturing.costing.rollup.archiveConfirmText' => ['La versione archiviata non è più il costo standard attivo.', 'The archived version is no longer the active standard cost.', 'Die archivierte Version ist nicht mehr die aktive Standardkostenbasis.', 'La version archivée n’est plus le coût standard actif.'],
            'manufacturing.costing.rollup.deleteConfirmTitle' => ['Eliminare la versione simulata?', 'Delete the simulated version?', 'Simulierte Version löschen?', 'Supprimer la version simulée ?'],
            'manufacturing.costing.rollup.deleteConfirmText' => ['La simulazione e il suo albero dei costi vengono eliminati.', 'The simulation and its cost tree are deleted.', 'Die Simulation und ihr Kostenbaum werden gelöscht.', 'La simulation et son arbre de coûts sont supprimés.'],
            'manufacturing.costing.rollup.form.title' => ['Nuovo rollup o ricalcolo', 'New rollup or recalculation', 'Neuer Rollup oder Neuberechnung', 'Nouveau cumul ou recalcul'],
            'manufacturing.costing.rollup.field.code' => ['Codice versione', 'Version code', 'Versionscode', 'Code de la version'],
            'manufacturing.costing.rollup.field.name' => ['Nome', 'Name', 'Bezeichnung', 'Nom'],
            'manufacturing.costing.rollup.field.fiscal_year' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'manufacturing.costing.rollup.field.effective_from' => ['Valida dal', 'Effective from', 'Gültig ab', 'Valable dès le'],
            'manufacturing.costing.rollup.field.effective_to' => ['Valida fino al', 'Effective to', 'Gültig bis', 'Valable jusqu’au'],
            'manufacturing.costing.rollup.field.standard' => ['Standard di valutazione', 'Valuation standard', 'Bewertungsstandard', 'Norme d’évaluation'],
            'manufacturing.costing.rollup.field.items' => ['Articoli da calcolare (facoltativo)', 'Items to roll up (optional)', 'Zu kalkulierende Artikel (optional)', 'Articles à cumuler (facultatif)'],
            'manufacturing.costing.rollup.field.items_hint' => ['Tutti gli articoli prodotti', 'All manufactured items', 'Alle Fertigungsartikel', 'Tous les articles fabriqués'],
            'manufacturing.costing.rollup.field.notes' => ['Note', 'Notes', 'Bemerkungen', 'Remarques'],
            'manufacturing.costing.rollup.summary.standard' => ['Standard', 'Standard', 'Standard', 'Norme'],
            'manufacturing.costing.rollup.summary.items' => ['Articoli', 'Items', 'Artikel', 'Articles'],
            'manufacturing.costing.rollup.summary.nodes' => ['Nodi', 'Nodes', 'Knoten', 'Nœuds'],
            'manufacturing.costing.rollup.summary.total' => ['Valore standard totale', 'Total standard value', 'Standardwert total', 'Valeur standard totale'],
            'manufacturing.costing.rollup.summary.calculated' => ['Calcolata il', 'Calculated on', 'Berechnet am', 'Calculée le'],
            'manufacturing.costing.rollup.summary.frozen' => ['Congelata il', 'Frozen on', 'Eingefroren am', 'Gelée le'],
            'manufacturing.costing.rollup.tree.title' => ['Albero dei costi standard', 'Standard cost tree', 'Standardkostenbaum', 'Arbre des coûts standard'],
            'manufacturing.costing.rollup.root' => ['Articolo radice', 'Root item', 'Wurzelartikel', 'Article racine'],
            'manufacturing.costing.rollup.allRoots' => ['Tutti gli articoli radice', 'All root items', 'Alle Wurzelartikel', 'Tous les articles racines'],
            'manufacturing.costing.rollup.expandAll' => ['Espandi tutto', 'Expand all', 'Alle aufklappen', 'Tout développer'],
            'manufacturing.costing.rollup.collapseAll' => ['Comprimi tutto', 'Collapse all', 'Alle zuklappen', 'Tout réduire'],
            'manufacturing.costing.rollup.level' => ['Livello {level}', 'Level {level}', 'Stufe {level}', 'Niveau {level}'],
            'manufacturing.costing.rollup.composition.title' => ['Composizione del costo standard', 'Standard cost composition', 'Zusammensetzung der Standardkosten', 'Composition du coût standard'],
            'manufacturing.costing.rollup.col.node' => ['Articolo / operazione', 'Item / operation', 'Artikel / Arbeitsgang', 'Article / opération'],
            'manufacturing.costing.rollup.col.machine' => ['Macchina (attrezzaggio e marcia)', 'Machine (setup and run)', 'Maschine (Rüsten und Lauf)', 'Machine (réglage et marche)'],
            'manufacturing.costing.rollup.col.overhead' => ['Sovrapprezzo spese generali', 'Overhead surcharge', 'Gemeinkostenzuschlag', 'Supplément de frais généraux'],
            'manufacturing.costing.rollup.col.credit' => ['Accredito co/sottoprodotti', 'Co / by-product credit', 'Gutschrift Koppel-/Nebenprodukte', 'Crédit coproduits / sous-produits'],
            'manufacturing.costing.rollup.col.total' => ['Costo standard unitario', 'Standard unit cost', 'Standardkosten pro Einheit', 'Coût standard unitaire'],
            'manufacturing.costing.rollup.col.extended' => ['Costo esteso', 'Extended cost', 'Erweiterte Kosten', 'Coût étendu'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function orders(): array
    {
        return [
            'manufacturing.costing.orders.title' => ['Costi per ordine di produzione', 'Production order costs', 'Kosten je Fertigungsauftrag', 'Coûts par ordre de fabrication'],
            'manufacturing.costing.orders.subtitle' => ['Ledger dei costi per ordine: stato, metodo di valutazione, WIP e scostamento rispetto allo standard.', 'Cost ledger per order: status, valuation method, WIP and variance against standard.', 'Kosten-Ledger je Auftrag: Status, Bewertungsmethode, WIP und Abweichung vom Standard.', 'Grand livre des coûts par ordre : statut, méthode d’évaluation, WIP et écart par rapport au standard.'],
            'manufacturing.costing.orders.filter.status' => ['Stato del ledger', 'Ledger status', 'Ledger-Status', 'Statut du grand livre'],
            'manufacturing.costing.orders.filter.valuation' => ['Metodo di valutazione', 'Valuation method', 'Bewertungsmethode', 'Méthode d’évaluation'],
            'manufacturing.costing.orders.filter.search' => ['Cerca per numero ordine', 'Search by order number', 'Nach Auftragsnummer suchen', 'Rechercher par numéro d’ordre'],
            'manufacturing.costing.orders.col.order' => ['Ordine', 'Order', 'Auftrag', 'Ordre'],
            'manufacturing.costing.orders.col.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'manufacturing.costing.orders.col.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'manufacturing.costing.orders.col.valuation' => ['Valutazione', 'Valuation', 'Bewertung', 'Évaluation'],
            'manufacturing.costing.orders.col.planned' => ['Costo pianificato', 'Planned cost', 'Plankosten', 'Coût planifié'],
            'manufacturing.costing.orders.col.actual' => ['Costo effettivo', 'Actual cost', 'Istkosten', 'Coût réel'],
            'manufacturing.costing.orders.col.wip' => ['Saldo WIP', 'WIP balance', 'WIP-Saldo', 'Solde WIP'],
            'manufacturing.costing.orders.col.variance' => ['Scostamento', 'Variance', 'Abweichung', 'Écart'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sheet(): array
    {
        return [
            'manufacturing.costing.sheet.title' => ['Scheda costi ordine {order}', 'Cost sheet of order {order}', 'Auftragskalkulation {order}', 'Fiche de coûts de l’ordre {order}'],
            'manufacturing.costing.sheet.heading' => ['Scheda costi ordine', 'Order cost sheet', 'Auftragskalkulation', 'Fiche de coûts de l’ordre'],
            'manufacturing.costing.sheet.subtitle' => ['Costo pianificato e consuntivo per voce, saldo WIP in tempo reale e ponte dallo standard al costo effettivo.', 'Planned and actual cost per bucket, real-time WIP balance and the bridge from standard to actual cost.', 'Plan- und Istkosten je Kostenart, WIP-Saldo in Echtzeit und Überleitung von Standard- zu Istkosten.', 'Coût planifié et réel par poste, solde WIP en temps réel et passage du coût standard au coût réel.'],
            'manufacturing.costing.sheet.back' => ['Torna agli ordini', 'Back to orders', 'Zurück zu den Aufträgen', 'Retour aux ordres'],
            'manufacturing.costing.sheet.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'manufacturing.costing.sheet.order_status' => ['Stato ordine', 'Order status', 'Auftragsstatus', 'Statut de l’ordre'],
            'manufacturing.costing.sheet.ledger_status' => ['Stato ledger', 'Ledger status', 'Ledger-Status', 'Statut du grand livre'],
            'manufacturing.costing.sheet.quantity' => ['Quantità completata / obiettivo', 'Completed / target quantity', 'Fertiggestellte / Sollmenge', 'Quantité terminée / cible'],
            'manufacturing.costing.sheet.valuation' => ['Metodo di valutazione', 'Valuation method', 'Bewertungsmethode', 'Méthode d’évaluation'],
            'manufacturing.costing.sheet.settlement' => ['Consuntivazione ordine', 'Order settlement', 'Auftragsabrechnung', 'Décompte de l’ordre'],
            'manufacturing.costing.sheet.settled_at' => ['Consuntivato il', 'Settled on', 'Abgerechnet am', 'Décompté le'],
            'manufacturing.costing.sheet.stat.planned_unit' => ['Costo unitario pianificato', 'Planned unit cost', 'Geplante Stückkosten', 'Coût unitaire planifié'],
            'manufacturing.costing.sheet.stat.actual_unit' => ['Costo unitario effettivo', 'Actual unit cost', 'Ist-Stückkosten', 'Coût unitaire réel'],
            'manufacturing.costing.sheet.stat.wip' => ['Saldo WIP', 'WIP balance', 'WIP-Saldo', 'Solde WIP'],
            'manufacturing.costing.sheet.stat.variance' => ['Scostamento totale', 'Total variance', 'Gesamtabweichung', 'Écart total'],
            'manufacturing.costing.sheet.bucket.title' => ['Pianificato e consuntivo per voce di costo', 'Planned against actual per cost bucket', 'Plan gegen Ist je Kostenart', 'Planifié et réel par poste de coût'],
            'manufacturing.costing.sheet.col.bucket' => ['Voce di costo', 'Cost bucket', 'Kostenart', 'Poste de coût'],
            'manufacturing.costing.sheet.col.planned' => ['Pianificato', 'Planned', 'Plan', 'Planifié'],
            'manufacturing.costing.sheet.col.actual' => ['Effettivo', 'Actual', 'Ist', 'Réel'],
            'manufacturing.costing.sheet.col.variance' => ['Scostamento', 'Variance', 'Abweichung', 'Écart'],
            'manufacturing.costing.sheet.col.variance_pct' => ['Scostamento %', 'Variance %', 'Abweichung %', 'Écart %'],
            'manufacturing.costing.sheet.waterfall.title' => ['Dal costo standard al costo effettivo', 'From standard cost to actual cost', 'Von den Standardkosten zu den Istkosten', 'Du coût standard au coût réel'],
            'manufacturing.costing.sheet.tab.entries' => ['Movimenti ledger WIP', 'WIP ledger entries', 'WIP-Ledger-Buchungen', 'Écritures du grand livre WIP'],
            'manufacturing.costing.sheet.tab.variances' => ['Scomposizione scostamenti', 'Variance decomposition', 'Abweichungszerlegung', 'Décomposition des écarts'],
            'manufacturing.costing.sheet.tab.allocation' => ['Allocazione co/sottoprodotti', 'Co / by-product allocation', 'Koppel-/Nebenproduktzuordnung', 'Affectation coproduits / sous-produits'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ledgerAndAllocation(): array
    {
        return [
            'manufacturing.costing.entries.col.date' => ['Data', 'Date', 'Datum', 'Date'],
            'manufacturing.costing.entries.col.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'manufacturing.costing.entries.col.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'manufacturing.costing.entries.col.standard' => ['Importo standard', 'Standard amount', 'Standardbetrag', 'Montant standard'],
            'manufacturing.costing.entries.col.actual' => ['Importo effettivo', 'Actual amount', 'Istbetrag', 'Montant réel'],
            'manufacturing.costing.entries.col.wip_delta' => ['Variazione WIP', 'WIP change', 'WIP-Veränderung', 'Variation du WIP'],
            'manufacturing.costing.entries.col.wip_balance' => ['Saldo WIP dopo', 'WIP balance after', 'WIP-Saldo danach', 'Solde WIP après'],
            'manufacturing.costing.entry.field.type' => ['Tipo di movimento', 'Entry type', 'Buchungstyp', 'Type d’écriture'],
            'manufacturing.costing.entry.field.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'manufacturing.costing.entry.field.quantity' => ['Quantità recuperata', 'Recovered quantity', 'Gutgeschriebene Menge', 'Quantité récupérée'],
            'manufacturing.costing.entry.field.item' => ['Articolo recuperato', 'Recovered item', 'Gutgeschriebener Artikel', 'Article récupéré'],
            'manufacturing.costing.entry.field.minutes' => ['Minuti', 'Minutes', 'Minuten', 'Minutes'],
            'manufacturing.costing.entry.field.standard_rate' => ['Tariffa standard', 'Standard rate', 'Standardsatz', 'Taux standard'],
            'manufacturing.costing.entry.field.work_center' => ['Centro di lavoro', 'Work center', 'Arbeitsplatz', 'Poste de travail'],
            'manufacturing.costing.entry.field.posting_date' => ['Data di registrazione', 'Posting date', 'Buchungsdatum', 'Date de comptabilisation'],
            'manufacturing.costing.entry.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'manufacturing.costing.entry.post' => ['Registra movimento', 'Post entry', 'Buchung erfassen', 'Enregistrer l’écriture'],
            'manufacturing.costing.variances.empty' => ['Gli scostamenti vengono calcolati alla consuntivazione dell’ordine.', 'The variances are calculated when the order is settled.', 'Die Abweichungen werden bei der Auftragsabrechnung berechnet.', 'Les écarts sont calculés lors du décompte de l’ordre.'],
            'manufacturing.costing.variances.col.line' => ['Riga', 'Line', 'Position', 'Ligne'],
            'manufacturing.costing.allocation.empty' => ['Nessun coprodotto o sottoprodotto allocato per questo ordine.', 'No co-product or by-product is allocated for this order.', 'Für diesen Auftrag sind keine Koppel- oder Nebenprodukte zugeordnet.', 'Aucun coproduit ni sous-produit n’est affecté à cet ordre.'],
            'manufacturing.costing.allocation.col.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'manufacturing.costing.allocation.col.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'manufacturing.costing.allocation.col.share' => ['Quota %', 'Share %', 'Anteil %', 'Part %'],
            'manufacturing.costing.allocation.col.cost' => ['Costo allocato', 'Allocated cost', 'Zugeordnete Kosten', 'Coût affecté'],
            'manufacturing.costing.allocation.col.unit_cost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'manufacturing.costing.allocation.co_allocated' => ['Costo allocato ai coprodotti', 'Cost allocated to co-products', 'Auf Koppelprodukte verteilte Kosten', 'Coût affecté aux coproduits'],
            'manufacturing.costing.allocation.by_product_credit' => ['Accredito sottoprodotti', 'By-product credit', 'Gutschrift Nebenprodukte', 'Crédit sous-produits'],
            'manufacturing.costing.rules.title' => ['Regole di allocazione per output di distinta base', 'Allocation rules per bill of materials output', 'Zuordnungsregeln je Stücklisten-Output', 'Règles d’affectation par sortie de nomenclature'],
            'manufacturing.costing.rules.form.title' => ['Regola di allocazione', 'Allocation rule', 'Zuordnungsregel', 'Règle d’affectation'],
            'manufacturing.costing.rules.col.bom' => ['Distinta base', 'Bill of materials', 'Stückliste', 'Nomenclature'],
            'manufacturing.costing.rules.col.item' => ['Articolo in uscita', 'Output item', 'Output-Artikel', 'Article en sortie'],
            'manufacturing.costing.rules.col.type' => ['Tipo di prodotto', 'Product type', 'Produkttyp', 'Type de produit'],
            'manufacturing.costing.rules.col.method' => ['Metodo di allocazione', 'Allocation method', 'Zuordnungsmethode', 'Méthode d’affectation'],
            'manufacturing.costing.rules.col.ratio' => ['Quantità in uscita', 'Output quantity', 'Outputmenge', 'Quantité en sortie'],
            'manufacturing.costing.rules.col.basis' => ['Base di allocazione', 'Allocation basis', 'Zuordnungsbasis', 'Base d’affectation'],
            'manufacturing.costing.rules.col.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'manufacturing.costing.rules.field.ratio' => ['Quantità in uscita per quantità base', 'Output quantity per base quantity', 'Outputmenge je Basismenge', 'Quantité en sortie par quantité de base'],
            'manufacturing.costing.rules.field.sales_price' => ['Prezzo di vendita unitario', 'Unit sales price', 'Verkaufspreis pro Einheit', 'Prix de vente unitaire'],
            'manufacturing.costing.rules.field.further_cost' => ['Costo di ulteriore lavorazione unitario', 'Unit further processing cost', 'Weiterverarbeitungskosten pro Einheit', 'Coût de transformation ultérieure unitaire'],
            'manufacturing.costing.rules.field.selling_cost' => ['Costo di vendita unitario', 'Unit selling cost', 'Vertriebskosten pro Einheit', 'Coût de vente unitaire'],
            'manufacturing.costing.rules.field.physical_basis' => ['Base fisica unitaria', 'Unit physical basis', 'Physische Basis pro Einheit', 'Base physique unitaire'],
            'manufacturing.costing.rules.field.fixed_percentage' => ['Percentuale fissa (0-100)', 'Fixed percentage (0-100)', 'Fester Prozentsatz (0-100)', 'Pourcentage fixe (0-100)'],
            'manufacturing.costing.rules.deleteConfirmTitle' => ['Eliminare la regola?', 'Delete the rule?', 'Regel löschen?', 'Supprimer la règle ?'],
            'manufacturing.costing.rules.deleteConfirmText' => ['I prossimi ordini non useranno più questa regola di allocazione.', 'The next orders will no longer use this allocation rule.', 'Die nächsten Aufträge verwenden diese Zuordnungsregel nicht mehr.', 'Les prochains ordres n’utiliseront plus cette règle d’affectation.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settlement(): array
    {
        return [
            'manufacturing.costing.settlement.title' => ['Consuntivazione ordine', 'Order settlement', 'Auftragsabrechnung', 'Décompte de l’ordre'],
            'manufacturing.costing.settlement.posting_date' => ['Data di registrazione', 'Posting date', 'Buchungsdatum', 'Date de comptabilisation'],
            'manufacturing.costing.settlement.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'manufacturing.costing.settlement.compare' => ['Valutazione a costo effettivo e a costo standard', 'Actual cost against standard cost valuation', 'Bewertung zu Istkosten und zu Standardkosten', 'Évaluation au coût réel et au coût standard'],
            'manufacturing.costing.settlement.metric_label' => ['Grandezza', 'Metric', 'Grösse', 'Grandeur'],
            'manufacturing.costing.settlement.difference' => ['Differenza', 'Difference', 'Differenz', 'Différence'],
            'manufacturing.costing.settlement.metric.finished_goods_value' => ['Valore dei prodotti finiti', 'Finished goods value', 'Wert der Fertigerzeugnisse', 'Valeur des produits finis'],
            'manufacturing.costing.settlement.metric.total_variance' => ['Scostamento totale', 'Total variance', 'Gesamtabweichung', 'Écart total'],
            'manufacturing.costing.settlement.metric.actual_unit_cost' => ['Costo unitario effettivo', 'Actual unit cost', 'Ist-Stückkosten', 'Coût unitaire réel'],
            'manufacturing.costing.settlement.metric.standard_unit_cost' => ['Costo unitario standard', 'Standard unit cost', 'Standard-Stückkosten', 'Coût unitaire standard'],
            'manufacturing.costing.settlement.metric.wip_before' => ['WIP prima della consuntivazione', 'WIP before settlement', 'WIP vor der Abrechnung', 'WIP avant le décompte'],
            'manufacturing.costing.settlement.metric.residual_after_co_products' => ['Residuo dopo i coprodotti', 'Residual after co-products', 'Rest nach Koppelprodukten', 'Solde après coproduits'],
            'manufacturing.costing.settlement.method' => ['Metodo con cui consuntivare', 'Method to settle with', 'Abrechnungsmethode', 'Méthode de décompte'],
            'manufacturing.costing.settlement.identity_broken' => ['Costo standard più scostamenti non coincide con il costo effettivo: verifica i movimenti del ledger prima di consuntivare.', 'Standard cost plus variances does not equal the actual cost: check the ledger entries before settling.', 'Standardkosten plus Abweichungen entsprechen nicht den Istkosten: Prüfen Sie die Ledger-Buchungen vor der Abrechnung.', 'Le coût standard plus les écarts ne correspond pas au coût réel : vérifiez les écritures du grand livre avant le décompte.'],
            'manufacturing.costing.settlement.co_products' => ['Coprodotti e sottoprodotti', 'Co-products and by-products', 'Koppel- und Nebenprodukte', 'Coproduits et sous-produits'],
            'manufacturing.costing.settlement.settle' => ['Consuntiva e chiudi ordine', 'Settle and close order', 'Auftrag abrechnen und abschliessen', 'Décompter et clôturer l’ordre'],
            'manufacturing.costing.settlement.confirmTitle' => ['Consuntivare e chiudere l’ordine?', 'Settle and close the order?', 'Auftrag abrechnen und abschliessen?', 'Décompter et clôturer l’ordre ?'],
            'manufacturing.costing.settlement.confirmText' => ['I prodotti finiti vengono valutati a {value}, gli scostamenti sono registrati e l’ordine non è più modificabile.', 'The finished goods are valued at {value}, the variances are posted and the order can no longer be changed.', 'Die Fertigerzeugnisse werden mit {value} bewertet, die Abweichungen verbucht und der Auftrag kann nicht mehr geändert werden.', 'Les produits finis sont évalués à {value}, les écarts sont comptabilisés et l’ordre ne peut plus être modifié.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wip(): array
    {
        return [
            'manufacturing.costing.wip.title' => ['Valutazione WIP', 'WIP valuation', 'WIP-Bewertung', 'Évaluation du WIP'],
            'manufacturing.costing.wip.subtitle' => ['Prospetto statutario dei lavori in corso: costi diretti di produzione, spese generali industriali assorbite, costi non di produzione esclusi, svalutazione e valore.', 'Statutory schedule of work in progress: direct production cost, absorbed industrial overhead, excluded non-production cost, write-down and valuation.', 'Gesetzlicher Ausweis der unfertigen Erzeugnisse: direkte Herstellkosten, verrechnete Fertigungsgemeinkosten, ausgeschlossene Nicht-Herstellkosten, Wertberichtigung und Bewertung.', 'Tableau statutaire des en-cours : coûts directs de production, frais généraux industriels absorbés, coûts hors production exclus, dépréciation et valeur.'],
            'manufacturing.costing.wip.filter.fiscal_year' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'manufacturing.costing.wip.filter.period_end' => ['Fine periodo', 'Period end', 'Periodenende', 'Fin de période'],
            'manufacturing.costing.wip.filter.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'manufacturing.costing.wip.empty' => ['Nessun dato WIP: il prospetto compare quando ci sono ordini con ledger aperto.', 'No WIP data: the schedule appears when there are orders with an open ledger.', 'Keine WIP-Daten: Der Ausweis erscheint, sobald Aufträge mit offenem Ledger vorhanden sind.', 'Aucune donnée WIP : le tableau apparaît dès qu’il y a des ordres avec un grand livre ouvert.'],
            'manufacturing.costing.wip.col.order' => ['Ordine', 'Order', 'Auftrag', 'Ordre'],
            'manufacturing.costing.wip.col.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'manufacturing.costing.wip.col.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'manufacturing.costing.wip.col.direct' => ['Costo diretto di produzione', 'Direct production cost', 'Direkte Herstellkosten', 'Coût direct de production'],
            'manufacturing.costing.wip.col.overhead' => ['Spese generali industriali assorbite', 'Absorbed industrial overhead', 'Verrechnete Fertigungsgemeinkosten', 'Frais généraux industriels absorbés'],
            'manufacturing.costing.wip.col.excluded' => ['Costi non di produzione (esclusi)', 'Non-production cost (excluded)', 'Nicht-Herstellkosten (ausgeschlossen)', 'Coûts hors production (exclus)'],
            'manufacturing.costing.wip.col.production_cost' => ['Costo di produzione', 'Production cost', 'Herstellkosten', 'Coût de production'],
            'manufacturing.costing.wip.col.write_down' => ['Svalutazione', 'Write-down', 'Wertberichtigung', 'Dépréciation'],
            'manufacturing.costing.wip.col.valuation' => ['Valutazione', 'Valuation', 'Bewertung', 'Évaluation'],
            'manufacturing.costing.wip.col.wip_balance' => ['Saldo WIP', 'WIP balance', 'WIP-Saldo', 'Solde WIP'],
            'manufacturing.costing.wip.totals.valuation' => ['Valutazione totale', 'Total valuation', 'Bewertung total', 'Évaluation totale'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function varianceAnalysis(): array
    {
        return [
            'manufacturing.costing.variance_analysis.title' => ['Analisi degli scostamenti di produzione', 'Production variance analysis', 'Produktionsabweichungsanalyse', 'Analyse des écarts de production'],
            'manufacturing.costing.variance_analysis.subtitle' => ['Scostamenti tra costo standard e costo effettivo per causa, centro di lavoro, reparto e articolo.', 'Variances between standard and actual cost by cause, work center, department and item.', 'Abweichungen zwischen Standard- und Istkosten nach Ursache, Arbeitsplatz, Abteilung und Artikel.', 'Écarts entre coût standard et coût réel par cause, poste de travail, département et article.'],
            'manufacturing.costing.variance_analysis.filter.from' => ['Dal', 'From', 'Von', 'Du'],
            'manufacturing.costing.variance_analysis.filter.to' => ['Al', 'To', 'Bis', 'Au'],
            'manufacturing.costing.variance_analysis.filter.work_center' => ['Centro di lavoro', 'Work center', 'Arbeitsplatz', 'Poste de travail'],
            'manufacturing.costing.variance_analysis.filter.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'manufacturing.costing.variance_analysis.filter.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'manufacturing.costing.variance_analysis.filter.category' => ['Categoria di scostamento', 'Variance category', 'Abweichungskategorie', 'Catégorie d’écart'],
            'manufacturing.costing.variance_analysis.empty' => ['Nessuno scostamento nel periodo: gli scostamenti si formano alla consuntivazione degli ordini.', 'No variance in the period: variances arise when orders are settled.', 'Keine Abweichung im Zeitraum: Abweichungen entstehen bei der Auftragsabrechnung.', 'Aucun écart sur la période : les écarts naissent lors du décompte des ordres.'],
            'manufacturing.costing.variance_analysis.pareto.title' => ['Pareto degli scostamenti', 'Variance Pareto', 'Pareto der Abweichungen', 'Pareto des écarts'],
            'manufacturing.costing.variance_analysis.waterfall.title' => ['Dal costo standard al costo effettivo del periodo', 'From standard cost to actual cost of the period', 'Von den Standardkosten zu den Istkosten der Periode', 'Du coût standard au coût réel de la période'],
            'manufacturing.costing.variance_analysis.orders.title' => ['Ordini consuntivati', 'Settled orders', 'Abgerechnete Aufträge', 'Ordres décomptés'],
            'manufacturing.costing.variance_analysis.col.order' => ['Ordine', 'Order', 'Auftrag', 'Ordre'],
            'manufacturing.costing.variance_analysis.col.settled_on' => ['Consuntivato il', 'Settled on', 'Abgerechnet am', 'Décompté le'],
            'manufacturing.costing.variance_analysis.col.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'manufacturing.costing.kpi.total' => ['Scostamento totale', 'Total variance', 'Gesamtabweichung', 'Écart total'],
            'manufacturing.costing.kpi.favorable_vs_unfavorable' => ['Favorevole / sfavorevole', 'Favorable vs unfavorable', 'Günstig / ungünstig', 'Favorable / défavorable'],
            'manufacturing.costing.kpi.material_vs_conversion' => ['Materiali / trasformazione', 'Material vs conversion', 'Material / Konversion', 'Matières / transformation'],
            'manufacturing.costing.kpi.wip_balance' => ['Saldo WIP', 'WIP balance', 'WIP-Saldo', 'Solde WIP'],
            'manufacturing.costing.kpi.tone.favorable' => ['Favorevole', 'Favorable', 'Günstig', 'Favorable'],
            'manufacturing.costing.kpi.tone.unfavorable' => ['Sfavorevole', 'Unfavorable', 'Ungünstig', 'Défavorable'],
            'manufacturing.costing.kpi.tone.neutral' => ['In linea con lo standard', 'On standard', 'Auf Standard', 'Conforme au standard'],
            'manufacturing.costing.pareto_dimension.category' => ['Causa', 'Cause', 'Ursache', 'Cause'],
            'manufacturing.costing.pareto_dimension.work_center' => ['Centro di lavoro', 'Work center', 'Arbeitsplatz', 'Poste de travail'],
            'manufacturing.costing.pareto_dimension.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'manufacturing.costing.pareto_dimension.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
        ];
    }
}
