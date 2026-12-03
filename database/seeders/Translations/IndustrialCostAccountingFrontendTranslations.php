<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the industrial cost accounting module (Mod 148): navigation and page titles, the cost center tree and driver matrix editor, the
 * interactive BAB sheet (Betriebsabrechnungsbogen / foglio di ripartizione costi) with its analytical journal, the cost flow Sankey, the standard
 * versus actual variances, the activity based costing with the three contribution margin levels, and the WIP / finished goods valuation under
 * OIC 13 (Italy) and CO / Swiss GAAP FER (Switzerland).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * The Swiss terms (Betriebsabrechnungsbogen, Herstellkosten, Selbstkosten, Kalkulatorische Kosten) are the de-CH wording; legal acronyms (BAB, OIC 13,
 * FER, CO, ABC, WIP, MES, WMS) stay untranslated. Placeholders are written {name}.
 */
final class IndustrialCostAccountingFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::costCenters(),
            self::bab(),
            self::flowsAndVariances(),
            self::abc(),
            self::wip(),
            self::months(),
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
            'NAV.INDUSTRIAL_ACCOUNTING' => ['Contabilità industriale', 'Industrial cost accounting', 'Betriebsbuchhaltung', 'Comptabilité analytique industrielle'],
            'PAGE_TITLE.INDUSTRIAL_ACCOUNTING' => ['Contabilità industriale, BAB, costing ABC e valutazione rimanenze', 'Industrial cost accounting, BAB, ABC costing and inventory valuation', 'Betriebsbuchhaltung, BAB, ABC-Kalkulation und Bestandesbewertung', 'Comptabilité analytique industrielle, BAB, coûts ABC et évaluation des stocks'],
            'ica.nav.costCenters' => ['Centri di costo e driver', 'Cost centers and drivers', 'Kostenstellen und Treiber', 'Centres de coûts et inducteurs'],
            'ica.nav.bab' => ['Foglio di ripartizione (BAB)', 'BAB allocation sheet', 'Betriebsabrechnungsbogen (BAB)', 'Tableau de répartition (BAB)'],
            'ica.nav.flows' => ['Flussi di costo', 'Cost flows', 'Kostenflüsse', 'Flux de coûts'],
            'ica.nav.variances' => ['Scostamenti standard / consuntivo', 'Standard vs. actual variances', 'Abweichungen Standard / Ist', 'Écarts standard / réel'],
            'ica.nav.abc' => ['Costing ABC e margini', 'ABC costing and margins', 'ABC-Kalkulation und Deckungsbeiträge', 'Coûts ABC et marges'],
            'ica.nav.wip' => ['Valutazione rimanenze', 'Inventory valuation', 'Bestandesbewertung', 'Évaluation des stocks'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'ica.error.generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
            'ica.message.saved' => ['Dati salvati.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'ica.message.deleted' => ['Elemento eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'ica.message.simulated' => ['Simulazione BAB completata.', 'BAB simulation completed.', 'BAB-Simulation abgeschlossen.', 'Simulation BAB terminée.'],
            'ica.message.closed' => ['Periodo chiuso e scritture analitiche registrate.', 'Period closed and analytical entries posted.', 'Periode abgeschlossen und Betriebsbuchungen verbucht.', 'Période clôturée et écritures analytiques comptabilisées.'],
            'ica.message.computed' => ['Costi ABC calcolati.', 'ABC costs calculated.', 'ABC-Kosten berechnet.', 'Coûts ABC calculés.'],
            'ica.message.generated' => ['Valutazione generata.', 'Valuation generated.', 'Bewertung erstellt.', 'Évaluation générée.'],
            'ica.action.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'ica.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'ica.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'ica.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'ica.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'ica.common.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'ica.common.no' => ['No', 'No', 'Nein', 'Non'],
            'ica.common.none' => ['Non assegnato', 'Unassigned', 'Nicht zugeordnet', 'Non attribué'],
            'ica.period.year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'ica.period.month' => ['Mese', 'Month', 'Monat', 'Mois'],
            'ica.standard.CH_BAB_FER' => ['CH · BAB / Swiss GAAP FER', 'CH · BAB / Swiss GAAP FER', 'CH · BAB / Swiss GAAP FER', 'CH · BAB / Swiss GAAP FER'],
            'ica.standard.IT_OIC13' => ['IT · OIC 13', 'IT · OIC 13', 'IT · OIC 13', 'IT · OIC 13'],
            'ica.method.STEP_DOWN' => ['Cascata (step-down)', 'Step-down waterfall', 'Stufenleiterverfahren', 'Cascade (step-down)'],
            'ica.method.RECIPROCAL_MATRIX' => ['Matrice reciproca', 'Reciprocal matrix', 'Gleichungsverfahren (reziprok)', 'Matrice réciproque'],
            'ica.status.DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'ica.status.SIMULATED' => ['Simulato', 'Simulated', 'Simuliert', 'Simulé'],
            'ica.status.CLOSED' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clôturé'],
            'ica.status.EXPORTED' => ['Esportato', 'Exported', 'Exportiert', 'Exporté'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function costCenters(): array
    {
        return [
            'ica.cc.title' => ['Centri di costo e driver di allocazione', 'Cost centers and allocation drivers', 'Kostenstellen und Verteilungsschlüssel', 'Centres de coûts et inducteurs de répartition'],
            'ica.cc.subtitle' => ['Struttura gerarchica, capacità normale, pool di costo, tariffe standard e parametri kalkulatorische Kosten.', 'Hierarchy, normal capacity, cost pools, standard rates and the imputed-cost (Kalkulatorische Kosten) parameters.', 'Hierarchie, Normalkapazität, Kostenpools, Standardsätze und Parameter der kalkulatorischen Kosten.', 'Hiérarchie, capacité normale, pools de coûts, taux standard et paramètres des coûts calculatoires.'],
            'ica.cc.tab.centers' => ['Centri di costo', 'Cost centers', 'Kostenstellen', 'Centres de coûts'],
            'ica.cc.tab.drivers' => ['Driver', 'Drivers', 'Treiber', 'Inducteurs'],
            'ica.cc.tab.matrix' => ['Matrice dei driver', 'Driver matrix', 'Treibermatrix', 'Matrice des inducteurs'],
            'ica.cc.form.title' => ['Centro di costo', 'Cost center', 'Kostenstelle', 'Centre de coûts'],
            'ica.cc.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'ica.cc.field.name' => ['Nome', 'Name', 'Bezeichnung', 'Nom'],
            'ica.cc.field.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'ica.cc.field.parent' => ['Centro padre', 'Parent center', 'Übergeordnete Stelle', 'Centre parent'],
            'ica.cc.field.order' => ['Ordine cascata', 'Step-down order', 'Reihenfolge', 'Ordre de cascade'],
            'ica.cc.field.normalHours' => ['Ore capacità normale', 'Normal capacity hours', 'Normalkapazität (Std.)', 'Heures de capacité normale'],
            'ica.cc.field.practicalHours' => ['Ore capacità pratica', 'Practical capacity hours', 'Praktische Kapazität (Std.)', 'Heures de capacité pratique'],
            'ica.cc.field.fixedPool' => ['Pool costi fissi', 'Fixed cost pool', 'Fixkostenpool', 'Pool de coûts fixes'],
            'ica.cc.field.variablePool' => ['Pool costi variabili', 'Variable cost pool', 'Variabler Kostenpool', 'Pool de coûts variables'],
            'ica.cc.field.standardRate' => ['Tariffa oraria standard', 'Standard hourly rate', 'Standard-Stundensatz', 'Taux horaire standard'],
            'ica.cc.field.depreciationDelta' => ['Delta ammortamento (kalkulatorische Abschreibungen)', 'Depreciation delta (Kalkulatorische Abschreibungen)', 'Delta Abschreibung (kalkulatorische Abschreibungen)', 'Delta d’amortissement (amortissements calculatoires)'],
            'ica.cc.field.interestRate' => ['Tasso interesse figurativo', 'Imputed interest rate', 'Kalkulatorischer Zinssatz', 'Taux d’intérêt calculatoire'],
            'ica.cc.field.investedCapital' => ['Capitale investito', 'Invested capital', 'Betriebsnotwendiges Kapital', 'Capital investi'],
            'ica.cc.field.glPrefix' => ['Prefisso conti di contabilità generale', 'General ledger account prefix', 'Kontenprefix Finanzbuchhaltung', 'Préfixe des comptes de comptabilité générale'],
            'ica.cc.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'ica.category.ProductionDirect' => ['Produzione diretta', 'Direct production', 'Hauptkostenstelle (Produktion)', 'Production directe'],
            'ica.category.AuxiliaryService' => ['Servizio ausiliario', 'Auxiliary service', 'Hilfskostenstelle', 'Service auxiliaire'],
            'ica.category.StructureOverhead' => ['Struttura e spese generali', 'Structure overhead', 'Gemeinkostenstelle (Verwaltung)', 'Structure et frais généraux'],
            'ica.driver.code' => ['Codice', 'Code', 'Code', 'Code'],
            'ica.driver.name' => ['Nome', 'Name', 'Bezeichnung', 'Nom'],
            'ica.driver.unit' => ['Unità di misura', 'Unit of measure', 'Mengeneinheit', 'Unité de mesure'],
            'ica.driver.source' => ['Origine', 'Source', 'Quelle', 'Source'],
            'ica.driver.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'ica.source.MANUAL' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'ica.source.MES_MOD061' => ['MES (produzione)', 'MES (production)', 'MES (Produktion)', 'MES (production)'],
            'ica.source.WMS_MOD051' => ['WMS (magazzino)', 'WMS (warehouse)', 'WMS (Lager)', 'WMS (entrepôt)'],
            'ica.source.PAYROLL_MOD075' => ['Paghe e personale', 'Payroll and HR', 'Lohn und Personal', 'Paie et personnel'],
            'ica.source.GL_ACCOUNTS' => ['Conti di contabilità generale', 'General ledger accounts', 'Konten der Finanzbuchhaltung', 'Comptes de comptabilité générale'],
            'ica.driverType.FIXED' => ['Fisso', 'Fixed', 'Fix', 'Fixe'],
            'ica.driverType.VARIABLE' => ['Variabile', 'Variable', 'Variabel', 'Variable'],
            'ica.driverType.STATISTICAL' => ['Statistico', 'Statistical', 'Statistisch', 'Statistique'],
            'ica.driverName.sqm' => ['Superficie (mq)', 'Floor area (sqm)', 'Fläche (m²)', 'Surface (m²)'],
            'ica.driverName.kwh' => ['Consumo energetico (kWh)', 'Energy consumption (kWh)', 'Energieverbrauch (kWh)', 'Consommation d’énergie (kWh)'],
            'ica.driverName.machine_hours' => ['Ore macchina', 'Machine hours', 'Maschinenstunden', 'Heures machine'],
            'ica.driverName.man_hours' => ['Ore uomo', 'Man hours', 'Arbeitsstunden', 'Heures-homme'],
            'ica.driverName.setup_count' => ['Numero di attrezzaggi', 'Number of set-ups', 'Anzahl Rüstvorgänge', 'Nombre de réglages'],
            'ica.driverName.quality_checks' => ['Controlli qualità', 'Quality checks', 'Qualitätsprüfungen', 'Contrôles qualité'],
            'ica.driverName.order_lines' => ['Righe d’ordine', 'Order lines', 'Auftragspositionen', 'Lignes de commande'],
            'ica.driverName.pallet_moves' => ['Movimentazioni di pallet', 'Pallet moves', 'Palettenbewegungen', 'Mouvements de palettes'],
            'ica.driverName.headcount' => ['Numero di addetti', 'Headcount', 'Mitarbeiterzahl', 'Effectif'],
            'ica.matrix.source' => ['Centro che cede', 'Supplying center', 'Leistende Stelle', 'Centre fournisseur'],
            'ica.matrix.target' => ['Centro che riceve', 'Receiving center', 'Empfangende Stelle', 'Centre receveur'],
            'ica.matrix.driver' => ['Driver', 'Driver', 'Treiber', 'Inducteur'],
            'ica.matrix.quantity' => ['Quantità driver', 'Driver quantity', 'Treibermenge', 'Quantité de l’inducteur'],
            'ica.matrix.percentage' => ['Ripartizione fissa %', 'Fixed split %', 'Fester Anteil %', 'Répartition fixe %'],
            'ica.matrix.addCell' => ['Aggiungi riga', 'Add row', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'ica.matrix.sync' => ['Sincronizza da MES / WMS / paghe', 'Sync from MES / WMS / payroll', 'Aus MES / WMS / Lohn synchronisieren', 'Synchroniser depuis MES / WMS / paie'],
            'ica.matrix.synced' => ['{count} pool di attività aggiornati dall’ERP.', '{count} activity pools updated from the ERP.', '{count} Aktivitätspools aus dem ERP aktualisiert.', '{count} pools d’activité mis à jour depuis l’ERP.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function bab(): array
    {
        return [
            'ica.bab.title' => ['Foglio di ripartizione costi (BAB)', 'Cost allocation sheet (BAB)', 'Betriebsabrechnungsbogen (BAB)', 'Tableau de répartition des charges (BAB)'],
            'ica.bab.subtitle' => ['Costi primari, costi figurativi e ribaltamento dei centri ausiliari e di struttura sui centri produttivi.', 'Primary costs, imputed costs and the transfer of the auxiliary and structure centers to the production centers.', 'Primärkosten, kalkulatorische Kosten und Umlage der Hilfs- und Gemeinkostenstellen auf die Produktionsstellen.', 'Coûts primaires, coûts calculatoires et refacturation des centres auxiliaires et de structure vers les centres de production.'],
            'ica.bab.simulate' => ['Simula BAB', 'Simulate BAB run', 'BAB simulieren', 'Simuler le BAB'],
            'ica.bab.close' => ['Chiudi periodo e registra scritture analitiche', 'Close period and post analytical entries', 'Periode abschliessen und Betriebsbuchungen verbuchen', 'Clôturer la période et comptabiliser les écritures analytiques'],
            'ica.bab.closeConfirmTitle' => ['Chiudere il periodo?', 'Close the period?', 'Periode abschliessen?', 'Clôturer la période ?'],
            'ica.bab.closeConfirmText' => ['Il periodo verrà chiuso con la metodologia e il metodo selezionati e le scritture analitiche saranno registrate. L’operazione non è reversibile.', 'The period will be closed with the selected methodology and method and the analytical entries will be posted. This cannot be undone.', 'Die Periode wird mit der gewählten Methodik und Verfahren abgeschlossen und die Betriebsbuchungen werden verbucht. Dies kann nicht rückgängig gemacht werden.', 'La période sera clôturée avec la méthodologie et la méthode choisies et les écritures analytiques seront comptabilisées. Cette opération est irréversible.'],
            'ica.bab.journal' => ['Scritture analitiche (extra-contabili)', 'Analytical (extra-accounting) entries', 'Betriebsbuchungen (kalkulatorisch)', 'Écritures analytiques (extra-comptables)'],
            'ica.bab.empty' => ['Nessun ribaltamento per il periodo: esegui una simulazione BAB.', 'No allocation for the period: run a BAB simulation.', 'Keine Umlage für die Periode: BAB-Simulation ausführen.', 'Aucune répartition pour la période : lancez une simulation BAB.'],
            'ica.bab.unallocated' => ['Alcuni centri di servizio non hanno destinatari: il loro costo non è stato ribaltato.', 'Some service centers have no receivers: their cost was not transferred.', 'Einige Hilfsstellen haben keine Empfänger: ihre Kosten wurden nicht umgelegt.', 'Certains centres de service n’ont aucun destinataire : leur coût n’a pas été transféré.'],
            'ica.bab.item' => ['Voce', 'Item', 'Position', 'Poste'],
            'ica.bab.total' => ['Totale', 'Total', 'Total', 'Total'],
            'ica.bab.rateGap' => ['Scostamento tariffa (effettiva − standard)', 'Rate gap (actual − standard)', 'Satzabweichung (Ist − Standard)', 'Écart de taux (réel − standard)'],
            'ica.bab.row.primary_fixed' => ['Costi primari fissi', 'Primary fixed costs', 'Primäre Fixkosten', 'Coûts primaires fixes'],
            'ica.bab.row.primary_variable' => ['Costi primari variabili', 'Primary variable costs', 'Primäre variable Kosten', 'Coûts primaires variables'],
            'ica.bab.row.kalkulatorische' => ['Costi figurativi (Kalkulatorische Kosten)', 'Imputed costs (Kalkulatorische Kosten)', 'Kalkulatorische Kosten', 'Coûts calculatoires'],
            'ica.bab.row.secondary_received' => ['Costi secondari ricevuti (+)', 'Secondary costs received (+)', 'Erhaltene Sekundärkosten (+)', 'Coûts secondaires reçus (+)'],
            'ica.bab.row.secondary_ceded' => ['Costi secondari ceduti (−)', 'Secondary costs ceded (−)', 'Abgegebene Sekundärkosten (−)', 'Coûts secondaires cédés (−)'],
            'ica.bab.row.total' => ['Costo totale del centro', 'Total center cost', 'Gesamtkosten der Stelle', 'Coût total du centre'],
            'ica.bab.row.actual_hours' => ['Ore effettive', 'Actual hours', 'Ist-Stunden', 'Heures réelles'],
            'ica.bab.row.standard_hours' => ['Ore standard ammesse', 'Standard hours allowed', 'Standardstunden (zulässig)', 'Heures standard admises'],
            'ica.bab.row.normal_hours' => ['Ore capacità normale', 'Normal capacity hours', 'Normalkapazität (Std.)', 'Heures de capacité normale'],
            'ica.bab.row.actual_rate' => ['Tariffa oraria macchina effettiva', 'Actual hourly machine rate', 'Ist-Maschinenstundensatz', 'Taux horaire machine réel'],
            'ica.bab.row.standard_rate' => ['Tariffa oraria standard', 'Standard hourly rate', 'Standard-Maschinenstundensatz', 'Taux horaire standard'],
            'ica.journal.kind' => ['Tipo', 'Kind', 'Art', 'Type'],
            'ica.journal.debit' => ['Dare', 'Debit', 'Soll', 'Débit'],
            'ica.journal.credit' => ['Avere', 'Credit', 'Haben', 'Crédit'],
            'ica.journal.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'ica.journal.kind.primary' => ['Costo primario', 'Primary cost', 'Primärkosten', 'Coût primaire'],
            'ica.journal.kind.imputed' => ['Costo figurativo', 'Imputed cost', 'Kalkulatorische Kosten', 'Coût calculatoire'],
            'ica.journal.kind.secondary' => ['Ribaltamento secondario', 'Secondary transfer', 'Sekundärumlage', 'Refacturation secondaire'],
            'ica.journal.kind.absorption' => ['Assorbimento su WIP', 'Absorption to WIP', 'Absorption auf Halbfabrikate', 'Absorption sur encours'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function flowsAndVariances(): array
    {
        return [
            'ica.flows.title' => ['Flussi di costo', 'Cost flows', 'Kostenflüsse', 'Flux de coûts'],
            'ica.flows.subtitle' => ['Dai costi primari ai centri di struttura e ausiliari, ai centri produttivi e ai pool ABC, fino a prodotti e margine.', 'From the primary costs through the structure and auxiliary centers, the production centers and the ABC pools to products and margin.', 'Von den Primärkosten über Gemeinkosten- und Hilfsstellen, Produktionsstellen und ABC-Pools zu Produkten und Marge.', 'Des coûts primaires aux centres de structure et auxiliaires, aux centres de production et aux pools ABC, jusqu’aux produits et à la marge.'],
            'ica.flows.empty' => ['Nessun flusso di costo disponibile per il periodo: esegui prima una simulazione BAB.', 'No cost flow available for the period: run a BAB simulation first.', 'Für die Periode sind keine Kostenflüsse verfügbar: zuerst eine BAB-Simulation ausführen.', 'Aucun flux de coûts disponible pour la période : lancez d’abord une simulation BAB.'],
            'ica.flows.node.payables' => ['Fatture fornitori e paghe', 'Vendor invoices and payroll', 'Lieferantenrechnungen und Löhne', 'Factures fournisseurs et paie'],
            'ica.flows.node.imputed' => ['Costi figurativi', 'Imputed costs', 'Kalkulatorische Kosten', 'Coûts calculatoires'],
            'ica.flows.node.margin' => ['Margine netto', 'Net margin', 'Nettomarge', 'Marge nette'],
            'ica.var.title' => ['Scostamenti standard / consuntivo', 'Standard vs. actual variances', 'Abweichungen Standard / Ist', 'Écarts standard / réel'],
            'ica.var.subtitle' => ['Scostamento di prezzo, di efficienza e di volume per centro produttivo (positivo = sfavorevole).', 'Price, efficiency and volume variance per production center (positive = unfavorable).', 'Preis-, Effizienz- und Volumenabweichung je Produktionsstelle (positiv = ungünstig).', 'Écart de prix, d’efficience et de volume par centre de production (positif = défavorable).'],
            'ica.var.empty' => ['Nessun dato per il periodo: esegui una simulazione BAB con le ore effettive.', 'No data for the period: run a BAB simulation with the actual hours.', 'Keine Daten für die Periode: BAB-Simulation mit den Ist-Stunden ausführen.', 'Aucune donnée pour la période : lancez une simulation BAB avec les heures réelles.'],
            'ica.var.price' => ['Scostamento di prezzo / spesa', 'Price / spending variance', 'Preis- / Verbrauchsabweichung', 'Écart de prix / dépense'],
            'ica.var.efficiency' => ['Scostamento di efficienza', 'Efficiency variance', 'Effizienzabweichung', 'Écart d’efficience'],
            'ica.var.volume' => ['Scostamento di volume / sotto-attività', 'Volume / sub-activity variance', 'Volumen- / Beschäftigungsabweichung', 'Écart de volume / sous-activité'],
            'ica.var.total' => ['Scostamento totale', 'Total variance', 'Gesamtabweichung', 'Écart total'],
            'ica.var.favorable' => ['Favorevole', 'Favorable', 'Günstig', 'Favorable'],
            'ica.var.unfavorable' => ['Sfavorevole', 'Unfavorable', 'Ungünstig', 'Défavorable'],
            'ica.var.actualHours' => ['Ore effettive', 'Actual hours', 'Ist-Stunden', 'Heures réelles'],
            'ica.var.standardHours' => ['Ore standard', 'Standard hours', 'Standardstunden', 'Heures standard'],
            'ica.var.actualRate' => ['Tariffa effettiva', 'Actual rate', 'Ist-Satz', 'Taux réel'],
            'ica.var.standardRate' => ['Tariffa standard', 'Standard rate', 'Standardsatz', 'Taux standard'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function abc(): array
    {
        return [
            'ica.abc.title' => ['Costing ABC e margini di contribuzione', 'ABC costing and contribution margins', 'ABC-Kalkulation und Deckungsbeiträge', 'Coûts ABC et marges sur coûts variables'],
            'ica.abc.subtitle' => ['Pool di attività, costo pieno industriale per lotto contro costing tradizionale e conto economico a margine di contribuzione di 1°, 2° e 3° livello.', 'Activity pools, industrial full cost per batch against traditional costing and the contribution margin statement of level 1, 2 and 3.', 'Aktivitätspools, industrielle Vollkosten je Los gegenüber der traditionellen Kalkulation und Deckungsbeitragsrechnung der Stufen 1, 2 und 3.', 'Pools d’activité, coût complet industriel par lot face au coût traditionnel et compte de résultat par marge de contribution de niveau 1, 2 et 3.'],
            'ica.abc.tab.pools' => ['Pool di attività', 'Activity pools', 'Aktivitätspools', 'Pools d’activité'],
            'ica.abc.tab.costing' => ['Costing per lotto', 'Batch costing', 'Losskalkulation', 'Coûts par lot'],
            'ica.abc.tab.margins' => ['Margini di contribuzione', 'Contribution margins', 'Deckungsbeiträge', 'Marges de contribution'],
            'ica.abc.pool.code' => ['Codice', 'Code', 'Code', 'Code'],
            'ica.abc.pool.name' => ['Nome', 'Name', 'Bezeichnung', 'Nom'],
            'ica.abc.pool.type' => ['Attività', 'Activity', 'Aktivität', 'Activité'],
            'ica.abc.pool.cost' => ['Costo totale attività', 'Total activity cost', 'Gesamte Aktivitätskosten', 'Coût total de l’activité'],
            'ica.abc.pool.volume' => ['Volume driver', 'Driver volume', 'Treibervolumen', 'Volume de l’inducteur'],
            'ica.abc.pool.rate' => ['Tariffa per unità di driver', 'Rate per driver unit', 'Satz je Treibereinheit', 'Taux par unité d’inducteur'],
            'ica.activity.MachineSetup' => ['Attrezzaggio macchina', 'Machine set-up', 'Maschinenrüstung', 'Réglage machine'],
            'ica.activity.QualityInspection' => ['Controllo qualità', 'Quality inspection', 'Qualitätsprüfung', 'Contrôle qualité'],
            'ica.activity.PurchaseOrderProcessing' => ['Gestione ordini d’acquisto', 'Purchase order processing', 'Bestellabwicklung', 'Traitement des commandes d’achat'],
            'ica.activity.PalletPicking' => ['Prelievo pallet', 'Pallet picking', 'Palettenkommissionierung', 'Préparation de palettes'],
            'ica.activity.EngineeringChange' => ['Modifica tecnica', 'Engineering change', 'Konstruktionsänderung', 'Modification technique'],
            'ica.activity.Custom' => ['Personalizzata', 'Custom', 'Benutzerdefiniert', 'Personnalisée'],
            'ica.abc.addBatch' => ['Aggiungi lotto', 'Add batch', 'Los hinzufügen', 'Ajouter un lot'],
            'ica.abc.simulate' => ['Simula (senza salvare)', 'Simulate (do not save)', 'Simulieren (ohne Speichern)', 'Simuler (sans enregistrer)'],
            'ica.abc.compute' => ['Calcola e salva', 'Calculate and save', 'Berechnen und speichern', 'Calculer et enregistrer'],
            'ica.abc.batch.lot' => ['Lotto / prodotto', 'Batch / product', 'Los / Produkt', 'Lot / produit'],
            'ica.abc.batch.family' => ['Famiglia prodotto', 'Product family', 'Produktfamilie', 'Famille de produits'],
            'ica.abc.batch.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'ica.abc.batch.price' => ['Prezzo di vendita unitario', 'Unit selling price', 'Verkaufspreis je Einheit', 'Prix de vente unitaire'],
            'ica.abc.batch.material' => ['Materiali diretti', 'Direct material', 'Materialeinzelkosten', 'Matières directes'],
            'ica.abc.batch.labor' => ['Lavoro diretto', 'Direct labor', 'Fertigungslöhne', 'Main-d’œuvre directe'],
            'ica.abc.batch.machine' => ['Costo macchina diretto', 'Direct machine cost', 'Maschineneinzelkosten', 'Coût machine direct'],
            'ica.abc.res.traditionalUnit' => ['Costo unitario tradizionale', 'Traditional unit cost', 'Stückkosten traditionell', 'Coût unitaire traditionnel'],
            'ica.abc.res.abcUnit' => ['Costo unitario industriale ABC', 'ABC industrial unit cost', 'Industrielle Stückkosten ABC', 'Coût unitaire industriel ABC'],
            'ica.abc.res.fullUnit' => ['Costo pieno unitario', 'Full unit cost', 'Vollkosten je Einheit', 'Coût complet unitaire'],
            'ica.abc.cm1' => ['Margine 1° livello', 'Contribution margin 1', 'Deckungsbeitrag I', 'Marge de contribution 1'],
            'ica.abc.cm2' => ['Margine 2° livello', 'Contribution margin 2', 'Deckungsbeitrag II', 'Marge de contribution 2'],
            'ica.abc.cm3' => ['Margine 3° livello', 'Contribution margin 3', 'Deckungsbeitrag III', 'Marge de contribution 3'],
            'ica.abc.cm3pct' => ['Margine 3° livello %', 'Contribution margin 3 %', 'Deckungsbeitrag III %', 'Marge de contribution 3 %'],
            'ica.abc.erosion' => ['Margine eroso (basso volume)', 'Margin eroded (low volume)', 'Marge erodiert (kleines Volumen)', 'Marge érodée (faible volume)'],
            'ica.abc.group.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'ica.abc.group.family' => ['Famiglia prodotto', 'Product family', 'Produktfamilie', 'Famille de produits'],
            'ica.abc.group.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'ica.abc.margin.revenue' => ['Ricavi', 'Revenue', 'Erlöse', 'Chiffre d’affaires'],
            'ica.abc.margin.eroding' => ['Lotti con margine eroso', 'Batches with eroded margin', 'Lose mit erodierter Marge', 'Lots à marge érodée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wip(): array
    {
        return [
            'ica.wip.title' => ['Valutazione di fine anno di semilavorati e prodotti finiti', 'Year-end valuation of WIP and finished goods', 'Jahresend-Bewertung von Halb- und Fertigfabrikaten', 'Évaluation de fin d’année des encours et produits finis'],
            'ica.wip.subtitle' => ['OIC 13 (Italia): costo di produzione su capacità normale; CO / Swiss GAAP FER (Svizzera): Herstellkosten e Selbstkosten.', 'OIC 13 (Italy): production cost on normal capacity; CO / Swiss GAAP FER (Switzerland): Herstellkosten and Selbstkosten.', 'OIC 13 (Italien): Herstellungskosten auf Normalkapazität; OR / Swiss GAAP FER (Schweiz): Herstellkosten und Selbstkosten.', 'OIC 13 (Italie) : coût de production sur capacité normale ; CO / Swiss GAAP FER (Suisse) : Herstellkosten et Selbstkosten.'],
            'ica.wip.addLine' => ['Aggiungi riga', 'Add line', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'ica.wip.generate' => ['Genera valutazione', 'Generate valuation', 'Bewertung erstellen', 'Générer l’évaluation'],
            'ica.wip.export.csv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'ica.wip.export.xlsx' => ['Esporta Excel', 'Export Excel', 'Excel exportieren', 'Exporter en Excel'],
            'ica.wip.export.pdf' => ['Esporta PDF', 'Export PDF', 'PDF exportieren', 'Exporter en PDF'],
            'ica.wip.export.json' => ['Esporta JSON', 'Export JSON', 'JSON exportieren', 'Exporter en JSON'],
            'ica.itemType.WIP_SEMILAVORATO' => ['Semilavorato (WIP)', 'Work in process (WIP)', 'Halbfabrikat (WIP)', 'Encours (WIP)'],
            'ica.itemType.FINISHED_GOOD' => ['Prodotto finito', 'Finished good', 'Fertigfabrikat', 'Produit fini'],
            'ica.wip.line.type' => ['Tipo', 'Type', 'Art', 'Type'],
            'ica.wip.line.label' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'ica.wip.line.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'ica.wip.line.completion' => ['Avanzamento %', 'Completion %', 'Fertigstellungsgrad %', 'Avancement %'],
            'ica.wip.line.direct' => ['Costo diretto unitario', 'Direct cost per unit', 'Einzelkosten je Einheit', 'Coût direct unitaire'],
            'ica.wip.line.fixed' => ['Spese generali fisse unitarie', 'Fixed overhead per unit', 'Fixe Gemeinkosten je Einheit', 'Frais généraux fixes unitaires'],
            'ica.wip.line.variable' => ['Spese generali variabili unitarie', 'Variable overhead per unit', 'Variable Gemeinkosten je Einheit', 'Frais généraux variables unitaires'],
            'ica.wip.line.utilization' => ['Utilizzo capacità (effettiva / normale)', 'Capacity utilization (actual / normal)', 'Kapazitätsauslastung (Ist / Normal)', 'Utilisation de la capacité (réelle / normale)'],
            'ica.wip.line.admin' => ['Spese amministrative e commerciali unitarie', 'Administrative and commercial cost per unit', 'Verwaltungs- und Vertriebsgemeinkosten je Einheit', 'Frais administratifs et commerciaux unitaires'],
            'ica.wip.result.IT_OIC13' => ['Valutazione OIC 13 (art. 2426 n. 1 c.c.)', 'OIC 13 valuation (art. 2426 no. 1 Civil Code)', 'Bewertung nach OIC 13 (Art. 2426 Nr. 1 ital. ZGB)', 'Évaluation OIC 13 (art. 2426 n° 1 Code civil)'],
            'ica.wip.result.CH_BAB_FER' => ['Valutazione CO / Swiss GAAP FER (Herstellkosten)', 'CO / Swiss GAAP FER valuation (Herstellkosten)', 'Bewertung nach OR / Swiss GAAP FER (Herstellkosten)', 'Évaluation CO / Swiss GAAP FER (Herstellkosten)'],
            'ica.wip.col.direct' => ['Componente diretta', 'Direct component', 'Einzelkostenanteil', 'Composante directe'],
            'ica.wip.col.overhead' => ['Spese generali industriali capitalizzate', 'Capitalized industrial overhead', 'Aktivierte Fertigungsgemeinkosten', 'Frais généraux industriels incorporés'],
            'ica.wip.col.subActivity' => ['Oneri di sub-attività (esclusi)', 'Sub-activity cost (excluded)', 'Leerkosten der Unterbeschäftigung (ausgeschlossen)', 'Coûts de sous-activité (exclus)'],
            'ica.wip.col.admin.IT_OIC13' => ['Spese amministrative e commerciali (escluse)', 'Administrative and commercial cost (excluded)', 'Verwaltungs- und Vertriebskosten (ausgeschlossen)', 'Frais administratifs et commerciaux (exclus)'],
            'ica.wip.col.admin.CH_BAB_FER' => ['Verwaltungs- und Vertriebsgemeinkosten (Selbstkosten, esclusi)', 'Administration and sales overhead (Selbstkosten tier, excluded)', 'Verwaltungs- und Vertriebsgemeinkosten (Selbstkosten, ausgeschlossen)', 'Frais d’administration et de vente (niveau Selbstkosten, exclus)'],
            'ica.wip.col.unit' => ['Valore unitario', 'Unit value', 'Wert je Einheit', 'Valeur unitaire'],
            'ica.wip.col.total' => ['Valore totale', 'Total value', 'Gesamtwert', 'Valeur totale'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function months(): array
    {
        $names = [
            1 => ['Gennaio', 'January', 'Januar', 'Janvier'],
            2 => ['Febbraio', 'February', 'Februar', 'Février'],
            3 => ['Marzo', 'March', 'März', 'Mars'],
            4 => ['Aprile', 'April', 'April', 'Avril'],
            5 => ['Maggio', 'May', 'Mai', 'Mai'],
            6 => ['Giugno', 'June', 'Juni', 'Juin'],
            7 => ['Luglio', 'July', 'Juli', 'Juillet'],
            8 => ['Agosto', 'August', 'August', 'Août'],
            9 => ['Settembre', 'September', 'September', 'Septembre'],
            10 => ['Ottobre', 'October', 'Oktober', 'Octobre'],
            11 => ['Novembre', 'November', 'November', 'Novembre'],
            12 => ['Dicembre', 'December', 'Dezember', 'Décembre'],
        ];

        $out = [];

        foreach ($names as $number => $tuple) {
            $out['ica.month.'.$number] = $tuple;
        }

        return $out;
    }
}
