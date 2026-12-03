<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the integrated QMS + CMMS module (Mod 066, issue #199): navigation and page titles, the overview dashboard with its KPI cards and alerts,
 * the inspection plan builder, the inspection execution with the live tolerance verdict, the non-conformities, the 8D and CAPA workspace, the instrument
 * registry, the plant assets, the maintenance plans with the condition monitoring rules and the work orders.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Acronyms (ISO 9001, IATF 16949, GMP, 8D, CAPA, NCR, FMEA, AQL, LOTO, MTBF, MTTR, FPY, COPQ, LSL, USL, PM) stay untranslated.
 * The enumeration labels (QMC.V.*), the alert labels (QMC.ALERT.*), the API messages (QMC.MSG.*) and the validation errors (QMC.ERR.*) are seeded by
 * the quality-maintenance API module (QualityMaintenanceCatalogTranslations) and are not repeated here.
 */
final class QualityMaintenanceUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::overview(),
            self::inspectionPlans(),
            self::inspections(),
            self::ncrs(),
            self::eightD(),
            self::instruments(),
            self::assets(),
            self::maintenancePlans(),
            self::workOrders(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.QMC' => ['Qualità e manutenzione', 'Quality and maintenance', 'Qualität und Instandhaltung', 'Qualité et maintenance'],
            'NAV.QMC_OVERVIEW' => ['Panoramica', 'Overview', 'Übersicht', 'Vue d’ensemble'],
            'NAV.QMC_INSPECTION_PLANS' => ['Piani di controllo', 'Inspection plans', 'Prüfpläne', 'Plans de contrôle'],
            'NAV.QMC_INSPECTIONS' => ['Ispezioni', 'Inspections', 'Prüfungen', 'Inspections'],
            'NAV.QMC_NCRS' => ['Non conformità', 'Non-conformities', 'Abweichungen', 'Non-conformités'],
            'NAV.QMC_EIGHT_D' => ['8D e CAPA', '8D and CAPA', '8D und CAPA', '8D et CAPA'],
            'NAV.QMC_INSTRUMENTS' => ['Strumenti e tarature', 'Instruments and calibration', 'Messmittel und Kalibrierung', 'Instruments et étalonnage'],
            'NAV.QMC_ASSETS' => ['Impianti e macchine', 'Plant assets', 'Anlagen und Maschinen', 'Équipements et machines'],
            'NAV.QMC_PLANS' => ['Piani di manutenzione', 'Maintenance plans', 'Wartungspläne', 'Plans de maintenance'],
            'NAV.QMC_WORK_ORDERS' => ['Ordini di lavoro', 'Work orders', 'Arbeitsaufträge', 'Ordres de travail'],
            'PAGE_TITLE.QMC_OVERVIEW' => ['Qualità e manutenzione integrate: panoramica', 'Integrated quality and maintenance: overview', 'Integrierte Qualität und Instandhaltung: Übersicht', 'Qualité et maintenance intégrées : vue d’ensemble'],
            'PAGE_TITLE.QMC_INSPECTION_PLANS' => ['Piani di controllo qualità', 'Quality inspection plans', 'Qualitätsprüfpläne', 'Plans de contrôle qualité'],
            'PAGE_TITLE.QMC_INSPECTIONS' => ['Ispezioni di qualità', 'Quality inspections', 'Qualitätsprüfungen', 'Inspections qualité'],
            'PAGE_TITLE.QMC_NCRS' => ['Non conformità (NCR)', 'Non-conformities (NCR)', 'Abweichungen (NCR)', 'Non-conformités (NCR)'],
            'PAGE_TITLE.QMC_EIGHT_D' => ['Area di lavoro 8D e CAPA', '8D and CAPA workspace', 'Arbeitsbereich 8D und CAPA', 'Espace de travail 8D et CAPA'],
            'PAGE_TITLE.QMC_INSTRUMENTS' => ['Registro strumenti e stato di taratura', 'Instrument registry and calibration status', 'Messmittelregister und Kalibrierstatus', 'Registre des instruments et état d’étalonnage'],
            'PAGE_TITLE.QMC_ASSETS' => ['Impianti e macchine', 'Plant assets', 'Anlagen und Maschinen', 'Équipements et machines'],
            'PAGE_TITLE.QMC_PLANS' => ['Piani di manutenzione e monitoraggio delle condizioni', 'Maintenance plans and condition monitoring', 'Wartungspläne und Zustandsüberwachung', 'Plans de maintenance et surveillance conditionnelle'],
            'PAGE_TITLE.QMC_WORK_ORDERS' => ['Ordini di lavoro di manutenzione', 'Maintenance work orders', 'Wartungsaufträge', 'Ordres de travail de maintenance'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'QMC.UI.common.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'QMC.UI.common.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'QMC.UI.common.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'QMC.UI.common.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'QMC.UI.common.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'QMC.UI.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'QMC.UI.common.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'QMC.UI.common.code' => ['Codice', 'Code', 'Code', 'Code'],
            'QMC.UI.common.date' => ['Data', 'Date', 'Datum', 'Date'],
            'QMC.UI.common.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'QMC.UI.common.deleteConfirm' => ['Eliminare questo elemento?', 'Delete this item?', 'Dieses Element löschen?', 'Supprimer cet élément ?'],
            'QMC.UI.common.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'QMC.UI.common.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'QMC.UI.common.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'QMC.UI.common.error' => ['Operazione non riuscita. Riprovare.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
            'QMC.UI.common.from' => ['Dal', 'From', 'Von', 'Du'],
            'QMC.UI.common.invalidId' => ['Identificativo non valido (formato UUID).', 'Invalid identifier (UUID format).', 'Ungültige Kennung (UUID-Format).', 'Identifiant invalide (format UUID).'],
            'QMC.UI.common.loading' => ['Caricamento in corso...', 'Loading...', 'Wird geladen...', 'Chargement en cours...'],
            'QMC.UI.common.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'QMC.UI.common.no' => ['No', 'No', 'Nein', 'Non'],
            'QMC.UI.common.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'QMC.UI.common.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'QMC.UI.common.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'QMC.UI.common.overdue' => ['In ritardo', 'Overdue', 'Überfällig', 'En retard'],
            'QMC.UI.common.ownerId' => ['Responsabile (ID utente)', 'Owner (user ID)', 'Verantwortlicher (Benutzer-ID)', 'Responsable (ID utilisateur)'],
            'QMC.UI.common.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'QMC.UI.common.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'QMC.UI.common.required' => ['Campo obbligatorio.', 'This field is required.', 'Pflichtfeld.', 'Champ obligatoire.'],
            'QMC.UI.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'QMC.UI.common.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'QMC.UI.common.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'QMC.UI.common.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'QMC.UI.common.targetDate' => ['Data obiettivo', 'Target date', 'Zieldatum', 'Date cible'],
            'QMC.UI.common.to' => ['Al', 'To', 'Bis', 'Au'],
            'QMC.UI.common.view' => ['Visualizza', 'View', 'Ansicht', 'Affichage'],
            'QMC.UI.common.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'QMC.UI.unit.hours' => ['h', 'h', 'h', 'h'],
            'QMC.UI.tolerance.pass' => ['In tolleranza', 'In tolerance', 'In Toleranz', 'Dans la tolérance'],
            'QMC.UI.tolerance.warning_near_limit' => ['Vicino al limite', 'Near limit', 'Nahe der Grenze', 'Proche de la limite'],
            'QMC.UI.tolerance.fail' => ['Fuori tolleranza', 'Out of tolerance', 'Ausser Toleranz', 'Hors tolérance'],
            'QMC.UI.tolerance.notMeasured' => ['Non misurato', 'Not measured', 'Nicht gemessen', 'Non mesuré'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function overview(): array
    {
        return [
            'QMC.UI.overview.subtitle' => ['Indicatori di qualità e manutenzione e cose che richiedono attenzione adesso.', 'Quality and maintenance indicators and the things that need attention now.', 'Kennzahlen zu Qualität und Instandhaltung und was jetzt Aufmerksamkeit braucht.', 'Indicateurs de qualité et de maintenance et points qui demandent une attention immédiate.'],
            'QMC.UI.overview.newInspection' => ['Nuova ispezione', 'New inspection', 'Neue Prüfung', 'Nouvelle inspection'],
            'QMC.UI.overview.reportNcr' => ['Segnala una NCR', 'Report an NCR', 'NCR melden', 'Signaler une NCR'],
            'QMC.UI.overview.reportBreakdown' => ['Segnala un guasto', 'Report a breakdown', 'Störung melden', 'Signaler une panne'],
            'QMC.UI.overview.open8d' => ['Apri 8D e CAPA', 'Open 8D and CAPA', '8D und CAPA öffnen', 'Ouvrir 8D et CAPA'],
            'QMC.UI.overview.checkInstruments' => ['Controlla le tarature', 'Check calibrations', 'Kalibrierungen prüfen', 'Vérifier les étalonnages'],
            'QMC.UI.overview.alerts' => ['Allarmi', 'Alerts', 'Warnungen', 'Alertes'],
            'QMC.UI.overview.alertType' => ['Tipo', 'Type', 'Typ', 'Type'],
            'QMC.UI.overview.alertReference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'QMC.UI.overview.alertSeverity' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'QMC.UI.overview.noAlerts' => ['Nessun allarme: tutto sotto controllo.', 'No alerts: everything is under control.', 'Keine Warnungen: alles unter Kontrolle.', 'Aucune alerte : tout est sous contrôle.'],
            'QMC.UI.alertSeverity.high' => ['Alta', 'High', 'Hoch', 'Élevée'],
            'QMC.UI.alertSeverity.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'QMC.UI.kpi.fpy' => ['FPY (first pass yield)', 'FPY (first pass yield)', 'FPY (First Pass Yield)', 'FPY (first pass yield)'],
            'QMC.UI.kpi.openNcr' => ['NCR aperte', 'Open NCRs', 'Offene NCR', 'NCR ouvertes'],
            'QMC.UI.kpi.overdueCapa' => ['8D e CAPA in ritardo', 'Overdue 8D and CAPA', 'Überfällige 8D und CAPA', '8D et CAPA en retard'],
            'QMC.UI.kpi.copq' => ['COPQ (costo della non qualità)', 'COPQ (cost of poor quality)', 'COPQ (Kosten der Nichtqualität)', 'COPQ (coût de la non-qualité)'],
            'QMC.UI.kpi.mtbf' => ['MTBF', 'MTBF', 'MTBF', 'MTBF'],
            'QMC.UI.kpi.mttr' => ['MTTR', 'MTTR', 'MTTR', 'MTTR'],
            'QMC.UI.kpi.availability' => ['Disponibilità impianti', 'Asset availability', 'Anlagenverfügbarkeit', 'Disponibilité des équipements'],
            'QMC.UI.kpi.pmCompliance' => ['Rispetto dei piani PM', 'PM compliance', 'PM-Termintreue', 'Respect des plans PM'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspectionPlans(): array
    {
        return [
            'QMC.UI.plans.subtitle' => ['Caratteristiche da controllare, limiti di specifica e piano di campionamento (ISO 9001, IATF 16949, GMP).', 'Characteristics to inspect, specification limits and sampling plan (ISO 9001, IATF 16949, GMP).', 'Zu prüfende Merkmale, Spezifikationsgrenzen und Stichprobenplan (ISO 9001, IATF 16949, GMP).', 'Caractéristiques à contrôler, limites de spécification et plan d’échantillonnage (ISO 9001, IATF 16949, GMP).'],
            'QMC.UI.plans.new' => ['Nuovo piano di controllo', 'New inspection plan', 'Neuer Prüfplan', 'Nouveau plan de contrôle'],
            'QMC.UI.plans.edit' => ['Modifica piano di controllo', 'Edit inspection plan', 'Prüfplan bearbeiten', 'Modifier le plan de contrôle'],
            'QMC.UI.plans.view' => ['Piano di controllo', 'Inspection plan', 'Prüfplan', 'Plan de contrôle'],
            'QMC.UI.plans.empty' => ['Nessun piano di controllo. Creane uno per iniziare le ispezioni.', 'No inspection plans. Create one to start inspecting.', 'Keine Prüfpläne. Legen Sie einen an, um Prüfungen zu starten.', 'Aucun plan de contrôle. Créez-en un pour commencer les inspections.'],
            'QMC.UI.plans.revision' => ['Revisione', 'Revision', 'Revision', 'Révision'],
            'QMC.UI.plans.scope' => ['Ambito', 'Scope', 'Geltungsbereich', 'Périmètre'],
            'QMC.UI.plans.standards' => ['Norme', 'Standards', 'Normen', 'Normes'],
            'QMC.UI.plans.characteristics' => ['Caratteristiche', 'Characteristics', 'Merkmale', 'Caractéristiques'],
            'QMC.UI.plans.activate' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'QMC.UI.plans.activateConfirm' => ['Attivare il piano? Il piano attivo non è più modificabile.', 'Activate the plan? An active plan can no longer be edited.', 'Den Plan aktivieren? Ein aktiver Plan kann nicht mehr bearbeitet werden.', 'Activer le plan ? Un plan actif n’est plus modifiable.'],
            'QMC.UI.plans.newRevision' => ['Nuova revisione', 'New revision', 'Neue Revision', 'Nouvelle révision'],
            'QMC.UI.plans.reviseConfirm' => ['Creare una nuova revisione in bozza di questo piano?', 'Create a new draft revision of this plan?', 'Eine neue Entwurfsrevision dieses Plans erstellen?', 'Créer une nouvelle révision brouillon de ce plan ?'],
            'QMC.UI.plans.codeInvalid' => ['Codice obbligatorio: lettere, numeri e . _ - / ammessi.', 'Code required: letters, numbers and . _ - / are allowed.', 'Code erforderlich: Buchstaben, Zahlen und . _ - / erlaubt.', 'Code obligatoire : lettres, chiffres et . _ - / autorisés.'],
            'QMC.UI.plans.itemCategory' => ['Categoria articolo', 'Item category', 'Artikelkategorie', 'Catégorie d’article'],
            'QMC.UI.plans.itemId' => ['Articolo (ID)', 'Item (ID)', 'Artikel (ID)', 'Article (ID)'],
            'QMC.UI.plans.productionOrder' => ['Ordine di produzione', 'Production order', 'Fertigungsauftrag', 'Ordre de fabrication'],
            'QMC.UI.plans.sampling' => ['Campionamento', 'Sampling', 'Stichprobe', 'Échantillonnage'],
            'QMC.UI.plans.aqlLevel' => ['Livello AQL', 'AQL level', 'AQL-Stufe', 'Niveau AQL'],
            'QMC.UI.plans.aqlRequired' => ['Il campionamento AQL richiede il livello.', 'AQL sampling requires the level.', 'Die AQL-Stichprobe erfordert die Stufe.', 'L’échantillonnage AQL exige le niveau.'],
            'QMC.UI.plans.sampleSize' => ['Dimensione del campione', 'Sample size', 'Stichprobenumfang', 'Taille de l’échantillon'],
            'QMC.UI.plans.sampleSizeRequired' => ['Il campionamento fisso richiede la dimensione del campione.', 'Fixed sampling requires the sample size.', 'Die feste Stichprobe erfordert den Stichprobenumfang.', 'L’échantillonnage fixe exige la taille de l’échantillon.'],
            'QMC.UI.plans.noCharacteristics' => ['Aggiungi almeno una caratteristica da controllare.', 'Add at least one characteristic to inspect.', 'Fügen Sie mindestens ein zu prüfendes Merkmal hinzu.', 'Ajoutez au moins une caractéristique à contrôler.'],
            'QMC.UI.plans.addCharacteristic' => ['Aggiungi caratteristica', 'Add characteristic', 'Merkmal hinzufügen', 'Ajouter une caractéristique'],
            'QMC.UI.plans.removeCharacteristic' => ['Rimuovi caratteristica', 'Remove characteristic', 'Merkmal entfernen', 'Retirer la caractéristique'],
            'QMC.UI.plans.type' => ['Tipo di controllo', 'Inspection type', 'Prüfart', 'Type de contrôle'],
            'QMC.UI.plans.severity' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'QMC.UI.plans.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'QMC.UI.plans.nominal' => ['Nominale', 'Nominal', 'Nennwert', 'Nominal'],
            'QMC.UI.plans.warningMargin' => ['Margine di preallarme', 'Warning margin', 'Warnbereich', 'Marge d’alerte'],
            'QMC.UI.plans.maxDefects' => ['Difetti ammessi', 'Allowed defects', 'Zulässige Fehler', 'Défauts admis'],
            'QMC.UI.plans.instrumentType' => ['Tipo di strumento', 'Instrument type', 'Messmitteltyp', 'Type d’instrument'],
            'QMC.UI.plans.mandatory' => ['Obbligatoria', 'Mandatory', 'Pflicht', 'Obligatoire'],
            'QMC.UI.plans.limitsOrder' => ['LSL non può superare USL.', 'LSL cannot be above USL.', 'LSL darf USL nicht überschreiten.', 'LSL ne peut pas dépasser USL.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspections(): array
    {
        return [
            'QMC.UI.inspections.subtitle' => ['Esegui i controlli: l’esito di ogni misura è valutato subito contro le tolleranze.', 'Run the inspections: the verdict of every measurement is evaluated at once against the tolerances.', 'Prüfungen durchführen: Das Urteil jeder Messung wird sofort gegen die Toleranzen bewertet.', 'Exécutez les inspections : le verdict de chaque mesure est évalué aussitôt par rapport aux tolérances.'],
            'QMC.UI.inspections.new' => ['Nuova ispezione', 'New inspection', 'Neue Prüfung', 'Nouvelle inspection'],
            'QMC.UI.inspections.empty' => ['Nessuna ispezione trovata.', 'No inspections found.', 'Keine Prüfungen gefunden.', 'Aucune inspection trouvée.'],
            'QMC.UI.inspections.plan' => ['Piano di controllo', 'Inspection plan', 'Prüfplan', 'Plan de contrôle'],
            'QMC.UI.inspections.selectPlan' => ['Scegli un piano attivo', 'Choose an active plan', 'Aktiven Plan wählen', 'Choisissez un plan actif'],
            'QMC.UI.inspections.lot' => ['Lotto', 'Lot', 'Los', 'Lot'],
            'QMC.UI.inspections.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'QMC.UI.inspections.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'QMC.UI.inspections.referenceType' => ['Tipo di riferimento', 'Reference type', 'Referenztyp', 'Type de référence'],
            'QMC.UI.inspections.quantity' => ['Quantità ispezionata', 'Quantity inspected', 'Geprüfte Menge', 'Quantité inspectée'],
            'QMC.UI.inspections.rejected' => ['Quantità scartata', 'Quantity rejected', 'Zurückgewiesene Menge', 'Quantité rejetée'],
            'QMC.UI.inspections.inspectorId' => ['Ispettore (ID utente)', 'Inspector (user ID)', 'Prüfer (Benutzer-ID)', 'Inspecteur (ID utilisateur)'],
            'QMC.UI.inspections.autoNcr' => ['Apri automaticamente una NCR se respinta', 'Open an NCR automatically when rejected', 'Bei Zurückweisung automatisch eine NCR eröffnen', 'Ouvrir automatiquement une NCR en cas de rejet'],
            'QMC.UI.inspections.start' => ['Avvia ispezione', 'Start inspection', 'Prüfung starten', 'Démarrer l’inspection'],
            'QMC.UI.inspections.inspectedAt' => ['Ispezionata il', 'Inspected on', 'Geprüft am', 'Inspectée le'],
            'QMC.UI.inspections.execute' => ['Esegui', 'Execute', 'Durchführen', 'Exécuter'],
            'QMC.UI.inspections.suggested' => ['Esito previsto', 'Expected outcome', 'Erwartetes Ergebnis', 'Résultat attendu'],
            'QMC.UI.inspections.instrument' => ['Strumento di misura', 'Measuring instrument', 'Messmittel', 'Instrument de mesure'],
            'QMC.UI.inspections.selectInstrument' => ['Scegli lo strumento usato', 'Choose the instrument used', 'Verwendetes Messmittel wählen', 'Choisissez l’instrument utilisé'],
            'QMC.UI.inspections.measured' => ['Valore misurato', 'Measured value', 'Messwert', 'Valeur mesurée'],
            'QMC.UI.inspections.verdict' => ['Esito', 'Verdict', 'Urteil', 'Verdict'],
            'QMC.UI.inspections.defects' => ['Difetti riscontrati', 'Defects found', 'Gefundene Fehler', 'Défauts constatés'],
            'QMC.UI.inspections.saveResults' => ['Salva i risultati', 'Save results', 'Ergebnisse speichern', 'Enregistrer les résultats'],
            'QMC.UI.inspections.createNcr' => ['Crea NCR', 'Create NCR', 'NCR erstellen', 'Créer une NCR'],
            'QMC.UI.inspections.openNcr' => ['Apri la NCR', 'Open the NCR', 'NCR öffnen', 'Ouvrir la NCR'],
            'QMC.UI.inspections.completeTitle' => ['Chiusura dell’ispezione', 'Complete the inspection', 'Prüfung abschliessen', 'Clôture de l’inspection'],
            'QMC.UI.inspections.override' => ['Forza l’esito (solo approvatori)', 'Override the outcome (approvers only)', 'Ergebnis übersteuern (nur Freigeber)', 'Forcer le résultat (approbateurs uniquement)'],
            'QMC.UI.inspections.noOverride' => ['Esito calcolato', 'Calculated outcome', 'Berechnetes Ergebnis', 'Résultat calculé'],
            'QMC.UI.inspections.dispositionNotes' => ['Note sulla disposizione', 'Disposition notes', 'Hinweise zur Disposition', 'Notes de disposition'],
            'QMC.UI.inspections.complete' => ['Completa ispezione', 'Complete inspection', 'Prüfung abschliessen', 'Terminer l’inspection'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ncrs(): array
    {
        return [
            'QMC.UI.ncrs.subtitle' => ['Segnalazioni di non conformità con flusso di lavoro, contenimento, disposizione e costi.', 'Non-conformity reports with workflow, containment, disposition and costs.', 'Abweichungsmeldungen mit Workflow, Eindämmung, Disposition und Kosten.', 'Rapports de non-conformité avec flux de travail, confinement, disposition et coûts.'],
            'QMC.UI.ncrs.new' => ['Nuova NCR', 'New NCR', 'Neue NCR', 'Nouvelle NCR'],
            'QMC.UI.ncrs.empty' => ['Nessuna NCR trovata.', 'No NCRs found.', 'Keine NCR gefunden.', 'Aucune NCR trouvée.'],
            'QMC.UI.ncrs.titleField' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'QMC.UI.ncrs.severity' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'QMC.UI.ncrs.source' => ['Origine', 'Source', 'Quelle', 'Origine'],
            'QMC.UI.ncrSource.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'QMC.UI.ncrSource.customer_complaint' => ['Reclamo del cliente', 'Customer complaint', 'Kundenreklamation', 'Réclamation client'],
            'QMC.UI.ncrSource.internal' => ['Interna', 'Internal', 'Intern', 'Interne'],
            'QMC.UI.ncrSource.audit' => ['Audit', 'Audit', 'Audit', 'Audit'],
            'QMC.UI.ncrSource.manufacturing' => ['Produzione', 'Manufacturing', 'Fertigung', 'Fabrication'],
            'QMC.UI.ncrs.cost' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'QMC.UI.ncrs.detectedAt' => ['Rilevata il', 'Detected on', 'Festgestellt am', 'Détectée le'],
            'QMC.UI.ncrs.productId' => ['Articolo (ID)', 'Item (ID)', 'Artikel (ID)', 'Article (ID)'],
            'QMC.UI.ncrs.lot' => ['Lotto', 'Lot', 'Los', 'Lot'],
            'QMC.UI.ncrs.defectCode' => ['Codice difetto', 'Defect code', 'Fehlercode', 'Code défaut'],
            'QMC.UI.ncrs.quantityAffected' => ['Quantità interessata', 'Quantity affected', 'Betroffene Menge', 'Quantité concernée'],
            'QMC.UI.ncrs.quantityDefective' => ['Quantità difettosa', 'Quantity defective', 'Fehlerhafte Menge', 'Quantité défectueuse'],
            'QMC.UI.ncrs.estimatedCost' => ['Costo stimato', 'Estimated cost', 'Geschätzte Kosten', 'Coût estimé'],
            'QMC.UI.ncrs.actualCost' => ['Costo effettivo', 'Actual cost', 'Tatsächliche Kosten', 'Coût réel'],
            'QMC.UI.ncrs.rootCause' => ['Causa radice', 'Root cause', 'Grundursache', 'Cause racine'],
            'QMC.UI.ncrs.fromInspection' => ['dall’ispezione', 'from inspection', 'aus Prüfung', 'de l’inspection'],
            'QMC.UI.ncrs.containmentTitle' => ['Contenimento e disposizione', 'Containment and disposition', 'Eindämmung und Disposition', 'Confinement et disposition'],
            'QMC.UI.ncrs.containmentApplied' => ['Contenimento applicato il', 'Containment applied on', 'Eindämmung angewendet am', 'Confinement appliqué le'],
            'QMC.UI.ncrs.disposition' => ['Disposizione', 'Disposition', 'Disposition', 'Disposition'],
            'QMC.UI.ncrs.containmentAction' => ['Azione di contenimento', 'Containment action', 'Eindämmungsmassnahme', 'Action de confinement'],
            'QMC.UI.ncrs.applyContainment' => ['Applica il contenimento', 'Apply containment', 'Eindämmung anwenden', 'Appliquer le confinement'],
            'QMC.UI.ncrs.escalateTitle' => ['Escalation a 8D', 'Escalate to 8D', 'Eskalation zu 8D', 'Escalade vers 8D'],
            'QMC.UI.ncrs.escalate' => ['Apri un 8D', 'Open an 8D', '8D eröffnen', 'Ouvrir un 8D'],
            'QMC.UI.ncrs.eightDReports' => ['Rapporti 8D collegati', 'Linked 8D reports', 'Verknüpfte 8D-Berichte', 'Rapports 8D liés'],
            'QMC.UI.ncrs.capaActions' => ['Azioni CAPA collegate', 'Linked CAPA actions', 'Verknüpfte CAPA-Massnahmen', 'Actions CAPA liées'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function eightD(): array
    {
        return [
            'QMC.UI.eightD.subtitle' => ['Le otto discipline del rapporto 8D, dal team alla chiusura, con le azioni correttive e preventive (CAPA).', 'The eight disciplines of the 8D report, from the team to the closure, with corrective and preventive actions (CAPA).', 'Die acht Disziplinen des 8D-Berichts, vom Team bis zum Abschluss, mit Korrektur- und Vorbeugemassnahmen (CAPA).', 'Les huit disciplines du rapport 8D, de l’équipe à la clôture, avec les actions correctives et préventives (CAPA).'],
            'QMC.UI.eightD.new' => ['Nuovo 8D', 'New 8D', 'Neuer 8D', 'Nouveau 8D'],
            'QMC.UI.eightD.create' => ['Apri il rapporto 8D', 'Open the 8D report', '8D-Bericht eröffnen', 'Ouvrir le rapport 8D'],
            'QMC.UI.eightD.backToList' => ['Torna all’elenco', 'Back to the list', 'Zurück zur Liste', 'Retour à la liste'],
            'QMC.UI.eightD.empty' => ['Nessun rapporto 8D trovato.', 'No 8D reports found.', 'Keine 8D-Berichte gefunden.', 'Aucun rapport 8D trouvé.'],
            'QMC.UI.eightD.titleField' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'QMC.UI.eightD.origin' => ['Origine', 'Origin', 'Ursprung', 'Origine'],
            'QMC.UI.eightD.kind' => ['Tipo', 'Kind', 'Art', 'Nature'],
            'QMC.UI.eightD.leaderId' => ['Responsabile (ID utente)', 'Leader (user ID)', 'Leiter (Benutzer-ID)', 'Responsable (ID utilisateur)'],
            'QMC.UI.eightD.ncrIds' => ['NCR collegate (ID)', 'Linked NCRs (IDs)', 'Verknüpfte NCR (IDs)', 'NCR liées (ID)'],
            'QMC.UI.eightD.ncrIdsHint' => ['Identificativi separati da virgole; gli identificativi non validi sono ignorati.', 'Identifiers separated by commas; invalid identifiers are ignored.', 'Durch Kommas getrennte Kennungen; ungültige Kennungen werden ignoriert.', 'Identifiants séparés par des virgules ; les identifiants invalides sont ignorés.'],
            'QMC.UI.eightD.discipline' => ['Disciplina', 'Discipline', 'Disziplin', 'Discipline'],
            'QMC.UI.eightD.advance' => ['Avanza alla disciplina successiva', 'Advance to the next discipline', 'Zur nächsten Disziplin weiter', 'Passer à la discipline suivante'],
            'QMC.UI.eightD.cancel' => ['Annulla il rapporto', 'Cancel the report', 'Bericht stornieren', 'Annuler le rapport'],
            'QMC.UI.eightD.cancelConfirm' => ['Annullare questo rapporto 8D?', 'Cancel this 8D report?', 'Diesen 8D-Bericht stornieren?', 'Annuler ce rapport 8D ?'],
            'QMC.UI.eightD.d1.name' => ['Team', 'Team', 'Team', 'Équipe'],
            'QMC.UI.eightD.d2.name' => ['Problema 5W2H', 'Problem 5W2H', 'Problem 5W2H', 'Problème 5W2H'],
            'QMC.UI.eightD.d3.name' => ['Contenimento', 'Containment', 'Eindämmung', 'Confinement'],
            'QMC.UI.eightD.d4.name' => ['Causa radice', 'Root cause', 'Grundursache', 'Cause racine'],
            'QMC.UI.eightD.d5.name' => ['Azioni correttive', 'Corrective actions', 'Korrekturmassnahmen', 'Actions correctives'],
            'QMC.UI.eightD.d6.name' => ['Implementazione e verifica', 'Implementation and validation', 'Umsetzung und Validierung', 'Mise en œuvre et validation'],
            'QMC.UI.eightD.d7.name' => ['Prevenzione', 'Prevention', 'Vorbeugung', 'Prévention'],
            'QMC.UI.eightD.d8.name' => ['Riconoscimento e chiusura', 'Recognition and closure', 'Anerkennung und Abschluss', 'Reconnaissance et clôture'],
            'QMC.UI.eightD.d1.members' => ['Membri del team', 'Team members', 'Teammitglieder', 'Membres de l’équipe'],
            'QMC.UI.eightD.d1.userId' => ['ID utente', 'User ID', 'Benutzer-ID', 'ID utilisateur'],
            'QMC.UI.eightD.d1.role' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'QMC.UI.eightD.d1.addMember' => ['Aggiungi membro', 'Add member', 'Mitglied hinzufügen', 'Ajouter un membre'],
            'QMC.UI.eightD.d2.hint' => ['Descrivi il problema con le domande chi, che cosa, dove, quando, perché, come e quanti.', 'Describe the problem with who, what, where, when, why, how and how many.', 'Beschreiben Sie das Problem mit wer, was, wo, wann, warum, wie und wie viele.', 'Décrivez le problème avec qui, quoi, où, quand, pourquoi, comment et combien.'],
            'QMC.UI.eightD.d2.who' => ['Chi', 'Who', 'Wer', 'Qui'],
            'QMC.UI.eightD.d2.what' => ['Che cosa', 'What', 'Was', 'Quoi'],
            'QMC.UI.eightD.d2.where' => ['Dove', 'Where', 'Wo', 'Où'],
            'QMC.UI.eightD.d2.when' => ['Quando', 'When', 'Wann', 'Quand'],
            'QMC.UI.eightD.d2.why' => ['Perché', 'Why', 'Warum', 'Pourquoi'],
            'QMC.UI.eightD.d2.how' => ['Come', 'How', 'Wie', 'Comment'],
            'QMC.UI.eightD.d2.how_many' => ['Quanti', 'How many', 'Wie viele', 'Combien'],
            'QMC.UI.eightD.d3.action' => ['Azione di contenimento', 'Containment action', 'Eindämmungsmassnahme', 'Action de confinement'],
            'QMC.UI.eightD.d3.addAction' => ['Aggiungi azione', 'Add action', 'Massnahme hinzufügen', 'Ajouter une action'],
            'QMC.UI.eightD.d3.responsible' => ['Responsabile (ID utente)', 'Responsible (user ID)', 'Verantwortlicher (Benutzer-ID)', 'Responsable (ID utilisateur)'],
            'QMC.UI.eightD.d3.done' => ['Eseguita', 'Done', 'Erledigt', 'Réalisée'],
            'QMC.UI.eightD.d3.effectivenessVerified' => ['Efficacia del contenimento verificata', 'Containment effectiveness verified', 'Wirksamkeit der Eindämmung geprüft', 'Efficacité du confinement vérifiée'],
            'QMC.UI.eightD.d3.verifiedAt' => ['Verificata il', 'Verified on', 'Geprüft am', 'Vérifiée le'],
            'QMC.UI.eightD.d4.whys' => ['I 5 perché', 'The 5 whys', 'Die 5 Warum', 'Les 5 pourquoi'],
            'QMC.UI.eightD.d4.why' => ['Perché', 'Why', 'Warum', 'Pourquoi'],
            'QMC.UI.eightD.d4.ishikawa' => ['Diagramma di Ishikawa (6M)', 'Ishikawa diagram (6M)', 'Ishikawa-Diagramm (6M)', 'Diagramme d’Ishikawa (6M)'],
            'QMC.UI.eightD.d4.escapePoint' => ['Punto di fuga (perché non è stato intercettato)', 'Escape point (why it was not caught)', 'Entweichpunkt (warum es nicht entdeckt wurde)', 'Point d’échappement (pourquoi non détecté)'],
            'QMC.UI.eightD.d5.notes' => ['Note sulle azioni correttive scelte', 'Notes on the chosen corrective actions', 'Hinweise zu den gewählten Korrekturmassnahmen', 'Notes sur les actions correctives choisies'],
            'QMC.UI.eightD.d6.notes' => ['Note sull’implementazione e sulla verifica', 'Notes on the implementation and validation', 'Hinweise zu Umsetzung und Validierung', 'Notes sur la mise en œuvre et la validation'],
            'QMC.UI.eightD.d7.type' => ['Tipo', 'Type', 'Art', 'Type'],
            'QMC.UI.eightD.d7.done' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'QMC.UI.eightD.d7.addItem' => ['Aggiungi misura di prevenzione', 'Add prevention item', 'Vorbeugemassnahme hinzufügen', 'Ajouter une mesure de prévention'],
            'QMC.UI.eightD.d8.recognition' => ['Riconoscimento del team', 'Team recognition', 'Anerkennung des Teams', 'Reconnaissance de l’équipe'],
            'QMC.UI.eightD.d8.verifyTitle' => ['Verifica di efficacia', 'Effectiveness check', 'Wirksamkeitsprüfung', 'Vérification d’efficacité'],
            'QMC.UI.eightD.d8.result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'QMC.UI.eightD.d8.verifyNotes' => ['Note sulla verifica', 'Check notes', 'Hinweise zur Prüfung', 'Notes de vérification'],
            'QMC.UI.eightD.d8.verify' => ['Registra la verifica', 'Record the check', 'Prüfung erfassen', 'Enregistrer la vérification'],
            'QMC.UI.eightD.d8.closeTitle' => ['Chiusura e firma', 'Closure and sign-off', 'Abschluss und Freigabe', 'Clôture et validation'],
            'QMC.UI.eightD.d8.signedOff' => ['Firmato il', 'Signed off on', 'Freigegeben am', 'Validé le'],
            'QMC.UI.eightD.d8.closureNotes' => ['Note di chiusura', 'Closure notes', 'Abschlusshinweise', 'Notes de clôture'],
            'QMC.UI.eightD.d8.close' => ['Chiudi il rapporto', 'Close the report', 'Bericht abschliessen', 'Clôturer le rapport'],
            'QMC.UI.eightD.actions.title' => ['Tracker delle azioni', 'Action tracker', 'Massnahmenverfolgung', 'Suivi des actions'],
            'QMC.UI.eightD.actions.action' => ['Azione', 'Action', 'Massnahme', 'Action'],
            'QMC.UI.eightD.actions.type' => ['Tipo', 'Type', 'Art', 'Type'],
            'QMC.UI.eightD.actions.assignee' => ['Assegnatario (ID utente)', 'Assignee (user ID)', 'Zuständig (Benutzer-ID)', 'Responsable (ID utilisateur)'],
            'QMC.UI.eightD.actions.evidence' => ['Evidenza', 'Evidence', 'Nachweis', 'Preuve'],
            'QMC.UI.eightD.actions.evidenceNotes' => ['Note sull’evidenza', 'Evidence notes', 'Hinweise zum Nachweis', 'Notes sur la preuve'],
            'QMC.UI.eightD.actions.evidenceDocument' => ['Documento di evidenza (ID)', 'Evidence document (ID)', 'Nachweisdokument (ID)', 'Document de preuve (ID)'],
            'QMC.UI.eightD.actions.complete' => ['Completa', 'Complete', 'Abschliessen', 'Terminer'],
            'QMC.UI.eightD.actions.cancelConfirm' => ['Annullare questa azione?', 'Cancel this action?', 'Diese Massnahme stornieren?', 'Annuler cette action ?'],
            'QMC.UI.eightD.actions.add' => ['Aggiungi azione', 'Add action', 'Massnahme hinzufügen', 'Ajouter l’action'],
            'QMC.UI.eightD.actions.empty' => ['Nessuna azione registrata per questa disciplina.', 'No actions recorded for this discipline.', 'Keine Massnahmen für diese Disziplin erfasst.', 'Aucune action enregistrée pour cette discipline.'],
            'QMC.UI.effectiveness.effective' => ['Efficace', 'Effective', 'Wirksam', 'Efficace'],
            'QMC.UI.effectiveness.not_effective' => ['Non efficace', 'Not effective', 'Nicht wirksam', 'Non efficace'],
            'QMC.UI.ishikawa.man' => ['Uomo', 'Man', 'Mensch', 'Main-d’œuvre'],
            'QMC.UI.ishikawa.machine' => ['Macchina', 'Machine', 'Maschine', 'Machine'],
            'QMC.UI.ishikawa.material' => ['Materiale', 'Material', 'Material', 'Matière'],
            'QMC.UI.ishikawa.method' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'QMC.UI.ishikawa.measurement' => ['Misura', 'Measurement', 'Messung', 'Mesure'],
            'QMC.UI.ishikawa.environment' => ['Ambiente', 'Environment', 'Umgebung', 'Milieu'],
            'QMC.UI.prevention.fmea' => ['FMEA', 'FMEA', 'FMEA', 'FMEA'],
            'QMC.UI.prevention.control_plan' => ['Piano di controllo', 'Control plan', 'Prüfplan', 'Plan de surveillance'],
            'QMC.UI.prevention.sop' => ['Procedura operativa (SOP)', 'Standard operating procedure (SOP)', 'Standardarbeitsanweisung (SOP)', 'Procédure opérationnelle (SOP)'],
            'QMC.UI.prevention.training' => ['Formazione', 'Training', 'Schulung', 'Formation'],
            'QMC.UI.prevention.other' => ['Altro', 'Other', 'Sonstiges', 'Autre'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function instruments(): array
    {
        return [
            'QMC.UI.instruments.subtitle' => ['Stato di taratura degli strumenti di misura e giorni alla scadenza.', 'Calibration status of the measuring instruments and days to the due date.', 'Kalibrierstatus der Messmittel und Tage bis zur Fälligkeit.', 'État d’étalonnage des instruments de mesure et jours avant l’échéance.'],
            'QMC.UI.instruments.empty' => ['Nessuno strumento trovato.', 'No instruments found.', 'Keine Messmittel gefunden.', 'Aucun instrument trouvé.'],
            'QMC.UI.instruments.location' => ['Ubicazione', 'Location', 'Standort', 'Emplacement'],
            'QMC.UI.instruments.lastCalibrated' => ['Ultima taratura', 'Last calibration', 'Letzte Kalibrierung', 'Dernier étalonnage'],
            'QMC.UI.instruments.nextDue' => ['Prossima scadenza', 'Next due', 'Nächste Fälligkeit', 'Prochaine échéance'],
            'QMC.UI.instruments.daysToDue' => ['Giorni alla scadenza', 'Days to due', 'Tage bis fällig', 'Jours avant échéance'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function assets(): array
    {
        return [
            'QMC.UI.assets.subtitle' => ['Gerarchia di sito, linea, macchina e sottogruppo con criticità e stato operativo.', 'Hierarchy of site, line, machine and sub-assembly with criticality and operational status.', 'Hierarchie aus Standort, Linie, Maschine und Baugruppe mit Kritikalität und Betriebszustand.', 'Hiérarchie de site, ligne, machine et sous-ensemble avec criticité et état opérationnel.'],
            'QMC.UI.assets.empty' => ['Nessun impianto trovato.', 'No assets found.', 'Keine Anlagen gefunden.', 'Aucun équipement trouvé.'],
            'QMC.UI.assets.viewTree' => ['Albero', 'Tree', 'Baum', 'Arbre'],
            'QMC.UI.assets.viewList' => ['Elenco', 'List', 'Liste', 'Liste'],
            'QMC.UI.assets.criticality' => ['Criticità', 'Criticality', 'Kritikalität', 'Criticité'],
            'QMC.UI.assets.operationalStatus' => ['Stato operativo', 'Operational status', 'Betriebszustand', 'État opérationnel'],
            'QMC.UI.assets.type' => ['Tipo di nodo', 'Node type', 'Knotentyp', 'Type de nœud'],
            'QMC.UI.assets.hours' => ['Ore di funzionamento', 'Operating hours', 'Betriebsstunden', 'Heures de fonctionnement'],
            'QMC.UI.assets.cycles' => ['Cicli', 'Cycles', 'Zyklen', 'Cycles'],
            'QMC.UI.assets.openWorkOrders' => ['ordini di lavoro aperti', 'open work orders', 'offene Arbeitsaufträge', 'ordres de travail ouverts'],
            'QMC.UI.assets.profile' => ['Profilo', 'Profile', 'Profil', 'Profil'],
            'QMC.UI.assets.manufacturer' => ['Costruttore', 'Manufacturer', 'Hersteller', 'Constructeur'],
            'QMC.UI.assets.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'QMC.UI.assets.hoursMeterCode' => ['Codice contatore ore', 'Hour meter code', 'Code des Betriebsstundenzählers', 'Code du compteur d’heures'],
            'QMC.UI.assets.meterCodeInvalid' => ['Codice non valido: lettere, numeri e . _ - ammessi.', 'Invalid code: letters, numbers and . _ - are allowed.', 'Ungültiger Code: Buchstaben, Zahlen und . _ - erlaubt.', 'Code invalide : lettres, chiffres et . _ - autorisés.'],
            'QMC.UI.assets.spareParts' => ['Ricambi', 'Spare parts', 'Ersatzteile', 'Pièces de rechange'],
            'QMC.UI.assets.productId' => ['Articolo (ID)', 'Item (ID)', 'Artikel (ID)', 'Article (ID)'],
            'QMC.UI.assets.addSparePart' => ['Aggiungi ricambio', 'Add spare part', 'Ersatzteil hinzufügen', 'Ajouter une pièce'],
            'QMC.UI.assets.meters' => ['Contatori', 'Meters', 'Zähler', 'Compteurs'],
            'QMC.UI.assets.meter' => ['Contatore', 'Meter', 'Zähler', 'Compteur'],
            'QMC.UI.assets.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'QMC.UI.assets.source' => ['Fonte', 'Source', 'Quelle', 'Source'],
            'QMC.UI.assets.recordMeter' => ['Registra lettura', 'Record reading', 'Ablesung erfassen', 'Enregistrer le relevé'],
            'QMC.UI.assets.meterRequired' => ['Indica le ore o i cicli.', 'Enter the hours or the cycles.', 'Betriebsstunden oder Zyklen angeben.', 'Indiquez les heures ou les cycles.'],
            'QMC.UI.assets.readings' => ['Letture di condizione', 'Condition readings', 'Zustandsmessungen', 'Relevés de condition'],
            'QMC.UI.assets.rule' => ['Regola', 'Rule', 'Regel', 'Règle'],
            'QMC.UI.assets.selectRule' => ['Scegli una regola di monitoraggio', 'Choose a monitoring rule', 'Überwachungsregel wählen', 'Choisissez une règle de surveillance'],
            'QMC.UI.assets.noRules' => ['Nessuna regola di monitoraggio per questo impianto.', 'No monitoring rules for this asset.', 'Keine Überwachungsregeln für diese Anlage.', 'Aucune règle de surveillance pour cet équipement.'],
            'QMC.UI.assets.recordReading' => ['Registra la lettura', 'Record the reading', 'Messung erfassen', 'Enregistrer le relevé'],
            'QMC.UI.assets.plans' => ['Piani', 'Plans', 'Pläne', 'Plans'],
            'QMC.UI.assets.workOrders' => ['Ordini di lavoro', 'Work orders', 'Arbeitsaufträge', 'Ordres de travail'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function maintenancePlans(): array
    {
        return [
            'QMC.UI.plansCmms.subtitle' => ['Pianificazione a tempo, a contatore o predittiva e regole di monitoraggio delle condizioni.', 'Time, meter or predictive scheduling and condition monitoring rules.', 'Zeit-, zähler- oder prädiktive Planung und Regeln zur Zustandsüberwachung.', 'Planification par temps, par compteur ou prédictive et règles de surveillance conditionnelle.'],
            'QMC.UI.plansCmms.plansTab' => ['Piani di manutenzione', 'Maintenance plans', 'Wartungspläne', 'Plans de maintenance'],
            'QMC.UI.plansCmms.rulesTab' => ['Regole di condizione', 'Condition rules', 'Zustandsregeln', 'Règles de condition'],
            'QMC.UI.plansCmms.new' => ['Nuovo piano', 'New plan', 'Neuer Plan', 'Nouveau plan'],
            'QMC.UI.plansCmms.edit' => ['Modifica piano', 'Edit plan', 'Plan bearbeiten', 'Modifier le plan'],
            'QMC.UI.plansCmms.empty' => ['Nessun piano di manutenzione trovato.', 'No maintenance plans found.', 'Keine Wartungspläne gefunden.', 'Aucun plan de maintenance trouvé.'],
            'QMC.UI.plansCmms.asset' => ['Impianto', 'Asset', 'Anlage', 'Équipement'],
            'QMC.UI.plansCmms.selectAsset' => ['Scegli un impianto', 'Choose an asset', 'Anlage wählen', 'Choisissez un équipement'],
            'QMC.UI.plansCmms.strategy' => ['Strategia', 'Strategy', 'Strategie', 'Stratégie'],
            'QMC.UI.plansCmms.dueOnly' => ['Solo in scadenza', 'Due only', 'Nur fällige', 'Échus uniquement'],
            'QMC.UI.plansCmms.trigger' => ['Attivazione', 'Trigger', 'Auslöser', 'Déclenchement'],
            'QMC.UI.plansCmms.recurrence' => ['Ricorrenza', 'Recurrence', 'Wiederholung', 'Récurrence'],
            'QMC.UI.plansCmms.recurrenceUnit' => ['Unità di ricorrenza', 'Recurrence unit', 'Wiederholungseinheit', 'Unité de récurrence'],
            'QMC.UI.plansCmms.recurrenceInterval' => ['Intervallo', 'Interval', 'Intervall', 'Intervalle'],
            'QMC.UI.plansCmms.nextDue' => ['Prossima scadenza', 'Next due', 'Nächste Fälligkeit', 'Prochaine échéance'],
            'QMC.UI.plansCmms.nextDueDate' => ['Prima scadenza', 'First due date', 'Erste Fälligkeit', 'Première échéance'],
            'QMC.UI.plansCmms.due' => ['In scadenza', 'Due', 'Fällig', 'Échu'],
            'QMC.UI.plansCmms.openWorkOrder' => ['Ordine di lavoro aperto', 'Open work order', 'Offener Arbeitsauftrag', 'Ordre de travail ouvert'],
            'QMC.UI.plansCmms.generate' => ['Genera ordine di lavoro ora', 'Generate work order now', 'Arbeitsauftrag jetzt erzeugen', 'Générer l’ordre de travail maintenant'],
            'QMC.UI.plansCmms.generateConfirm' => ['Generare ora l’ordine di lavoro di questo piano?', 'Generate the work order of this plan now?', 'Den Arbeitsauftrag dieses Plans jetzt erzeugen?', 'Générer maintenant l’ordre de travail de ce plan ?'],
            'QMC.UI.plansCmms.maintenanceType' => ['Tipo di manutenzione', 'Maintenance type', 'Wartungsart', 'Type de maintenance'],
            'QMC.UI.plansCmms.meterCode' => ['Codice contatore', 'Meter code', 'Zählercode', 'Code du compteur'],
            'QMC.UI.plansCmms.meterInterval' => ['Intervallo del contatore', 'Meter interval', 'Zählerintervall', 'Intervalle du compteur'],
            'QMC.UI.plansCmms.meterRequired' => ['Un piano a contatore richiede il codice e l’intervallo del contatore.', 'A meter based plan needs the meter code and the meter interval.', 'Ein zählerbasierter Plan erfordert Zählercode und Zählerintervall.', 'Un plan basé sur compteur exige le code et l’intervalle du compteur.'],
            'QMC.UI.plansCmms.leadTime' => ['Anticipo (giorni)', 'Lead time (days)', 'Vorlauf (Tage)', 'Délai d’anticipation (jours)'],
            'QMC.UI.plansCmms.estimatedHours' => ['Durata stimata (ore)', 'Estimated duration (hours)', 'Geschätzte Dauer (Stunden)', 'Durée estimée (heures)'],
            'QMC.UI.plansCmms.estimatedCost' => ['Costo stimato', 'Estimated cost', 'Geschätzte Kosten', 'Coût estimé'],
            'QMC.UI.plansCmms.safety' => ['Sicurezza', 'Safety', 'Sicherheit', 'Sécurité'],
            'QMC.UI.plansCmms.loto' => ['Richiede LOTO (lockout-tagout)', 'Requires LOTO (lockout-tagout)', 'Erfordert LOTO (Lockout-Tagout)', 'Exige LOTO (consignation)'],
            'QMC.UI.plansCmms.safetyInstructions' => ['Istruzioni di sicurezza', 'Safety instructions', 'Sicherheitsanweisungen', 'Consignes de sécurité'],
            'QMC.UI.plansCmms.skills' => ['Competenze richieste', 'Required skills', 'Erforderliche Fähigkeiten', 'Compétences requises'],
            'QMC.UI.plansCmms.skillsHint' => ['Separate da virgole.', 'Separated by commas.', 'Durch Kommas getrennt.', 'Séparées par des virgules.'],
            'QMC.UI.plansCmms.checklist' => ['Lista di controllo', 'Checklist', 'Checkliste', 'Liste de contrôle'],
            'QMC.UI.plansCmms.task' => ['Attività', 'Task', 'Aufgabe', 'Tâche'],
            'QMC.UI.plansCmms.requiredTask' => ['Obbligatoria', 'Required', 'Erforderlich', 'Obligatoire'],
            'QMC.UI.plansCmms.addTask' => ['Aggiungi attività', 'Add task', 'Aufgabe hinzufügen', 'Ajouter une tâche'],
            'QMC.UI.plansCmms.newRule' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'QMC.UI.plansCmms.editRule' => ['Modifica regola', 'Edit rule', 'Regel bearbeiten', 'Modifier la règle'],
            'QMC.UI.plansCmms.noRules' => ['Nessuna regola di condizione definita.', 'No condition rules defined.', 'Keine Zustandsregeln definiert.', 'Aucune règle de condition définie.'],
            'QMC.UI.plansCmms.parameter' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'QMC.UI.plansCmms.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'QMC.UI.plansCmms.direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'QMC.UI.plansCmms.warning' => ['Soglia di preallarme', 'Warning threshold', 'Warnschwelle', 'Seuil d’alerte'],
            'QMC.UI.plansCmms.critical' => ['Soglia critica', 'Critical threshold', 'Kritische Schwelle', 'Seuil critique'],
            'QMC.UI.plansCmms.thresholdOrder' => ['La soglia di preallarme deve precedere quella critica nella direzione dell’allarme.', 'The warning threshold must come before the critical one in the direction of the alarm.', 'Die Warnschwelle muss in Alarmrichtung vor der kritischen Schwelle liegen.', 'Le seuil d’alerte doit précéder le seuil critique dans le sens de l’alarme.'],
            'QMC.UI.plansCmms.cooldown' => ['Pausa tra due allarmi (ore)', 'Cooldown between alarms (hours)', 'Pause zwischen Alarmen (Stunden)', 'Délai entre deux alarmes (heures)'],
            'QMC.UI.plansCmms.linkedPlan' => ['Piano collegato', 'Linked plan', 'Verknüpfter Plan', 'Plan lié'],
            'QMC.UI.plansCmms.autoWorkOrder' => ['Ordine di lavoro automatico', 'Automatic work order', 'Automatischer Arbeitsauftrag', 'Ordre de travail automatique'],
            'QMC.UI.plansCmms.readings' => ['Letture', 'Readings', 'Messwerte', 'Relevés'],
            'QMC.UI.plansCmms.rule' => ['Regola', 'Rule', 'Regel', 'Règle'],
            'QMC.UI.plansCmms.selectRule' => ['Scegli una regola', 'Choose a rule', 'Regel wählen', 'Choisissez une règle'],
            'QMC.UI.plansCmms.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'QMC.UI.plansCmms.recordReading' => ['Registra la lettura', 'Record the reading', 'Messwert erfassen', 'Enregistrer le relevé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function workOrders(): array
    {
        return [
            'QMC.UI.workOrders.subtitle' => ['Guasti, manutenzione preventiva e predittiva: assegna, esegui, completa e verifica.', 'Breakdowns, preventive and predictive maintenance: assign, execute, complete and verify.', 'Störungen, vorbeugende und prädiktive Wartung: zuweisen, ausführen, abschliessen und prüfen.', 'Pannes, maintenance préventive et prédictive : affecter, exécuter, terminer et vérifier.'],
            'QMC.UI.workOrders.new' => ['Nuovo ordine di lavoro', 'New work order', 'Neuer Arbeitsauftrag', 'Nouvel ordre de travail'],
            'QMC.UI.workOrders.viewTable' => ['Tabella', 'Table', 'Tabelle', 'Tableau'],
            'QMC.UI.workOrders.viewBoard' => ['Kanban', 'Kanban', 'Kanban', 'Kanban'],
            'QMC.UI.workOrders.empty' => ['Nessun ordine di lavoro trovato.', 'No work orders found.', 'Keine Arbeitsaufträge gefunden.', 'Aucun ordre de travail trouvé.'],
            'QMC.UI.workOrders.titleField' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'QMC.UI.workOrders.asset' => ['Impianto', 'Asset', 'Anlage', 'Équipement'],
            'QMC.UI.workOrders.kind' => ['Tipo', 'Kind', 'Art', 'Nature'],
            'QMC.UI.workOrders.priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'QMC.UI.workOrders.scheduled' => ['Pianificato per', 'Scheduled for', 'Geplant für', 'Planifié pour'],
            'QMC.UI.workOrders.tasks' => ['Attività', 'Tasks', 'Aufgaben', 'Tâches'],
            'QMC.UI.workOrders.noTasks' => ['Nessuna attività nell’ordine di lavoro.', 'No tasks in this work order.', 'Keine Aufgaben in diesem Arbeitsauftrag.', 'Aucune tâche dans cet ordre de travail.'],
            'QMC.UI.workOrders.requiredPending' => ['Attività obbligatorie ancora aperte', 'Required tasks still open', 'Noch offene Pflichtaufgaben', 'Tâches obligatoires encore ouvertes'],
            'QMC.UI.workOrders.stopsAsset' => ['Ferma l’impianto', 'Stops the asset', 'Legt die Anlage still', 'Arrête l’équipement'],
            'QMC.UI.workOrders.start' => ['Avvia', 'Start', 'Starten', 'Démarrer'],
            'QMC.UI.workOrders.waitParts' => ['In attesa di ricambi', 'Wait for parts', 'Auf Teile warten', 'En attente de pièces'],
            'QMC.UI.workOrders.verify' => ['Verifica', 'Verify', 'Prüfen', 'Vérifier'],
            'QMC.UI.workOrders.cancel' => ['Annulla', 'Cancel', 'Stornieren', 'Annuler'],
            'QMC.UI.workOrders.cancelConfirm' => ['Annullare questo ordine di lavoro?', 'Cancel this work order?', 'Diesen Arbeitsauftrag stornieren?', 'Annuler cet ordre de travail ?'],
            'QMC.UI.workOrders.downtime' => ['Fermo macchina', 'Downtime', 'Stillstand', 'Arrêt machine'],
            'QMC.UI.workOrders.minutes' => ['Minuti', 'Minutes', 'Minuten', 'Minutes'],
            'QMC.UI.workOrders.logDowntime' => ['Registra fermo', 'Log downtime', 'Stillstand erfassen', 'Enregistrer l’arrêt'],
            'QMC.UI.workOrders.downtimeTotal' => ['Fermo totale', 'Total downtime', 'Gesamtstillstand', 'Arrêt total'],
            'QMC.UI.workOrders.parts' => ['Ricambi usati', 'Parts used', 'Verbrauchte Teile', 'Pièces utilisées'],
            'QMC.UI.workOrders.part' => ['Ricambio', 'Part', 'Teil', 'Pièce'],
            'QMC.UI.workOrders.warehouseId' => ['Magazzino (ID)', 'Warehouse (ID)', 'Lager (ID)', 'Entrepôt (ID)'],
            'QMC.UI.workOrders.consumePart' => ['Scarica ricambio', 'Consume part', 'Teil verbuchen', 'Consommer la pièce'],
            'QMC.UI.workOrders.totalCost' => ['Costo totale', 'Total cost', 'Gesamtkosten', 'Coût total'],
            'QMC.UI.workOrders.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'QMC.UI.workOrders.estimatedCost' => ['Costo stimato', 'Estimated cost', 'Geschätzte Kosten', 'Coût estimé'],
            'QMC.UI.workOrders.technician' => ['Tecnico responsabile (ID utente)', 'Lead technician (user ID)', 'Leitender Techniker (Benutzer-ID)', 'Technicien responsable (ID utilisateur)'],
            'QMC.UI.workOrders.technicians' => ['Tecnici assegnati (ID utente)', 'Assigned technicians (user IDs)', 'Zugewiesene Techniker (Benutzer-IDs)', 'Techniciens affectés (ID utilisateur)'],
            'QMC.UI.workOrders.techniciansHint' => ['Identificativi separati da virgole.', 'Identifiers separated by commas.', 'Durch Kommas getrennte Kennungen.', 'Identifiants séparés par des virgules.'],
            'QMC.UI.workOrders.problem' => ['Descrizione del problema', 'Problem description', 'Problembeschreibung', 'Description du problème'],
            'QMC.UI.workOrders.failureCode' => ['Codice guasto', 'Failure code', 'Fehlercode', 'Code de panne'],
            'QMC.UI.workOrders.symptom' => ['Sintomo', 'Symptom', 'Symptom', 'Symptôme'],
            'QMC.UI.workOrders.cause' => ['Causa', 'Cause', 'Ursache', 'Cause'],
            'QMC.UI.workOrders.remedy' => ['Rimedio', 'Remedy', 'Abhilfe', 'Remède'],
            'QMC.UI.workOrders.initialTasks' => ['Attività iniziali', 'Initial tasks', 'Anfängliche Aufgaben', 'Tâches initiales'],
            'QMC.UI.workOrders.initialTasksHint' => ['Una attività per riga.', 'One task per line.', 'Eine Aufgabe pro Zeile.', 'Une tâche par ligne.'],
            'QMC.UI.workOrders.draft' => ['Salva come bozza', 'Save as draft', 'Als Entwurf speichern', 'Enregistrer comme brouillon'],
            'QMC.UI.workOrders.completeTitle' => ['Completamento', 'Completion', 'Abschluss', 'Achèvement'],
            'QMC.UI.workOrders.laborCost' => ['Costo manodopera', 'Labor cost', 'Lohnkosten', 'Coût de main-d’œuvre'],
            'QMC.UI.workOrders.partsCost' => ['Costo ricambi', 'Parts cost', 'Teilekosten', 'Coût des pièces'],
            'QMC.UI.workOrders.externalCost' => ['Costo servizi esterni', 'External service cost', 'Kosten externer Leistungen', 'Coût des services externes'],
            'QMC.UI.workOrders.downtimeHours' => ['Fermo (ore)', 'Downtime (hours)', 'Stillstand (Stunden)', 'Arrêt (heures)'],
            'QMC.UI.workOrders.meterReading' => ['Lettura del contatore', 'Meter reading', 'Zählerstand', 'Relevé du compteur'],
            'QMC.UI.workOrders.conditionAfter' => ['Condizione dopo la manutenzione', 'Condition after maintenance', 'Zustand nach der Wartung', 'État après la maintenance'],
            'QMC.UI.workOrders.capitalize' => ['Capitalizza come miglioria', 'Capitalize as an upgrade', 'Als Verbesserung aktivieren', 'Immobiliser comme amélioration'],
            'QMC.UI.workOrders.resolution' => ['Note di risoluzione', 'Resolution notes', 'Lösungshinweise', 'Notes de résolution'],
            'QMC.UI.workOrders.complete' => ['Completa ordine di lavoro', 'Complete work order', 'Arbeitsauftrag abschliessen', 'Terminer l’ordre de travail'],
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
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}
