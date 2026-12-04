<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the Industrial EAM / CMMS module (Mod 149, issue 395) in it / en / de / fr: navigation (NAV.EAM*), page titles
 * (PAGE_TITLE.EAM_*) and every interface text of the screens (EAM.UI.*): headings, buttons, table headers, placeholders, hints, empty states, toasts.
 * Each entry is [it, en, de, fr]. The texts of the errors, messages, enumerations, ISO 14224 codes, templates, registers and notifications (EAM.ERR / MSG /
 * ENUM / FC / TPL / REG / NOTIFY) are defined elsewhere and are not repeated here. Technical acronyms and regulations (EAM, CMMS, MRO, MTBF, MTTR, LOTO, QR,
 * KPI, IoT, ISO 14224, SUVA, EKAS, INAIL, D.Lgs. 81/08, Industria 4.0, Transizione 5.0) stay untranslated. Placeholders are written {name}.
 * These keys are served by the EAM dictionary (GET /api/v1/eam/dictionary) and, for NAV / PAGE_TITLE, by the frontend dictionary.
 */
final class EamUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::dashboard(),
            self::assets(),
            self::plans(),
            self::workOrders(),
            self::calendar(),
            self::spares(),
            self::safetyRegister(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.EAM' => ['Asset industriali (EAM)', 'Industrial assets (EAM)', 'Industrielle Anlagen (EAM)', 'Actifs industriels (EAM)'],
            'NAV.EAM_DASHBOARD' => ['Cruscotto KPI', 'KPI cockpit', 'KPI-Cockpit', 'Tableau de bord KPI'],
            'NAV.EAM_ASSETS' => ['Gerarchia asset', 'Asset hierarchy', 'Anlagenhierarchie', 'Hiérarchie des actifs'],
            'NAV.EAM_PLANS' => ['Piani preventivi', 'Preventive plans', 'Präventivpläne', 'Plans préventifs'],
            'NAV.EAM_WORK_ORDERS' => ['Ordini di lavoro', 'Work orders', 'Arbeitsaufträge', 'Ordres de travail'],
            'NAV.EAM_CALENDAR' => ['Calendario manutenzione e produzione', 'Maintenance and production calendar', 'Instandhaltungs- und Produktionskalender', 'Calendrier maintenance et production'],
            'NAV.EAM_SPARES' => ['Ricambi critici MRO', 'Critical MRO spares', 'Kritische MRO-Ersatzteile', 'Pièces de rechange critiques MRO'],
            'NAV.EAM_SAFETY_REGISTER' => ['Registro sicurezza', 'Safety register', 'Sicherheitsregister', 'Registre de sécurité'],
            'PAGE_TITLE.EAM_DASHBOARD' => ['Cruscotto KPI manutenzione industriale', 'Industrial maintenance KPI cockpit', 'KPI-Cockpit der industriellen Instandhaltung', 'Tableau de bord KPI de la maintenance industrielle'],
            'PAGE_TITLE.EAM_ASSETS' => ['Gerarchia funzionale degli asset', 'Functional asset hierarchy', 'Funktionale Anlagenhierarchie', 'Hiérarchie fonctionnelle des actifs'],
            'PAGE_TITLE.EAM_PLANS' => ['Piani di manutenzione preventiva', 'Preventive maintenance plans', 'Präventive Instandhaltungspläne', 'Plans de maintenance préventive'],
            'PAGE_TITLE.EAM_WORK_ORDERS' => ['Ordini di lavoro di manutenzione', 'Maintenance work orders', 'Instandhaltungsaufträge', 'Ordres de travail de maintenance'],
            'PAGE_TITLE.EAM_CALENDAR' => ['Calendario manutenzione e produzione', 'Maintenance and production calendar', 'Instandhaltungs- und Produktionskalender', 'Calendrier maintenance et production'],
            'PAGE_TITLE.EAM_SPARES' => ['Ricambi critici MRO', 'Critical MRO spares', 'Kritische MRO-Ersatzteile', 'Pièces de rechange critiques MRO'],
            'PAGE_TITLE.EAM_SAFETY_REGISTER' => ['Registro normativo sicurezza', 'Regulatory safety register', 'Regulatorisches Sicherheitsregister', 'Registre réglementaire de sécurité'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'EAM.UI.report_breakdown' => ['Segnala Guasto Bordo Linea', 'Report Line-Side Breakdown', 'Störung an der Linie melden', 'Signaler une panne en bord de ligne'],
            'EAM.UI.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'EAM.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'EAM.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'EAM.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'EAM.UI.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'EAM.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'EAM.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'EAM.UI.delete_confirm' => ['Eliminare definitivamente questo elemento?', 'Delete this item permanently?', 'Dieses Element endgültig löschen?', 'Supprimer définitivement cet élément ?'],
            'EAM.UI.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'EAM.UI.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'EAM.UI.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'EAM.UI.previous' => ['Precedente', 'Previous', 'Zurück', 'Précédent'],
            'EAM.UI.next' => ['Successiva', 'Next', 'Weiter', 'Suivant'],
            'EAM.UI.today' => ['Oggi', 'Today', 'Heute', 'Aujourd\'hui'],
            'EAM.UI.move_up' => ['Sposta su', 'Move up', 'Nach oben', 'Monter'],
            'EAM.UI.move_down' => ['Sposta giù', 'Move down', 'Nach unten', 'Descendre'],
            'EAM.UI.empty' => ['Nessun dato da mostrare.', 'Nothing to show.', 'Keine Daten vorhanden.', 'Aucune donnée à afficher.'],
            'EAM.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'EAM.UI.save_error' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L\'opération a échoué. Veuillez réessayer.'],
            'EAM.UI.select_placeholder' => ['Seleziona', 'Select', 'Auswählen', 'Sélectionner'],
            'EAM.UI.select_asset' => ['Seleziona un asset', 'Select an asset', 'Anlage auswählen', 'Sélectionner un actif'],
            'EAM.UI.select_item' => ['Seleziona un ricambio', 'Select a spare part', 'Ersatzteil auswählen', 'Sélectionner une pièce de rechange'],
            'EAM.UI.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'EAM.UI.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'EAM.UI.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'EAM.UI.date_range' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'EAM.UI.col_code' => ['Codice', 'Code', 'Code', 'Code'],
            'EAM.UI.col_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'EAM.UI.col_title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'EAM.UI.col_asset' => ['Asset', 'Asset', 'Anlage', 'Actif'],
            'EAM.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'EAM.UI.col_type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'EAM.UI.col_priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'EAM.UI.col_level' => ['Livello', 'Level', 'Ebene', 'Niveau'],
            'EAM.UI.col_criticality' => ['Criticità', 'Criticality', 'Kritikalität', 'Criticité'],
            'EAM.UI.col_active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'EAM.UI.col_flags' => ['Segnalazioni', 'Flags', 'Hinweise', 'Indicateurs'],
            'EAM.UI.col_downtime' => ['Fermo', 'Downtime', 'Stillstand', 'Arrêt'],
            'EAM.UI.col_item' => ['Ricambio', 'Spare part', 'Ersatzteil', 'Pièce de rechange'],
            'EAM.UI.col_outcome' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'EAM.UI.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'EAM.UI.overdue' => ['Scaduto', 'Overdue', 'Überfällig', 'En retard'],
            'EAM.UI.work_center' => ['Centro di lavoro', 'Work center', 'Arbeitsplatz', 'Poste de travail'],
            'EAM.UI.all_work_centers' => ['Tutti i centri di lavoro', 'All work centers', 'Alle Arbeitsplätze', 'Tous les postes de travail'],
            'EAM.UI.no_work_center' => ['Senza centro di lavoro', 'No work center', 'Ohne Arbeitsplatz', 'Sans poste de travail'],
            'EAM.UI.assigned_technician' => ['Tecnico assegnato', 'Assigned technician', 'Zugewiesener Techniker', 'Technicien affecté'],
            'EAM.UI.external_vendor' => ['Fornitore esterno', 'External vendor', 'Externer Lieferant', 'Fournisseur externe'],
            'EAM.UI.signature_placeholder' => ['Nome e cognome di chi firma', 'Full name of the signer', 'Vollständiger Name der unterzeichnenden Person', 'Nom complet du signataire'],
            'EAM.UI.cost_parts' => ['Ricambi', 'Parts', 'Ersatzteile', 'Pièces'],
            'EAM.UI.cost_labor' => ['Manodopera', 'Labor', 'Arbeit', 'Main-d\'œuvre'],
            'EAM.UI.cost_vendor' => ['Fornitore esterno', 'External vendor', 'Externer Lieferant', 'Fournisseur externe'],
            'EAM.UI.cost_total' => ['Costo totale', 'Total cost', 'Gesamtkosten', 'Coût total'],
            'EAM.UI.kpi_mtbf' => ['MTBF medio', 'Mean MTBF', 'Mittlere MTBF', 'MTBF moyen'],
            'EAM.UI.kpi_mttr' => ['MTTR medio', 'Mean MTTR', 'Mittlere MTTR', 'MTTR moyen'],
            'EAM.UI.kpi_availability' => ['Disponibilità flotta', 'Fleet availability', 'Flottenverfügbarkeit', 'Disponibilité du parc'],
            'EAM.UI.unit_strokes' => ['colpi', 'strokes', 'Hübe', 'coups'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'EAM.UI.dashboard_hint' => ['Disponibilità, MTBF/MTTR, guasti aperti, piani scaduti, ricambi critici e ispezioni in scadenza.', 'Availability, MTBF/MTTR, open breakdowns, overdue plans, critical spares and upcoming inspections.', 'Verfügbarkeit, MTBF/MTTR, offene Störungen, überfällige Pläne, kritische Ersatzteile und anstehende Prüfungen.', 'Disponibilité, MTBF/MTTR, pannes ouvertes, plans en retard, pièces critiques et inspections à venir.'],
            'EAM.UI.kpi_availability_hint' => ['Disponibilità media degli asset operativi.', 'Average availability of the operating assets.', 'Durchschnittliche Verfügbarkeit der betriebenen Anlagen.', 'Disponibilité moyenne des actifs en exploitation.'],
            'EAM.UI.kpi_assets_total' => ['{count} asset', '{count} assets', '{count} Anlagen', '{count} actifs'],
            'EAM.UI.kpi_mtbf_hint' => ['Tempo medio tra due guasti.', 'Mean time between failures.', 'Mittlere Zeit zwischen zwei Ausfällen.', 'Temps moyen entre deux pannes.'],
            'EAM.UI.kpi_mttr_hint' => ['Tempo medio di riparazione.', 'Mean time to repair.', 'Mittlere Reparaturzeit.', 'Temps moyen de réparation.'],
            'EAM.UI.kpi_open_breakdowns' => ['Guasti aperti', 'Open breakdowns', 'Offene Störungen', 'Pannes ouvertes'],
            'EAM.UI.kpi_overdue_plans' => ['Piani preventivi scaduti', 'Overdue preventive plans', 'Überfällige Präventivpläne', 'Plans préventifs en retard'],
            'EAM.UI.kpi_spares_below_min' => ['Ricambi critici sotto scorta minima', 'Critical spares below minimum', 'Kritische Ersatzteile unter Mindestbestand', 'Pièces critiques sous le stock minimum'],
            'EAM.UI.kpi_due_inspections' => ['Ispezioni in scadenza', 'Inspections due', 'Fällige Prüfungen', 'Inspections à échéance'],
            'EAM.UI.kpi_due_inspections_hint' => ['Entro 30 giorni.', 'Within 30 days.', 'Innerhalb von 30 Tagen.', 'Dans les 30 jours.'],
            'EAM.UI.chart_assets_by_status' => ['Asset per stato', 'Assets by status', 'Anlagen nach Status', 'Actifs par statut'],
            'EAM.UI.chart_open_wo_by_status' => ['Ordini di lavoro aperti per stato', 'Open work orders by status', 'Offene Arbeitsaufträge nach Status', 'Ordres de travail ouverts par statut'],
            'EAM.UI.chart_series_assets' => ['Asset', 'Assets', 'Anlagen', 'Actifs'],
            'EAM.UI.chart_series_work_orders' => ['Ordini di lavoro', 'Work orders', 'Arbeitsaufträge', 'Ordres de travail'],
            'EAM.UI.live_breakdowns_title' => ['Guasti in corso', 'Live breakdowns', 'Laufende Störungen', 'Pannes en cours'],
            'EAM.UI.no_live_breakdowns' => ['Nessun guasto in corso.', 'No breakdown in progress.', 'Keine Störung im Gange.', 'Aucune panne en cours.'],
            'EAM.UI.cost_alerts_title' => ['Costo di manutenzione contro valore di sostituzione', 'Maintenance cost vs replacement value', 'Instandhaltungskosten gegenüber Wiederbeschaffungswert', 'Coût de maintenance par rapport à la valeur de remplacement'],
            'EAM.UI.cost_alerts_hint' => ['Asset il cui costo annuo di manutenzione si avvicina al valore di sostituzione: valutare la sostituzione.', 'Assets whose yearly maintenance cost approaches the replacement value: consider replacing them.', 'Anlagen, deren jährliche Instandhaltungskosten sich dem Wiederbeschaffungswert nähern: Ersatz prüfen.', 'Actifs dont le coût annuel de maintenance approche la valeur de remplacement : envisager leur remplacement.'],
            'EAM.UI.no_cost_alerts' => ['Nessun asset oltre la soglia.', 'No asset above the threshold.', 'Keine Anlage über dem Schwellenwert.', 'Aucun actif au-dessus du seuil.'],
            'EAM.UI.col_annual_cost' => ['Costo annuo', 'Yearly cost', 'Jahreskosten', 'Coût annuel'],
            'EAM.UI.col_replacement_value' => ['Valore di sostituzione', 'Replacement value', 'Wiederbeschaffungswert', 'Valeur de remplacement'],
            'EAM.UI.col_cost_ratio' => ['Costo / valore', 'Cost / value', 'Kosten / Wert', 'Coût / valeur'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function assets(): array
    {
        return [
            'EAM.UI.assets_hint' => ['Stabilimento, reparto, linea, macchina e sottogruppo con criticità e stato in tempo reale.', 'Plant, department, line, machine and sub-assembly with criticality and live status.', 'Werk, Abteilung, Linie, Maschine und Baugruppe mit Kritikalität und Live-Status.', 'Usine, atelier, ligne, machine et sous-ensemble avec criticité et statut en temps réel.'],
            'EAM.UI.hierarchy' => ['Gerarchia', 'Hierarchy', 'Hierarchie', 'Hiérarchie'],
            'EAM.UI.empty_assets' => ['Nessun asset registrato. Crea il primo stabilimento.', 'No asset registered yet. Create the first plant.', 'Noch keine Anlage erfasst. Legen Sie das erste Werk an.', 'Aucun actif enregistré. Créez la première usine.'],
            'EAM.UI.select_asset_hint' => ['Seleziona un asset nella gerarchia per vedere contatori, KPI ed etichetta QR.', 'Select an asset in the hierarchy to see its counters, KPIs and QR label.', 'Wählen Sie eine Anlage in der Hierarchie, um Zähler, KPIs und QR-Etikett zu sehen.', 'Sélectionnez un actif dans la hiérarchie pour voir ses compteurs, KPI et étiquette QR.'],
            'EAM.UI.new_asset' => ['Nuovo asset', 'New asset', 'Neue Anlage', 'Nouvel actif'],
            'EAM.UI.edit_asset' => ['Modifica asset', 'Edit asset', 'Anlage bearbeiten', 'Modifier l\'actif'],
            'EAM.UI.add_child' => ['Aggiungi sotto-asset', 'Add child asset', 'Unteranlage hinzufügen', 'Ajouter un sous-actif'],
            'EAM.UI.asset_saved' => ['Asset {code} salvato.', 'Asset {code} saved.', 'Anlage {code} gespeichert.', 'Actif {code} enregistré.'],
            'EAM.UI.asset_deleted' => ['Asset {code} eliminato.', 'Asset {code} deleted.', 'Anlage {code} gelöscht.', 'Actif {code} supprimé.'],
            'EAM.UI.parent_asset' => ['Asset padre', 'Parent asset', 'Übergeordnete Anlage', 'Actif parent'],
            'EAM.UI.qr_tag' => ['Etichetta QR', 'QR tag', 'QR-Etikett', 'Étiquette QR'],
            'EAM.UI.qr_tag_placeholder' => ['Vuoto: generata come EAM:<codice>', 'Empty: generated as EAM:<code>', 'Leer: wird als EAM:<Code> erzeugt', 'Vide : générée sous la forme EAM:<code>'],
            'EAM.UI.manufacturer' => ['Costruttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'EAM.UI.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'EAM.UI.serial_number' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'EAM.UI.commissioning_date' => ['Data di messa in servizio', 'Commissioning date', 'Inbetriebnahmedatum', 'Date de mise en service'],
            'EAM.UI.fixed_asset_id' => ['Cespite collegato (ID)', 'Linked fixed asset (ID)', 'Verknüpftes Anlagegut (ID)', 'Immobilisation liée (ID)'],
            'EAM.UI.responsible_user' => ['Responsabile', 'Responsible person', 'Verantwortliche Person', 'Responsable'],
            'EAM.UI.jurisdiction' => ['Giurisdizione', 'Jurisdiction', 'Rechtsraum', 'Juridiction'],
            'EAM.UI.equipment_class' => ['Classe di apparecchiatura ISO 14224', 'ISO 14224 equipment class', 'ISO-14224-Geräteklasse', 'Classe d\'équipement ISO 14224'],
            'EAM.UI.replacement_value' => ['Valore di sostituzione', 'Replacement value', 'Wiederbeschaffungswert', 'Valeur de remplacement'],
            'EAM.UI.tax_credit_program' => ['Programma di credito d\'imposta', 'Tax credit programme', 'Steuergutschrift-Programm', 'Programme de crédit d\'impôt'],
            'EAM.UI.sworn_appraisal_reference' => ['Riferimento perizia giurata', 'Sworn appraisal reference', 'Referenz des beeideten Gutachtens', 'Référence de l\'expertise assermentée'],
            'EAM.UI.sworn_appraisal_date' => ['Data perizia giurata', 'Sworn appraisal date', 'Datum des beeideten Gutachtens', 'Date de l\'expertise assermentée'],
            'EAM.UI.appraisal_required_hint' => ['Per Industria 4.0 / Transizione 5.0 serve la perizia giurata: indica il riferimento, altrimenti l\'asset risulta non conforme.', 'Industria 4.0 / Transizione 5.0 needs the sworn appraisal: enter its reference, otherwise the asset is flagged as non-compliant.', 'Für Industria 4.0 / Transizione 5.0 ist das beeidete Gutachten erforderlich: Referenz angeben, sonst gilt die Anlage als nicht konform.', 'Industria 4.0 / Transizione 5.0 exige l\'expertise assermentée : indiquez sa référence, sinon l\'actif est signalé non conforme.'],
            'EAM.UI.tab_general' => ['Dati generali', 'General', 'Allgemein', 'Général'],
            'EAM.UI.tab_kpis' => ['KPI', 'KPIs', 'KPIs', 'KPI'],
            'EAM.UI.tab_qr' => ['Etichetta QR', 'QR label', 'QR-Etikett', 'Étiquette QR'],
            'EAM.UI.open_work_orders' => ['Ordini di lavoro aperti', 'Open work orders', 'Offene Arbeitsaufträge', 'Ordres de travail ouverts'],
            'EAM.UI.counters_title' => ['Contatori', 'Counters', 'Zähler', 'Compteurs'],
            'EAM.UI.counters_current' => ['Valori attuali: {hours} ore di funzionamento, {strokes} cicli / colpi.', 'Current values: {hours} running hours, {strokes} cycles / strokes.', 'Aktuelle Werte: {hours} Betriebsstunden, {strokes} Zyklen / Hübe.', 'Valeurs actuelles : {hours} heures de fonctionnement, {strokes} cycles / coups.'],
            'EAM.UI.counters_empty' => ['Inserisci almeno un contatore o una metrica.', 'Enter at least one counter or metric.', 'Geben Sie mindestens einen Zähler oder eine Kennzahl ein.', 'Saisissez au moins un compteur ou une mesure.'],
            'EAM.UI.counters_saved' => ['Contatori aggiornati.', 'Counters updated.', 'Zähler aktualisiert.', 'Compteurs mis à jour.'],
            'EAM.UI.counter_mode_set' => ['Imposta valore', 'Set value', 'Wert setzen', 'Définir la valeur'],
            'EAM.UI.counter_mode_add' => ['Aggiungi incremento', 'Add increment', 'Zuwachs addieren', 'Ajouter un incrément'],
            'EAM.UI.counter_source' => ['Fonte', 'Source', 'Quelle', 'Source'],
            'EAM.UI.recorded_at' => ['Rilevato il', 'Recorded at', 'Erfasst am', 'Relevé le'],
            'EAM.UI.record_counters' => ['Registra contatori', 'Record counters', 'Zähler erfassen', 'Enregistrer les compteurs'],
            'EAM.UI.running_hours' => ['Ore di funzionamento', 'Running hours', 'Betriebsstunden', 'Heures de fonctionnement'],
            'EAM.UI.cycles_stroke' => ['Cicli / colpi di produzione', 'Production cycles / strokes', 'Produktionszyklen / Hübe', 'Cycles / coups de production'],
            'EAM.UI.last_counter_at' => ['Ultimo rilevamento', 'Last reading', 'Letzte Erfassung', 'Dernier relevé'],
            'EAM.UI.iot_metrics' => ['Metriche IoT', 'IoT metrics', 'IoT-Messwerte', 'Mesures IoT'],
            'EAM.UI.iot_metric_key' => ['Chiave metrica', 'Metric key', 'Messwert-Schlüssel', 'Clé de mesure'],
            'EAM.UI.iot_metric_value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'EAM.UI.add_metric' => ['Aggiungi metrica', 'Add metric', 'Messwert hinzufügen', 'Ajouter une mesure'],
            'EAM.UI.kpi_breakdown_count' => ['Guasti', 'Breakdowns', 'Störungen', 'Pannes'],
            'EAM.UI.kpi_total_downtime' => ['Fermo totale: {time} h:min', 'Total downtime: {time} h:min', 'Gesamtstillstand: {time} Std:Min', 'Arrêt total : {time} h:min'],
            'EAM.UI.kpi_annual_cost' => ['Costo annuo di manutenzione', 'Yearly maintenance cost', 'Jährliche Instandhaltungskosten', 'Coût annuel de maintenance'],
            'EAM.UI.cost_ratio_hint' => ['Costo annuo rispetto al valore di sostituzione.', 'Yearly cost against the replacement value.', 'Jahreskosten im Verhältnis zum Wiederbeschaffungswert.', 'Coût annuel par rapport à la valeur de remplacement.'],
            'EAM.UI.recent_work_orders' => ['Ordini di lavoro recenti', 'Recent work orders', 'Letzte Arbeitsaufträge', 'Ordres de travail récents'],
            'EAM.UI.col_wo_number' => ['N. ordine', 'Order no.', 'Auftragsnr.', 'N° d\'ordre'],
            'EAM.UI.qr_label' => ['Etichetta QR dell\'asset {code}', 'QR label of asset {code}', 'QR-Etikett der Anlage {code}', 'Étiquette QR de l\'actif {code}'],
            'EAM.UI.qr_hint' => ['Stampa l\'etichetta e applicala alla macchina: scansionandola a bordo linea si segnala il guasto senza cercare l\'asset.', 'Print the label and attach it to the machine: scanning it at the line reports the breakdown without searching for the asset.', 'Etikett drucken und an der Maschine anbringen: Der Scan an der Linie meldet die Störung, ohne die Anlage zu suchen.', 'Imprimez l\'étiquette et collez-la sur la machine : en la scannant en bord de ligne, la panne est signalée sans chercher l\'actif.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function plans(): array
    {
        return [
            'EAM.UI.plans_hint' => ['Piani su calendario, ore di funzionamento, colpi di produzione o soglia IoT; checklist, kit ricambi e procedura LOTO.', 'Plans on calendar, running hours, production strokes or IoT threshold; checklist, spare parts kit and LOTO procedure.', 'Pläne nach Kalender, Betriebsstunden, Produktionshüben oder IoT-Schwellenwert; Checkliste, Ersatzteilkit und LOTO-Verfahren.', 'Plans selon le calendrier, les heures de fonctionnement, les coups de production ou un seuil IoT ; check-list, kit de pièces et procédure LOTO.'],
            'EAM.UI.new_plan' => ['Nuovo piano', 'New plan', 'Neuer Plan', 'Nouveau plan'],
            'EAM.UI.edit_plan' => ['Modifica piano', 'Edit plan', 'Plan bearbeiten', 'Modifier le plan'],
            'EAM.UI.plan_saved' => ['Piano {code} salvato.', 'Plan {code} saved.', 'Plan {code} gespeichert.', 'Plan {code} enregistré.'],
            'EAM.UI.plan_deleted' => ['Piano {code} eliminato.', 'Plan {code} deleted.', 'Plan {code} gelöscht.', 'Plan {code} supprimé.'],
            'EAM.UI.evaluate_now' => ['Valuta ora i piani', 'Evaluate plans now', 'Pläne jetzt auswerten', 'Évaluer les plans maintenant'],
            'EAM.UI.evaluate_result' => ['Valutati {evaluated} piani: generati {generated} ordini di lavoro, {skipped} saltati.', 'Evaluated {evaluated} plans: {generated} work orders generated, {skipped} skipped.', '{evaluated} Pläne ausgewertet: {generated} Arbeitsaufträge erzeugt, {skipped} übersprungen.', '{evaluated} plans évalués : {generated} ordres de travail générés, {skipped} ignorés.'],
            'EAM.UI.plans_filter' => ['Stato del piano', 'Plan state', 'Planstatus', 'État du plan'],
            'EAM.UI.filter_overdue' => ['Scaduti', 'Overdue', 'Überfällig', 'En retard'],
            'EAM.UI.filter_active' => ['Attivi', 'Active', 'Aktiv', 'Actifs'],
            'EAM.UI.filter_inactive' => ['Non attivi', 'Inactive', 'Inaktiv', 'Inactifs'],
            'EAM.UI.trigger_type' => ['Tipo di innesco', 'Trigger type', 'Auslösertyp', 'Type de déclencheur'],
            'EAM.UI.next_due' => ['Prossima scadenza', 'Next due', 'Nächste Fälligkeit', 'Prochaine échéance'],
            'EAM.UI.every_days' => ['Ogni {value} giorni', 'Every {value} days', 'Alle {value} Tage', 'Tous les {value} jours'],
            'EAM.UI.every_hours' => ['Ogni {value} ore di funzionamento', 'Every {value} running hours', 'Alle {value} Betriebsstunden', 'Toutes les {value} heures de fonctionnement'],
            'EAM.UI.every_strokes' => ['Ogni {value} colpi', 'Every {value} strokes', 'Alle {value} Hübe', 'Tous les {value} coups'],
            'EAM.UI.iot_rule' => ['Quando {metric} raggiunge {value}', 'When {metric} reaches {value}', 'Wenn {metric} den Wert {value} erreicht', 'Lorsque {metric} atteint {value}'],
            'EAM.UI.calendar_interval_days' => ['Intervallo (giorni)', 'Interval (days)', 'Intervall (Tage)', 'Intervalle (jours)'],
            'EAM.UI.hours_interval' => ['Intervallo (ore di funzionamento)', 'Interval (running hours)', 'Intervall (Betriebsstunden)', 'Intervalle (heures de fonctionnement)'],
            'EAM.UI.strokes_interval' => ['Intervallo (colpi di produzione)', 'Interval (production strokes)', 'Intervall (Produktionshübe)', 'Intervalle (coups de production)'],
            'EAM.UI.iot_threshold_value' => ['Valore soglia', 'Threshold value', 'Schwellenwert', 'Valeur seuil'],
            'EAM.UI.estimated_downtime_minutes' => ['Fermo stimato (minuti)', 'Estimated downtime (minutes)', 'Geschätzter Stillstand (Minuten)', 'Arrêt estimé (minutes)'],
            'EAM.UI.checklist' => ['Checklist di intervento', 'Task checklist', 'Arbeits-Checkliste', 'Check-list d\'intervention'],
            'EAM.UI.checklist_step' => ['Attività da eseguire', 'Task to perform', 'Auszuführende Tätigkeit', 'Tâche à exécuter'],
            'EAM.UI.mandatory' => ['Obbligatoria', 'Mandatory', 'Pflicht', 'Obligatoire'],
            'EAM.UI.add_step' => ['Aggiungi passo', 'Add step', 'Schritt hinzufügen', 'Ajouter une étape'],
            'EAM.UI.spare_parts_kit' => ['Kit ricambi MRO', 'MRO spare parts kit', 'MRO-Ersatzteilkit', 'Kit de pièces de rechange MRO'],
            'EAM.UI.add_kit_item' => ['Aggiungi ricambio', 'Add spare part', 'Ersatzteil hinzufügen', 'Ajouter une pièce'],
            'EAM.UI.loto_procedure' => ['Procedura di blocco LOTO', 'LOTO lockout procedure', 'LOTO-Verriegelungsverfahren', 'Procédure de consignation LOTO'],
            'EAM.UI.requires_loto' => ['Richiede LOTO', 'Requires LOTO', 'LOTO erforderlich', 'LOTO requis'],
            'EAM.UI.loto_template' => ['Modello di procedura', 'Procedure template', 'Verfahrensvorlage', 'Modèle de procédure'],
            'EAM.UI.loto_step' => ['Passo della procedura LOTO', 'LOTO procedure step', 'Schritt des LOTO-Verfahrens', 'Étape de la procédure LOTO'],
            'EAM.UI.loto_notes' => ['Note sulla procedura', 'Procedure notes', 'Hinweise zum Verfahren', 'Notes sur la procédure'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function workOrders(): array
    {
        return [
            'EAM.UI.work_orders_hint' => ['Tabella o lavagna Kanban per stato; da qui si apre il dettaglio con LOTO, ricambi e chiusura.', 'Table or Kanban board by status; open the detail for LOTO, spare parts and closing.', 'Tabelle oder Kanban-Board nach Status; im Detail LOTO, Ersatzteile und Abschluss.', 'Tableau ou tableau Kanban par statut ; ouvrez le détail pour le LOTO, les pièces et la clôture.'],
            'EAM.UI.work_order' => ['Ordine di lavoro', 'Work order', 'Arbeitsauftrag', 'Ordre de travail'],
            'EAM.UI.new_work_order' => ['Nuovo ordine di lavoro', 'New work order', 'Neuer Arbeitsauftrag', 'Nouvel ordre de travail'],
            'EAM.UI.view_table' => ['Tabella', 'Table', 'Tabelle', 'Tableau'],
            'EAM.UI.view_board' => ['Kanban', 'Kanban', 'Kanban', 'Kanban'],
            'EAM.UI.wo_search_placeholder' => ['Numero ordine o descrizione', 'Order number or description', 'Auftragsnummer oder Beschreibung', 'Numéro d\'ordre ou description'],
            'EAM.UI.scheduled_for' => ['Pianificato per', 'Scheduled for', 'Geplant für', 'Planifié pour'],
            'EAM.UI.started_at' => ['Avviato il', 'Started at', 'Gestartet am', 'Démarré le'],
            'EAM.UI.completed_at' => ['Completato il', 'Completed at', 'Abgeschlossen am', 'Terminé le'],
            'EAM.UI.plan' => ['Piano', 'Plan', 'Plan', 'Plan'],
            'EAM.UI.reported_via' => ['Segnalato tramite', 'Reported via', 'Gemeldet über', 'Signalé via'],
            'EAM.UI.via_qr' => ['Codice QR a bordo linea', 'QR code at the line', 'QR-Code an der Linie', 'Code QR en bord de ligne'],
            'EAM.UI.via_terminal' => ['Terminale di linea', 'Line terminal', 'Linienterminal', 'Terminal de ligne'],
            'EAM.UI.via_api' => ['Integrazione (API)', 'Integration (API)', 'Integration (API)', 'Intégration (API)'],
            'EAM.UI.via_manual' => ['Inserimento manuale', 'Manual entry', 'Manuelle Eingabe', 'Saisie manuelle'],
            'EAM.UI.via_plan' => ['Piano preventivo', 'Preventive plan', 'Präventivplan', 'Plan préventif'],
            'EAM.UI.failure_description' => ['Descrizione del guasto', 'Failure description', 'Störungsbeschreibung', 'Description de la panne'],
            'EAM.UI.failure_code' => ['Modo di guasto ISO 14224', 'ISO 14224 failure mode', 'ISO-14224-Ausfallart', 'Mode de défaillance ISO 14224'],
            'EAM.UI.failure_code_optional' => ['Modo di guasto ISO 14224 (facoltativo)', 'ISO 14224 failure mode (optional)', 'ISO-14224-Ausfallart (optional)', 'Mode de défaillance ISO 14224 (facultatif)'],
            'EAM.UI.failure_mode_required' => ['Modo di guasto ISO 14224 (obbligatorio per i guasti)', 'ISO 14224 failure mode (required for breakdowns)', 'ISO-14224-Ausfallart (bei Störungen erforderlich)', 'Mode de défaillance ISO 14224 (obligatoire pour les pannes)'],
            'EAM.UI.fc_failure_mode' => ['Modo di guasto', 'Failure mode', 'Ausfallart', 'Mode de défaillance'],
            'EAM.UI.fc_mechanism_family' => ['Famiglia del meccanismo di guasto', 'Failure mechanism family', 'Ausfallmechanismus-Familie', 'Famille de mécanisme de défaillance'],
            'EAM.UI.fc_mechanism' => ['Meccanismo di guasto', 'Failure mechanism', 'Ausfallmechanismus', 'Mécanisme de défaillance'],
            'EAM.UI.fc_cause' => ['Causa del guasto', 'Failure cause', 'Ausfallursache', 'Cause de la défaillance'],
            'EAM.UI.breakdown_title' => ['Segnala Guasto Bordo Linea', 'Report Line-Side Breakdown', 'Störung an der Linie melden', 'Signaler une panne en bord de ligne'],
            'EAM.UI.breakdown_submit' => ['Segnala guasto e ferma la macchina', 'Report breakdown and stop the machine', 'Störung melden und Maschine stoppen', 'Signaler la panne et arrêter la machine'],
            'EAM.UI.breakdown_reported' => ['Guasto segnalato: ordine di lavoro {number}.', 'Breakdown reported: work order {number}.', 'Störung gemeldet: Arbeitsauftrag {number}.', 'Panne signalée : ordre de travail {number}.'],
            'EAM.UI.downtime_running' => ['Fermo macchina in corso', 'Machine downtime running', 'Maschinenstillstand läuft', 'Arrêt machine en cours'],
            'EAM.UI.downtime_hint' => ['Il cronometro parte dal momento della segnalazione e si ferma al riavvio della macchina.', 'The clock starts when the breakdown is reported and stops when the machine restarts.', 'Die Uhr startet mit der Meldung und stoppt beim Neustart der Maschine.', 'Le chronomètre démarre au signalement et s\'arrête au redémarrage de la machine.'],
            'EAM.UI.open_work_order' => ['Apri l\'ordine di lavoro', 'Open the work order', 'Arbeitsauftrag öffnen', 'Ouvrir l\'ordre de travail'],
            'EAM.UI.open_existing_breakdown' => ['Apri il guasto già aperto', 'Open the breakdown that is already open', 'Bereits offene Störung öffnen', 'Ouvrir la panne déjà ouverte'],
            'EAM.UI.qr_scan_label' => ['Codice QR della macchina', 'Machine QR code', 'QR-Code der Maschine', 'Code QR de la machine'],
            'EAM.UI.qr_scan_placeholder' => ['Scansiona o incolla il codice, es. EAM:PR-01', 'Scan or paste the code, e.g. EAM:PR-01', 'Code scannen oder einfügen, z. B. EAM:PR-01', 'Scannez ou collez le code, p. ex. EAM:PR-01'],
            'EAM.UI.qr_resolve' => ['Trova asset', 'Find asset', 'Anlage finden', 'Trouver l\'actif'],
            'EAM.UI.or_select_asset' => ['Oppure scegli l\'asset', 'Or pick the asset', 'Oder Anlage wählen', 'Ou choisissez l\'actif'],
            'EAM.UI.assign' => ['Assegna', 'Assign', 'Zuweisen', 'Affecter'],
            'EAM.UI.action_start' => ['Avvia lavoro', 'Start work', 'Arbeit starten', 'Démarrer le travail'],
            'EAM.UI.action_pending_parts' => ['In attesa di ricambi', 'Wait for parts', 'Auf Ersatzteile warten', 'En attente de pièces'],
            'EAM.UI.action_complete' => ['Completa', 'Complete', 'Abschliessen', 'Terminer'],
            'EAM.UI.action_verify_close' => ['Verifica e chiudi', 'Verify and close', 'Prüfen und schliessen', 'Vérifier et clôturer'],
            'EAM.UI.action_cancel' => ['Annulla ordine', 'Cancel order', 'Auftrag stornieren', 'Annuler l\'ordre'],
            'EAM.UI.cancel_reason' => ['Motivo dell\'annullamento', 'Reason for cancelling', 'Stornierungsgrund', 'Motif de l\'annulation'],
            'EAM.UI.cancel_confirm' => ['Conferma annullamento', 'Confirm cancellation', 'Stornierung bestätigen', 'Confirmer l\'annulation'],
            'EAM.UI.start_blocked_loto' => ['L\'avvio è bloccato finché il permesso LOTO non è firmato.', 'Starting is blocked until the LOTO permit is signed.', 'Der Start ist gesperrt, bis die LOTO-Freigabe unterschrieben ist.', 'Le démarrage est bloqué tant que le permis LOTO n\'est pas signé.'],
            'EAM.UI.loto_signoff' => ['Firma della procedura LOTO', 'LOTO sign-off', 'LOTO-Freigabe', 'Validation LOTO'],
            'EAM.UI.loto_required_hint' => ['Esegui e spunta tutti i passi di blocco/etichettatura, poi firma: solo allora si può avviare il lavoro.', 'Carry out and tick every lockout / tagout step, then sign: only then can the work start.', 'Alle Verriegelungs-/Kennzeichnungsschritte ausführen und abhaken, dann unterschreiben: erst dann darf die Arbeit beginnen.', 'Exécutez et cochez toutes les étapes de consignation, puis signez : le travail ne peut démarrer qu\'ensuite.'],
            'EAM.UI.loto_signed' => ['LOTO firmato', 'LOTO signed', 'LOTO unterschrieben', 'LOTO signé'],
            'EAM.UI.loto_signed_by' => ['Firmato da {name} il {date}.', 'Signed by {name} on {date}.', 'Unterschrieben von {name} am {date}.', 'Signé par {name} le {date}.'],
            'EAM.UI.loto_sign' => ['Firma il permesso LOTO', 'Sign the LOTO permit', 'LOTO-Freigabe unterschreiben', 'Signer le permis LOTO'],
            'EAM.UI.loto_signature' => ['Firma (nome e cognome)', 'Signature (full name)', 'Unterschrift (vollständiger Name)', 'Signature (nom complet)'],
            'EAM.UI.padlock_reference' => ['Riferimento lucchetto', 'Padlock reference', 'Vorhängeschloss-Referenz', 'Référence du cadenas'],
            'EAM.UI.photo_references' => ['Riferimenti foto', 'Photo references', 'Foto-Referenzen', 'Références photo'],
            'EAM.UI.photo_reference_placeholder' => ['Codice o nome del file della foto', 'Photo code or file name', 'Foto-Code oder Dateiname', 'Code ou nom de fichier de la photo'],
            'EAM.UI.execution_checklist' => ['Checklist di esecuzione', 'Execution checklist', 'Ausführungs-Checkliste', 'Check-list d\'exécution'],
            'EAM.UI.spare_parts' => ['Ricambi', 'Spare parts', 'Ersatzteile', 'Pièces de rechange'],
            'EAM.UI.reserved_qty' => ['Riservata', 'Reserved', 'Reserviert', 'Réservée'],
            'EAM.UI.consumed_qty' => ['Consumata', 'Consumed', 'Verbraucht', 'Consommée'],
            'EAM.UI.unit_cost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'EAM.UI.consume_parts' => ['Consuma ricambi', 'Consume spare parts', 'Ersatzteile verbrauchen', 'Consommer des pièces'],
            'EAM.UI.consume_submit' => ['Registra consumo', 'Record consumption', 'Verbrauch buchen', 'Enregistrer la consommation'],
            'EAM.UI.signatures' => ['Firme digitali', 'Digital signatures', 'Digitale Unterschriften', 'Signatures numériques'],
            'EAM.UI.complete_title' => ['Completa ordine di lavoro', 'Complete work order', 'Arbeitsauftrag abschliessen', 'Terminer l\'ordre de travail'],
            'EAM.UI.complete_submit' => ['Firma e completa', 'Sign and complete', 'Unterschreiben und abschliessen', 'Signer et terminer'],
            'EAM.UI.root_cause' => ['Analisi della causa radice', 'Root cause analysis', 'Ursachenanalyse', 'Analyse des causes profondes'],
            'EAM.UI.resolution_notes' => ['Note di risoluzione', 'Resolution notes', 'Lösungshinweise', 'Notes de résolution'],
            'EAM.UI.labor_hours' => ['Ore di manodopera interna', 'Internal labor hours', 'Interne Arbeitsstunden', 'Heures de main-d\'œuvre interne'],
            'EAM.UI.labor_cost' => ['Costo manodopera interna', 'Internal labor cost', 'Interne Arbeitskosten', 'Coût de la main-d\'œuvre interne'],
            'EAM.UI.vendor_cost' => ['Costo fornitore esterno', 'External vendor cost', 'Kosten des externen Lieferanten', 'Coût du fournisseur externe'],
            'EAM.UI.machine_restarted_at' => ['Macchina riavviata il', 'Machine restarted at', 'Maschine neu gestartet am', 'Machine redémarrée le'],
            'EAM.UI.operator_signature' => ['Firma dell\'operatore', 'Operator signature', 'Unterschrift des Bedieners', 'Signature de l\'opérateur'],
            'EAM.UI.technician_signature' => ['Firma del tecnico', 'Technician signature', 'Unterschrift des Technikers', 'Signature du technicien'],
            'EAM.UI.inspection_block' => ['Esito dell\'ispezione di sicurezza', 'Safety inspection outcome', 'Ergebnis der Sicherheitsprüfung', 'Résultat de l\'inspection de sécurité'],
            'EAM.UI.record_inspection' => ['Registra nel registro di sicurezza', 'Record in the safety register', 'Im Sicherheitsregister erfassen', 'Enregistrer dans le registre de sécurité'],
            'EAM.UI.inspector_name' => ['Ispettore', 'Inspector', 'Prüfer', 'Inspecteur'],
            'EAM.UI.inspector_body' => ['Abilitazione o ente dell\'ispettore', 'Inspector licence or body', 'Zulassung oder Stelle des Prüfers', 'Habilitation ou organisme de l\'inspecteur'],
            'EAM.UI.next_inspection_date' => ['Prossima ispezione obbligatoria', 'Next mandatory inspection', 'Nächste Pflichtprüfung', 'Prochaine inspection obligatoire'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function calendar(): array
    {
        return [
            'EAM.UI.calendar_hint' => ['Manutenzione, guasti e controlli di sicurezza sovrapposti alla produzione per centro di lavoro.', 'Maintenance, breakdowns and safety inspections laid over production by work center.', 'Instandhaltung, Störungen und Sicherheitsprüfungen über der Produktion je Arbeitsplatz.', 'Maintenance, pannes et contrôles de sécurité superposés à la production par poste de travail.'],
            'EAM.UI.calendar_span' => ['Durata', 'Span', 'Zeitspanne', 'Durée'],
            'EAM.UI.span_week' => ['1 settimana', '1 week', '1 Woche', '1 semaine'],
            'EAM.UI.span_two_weeks' => ['2 settimane', '2 weeks', '2 Wochen', '2 semaines'],
            'EAM.UI.span_four_weeks' => ['4 settimane', '4 weeks', '4 Wochen', '4 semaines'],
            'EAM.UI.cal_kind_production' => ['Produzione', 'Production', 'Produktion', 'Production'],
            'EAM.UI.cal_kind_preventive' => ['Manutenzione preventiva', 'Preventive maintenance', 'Präventive Instandhaltung', 'Maintenance préventive'],
            'EAM.UI.cal_kind_breakdown' => ['Guasto', 'Breakdown', 'Störung', 'Panne'],
            'EAM.UI.cal_kind_safety_inspection' => ['Ispezione di sicurezza', 'Safety inspection', 'Sicherheitsprüfung', 'Inspection de sécurité'],
            'EAM.UI.cal_kind_capacity_block' => ['Blocco di capacità', 'Capacity block', 'Kapazitätssperre', 'Blocage de capacité'],
            'EAM.UI.cal_conflict' => ['Conflitto: la produzione è pianificata durante una manutenzione', 'Conflict: production is planned during maintenance', 'Konflikt: Produktion ist während einer Wartung geplant', 'Conflit : la production est planifiée pendant une maintenance'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function spares(): array
    {
        return [
            'EAM.UI.spares_hint' => ['Scorta dei ricambi critici rispetto alla soglia minima, con riordino e tempi di consegna.', 'Critical spare stock against the minimum threshold, with reorder and lead time.', 'Bestand kritischer Ersatzteile gegenüber dem Mindestbestand, mit Nachbestellung und Lieferzeit.', 'Stock des pièces critiques par rapport au seuil minimum, avec réapprovisionnement et délai.'],
            'EAM.UI.new_spare' => ['Nuovo ricambio critico', 'New critical spare', 'Neues kritisches Ersatzteil', 'Nouvelle pièce critique'],
            'EAM.UI.edit_spare' => ['Modifica ricambio critico', 'Edit critical spare', 'Kritisches Ersatzteil bearbeiten', 'Modifier la pièce critique'],
            'EAM.UI.spare_saved' => ['Ricambio critico salvato.', 'Critical spare saved.', 'Kritisches Ersatzteil gespeichert.', 'Pièce critique enregistrée.'],
            'EAM.UI.spare_deleted' => ['Ricambio critico eliminato.', 'Critical spare deleted.', 'Kritisches Ersatzteil gelöscht.', 'Pièce critique supprimée.'],
            'EAM.UI.only_low' => ['Solo sotto scorta', 'Only below stock', 'Nur unter Bestand', 'Seulement sous le stock'],
            'EAM.UI.col_health' => ['Stato scorta', 'Stock health', 'Bestandsstatus', 'État du stock'],
            'EAM.UI.col_stock' => ['Giacenza e minimo', 'Stock and minimum', 'Bestand und Minimum', 'Stock et minimum'],
            'EAM.UI.stock_bar_label' => ['Giacenza {onHand}, minimo {min}', 'On hand {onHand}, minimum {min}', 'Bestand {onHand}, Minimum {min}', 'En stock {onHand}, minimum {min}'],
            'EAM.UI.spares_summary' => ['{out} esauriti, {low} sotto scorta.', '{out} out of stock, {low} low.', '{out} nicht lieferbar, {low} knapp.', '{out} en rupture, {low} bas.'],
            'EAM.UI.min_stock' => ['Scorta minima', 'Minimum stock', 'Mindestbestand', 'Stock minimum'],
            'EAM.UI.reorder_qty' => ['Quantità di riordino', 'Reorder quantity', 'Nachbestellmenge', 'Quantité de réapprovisionnement'],
            'EAM.UI.lead_time_days' => ['Tempo di consegna (giorni)', 'Lead time (days)', 'Lieferzeit (Tage)', 'Délai de livraison (jours)'],
            'EAM.UI.critical_spare' => ['Ricambio critico', 'Critical spare', 'Kritisches Ersatzteil', 'Pièce critique'],
            'EAM.UI.available_qty' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'EAM.UI.reorder_status' => ['Riordino', 'Reorder', 'Nachbestellung', 'Réapprovisionnement'],
            'EAM.UI.reorder_reorder_needed' => ['Da riordinare', 'Reorder needed', 'Nachbestellen', 'À réapprovisionner'],
            'EAM.UI.reorder_ordered' => ['Ordinato', 'Ordered', 'Bestellt', 'Commandé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function safetyRegister(): array
    {
        return [
            'EAM.UI.safety_hint' => ['Ispezioni obbligatorie, registro firmato e hash di integrità per Svizzera e Italia.', 'Mandatory inspections, signed register and integrity hash for Switzerland and Italy.', 'Pflichtprüfungen, signiertes Register und Integritäts-Hash für die Schweiz und Italien.', 'Inspections obligatoires, registre signé et hash d\'intégrité pour la Suisse et l\'Italie.'],
            'EAM.UI.juris_title_CH_SUVA' => ['Svizzera: SUVA / CFSL / OMacch', 'Switzerland: SUVA / CFSL / OMacch', 'Schweiz: SUVA / EKAS / VUV', 'Suisse : SUVA / CFST / OPA'],
            'EAM.UI.juris_title_IT_DLGS81' => ['Italia: D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0', 'Italy: D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0', 'Italien: D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0', 'Italie : D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0'],
            'EAM.UI.juris_note_CH_SUVA' => ['Controlli periodici delle attrezzature di lavoro secondo SUVA ed EKAS, con registro delle verifiche e firma dell\'ispettore.', 'Periodic checks of work equipment under SUVA and EKAS, with a register of the checks and the inspector\'s signature.', 'Periodische Prüfungen der Arbeitsmittel nach SUVA und EKAS, mit Prüfregister und Unterschrift des Prüfers.', 'Contrôles périodiques des équipements de travail selon la SUVA et la CFST, avec registre des vérifications et signature de l\'inspecteur.'],
            'EAM.UI.juris_note_IT_DLGS81' => ['Verifiche periodiche delle attrezzature (Art. 71 D.Lgs. 81/08) con ASL o ARPA, e perizia per i beni agevolati Industria 4.0 / Transizione 5.0.', 'Periodic equipment checks (Art. 71 D.Lgs. 81/08) with ASL or ARPA, and the appraisal for assets under Industria 4.0 / Transizione 5.0.', 'Periodische Prüfungen der Arbeitsmittel (Art. 71 D.Lgs. 81/08) durch ASL oder ARPA und Gutachten für Anlagen unter Industria 4.0 / Transizione 5.0.', 'Vérifications périodiques des équipements (Art. 71 D.Lgs. 81/08) avec l\'ASL ou l\'ARPA, et expertise pour les biens relevant d\'Industria 4.0 / Transizione 5.0.'],
            'EAM.UI.upcoming_inspections' => ['Prossime ispezioni', 'Upcoming inspections', 'Anstehende Prüfungen', 'Inspections à venir'],
            'EAM.UI.inspection_type' => ['Tipo di ispezione', 'Inspection type', 'Prüfungsart', 'Type d\'inspection'],
            'EAM.UI.days_to_due' => ['{days} giorni alla scadenza', '{days} days to due', 'In {days} Tagen fällig', '{days} jours avant l\'échéance'],
            'EAM.UI.findings' => ['Rilievi', 'Findings', 'Feststellungen', 'Constats'],
            'EAM.UI.finding_missing_appraisal' => ['Perizia giurata mancante', 'Sworn appraisal missing', 'Beeidetes Gutachten fehlt', 'Expertise assermentée manquante'],
            'EAM.UI.schedule_overdue' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            'EAM.UI.schedule_due_soon' => ['In scadenza', 'Due soon', 'Bald fällig', 'Bientôt due'],
            'EAM.UI.schedule_ok' => ['In regola', 'Up to date', 'In Ordnung', 'À jour'],
            'EAM.UI.signed_register' => ['Registro firmato', 'Signed register', 'Signiertes Register', 'Registre signé'],
            'EAM.UI.col_signed_at' => ['Firmato il', 'Signed at', 'Unterschrieben am', 'Signé le'],
            'EAM.UI.entry_hash' => ['Hash della voce', 'Entry hash', 'Hash des Eintrags', 'Hash de l\'entrée'],
            'EAM.UI.previous_hash' => ['Hash della voce precedente', 'Previous entry hash', 'Hash des vorherigen Eintrags', 'Hash de l\'entrée précédente'],
            'EAM.UI.digital_signature' => ['Firma digitale', 'Digital signature', 'Digitale Signatur', 'Signature numérique'],
            'EAM.UI.export_pdf' => ['Scarica PDF del registro', 'Download register PDF', 'Register-PDF herunterladen', 'Télécharger le PDF du registre'],
            'EAM.UI.export_done' => ['PDF del registro scaricato.', 'Register PDF downloaded.', 'Register-PDF heruntergeladen.', 'PDF du registre téléchargé.'],
            'EAM.UI.export_error' => ['Impossibile scaricare il PDF.', 'The PDF could not be downloaded.', 'Das PDF konnte nicht heruntergeladen werden.', 'Impossible de télécharger le PDF.'],
            'EAM.UI.record_inspection_title' => ['Registra ispezione', 'Record inspection', 'Prüfung erfassen', 'Enregistrer une inspection'],
            'EAM.UI.inspection_recorded' => ['Ispezione registrata e firmata.', 'Inspection recorded and signed.', 'Prüfung erfasst und signiert.', 'Inspection enregistrée et signée.'],
            'EAM.UI.checklist_template' => ['Modello di checklist', 'Checklist template', 'Checklisten-Vorlage', 'Modèle de check-list'],
            'EAM.UI.sign_and_record' => ['Firma e registra', 'Sign and record', 'Unterschreiben und erfassen', 'Signer et enregistrer'],
            'EAM.UI.schedules' => ['Scadenziario delle ispezioni', 'Inspection schedule', 'Prüfplan', 'Calendrier des inspections'],
            'EAM.UI.new_schedule' => ['Nuova scadenza', 'New schedule', 'Neuer Prüftermin', 'Nouvelle échéance'],
            'EAM.UI.edit_schedule' => ['Modifica scadenza', 'Edit schedule', 'Prüftermin bearbeiten', 'Modifier l\'échéance'],
            'EAM.UI.schedule_saved' => ['Scadenza salvata.', 'Schedule saved.', 'Prüftermin gespeichert.', 'Échéance enregistrée.'],
            'EAM.UI.schedule_deleted' => ['Scadenza eliminata.', 'Schedule deleted.', 'Prüftermin gelöscht.', 'Échéance supprimée.'],
            'EAM.UI.regulation_reference' => ['Riferimento normativo', 'Regulation reference', 'Rechtsgrundlage', 'Référence réglementaire'],
            'EAM.UI.inspecting_body' => ['Ente ispettivo', 'Inspecting body', 'Prüfstelle', 'Organisme d\'inspection'],
            'EAM.UI.interval_months' => ['Intervallo (mesi)', 'Interval (months)', 'Intervall (Monate)', 'Intervalle (mois)'],
            'EAM.UI.last_inspected_on' => ['Ultima ispezione', 'Last inspected on', 'Zuletzt geprüft am', 'Dernière inspection le'],
        ];
    }
}
