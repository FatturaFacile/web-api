<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the CMMS module (issue 202) in it / en / de / fr: navigation (NAV.CMMS*), page titles (PAGE_TITLE.CMMS_*), interface texts
 * (CMMS.UI) and enumeration labels (CMMS.V). Each entry is [it, en, de, fr]. Technical acronyms (CMMS, MTBF, MTTR, LOTO, IoT, MES, KPI) stay untranslated.
 * Placeholders are written {name}. These keys are served by the frontend dictionary only.
 */
final class CmmsUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::screens(),
            self::columns(),
            self::fields(),
            self::actions(),
            self::messages(),
            self::values(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CMMS' => ['Manutenzione (CMMS)', 'Maintenance (CMMS)', 'Instandhaltung (CMMS)', 'Maintenance (GMAO/CMMS)'],
            'NAV.CMMS_DASHBOARD' => ['Affidabilità e costi', 'Reliability and costs', 'Zuverlässigkeit und Kosten', 'Fiabilité et coûts'],
            'NAV.CMMS_ASSETS' => ['Asset e gerarchia', 'Assets and hierarchy', 'Anlagen und Hierarchie', 'Actifs et hiérarchie'],
            'NAV.CMMS_PLANS' => ['Piani di manutenzione', 'Maintenance plans', 'Wartungspläne', 'Plans de maintenance'],
            'NAV.CMMS_WORK_ORDERS' => ['Ordini di manutenzione', 'Work orders', 'Wartungsaufträge', 'Ordres de maintenance'],
            'NAV.CMMS_SPARE_PARTS' => ['Ricambi critici', 'Critical spare parts', 'Kritische Ersatzteile', 'Pièces de rechange critiques'],
            'PAGE_TITLE.CMMS_DASHBOARD' => ['Affidabilità, MTBF, MTTR e costi di manutenzione', 'Reliability, MTBF, MTTR and maintenance costs', 'Zuverlässigkeit, MTBF, MTTR und Instandhaltungskosten', 'Fiabilité, MTBF, MTTR et coûts de maintenance'],
            'PAGE_TITLE.CMMS_ASSETS' => ['Censimento asset aziendali', 'Company asset registry', 'Anlagenverzeichnis des Unternehmens', 'Registre des actifs de l’entreprise'],
            'PAGE_TITLE.CMMS_PLANS' => ['Piani di manutenzione preventiva e programmata', 'Preventive and scheduled maintenance plans', 'Pläne für vorbeugende und geplante Instandhaltung', 'Plans de maintenance préventive et planifiée'],
            'PAGE_TITLE.CMMS_WORK_ORDERS' => ['Ordini di manutenzione e guasti', 'Work orders and breakdowns', 'Wartungsaufträge und Störungen', 'Ordres de maintenance et pannes'],
            'PAGE_TITLE.CMMS_WORK_ORDER_DETAIL' => ['Dettaglio ordine di manutenzione', 'Work order detail', 'Details des Wartungsauftrags', 'Détail de l’ordre de maintenance'],
            'PAGE_TITLE.CMMS_SPARE_PARTS' => ['Scorte e parti di ricambio critiche', 'Critical spare parts and reorders', 'Kritische Ersatzteile und Nachbestellungen', 'Pièces de rechange critiques et réapprovisionnements'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'CMMS.UI.dashboard_hint' => ['MTBF, MTTR e disponibilità calcolati sui guasti correttivi, con aggregazione lungo la gerarchia degli asset.', 'MTBF, MTTR and availability computed on corrective failures, rolled up through the asset hierarchy.', 'MTBF, MTTR und Verfügbarkeit aus den korrektiven Störungen, entlang der Anlagenhierarchie aggregiert.', 'MTBF, MTTR et disponibilité calculés sur les pannes correctives, agrégés le long de la hiérarchie des actifs.'],
            'CMMS.UI.assets_hint' => ['Stabilimento, linea, macchina, sotto-assieme e componente: seleziona un asset per vedere KPI, piani, ordini e ricambi.', 'Plant, production line, machine, sub-assembly and component: select an asset to see KPIs, plans, orders and spare parts.', 'Werk, Linie, Maschine, Baugruppe und Komponente: Anlage wählen, um KPIs, Pläne, Aufträge und Ersatzteile zu sehen.', 'Site, ligne, machine, sous-ensemble et composant: sélectionnez un actif pour voir KPI, plans, ordres et pièces de rechange.'],
            'CMMS.UI.plans_hint' => ['Piani a calendario, a utilizzo o ibridi; gli ordini preventivi si generano alla scadenza o al superamento della soglia del contatore.', 'Time, usage or hybrid plans; preventive orders are generated when due or when the meter threshold is reached.', 'Zeit-, nutzungs- oder hybride Pläne; vorbeugende Aufträge entstehen bei Fälligkeit oder Erreichen der Zählerschwelle.', 'Plans calendaires, d’usage ou hybrides; les ordres préventifs sont générés à l’échéance ou au franchissement du seuil du compteur.'],
            'CMMS.UI.work_orders_hint' => ['Ordini preventivi, predittivi e correttivi con flusso di stato, priorità e costi.', 'Preventive, predictive and corrective orders with status workflow, priority and costs.', 'Vorbeugende, vorausschauende und korrektive Aufträge mit Statusablauf, Priorität und Kosten.', 'Ordres préventifs, prédictifs et correctifs avec flux de statut, priorité et coûts.'],
            'CMMS.UI.spare_parts_hint' => ['Ricambi critici degli asset con stato delle scorte e richieste di riordino automatiche.', 'Critical spare parts of the assets with stock health and automatic reorder requests.', 'Kritische Ersatzteile der Anlagen mit Bestandsstatus und automatischen Nachbestellungen.', 'Pièces de rechange critiques des actifs avec état des stocks et demandes de réapprovisionnement automatiques.'],
            'CMMS.UI.hierarchy' => ['Gerarchia asset', 'Asset hierarchy', 'Anlagenhierarchie', 'Hiérarchie des actifs'],
            'CMMS.UI.empty_assets' => ['Nessun asset censito: creane uno per iniziare.', 'No assets yet: create one to start.', 'Noch keine Anlagen: legen Sie eine an, um zu beginnen.', 'Aucun actif: créez-en un pour commencer.'],
            'CMMS.UI.select_asset' => ['Seleziona un asset dalla gerarchia.', 'Select an asset from the hierarchy.', 'Wählen Sie eine Anlage aus der Hierarchie.', 'Sélectionnez un actif dans la hiérarchie.'],
            'CMMS.UI.empty' => ['Nessun dato.', 'No data.', 'Keine Daten.', 'Aucune donnée.'],
            'CMMS.UI.load_error' => ['Caricamento non riuscito.', 'Loading failed.', 'Laden fehlgeschlagen.', 'Échec du chargement.'],
            'CMMS.UI.save_error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'CMMS.UI.pareto_title' => ['Pareto dei guasti', 'Failure Pareto', 'Störungs-Pareto', 'Pareto des pannes'],
            'CMMS.UI.cost_title' => ['Costi di manutenzione per mese', 'Maintenance costs per month', 'Instandhaltungskosten pro Monat', 'Coûts de maintenance par mois'],
            'CMMS.UI.reliability_by_asset' => ['Affidabilità per asset', 'Reliability by asset', 'Zuverlässigkeit je Anlage', 'Fiabilité par actif'],
            'CMMS.UI.chart_failures' => ['Guasti', 'Failures', 'Störungen', 'Pannes'],
            'CMMS.UI.chart_cumulative' => ['% cumulata', 'Cumulative %', 'Kumuliert %', '% cumulé'],
            'CMMS.UI.checklist' => ['Checklist', 'Checklist', 'Checkliste', 'Liste de contrôle'],
            'CMMS.UI.analysis' => ['Analisi del guasto', 'Failure analysis', 'Störungsanalyse', 'Analyse de la panne'],
            'CMMS.UI.assignment' => ['Assegnazione', 'Assignment', 'Zuweisung', 'Affectation'],
            'CMMS.UI.timer' => ['Cronometro e registro tempi', 'Timer and time log', 'Stoppuhr und Zeiterfassung', 'Chronomètre et journal des temps'],
            'CMMS.UI.parts_consumption' => ['Ricambi consumati', 'Spare parts consumption', 'Ersatzteilverbrauch', 'Consommation de pièces'],
            'CMMS.UI.attachments' => ['Documenti e allegati', 'Documents and attachments', 'Dokumente und Anhänge', 'Documents et pièces jointes'],
            'CMMS.UI.specs' => ['Specifiche tecniche', 'Technical specifications', 'Technische Spezifikationen', 'Spécifications techniques'],
            'CMMS.UI.reading_title' => ['Lettura contatore', 'Meter reading', 'Zählerstand', 'Relevé de compteur'],
            'CMMS.UI.reading_simulator' => ['Simulatore IoT / MES', 'IoT / MES simulator', 'IoT-/MES-Simulator', 'Simulateur IoT / MES'],
            'CMMS.UI.transition_title' => ['Cambio di stato', 'Status change', 'Statuswechsel', 'Changement de statut'],
            'CMMS.UI.move_asset' => ['Sposta asset', 'Move asset', 'Anlage verschieben', 'Déplacer l’actif'],
            'CMMS.UI.move_hint' => ['Scegli il nuovo asset padre; lascia vuoto per renderlo radice.', 'Choose the new parent asset; leave empty to make it a root.', 'Neue übergeordnete Anlage wählen; leer lassen, um sie zur Wurzel zu machen.', 'Choisissez le nouvel actif parent; laissez vide pour en faire une racine.'],
            'CMMS.UI.tab_details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'CMMS.UI.tab_sub_assets' => ['Sotto-asset', 'Sub-assets', 'Unteranlagen', 'Sous-actifs'],
            'CMMS.UI.tab_plans' => ['Piani', 'Plans', 'Pläne', 'Plans'],
            'CMMS.UI.tab_work_orders' => ['Storico ordini', 'Work order history', 'Auftragshistorie', 'Historique des ordres'],
            'CMMS.UI.tab_spare_parts' => ['Ricambi (distinta)', 'Spare parts (BOM)', 'Ersatzteile (Stückliste)', 'Pièces de rechange (nomenclature)'],
            'CMMS.UI.tab_meter' => ['Letture contatore', 'Meter readings', 'Zählerstände', 'Relevés de compteur'],
            'CMMS.UI.tab_plan_list' => ['Elenco piani', 'Plan list', 'Planliste', 'Liste des plans'],
            'CMMS.UI.tab_calendar' => ['Calendario scadenze', 'Due date schedule', 'Fälligkeitskalender', 'Calendrier des échéances'],
            'CMMS.UI.tab_list' => ['Elenco', 'List', 'Liste', 'Liste'],
            'CMMS.UI.tab_board' => ['Lavagna per stato', 'Status board', 'Statustafel', 'Tableau par statut'],
            'CMMS.UI.tab_inventory' => ['Ricambi critici', 'Critical spare parts', 'Kritische Ersatzteile', 'Pièces critiques'],
            'CMMS.UI.tab_reorders' => ['Richieste di riordino', 'Reorder requests', 'Nachbestellanforderungen', 'Demandes de réapprovisionnement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'CMMS.UI.col_actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'CMMS.UI.col_asset' => ['Asset', 'Asset', 'Anlage', 'Actif'],
            'CMMS.UI.col_code' => ['Codice', 'Code', 'Code', 'Code'],
            'CMMS.UI.col_cost' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'CMMS.UI.col_criticality' => ['Criticità', 'Criticality', 'Kritikalität', 'Criticité'],
            'CMMS.UI.col_due_date' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'CMMS.UI.col_health' => ['Stato scorta', 'Stock health', 'Bestandsstatus', 'État du stock'],
            'CMMS.UI.col_interval' => ['Intervallo', 'Interval', 'Intervall', 'Intervalle'],
            'CMMS.UI.col_level' => ['Livello', 'Level', 'Ebene', 'Niveau'],
            'CMMS.UI.col_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'CMMS.UI.col_next_due' => ['Prossima scadenza', 'Next due', 'Nächste Fälligkeit', 'Prochaine échéance'],
            'CMMS.UI.col_number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'CMMS.UI.col_plan' => ['Piano', 'Plan', 'Plan', 'Plan'],
            'CMMS.UI.col_priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'CMMS.UI.col_product' => ['Articolo', 'Product', 'Artikel', 'Article'],
            'CMMS.UI.col_qty' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'CMMS.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'CMMS.UI.col_title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'CMMS.UI.col_trigger' => ['Trigger', 'Trigger', 'Auslöser', 'Déclencheur'],
            'CMMS.UI.col_type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'CMMS.UI.kpi_availability' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'CMMS.UI.kpi_downtime_hours' => ['Fermo totale: {hours} h', 'Total downtime: {hours} h', 'Gesamtstillstand: {hours} h', 'Arrêt total: {hours} h'],
            'CMMS.UI.kpi_failures' => ['Guasti', 'Failures', 'Störungen', 'Pannes'],
            'CMMS.UI.kpi_mtbf' => ['MTBF', 'MTBF', 'MTBF', 'MTBF'],
            'CMMS.UI.kpi_mtbf_hint' => ['Tempo medio tra i guasti', 'Mean time between failures', 'Mittlere Zeit zwischen Störungen', 'Temps moyen entre pannes'],
            'CMMS.UI.kpi_mttr' => ['MTTR', 'MTTR', 'MTTR', 'MTTR'],
            'CMMS.UI.kpi_mttr_hint' => ['Tempo medio di riparazione', 'Mean time to repair', 'Mittlere Reparaturzeit', 'Temps moyen de réparation'],
            'CMMS.UI.kpi_open_wo' => ['Ordini aperti', 'Open work orders', 'Offene Aufträge', 'Ordres ouverts'],
            'CMMS.UI.kpi_overdue_wo' => ['Ordini in ritardo', 'Overdue work orders', 'Überfällige Aufträge', 'Ordres en retard'],
            'CMMS.UI.kpi_preventive_ratio' => ['Quota preventiva', 'Preventive share', 'Anteil vorbeugend', 'Part préventive'],
            'CMMS.UI.kpi_total_cost' => ['Costo di manutenzione', 'Maintenance cost', 'Instandhaltungskosten', 'Coût de maintenance'],
            'CMMS.UI.labor_cost' => ['Manodopera', 'Labor', 'Arbeit', 'Main-d’œuvre'],
            'CMMS.UI.parts_cost' => ['Ricambi', 'Parts', 'Ersatzteile', 'Pièces'],
            'CMMS.UI.labor_time' => ['Tempo di lavoro', 'Labor time', 'Arbeitszeit', 'Temps de travail'],
            'CMMS.UI.downtime' => ['Fermo', 'Downtime', 'Stillstand', 'Arrêt'],
            'CMMS.UI.downtime_minutes' => ['Fermo (min)', 'Downtime (min)', 'Stillstand (Min.)', 'Arrêt (min)'],
            'CMMS.UI.pending_reorders' => ['Riordini in attesa', 'Pending reorders', 'Offene Nachbestellungen', 'Réapprovisionnements en attente'],
            'CMMS.UI.on_hand' => ['Giacenza', 'On hand', 'Bestand', 'En stock'],
            'CMMS.UI.qty_planned' => ['Prevista', 'Planned', 'Geplant', 'Prévue'],
            'CMMS.UI.qty_consumed' => ['Consumata', 'Consumed', 'Verbraucht', 'Consommée'],
            'CMMS.UI.unit_cost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'CMMS.UI.minutes' => ['Minuti', 'Minutes', 'Minuten', 'Minutes'],
            'CMMS.UI.reading_at' => ['Data e ora lettura', 'Reading date and time', 'Datum und Uhrzeit der Ablesung', 'Date et heure du relevé'],
            'CMMS.UI.reading_value' => ['Valore letto', 'Reading value', 'Zählerstand', 'Valeur relevée'],
            'CMMS.UI.reading_delta' => ['Variazione', 'Change', 'Änderung', 'Variation'],
            'CMMS.UI.reading_source' => ['Origine', 'Source', 'Quelle', 'Source'],
            'CMMS.UI.reorder_trigger' => ['Origine richiesta', 'Request origin', 'Ursprung der Anforderung', 'Origine de la demande'],
            'CMMS.UI.spec_key' => ['Caratteristica', 'Characteristic', 'Merkmal', 'Caractéristique'],
            'CMMS.UI.spec_value' => ['Valore', 'Value', 'Wert', 'Valeur'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'CMMS.UI.advance_notice_days' => ['Preavviso (giorni)', 'Advance notice (days)', 'Vorlaufzeit (Tage)', 'Préavis (jours)'],
            'CMMS.UI.assignee' => ['Assegnato a', 'Assigned to', 'Zugewiesen an', 'Affecté à'],
            'CMMS.UI.barcode' => ['Codice QR / barcode', 'QR code / barcode', 'QR-Code / Barcode', 'Code QR / code-barres'],
            'CMMS.UI.completed_at' => ['Completato il', 'Completed at', 'Abgeschlossen am', 'Terminé le'],
            'CMMS.UI.current_reading' => ['Lettura attuale', 'Current reading', 'Aktueller Stand', 'Relevé actuel'],
            'CMMS.UI.department' => ['Reparto', 'Department', 'Abteilung', 'Service'],
            'CMMS.UI.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'CMMS.UI.ended_at' => ['Fine', 'End', 'Ende', 'Fin'],
            'CMMS.UI.estimated_duration' => ['Durata stimata (min)', 'Estimated duration (min)', 'Geschätzte Dauer (Min.)', 'Durée estimée (min)'],
            'CMMS.UI.external_ref' => ['Riferimento esterno (idempotenza)', 'External reference (idempotency)', 'Externe Referenz (Idempotenz)', 'Référence externe (idempotence)'],
            'CMMS.UI.failed_at' => ['Guasto avvenuto il', 'Failure occurred at', 'Störung eingetreten am', 'Panne survenue le'],
            'CMMS.UI.failure_mode' => ['Modalità di guasto', 'Failure mode', 'Ausfallart', 'Mode de défaillance'],
            'CMMS.UI.installation_date' => ['Data di installazione', 'Installation date', 'Installationsdatum', 'Date d’installation'],
            'CMMS.UI.is_active' => ['Piano attivo', 'Active plan', 'Aktiver Plan', 'Plan actif'],
            'CMMS.UI.is_critical' => ['Ricambio critico', 'Critical spare part', 'Kritisches Ersatzteil', 'Pièce critique'],
            'CMMS.UI.lead_time_days' => ['Lead time (giorni)', 'Lead time (days)', 'Lieferzeit (Tage)', 'Délai (jours)'],
            'CMMS.UI.location' => ['Ubicazione', 'Location', 'Standort', 'Emplacement'],
            'CMMS.UI.loto_procedure' => ['Procedura LOTO', 'LOTO procedure', 'LOTO-Verfahren', 'Procédure LOTO'],
            'CMMS.UI.manufacture_year' => ['Anno di costruzione', 'Year of manufacture', 'Baujahr', 'Année de fabrication'],
            'CMMS.UI.manufacturer' => ['Costruttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'CMMS.UI.meter_type' => ['Tipo di contatore', 'Meter type', 'Zählertyp', 'Type de compteur'],
            'CMMS.UI.meter_unit' => ['Unità del contatore', 'Meter unit', 'Zählereinheit', 'Unité du compteur'],
            'CMMS.UI.min_stock' => ['Scorta minima', 'Minimum stock', 'Mindestbestand', 'Stock minimum'],
            'CMMS.UI.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'CMMS.UI.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'CMMS.UI.operating_hours_per_day' => ['Ore di esercizio al giorno', 'Operating hours per day', 'Betriebsstunden pro Tag', 'Heures de fonctionnement par jour'],
            'CMMS.UI.parent_asset' => ['Asset padre', 'Parent asset', 'Übergeordnete Anlage', 'Actif parent'],
            'CMMS.UI.range_from' => ['Dal', 'From', 'Von', 'Du'],
            'CMMS.UI.range_to' => ['Al', 'To', 'Bis', 'Au'],
            'CMMS.UI.recommended_quantity' => ['Quantità consigliata', 'Recommended quantity', 'Empfohlene Menge', 'Quantité recommandée'],
            'CMMS.UI.reject_reason' => ['Motivo del rifiuto', 'Reason for rejection', 'Ablehnungsgrund', 'Motif du refus'],
            'CMMS.UI.reorder_point' => ['Punto di riordino', 'Reorder point', 'Meldebestand', 'Point de commande'],
            'CMMS.UI.reorder_quantity' => ['Quantità di riordino', 'Reorder quantity', 'Nachbestellmenge', 'Quantité de réapprovisionnement'],
            'CMMS.UI.required_parts' => ['Ricambi necessari', 'Required spare parts', 'Benötigte Ersatzteile', 'Pièces nécessaires'],
            'CMMS.UI.required_skills' => ['Competenze richieste', 'Required skills', 'Erforderliche Qualifikationen', 'Compétences requises'],
            'CMMS.UI.resolution_notes' => ['Note di risoluzione', 'Resolution notes', 'Lösungsnotizen', 'Notes de résolution'],
            'CMMS.UI.restored_at' => ['Servizio ripristinato il', 'Service restored at', 'Betrieb wiederhergestellt am', 'Service rétabli le'],
            'CMMS.UI.root_cause' => ['Causa radice', 'Root cause', 'Grundursache', 'Cause racine'],
            'CMMS.UI.safety_instructions' => ['Istruzioni di sicurezza', 'Safety instructions', 'Sicherheitshinweise', 'Consignes de sécurité'],
            'CMMS.UI.safety_stock' => ['Scorta di sicurezza', 'Safety stock', 'Sicherheitsbestand', 'Stock de sécurité'],
            'CMMS.UI.scheduled_for' => ['Pianificato per', 'Scheduled for', 'Geplant für', 'Planifié pour'],
            'CMMS.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'CMMS.UI.serial_number' => ['Matricola', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'CMMS.UI.started_at' => ['Inizio', 'Start', 'Beginn', 'Début'],
            'CMMS.UI.symptom' => ['Sintomo', 'Symptom', 'Symptom', 'Symptôme'],
            'CMMS.UI.task_max' => ['Massimo', 'Maximum', 'Maximum', 'Maximum'],
            'CMMS.UI.task_min' => ['Minimo', 'Minimum', 'Minimum', 'Minimum'],
            'CMMS.UI.task_required' => ['Obbligatorio', 'Required', 'Pflicht', 'Obligatoire'],
            'CMMS.UI.task_result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'CMMS.UI.task_unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'CMMS.UI.time_interval' => ['Ogni', 'Every', 'Alle', 'Tous les'],
            'CMMS.UI.time_unit' => ['Unità di tempo', 'Time unit', 'Zeiteinheit', 'Unité de temps'],
            'CMMS.UI.tolerance_days' => ['Tolleranza (giorni)', 'Tolerance (days)', 'Toleranz (Tage)', 'Tolérance (jours)'],
            'CMMS.UI.usage_interval' => ['Ogni (unità di utilizzo)', 'Every (usage units)', 'Alle (Nutzungseinheiten)', 'Tous les (unités d’usage)'],
            'CMMS.UI.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'CMMS.UI.warranty_expires_at' => ['Scadenza garanzia', 'Warranty expiry', 'Garantieablauf', 'Fin de garantie'],
            'CMMS.UI.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'CMMS.UI.no' => ['No', 'No', 'Nein', 'Non'],
            'CMMS.UI.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'CMMS.UI.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'CMMS.UI.only_critical' => ['Solo critici', 'Critical only', 'Nur kritische', 'Critiques seulement'],
            'CMMS.UI.only_overdue' => ['Solo in ritardo', 'Overdue only', 'Nur überfällige', 'En retard seulement'],
            'CMMS.UI.out_of_range' => ['Fuori tolleranza', 'Out of range', 'Außerhalb der Toleranz', 'Hors tolérance'],
            'CMMS.UI.task_done' => ['Eseguito', 'Done', 'Erledigt', 'Effectué'],
            'CMMS.UI.timer_running' => ['In corso da {minutes} min', 'Running for {minutes} min', 'Läuft seit {minutes} Min.', 'En cours depuis {minutes} min'],
            'CMMS.UI.transition_to' => ['Nuovo stato', 'New status', 'Neuer Status', 'Nouveau statut'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'CMMS.UI.add_part' => ['Aggiungi ricambio', 'Add part', 'Ersatzteil hinzufügen', 'Ajouter une pièce'],
            'CMMS.UI.add_reading' => ['Registra lettura', 'Record reading', 'Zählerstand erfassen', 'Enregistrer un relevé'],
            'CMMS.UI.add_spec' => ['Aggiungi specifica', 'Add specification', 'Spezifikation hinzufügen', 'Ajouter une spécification'],
            'CMMS.UI.add_sub_asset' => ['Aggiungi sotto-asset', 'Add sub-asset', 'Unteranlage hinzufügen', 'Ajouter un sous-actif'],
            'CMMS.UI.add_task' => ['Aggiungi operazione', 'Add task', 'Aufgabe hinzufügen', 'Ajouter une tâche'],
            'CMMS.UI.add_time_log' => ['Registra tempo', 'Log time', 'Zeit erfassen', 'Enregistrer un temps'],
            'CMMS.UI.approve_convert' => ['Approva e converti in richiesta d’acquisto', 'Approve and convert to purchase requisition', 'Genehmigen und in Bestellanforderung umwandeln', 'Approuver et convertir en demande d’achat'],
            'CMMS.UI.assign' => ['Assegna', 'Assign', 'Zuweisen', 'Affecter'],
            'CMMS.UI.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'CMMS.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'CMMS.UI.close' => ['Chiudi', 'Close', 'Schließen', 'Fermer'],
            'CMMS.UI.confirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'CMMS.UI.consume' => ['Consuma', 'Consume', 'Verbrauchen', 'Consommer'],
            'CMMS.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'CMMS.UI.delete_confirm' => ['Eliminare definitivamente?', 'Delete permanently?', 'Endgültig löschen?', 'Supprimer définitivement ?'],
            'CMMS.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'CMMS.UI.edit_asset' => ['Modifica asset', 'Edit asset', 'Anlage bearbeiten', 'Modifier l’actif'],
            'CMMS.UI.edit_plan' => ['Modifica piano', 'Edit plan', 'Plan bearbeiten', 'Modifier le plan'],
            'CMMS.UI.edit_spare_part' => ['Modifica ricambio', 'Edit spare part', 'Ersatzteil bearbeiten', 'Modifier la pièce'],
            'CMMS.UI.evaluate_now' => ['Valuta i piani ora', 'Evaluate plans now', 'Pläne jetzt prüfen', 'Évaluer les plans maintenant'],
            'CMMS.UI.evaluate_reorders' => ['Verifica soglie di riordino', 'Check reorder thresholds', 'Nachbestellschwellen prüfen', 'Vérifier les seuils de réapprovisionnement'],
            'CMMS.UI.generate_wo' => ['Genera ordine', 'Generate order', 'Auftrag erzeugen', 'Générer l’ordre'],
            'CMMS.UI.move' => ['Sposta', 'Move', 'Verschieben', 'Déplacer'],
            'CMMS.UI.new_asset' => ['Nuovo asset', 'New asset', 'Neue Anlage', 'Nouvel actif'],
            'CMMS.UI.new_plan' => ['Nuovo piano', 'New plan', 'Neuer Plan', 'Nouveau plan'],
            'CMMS.UI.new_spare_part' => ['Nuovo ricambio', 'New spare part', 'Neues Ersatzteil', 'Nouvelle pièce'],
            'CMMS.UI.new_work_order' => ['Nuovo ordine', 'New work order', 'Neuer Auftrag', 'Nouvel ordre'],
            'CMMS.UI.open_wo' => ['Apri ordine', 'Open order', 'Auftrag öffnen', 'Ouvrir l’ordre'],
            'CMMS.UI.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'CMMS.UI.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'CMMS.UI.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'CMMS.UI.reading_submit' => ['Invia lettura', 'Submit reading', 'Zählerstand senden', 'Envoyer le relevé'],
            'CMMS.UI.report_breakdown' => ['Segnala guasto', 'Report breakdown', 'Störung melden', 'Signaler une panne'],
            'CMMS.UI.report_breakdown_submit' => ['Segnala', 'Report', 'Melden', 'Signaler'],
            'CMMS.UI.request_reorder' => ['Richiedi riordino', 'Request reorder', 'Nachbestellung anfordern', 'Demander un réapprovisionnement'],
            'CMMS.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'CMMS.UI.timer_start' => ['Avvia cronometro', 'Start timer', 'Stoppuhr starten', 'Démarrer le chronomètre'],
            'CMMS.UI.timer_stop' => ['Ferma cronometro', 'Stop timer', 'Stoppuhr anhalten', 'Arrêter le chronomètre'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'CMMS.UI.assigned' => ['Ordine assegnato.', 'Work order assigned.', 'Auftrag zugewiesen.', 'Ordre affecté.'],
            'CMMS.UI.breakdown_reported' => ['Guasto segnalato: ordine correttivo aperto.', 'Breakdown reported: corrective work order opened.', 'Störung gemeldet: korrektiver Auftrag eröffnet.', 'Panne signalée: ordre correctif ouvert.'],
            'CMMS.UI.deleted' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'CMMS.UI.evaluated' => ['Valutazione completata: {count} ordini generati.', 'Evaluation completed: {count} work orders generated.', 'Prüfung abgeschlossen: {count} Aufträge erzeugt.', 'Évaluation terminée: {count} ordres générés.'],
            'CMMS.UI.move_invalid' => ['Un asset non può essere spostato sotto se stesso o sotto un proprio discendente.', 'An asset cannot be moved below itself or one of its descendants.', 'Eine Anlage kann nicht unter sich selbst oder einen Nachfolger verschoben werden.', 'Un actif ne peut pas être déplacé sous lui-même ou sous l’un de ses descendants.'],
            'CMMS.UI.moved' => ['Asset spostato.', 'Asset moved.', 'Anlage verschoben.', 'Actif déplacé.'],
            'CMMS.UI.part_consumed' => ['Ricambio consumato e scorta aggiornata.', 'Part consumed and stock updated.', 'Ersatzteil verbraucht und Bestand aktualisiert.', 'Pièce consommée et stock mis à jour.'],
            'CMMS.UI.reading_saved' => ['Lettura registrata: {value}.', 'Reading recorded: {value}.', 'Zählerstand erfasst: {value}.', 'Relevé enregistré: {value}.'],
            'CMMS.UI.reorder_converted' => ['Riordino approvato e convertito in richiesta d’acquisto.', 'Reorder approved and converted to a purchase requisition.', 'Nachbestellung genehmigt und in Bestellanforderung umgewandelt.', 'Réapprovisionnement approuvé et converti en demande d’achat.'],
            'CMMS.UI.reorder_rejected' => ['Richiesta di riordino rifiutata.', 'Reorder request rejected.', 'Nachbestellanforderung abgelehnt.', 'Demande de réapprovisionnement refusée.'],
            'CMMS.UI.reorder_requested' => ['Richiesta di riordino creata.', 'Reorder request created.', 'Nachbestellanforderung erstellt.', 'Demande de réapprovisionnement créée.'],
            'CMMS.UI.reorders_evaluated' => ['Verifica completata: {count} nuove richieste.', 'Check completed: {count} new requests.', 'Prüfung abgeschlossen: {count} neue Anforderungen.', 'Vérification terminée: {count} nouvelles demandes.'],
            'CMMS.UI.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'CMMS.UI.timer_started' => ['Cronometro avviato.', 'Timer started.', 'Stoppuhr gestartet.', 'Chronomètre démarré.'],
            'CMMS.UI.timer_stopped' => ['Cronometro fermato: tempo registrato.', 'Timer stopped: time logged.', 'Stoppuhr angehalten: Zeit erfasst.', 'Chronomètre arrêté: temps enregistré.'],
            'CMMS.UI.transitioned' => ['Stato aggiornato.', 'Status updated.', 'Status aktualisiert.', 'Statut mis à jour.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'CMMS.V.ASSET_LEVEL.plant' => ['Stabilimento', 'Plant', 'Werk', 'Site'],
            'CMMS.V.ASSET_LEVEL.production_line' => ['Linea di produzione', 'Production line', 'Produktionslinie', 'Ligne de production'],
            'CMMS.V.ASSET_LEVEL.machine' => ['Macchina', 'Machine', 'Maschine', 'Machine'],
            'CMMS.V.ASSET_LEVEL.sub_assembly' => ['Sotto-assieme', 'Sub-assembly', 'Baugruppe', 'Sous-ensemble'],
            'CMMS.V.ASSET_LEVEL.component' => ['Componente', 'Component', 'Komponente', 'Composant'],
            'CMMS.V.CRITICALITY.low' => ['Bassa', 'Low', 'Niedrig', 'Faible'],
            'CMMS.V.CRITICALITY.medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'CMMS.V.CRITICALITY.high' => ['Alta', 'High', 'Hoch', 'Élevée'],
            'CMMS.V.CRITICALITY.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'CMMS.V.OPERATIONAL_STATUS.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'CMMS.V.OPERATIONAL_STATUS.in_maintenance' => ['In manutenzione', 'In maintenance', 'In Wartung', 'En maintenance'],
            'CMMS.V.OPERATIONAL_STATUS.standby' => ['In standby', 'Standby', 'Standby', 'En veille'],
            'CMMS.V.OPERATIONAL_STATUS.decommissioned' => ['Dismesso', 'Decommissioned', 'Außer Betrieb', 'Déclassé'],
            'CMMS.V.METER_TYPE.operating_hours' => ['Ore di funzionamento', 'Operating hours', 'Betriebsstunden', 'Heures de fonctionnement'],
            'CMMS.V.METER_TYPE.cycles' => ['Cicli', 'Cycles', 'Zyklen', 'Cycles'],
            'CMMS.V.METER_TYPE.kilometers' => ['Chilometri', 'Kilometers', 'Kilometer', 'Kilomètres'],
            'CMMS.V.METER_TYPE.custom' => ['Personalizzato', 'Custom', 'Benutzerdefiniert', 'Personnalisé'],
            'CMMS.V.READING_SOURCE.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'CMMS.V.READING_SOURCE.iot' => ['IoT', 'IoT', 'IoT', 'IoT'],
            'CMMS.V.READING_SOURCE.mes' => ['MES', 'MES', 'MES', 'MES'],
            'CMMS.V.TRIGGER_TYPE.time' => ['A calendario', 'Time based', 'Zeitbasiert', 'Calendaire'],
            'CMMS.V.TRIGGER_TYPE.usage' => ['A utilizzo', 'Usage based', 'Nutzungsbasiert', 'À l’usage'],
            'CMMS.V.TRIGGER_TYPE.hybrid' => ['Ibrido (il primo che scatta)', 'Hybrid (whichever comes first)', 'Hybrid (was zuerst eintritt)', 'Hybride (le premier atteint)'],
            'CMMS.V.TIME_UNIT.days' => ['giorni', 'days', 'Tage', 'jours'],
            'CMMS.V.TIME_UNIT.weeks' => ['settimane', 'weeks', 'Wochen', 'semaines'],
            'CMMS.V.TIME_UNIT.months' => ['mesi', 'months', 'Monate', 'mois'],
            'CMMS.V.TIME_UNIT.years' => ['anni', 'years', 'Jahre', 'ans'],
            'CMMS.V.TASK_TYPE.measurement' => ['Misura', 'Measurement', 'Messung', 'Mesure'],
            'CMMS.V.TASK_TYPE.boolean' => ['Controllo sì/no', 'Yes/no check', 'Ja/Nein-Prüfung', 'Contrôle oui/non'],
            'CMMS.V.TASK_TYPE.text' => ['Nota di testo', 'Text note', 'Textnotiz', 'Note texte'],
            'CMMS.V.WO_TYPE.preventive' => ['Preventiva', 'Preventive', 'Vorbeugend', 'Préventive'],
            'CMMS.V.WO_TYPE.predictive' => ['Programmata / predittiva', 'Scheduled / predictive', 'Geplant / vorausschauend', 'Planifiée / prédictive'],
            'CMMS.V.WO_TYPE.corrective' => ['Correttiva (guasto)', 'Corrective (breakdown)', 'Korrektiv (Störung)', 'Corrective (panne)'],
            'CMMS.V.WO_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'CMMS.V.WO_STATUS.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'CMMS.V.WO_STATUS.scheduled' => ['Pianificato', 'Scheduled', 'Geplant', 'Planifié'],
            'CMMS.V.WO_STATUS.in_progress' => ['In corso', 'In progress', 'In Arbeit', 'En cours'],
            'CMMS.V.WO_STATUS.waiting_parts' => ['In attesa ricambi', 'Waiting for parts', 'Wartet auf Teile', 'En attente de pièces'],
            'CMMS.V.WO_STATUS.completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'CMMS.V.WO_STATUS.closed' => ['Verificato e chiuso', 'Verified and closed', 'Geprüft und geschlossen', 'Vérifié et clôturé'],
            'CMMS.V.WO_STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'CMMS.V.WO_TRANSITION.draft' => ['Riporta in bozza', 'Back to draft', 'Zurück zum Entwurf', 'Remettre en brouillon'],
            'CMMS.V.WO_TRANSITION.open' => ['Apri / richiedi', 'Open / request', 'Öffnen / anfordern', 'Ouvrir / demander'],
            'CMMS.V.WO_TRANSITION.scheduled' => ['Pianifica', 'Schedule', 'Einplanen', 'Planifier'],
            'CMMS.V.WO_TRANSITION.in_progress' => ['Avvia lavoro', 'Start work', 'Arbeit beginnen', 'Démarrer le travail'],
            'CMMS.V.WO_TRANSITION.waiting_parts' => ['Metti in attesa ricambi', 'Wait for parts', 'Auf Teile warten', 'Attendre des pièces'],
            'CMMS.V.WO_TRANSITION.completed' => ['Completa', 'Complete', 'Abschließen', 'Terminer'],
            'CMMS.V.WO_TRANSITION.closed' => ['Verifica e chiudi', 'Verify and close', 'Prüfen und schließen', 'Vérifier et clôturer'],
            'CMMS.V.WO_TRANSITION.cancelled' => ['Annulla ordine', 'Cancel order', 'Auftrag stornieren', 'Annuler l’ordre'],
            'CMMS.V.PRIORITY.low' => ['Bassa', 'Low', 'Niedrig', 'Basse'],
            'CMMS.V.PRIORITY.normal' => ['Normale', 'Normal', 'Normal', 'Normale'],
            'CMMS.V.PRIORITY.high' => ['Alta', 'High', 'Hoch', 'Haute'],
            'CMMS.V.PRIORITY.emergency' => ['Emergenza / fermo linea', 'Emergency / line stop', 'Notfall / Linienstillstand', 'Urgence / arrêt de ligne'],
            'CMMS.V.REORDER_STATUS.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'CMMS.V.REORDER_STATUS.approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'CMMS.V.REORDER_STATUS.converted' => ['Convertita in richiesta d’acquisto', 'Converted to purchase requisition', 'In Bestellanforderung umgewandelt', 'Convertie en demande d’achat'],
            'CMMS.V.REORDER_STATUS.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Refusée'],
            'CMMS.V.REORDER_TRIGGER.work_order' => ['Ordine di manutenzione', 'Work order', 'Wartungsauftrag', 'Ordre de maintenance'],
            'CMMS.V.REORDER_TRIGGER.threshold' => ['Soglia di scorta', 'Stock threshold', 'Bestandsschwelle', 'Seuil de stock'],
            'CMMS.V.REORDER_TRIGGER.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'CMMS.V.HEALTH.ok' => ['OK', 'OK', 'OK', 'OK'],
            'CMMS.V.HEALTH.low' => ['Scorta bassa', 'Low stock', 'Niedriger Bestand', 'Stock bas'],
            'CMMS.V.HEALTH.critical' => ['Critica / esaurita', 'Critical / out of stock', 'Kritisch / nicht vorrätig', 'Critique / épuisé'],
            'CMMS.V.CAL_STATE.upcoming' => ['In programma', 'Upcoming', 'Anstehend', 'À venir'],
            'CMMS.V.CAL_STATE.due' => ['In scadenza', 'Due', 'Fällig', 'À échéance'],
            'CMMS.V.CAL_STATE.overdue' => ['In ritardo', 'Overdue', 'Überfällig', 'En retard'],
            'CMMS.V.CAL_STATE.generated' => ['Ordine generato', 'Order generated', 'Auftrag erzeugt', 'Ordre généré'],
            'CMMS.V.PARETO_BY.asset' => ['Per asset', 'By asset', 'Nach Anlage', 'Par actif'],
            'CMMS.V.PARETO_BY.cause' => ['Per causa', 'By cause', 'Nach Ursache', 'Par cause'],
        ];
    }
}
