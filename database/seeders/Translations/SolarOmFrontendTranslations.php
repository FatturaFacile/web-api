<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the solar PV and BESS operations and maintenance module (Mod 397): the control room, the plant digital twin and
 * telemetry, the CEI EN 62446-3 thermographic map with the RMA dossier, the washing and mowing planner, the SPI / ADM / OIBT
 * regulatory cockpit and the codes the API reports. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the
 * German text de-CH and the French text fr-CH. Legal and technical acronyms (SPI, ADM, GSE, GAUDÌ, OIBT, ESTI, Pronovo, PID,
 * IEC, CEI, PR, MPPT, BESS, SLA, DSO, RMA) stay untranslated. Placeholders are written {name}.
 */
final class SolarOmFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::fields(),
            self::screens(),
            self::enumerations(),
            self::codes(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.SOLAR_OM' => ['Solare e BESS O&M', 'Solar and BESS O&M', 'Solar und BESS O&M', 'Solaire et BESS O&M'],
            'NAV.SOLAR_OM_DASHBOARD' => ['Control room portafoglio', 'Portfolio control room', 'Leitstand Portfolio', 'Salle de contrôle du portefeuille'],
            'NAV.SOLAR_OM_TWIN' => ['Gemello digitale e telemetria', 'Digital twin and telemetry', 'Digitaler Zwilling und Telemetrie', 'Jumeau numérique et télémétrie'],
            'NAV.SOLAR_OM_THERMOGRAPHY' => ['Mappa termografica', 'Thermographic map', 'Thermografische Karte', 'Carte thermographique'],
            'NAV.SOLAR_OM_WASHING' => ['Lavaggio e sfalcio', 'Washing and mowing', 'Reinigung und Mahd', 'Lavage et fauchage'],
            'NAV.SOLAR_OM_COMPLIANCE' => ['Scadenzario normativo', 'Regulatory calendar', 'Regulatorischer Kalender', 'Calendrier réglementaire'],
            'PAGE_TITLE.SOLAR_OM_DASHBOARD' => ['Control room O&M solare e BESS', 'Solar and BESS O&M control room', 'Leitstand Solar und BESS O&M', 'Salle de contrôle O&M solaire et BESS'],
            'PAGE_TITLE.SOLAR_OM_TWIN' => ['Gemello digitale dell\'impianto', 'Plant digital twin', 'Digitaler Zwilling der Anlage', 'Jumeau numérique de la centrale'],
            'PAGE_TITLE.SOLAR_OM_THERMOGRAPHY' => ['Mappa termografica CEI EN 62446-3', 'CEI EN 62446-3 thermographic map', 'Thermografische Karte CEI EN 62446-3', 'Carte thermographique CEI EN 62446-3'],
            'PAGE_TITLE.SOLAR_OM_WASHING' => ['Lavaggio moduli e sfalcio', 'Module washing and mowing', 'Modulreinigung und Mahd', 'Lavage des modules et fauchage'],
            'PAGE_TITLE.SOLAR_OM_COMPLIANCE' => ['Scadenzario SPI, ADM e OIBT', 'SPI, ADM and OIBT calendar', 'Kalender SPI, ADM und NIV', 'Calendrier SPI, ADM et OIBT'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'solarOm.action.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'solarOm.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'solarOm.action.generate' => ['Genera', 'Generate', 'Erstellen', 'Générer'],
            'solarOm.action.download' => ['Scarica CSV', 'Download CSV', 'CSV herunterladen', 'Télécharger le CSV'],
            'solarOm.action.recompute' => ['Ricalcola PR e SLA', 'Recompute PR and SLA', 'PR und SLA neu berechnen', 'Recalculer PR et SLA'],
            'solarOm.action.invoiceOmFee' => ['Fattura canone O&M', 'Invoice O&M fee', 'O&M-Gebühr fakturieren', 'Facturer la redevance O&M'],
            'solarOm.action.invoiceSla' => ['Fattura bonus / penale SLA', 'Invoice SLA bonus / penalty', 'SLA-Bonus / Pönale fakturieren', 'Facturer bonus / pénalité SLA'],
            'solarOm.action.invoice' => ['Genera fattura / QR-bill', 'Generate invoice / QR-bill', 'Rechnung / QR-Rechnung erstellen', 'Générer facture / QR-facture'],
            'solarOm.action.importReport' => ['Importa rapporto drone', 'Import drone report', 'Drohnenbericht importieren', 'Importer le rapport drone'],
            'solarOm.action.import' => ['Importa', 'Import', 'Importieren', 'Importer'],
            'solarOm.action.createWorkOrder' => ['Crea ordine di lavoro', 'Create field work order', 'Arbeitsauftrag erstellen', 'Créer l\'ordre de travail'],
            'solarOm.action.generateRma' => ['Genera dossier garanzia RMA', 'Generate RMA warranty dossier', 'RMA-Garantiedossier erstellen', 'Générer le dossier de garantie RMA'],
            'solarOm.action.newCampaign' => ['Nuova campagna', 'New campaign', 'Neue Kampagne', 'Nouvelle campagne'],
            'solarOm.action.plan' => ['Pianifica', 'Plan', 'Planen', 'Planifier'],
            'solarOm.action.execute' => ['Registra esecuzione', 'Log execution', 'Durchführung erfassen', 'Enregistrer l\'exécution'],
            'solarOm.action.certify' => ['Certifica recupero resa', 'Certify yield recovery', 'Ertragsgewinn zertifizieren', 'Certifier le gain de rendement'],
            'solarOm.action.generateCalendar' => ['Genera scadenzario', 'Generate calendar', 'Kalender erstellen', 'Générer le calendrier'],
            'solarOm.action.recordCertificate' => ['Registra certificato', 'Record certificate', 'Zertifikat erfassen', 'Enregistrer le certificat'],
            'solarOm.action.markSubmitted' => ['Segna come caricato', 'Mark as uploaded', 'Als hochgeladen markieren', 'Marquer comme déposé'],
            'solarOm.action.exportAdm' => ['Esporta dichiarazione ADM', 'Export ADM declaration', 'ADM-Erklärung exportieren', 'Exporter la déclaration ADM'],

            'solarOm.tab.hierarchy' => ['Gerarchia impianto', 'Plant hierarchy', 'Anlagenhierarchie', 'Hiérarchie de la centrale'],
            'solarOm.tab.telemetry' => ['Telemetria IEC 61724-1', 'IEC 61724-1 telemetry', 'Telemetrie IEC 61724-1', 'Télémétrie CEI 61724-1'],

            'solarOm.badge.soiling' => ['Soiling', 'Soiling', 'Verschmutzung', 'Salissure'],
            'solarOm.badge.proposal' => ['Proposta automatica', 'Automatic proposal', 'Automatischer Vorschlag', 'Proposition automatique'],
            'solarOm.badge.completed' => ['Completato', 'Completed', 'Erledigt', 'Accompli'],

            'solarOm.unit.years' => ['anni', 'years', 'Jahre', 'ans'],

            'solarOm.kpi.managedMwp' => ['MWp gestiti', 'Managed MWp', 'Verwaltete MWp', 'MWc gérés'],
            'solarOm.kpi.bessMwh' => ['MWh BESS', 'BESS MWh', 'BESS MWh', 'MWh BESS'],
            'solarOm.kpi.weightedPr' => ['PR ponderato (IEC 61724-1)', 'Weighted PR (IEC 61724-1)', 'Gewichtete PR (IEC 61724-1)', 'PR pondéré (CEI 61724-1)'],
            'solarOm.kpi.availability' => ['Disponibilità SLA', 'SLA availability', 'SLA-Verfügbarkeit', 'Disponibilité SLA'],
            'solarOm.kpi.belowSla' => ['{count} impianti sotto garanzia', '{count} plants below the guarantee', '{count} Anlagen unter Garantie', '{count} centrales sous la garantie'],
            'solarOm.kpi.lostProduction' => ['Produzione persa', 'Lost production', 'Verlorene Produktion', 'Production perdue'],
            'solarOm.kpi.activeAlerts' => ['Allarmi stringhe / inverter', 'String / inverter alerts', 'String- / Wechselrichter-Alarme', 'Alertes strings / onduleurs'],
            'solarOm.kpi.deadlines' => ['Scadenze critiche SPI / ADM / OIBT', 'Critical SPI / ADM / OIBT deadlines', 'Kritische Fristen SPI / ADM / NIV', 'Échéances critiques SPI / ADM / OIBT'],

            'solarOm.section.deadlines' => ['Prossime scadenze normative', 'Upcoming regulatory deadlines', 'Anstehende regulatorische Fristen', 'Prochaines échéances réglementaires'],
            'solarOm.section.hierarchy' => ['Sottocampo → cabina → inverter → MPPT → stringa', 'Subfield → cabin → inverter → MPPT → string', 'Subfeld → Station → Wechselrichter → MPPT → String', 'Sous-champ → poste → onduleur → MPPT → string'],
            'solarOm.section.modules' => ['Moduli con matricola e flash test', 'Modules with serial number and flash test', 'Module mit Seriennummer und Flash-Test', 'Modules avec numéro de série et flash test'],
            'solarOm.section.liveLoss' => ['Perdita di produzione in tempo reale', 'Real-time lost production', 'Produktionsverlust in Echtzeit', 'Perte de production en temps réel'],
            'solarOm.section.sla' => ['Disponibilità contrattuale e simulazione bonus / penale', 'Contractual availability and bonus / penalty simulation', 'Vertragliche Verfügbarkeit und Bonus- / Pönale-Simulation', 'Disponibilité contractuelle et simulation bonus / pénalité'],
            'solarOm.section.campaigns' => ['Campagne di lavaggio e sfalcio', 'Washing and mowing campaigns', 'Reinigungs- und Mahdkampagnen', 'Campagnes de lavage et fauchage'],

            'solarOm.empty.deadlines' => ['Nessuna scadenza critica.', 'No critical deadline.', 'Keine kritische Frist.', 'Aucune échéance critique.'],
            'solarOm.empty.modules' => ['Seleziona una stringa per vedere i suoi moduli.', 'Select a string to see its modules.', 'Wählen Sie einen String, um seine Module zu sehen.', 'Sélectionnez un string pour voir ses modules.'],
            'solarOm.empty.twin' => ['Nessun impianto selezionato.', 'No plant selected.', 'Keine Anlage gewählt.', 'Aucune centrale sélectionnée.'],
            'solarOm.empty.series' => ['Nessun dato di telemetria nel periodo.', 'No telemetry in the period.', 'Keine Telemetriedaten in der Periode.', 'Aucune télémétrie sur la période.'],
            'solarOm.empty.inspections' => ['Nessuna ispezione importata: importa un rapporto drone.', 'No inspection imported: import a drone report.', 'Keine Inspektion importiert: Drohnenbericht importieren.', 'Aucune inspection importée : importez un rapport drone.'],
            'solarOm.empty.campaigns' => ['Nessuna campagna.', 'No campaign.', 'Keine Kampagne.', 'Aucune campagne.'],
            'solarOm.empty.compliance' => ['Nessuna scadenza: genera lo scadenzario dell\'impianto.', 'No obligation: generate the calendar of the plant.', 'Keine Pflicht: Kalender der Anlage erstellen.', 'Aucune obligation : générez le calendrier de la centrale.'],

            'solarOm.message.saved' => ['Dati salvati.', 'Data saved.', 'Daten gespeichert.', 'Données enregistrées.'],
            'solarOm.message.recomputed' => ['Indicatori ricalcolati.', 'Figures recomputed.', 'Kennzahlen neu berechnet.', 'Indicateurs recalculés.'],
            'solarOm.message.invoiced' => ['Documento generato.', 'Document generated.', 'Dokument erstellt.', 'Document généré.'],
            'solarOm.message.imported' => ['Rapporto importato e mappato.', 'Report imported and mapped.', 'Bericht importiert und zugeordnet.', 'Rapport importé et cartographié.'],
            'solarOm.message.workOrderCreated' => ['Ordine di lavoro creato.', 'Work order created.', 'Arbeitsauftrag erstellt.', 'Ordre de travail créé.'],
            'solarOm.message.rmaGenerated' => ['Dossier RMA generato.', 'RMA dossier generated.', 'RMA-Dossier erstellt.', 'Dossier RMA généré.'],
            'solarOm.message.certified' => ['Recupero di resa certificato.', 'Yield recovery certified.', 'Ertragsgewinn zertifiziert.', 'Gain de rendement certifié.'],
            'solarOm.message.calendarGenerated' => ['Scadenzario generato.', 'Calendar generated.', 'Kalender erstellt.', 'Calendrier généré.'],

            'solarOm.countdown.left' => ['tra {days} giorni', 'in {days} days', 'in {days} Tagen', 'dans {days} jours'],
            'solarOm.countdown.overdue' => ['scaduta da {days} giorni', 'overdue by {days} days', '{days} Tage überfällig', 'en retard de {days} jours'],

            'solarOm.chart.energy' => ['Energia attesa e prodotta', 'Expected and actual energy', 'Erwartete und tatsächliche Energie', 'Énergie attendue et produite'],
            'solarOm.chart.pr' => ['Performance ratio e soiling', 'Performance ratio and soiling', 'Performance Ratio und Verschmutzung', 'Performance ratio et salissure'],
            'solarOm.chart.availability' => ['Disponibilità tecnica', 'Technical availability', 'Technische Verfügbarkeit', 'Disponibilité technique'],
            'solarOm.chart.soilingCurve' => ['Curva di decadimento del PR', 'PR decay curve', 'PR-Abfallkurve', 'Courbe de décroissance du PR'],
            'solarOm.chart.hPoa' => ['Irraggiamento H_POA (kWh/m²)', 'Irradiation H_POA (kWh/m²)', 'Einstrahlung H_POA (kWh/m²)', 'Irradiation H_POA (kWh/m²)'],
            'solarOm.chart.expected' => ['Energia attesa corretta in T (kWh)', 'Temperature corrected expected energy (kWh)', 'Temperaturkorrigierte Sollenergie (kWh)', 'Énergie attendue corrigée en T (kWh)'],
            'solarOm.chart.actual' => ['Energia AC prodotta (kWh)', 'Actual AC energy (kWh)', 'Erzeugte AC-Energie (kWh)', 'Énergie AC produite (kWh)'],
            'solarOm.chart.prSeries' => ['PR IEC 61724-1 (%)', 'PR IEC 61724-1 (%)', 'PR IEC 61724-1 (%)', 'PR CEI 61724-1 (%)'],
            'solarOm.chart.prCorrected' => ['PR corretto in temperatura (%)', 'Temperature corrected PR (%)', 'Temperaturkorrigierte PR (%)', 'PR corrigé en température (%)'],
            'solarOm.chart.soiling' => ['Indice di soiling (%)', 'Soiling loss index (%)', 'Verschmutzungsindex (%)', 'Indice de salissure (%)'],
            'solarOm.chart.baseline' => ['PR di riferimento a pannelli puliti', 'Clean panel reference PR', 'Referenz-PR bei sauberen Modulen', 'PR de référence à panneaux propres'],
            'solarOm.chart.availabilitySeries' => ['Disponibilità contrattuale (%)', 'Contractual availability (%)', 'Vertragliche Verfügbarkeit (%)', 'Disponibilité contractuelle (%)'],
            'solarOm.chart.curtailment' => ['Ore di distacco DSO / forza maggiore', 'DSO curtailment / force majeure hours', 'DSO-Abregelung / höhere Gewalt (Stunden)', 'Heures d\'écrêtement DSO / force majeure'],
            'solarOm.chart.guarantee' => ['Disponibilità garantita', 'Guaranteed availability', 'Garantierte Verfügbarkeit', 'Disponibilité garantie'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'solarOm.field.plant' => ['Impianto', 'Plant', 'Anlage', 'Centrale'],
            'solarOm.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'solarOm.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'solarOm.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'solarOm.field.plantType' => ['Tipologia', 'Plant type', 'Anlagentyp', 'Type de centrale'],
            'solarOm.field.slaStatus' => ['Stato SLA', 'SLA status', 'SLA-Status', 'Statut SLA'],
            'solarOm.field.soilingAlert' => ['Solo allarme soiling', 'Soiling alert only', 'Nur Verschmutzungsalarm', 'Alerte salissure seulement'],
            'solarOm.field.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'solarOm.field.table' => ['Tavolo', 'Table', 'Tisch', 'Table'],
            'solarOm.field.serial' => ['Matricola', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'solarOm.field.string' => ['Stringa', 'String', 'String', 'String'],
            'solarOm.field.inverter' => ['Inverter', 'Inverter', 'Wechselrichter', 'Onduleur'],
            'solarOm.field.inspection' => ['Ispezione', 'Inspection', 'Inspektion', 'Inspection'],
            'solarOm.field.inspectedOn' => ['Data del volo', 'Flight date', 'Flugdatum', 'Date du vol'],
            'solarOm.field.operator' => ['Operatore drone', 'Drone operator', 'Drohnenbetreiber', 'Opérateur du drone'],
            'solarOm.field.drone' => ['Modello drone / camera', 'Drone / camera model', 'Drohnen- / Kameramodell', 'Modèle de drone / caméra'],
            'solarOm.field.manufacturer' => ['Costruttore e modello', 'Manufacturer and model', 'Hersteller und Modell', 'Fabricant et modèle'],
            'solarOm.field.installation' => ['Installazione e garanzia', 'Installation and warranty', 'Installation und Garantie', 'Installation et garantie'],
            'solarOm.field.customer' => ['Cliente da fatturare', 'Customer to invoice', 'Zu fakturierender Kunde', 'Client à facturer'],
            'solarOm.field.months' => ['Mesi di canone', 'Months of fee', 'Gebührenmonate', 'Mois de redevance'],
            'solarOm.field.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'solarOm.field.campaignType' => ['Tipo di campagna', 'Campaign type', 'Kampagnentyp', 'Type de campagne'],
            'solarOm.field.method' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'solarOm.field.scheduledDate' => ['Data pianificata', 'Scheduled date', 'Geplantes Datum', 'Date prévue'],
            'solarOm.field.executedOn' => ['Data di esecuzione', 'Execution date', 'Durchführungsdatum', 'Date d\'exécution'],
            'solarOm.field.conductivity' => ['Conducibilità acqua (µS/cm)', 'Water conductivity (µS/cm)', 'Leitfähigkeit des Wassers (µS/cm)', 'Conductivité de l\'eau (µS/cm)'],
            'solarOm.field.obligation' => ['Adempimento', 'Obligation', 'Pflicht', 'Obligation'],
            'solarOm.field.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'solarOm.field.lastCompleted' => ['Ultimo completamento', 'Last completed', 'Zuletzt erledigt', 'Dernier accomplissement'],
            'solarOm.field.certificate' => ['Certificato / protocollo', 'Certificate / protocol', 'Zertifikat / Protokoll', 'Certificat / protocole'],
            'solarOm.field.portalReference' => ['Riferimento portale', 'Portal reference', 'Portalreferenz', 'Référence du portail'],
            'solarOm.field.technician' => ['Tecnico assegnato', 'Assigned technician', 'Zugewiesener Techniker', 'Technicien assigné'],
            'solarOm.field.completedOn' => ['Data di completamento', 'Completion date', 'Erledigungsdatum', 'Date d\'accomplissement'],
            'solarOm.field.showCompleted' => ['Mostra completati', 'Show completed', 'Erledigte anzeigen', 'Afficher les accomplis'],
            'solarOm.field.year' => ['Anno di competenza', 'Reference year', 'Bezugsjahr', 'Année de référence'],

            'solarOm.column.pr' => ['PR', 'PR', 'PR', 'PR'],
            'solarOm.column.availability' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'solarOm.column.sla' => ['SLA', 'SLA', 'SLA', 'SLA'],
            'solarOm.column.lostProduction' => ['Produzione persa', 'Lost production', 'Verlorene Produktion', 'Production perdue'],
            'solarOm.column.alerts' => ['Avvisi', 'Alerts', 'Hinweise', 'Alertes'],
            'solarOm.column.reason' => ['Causa', 'Cause', 'Ursache', 'Cause'],
            'solarOm.column.deviation' => ['Scostamento', 'Deviation', 'Abweichung', 'Écart'],
            'solarOm.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'solarOm.column.gain' => ['Guadagno PR', 'PR gain', 'PR-Gewinn', 'Gain de PR'],
            'solarOm.column.recovered' => ['kWh recuperati', 'Recovered kWh', 'Zurückgewonnene kWh', 'kWh récupérés'],
            'solarOm.column.cost' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'solarOm.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'solarOm.liveLoss.none' => ['Nessuna anomalia di stringa o inverter in tempo reale.', 'No real-time string or inverter anomaly.', 'Keine Echtzeit-Anomalie bei Strings oder Wechselrichtern.', 'Aucune anomalie de string ou d\'onduleur en temps réel.'],
            'solarOm.liveLoss.summary' => ['Perdita in corso: {kw} kW, {cost} {currency} all\'ora. Priorità alle squadre di campo.', 'Loss in progress: {kw} kW, {cost} {currency} per hour. Dispatch the field crews first.', 'Laufender Verlust: {kw} kW, {cost} {currency} pro Stunde. Feldteams priorisieren.', 'Perte en cours : {kw} kW, {cost} {currency} par heure. Prioriser les équipes terrain.'],
            'solarOm.sla.achieved' => ['Disponibilità raggiunta', 'Achieved availability', 'Erreichte Verfügbarkeit', 'Disponibilité atteinte'],
            'solarOm.sla.guaranteed' => ['Disponibilità garantita', 'Guaranteed availability', 'Garantierte Verfügbarkeit', 'Disponibilité garantie'],
            'solarOm.sla.curtailment' => ['Distacco DSO escluso', 'DSO curtailment excluded', 'DSO-Abregelung ausgeschlossen', 'Écrêtement DSO exclu'],
            'solarOm.billing.title' => ['Genera documento di fatturazione', 'Generate billing document', 'Abrechnungsdokument erstellen', 'Générer le document de facturation'],
            'solarOm.thermography.summary' => ['Ispezione {code} del {date}: {defects} anomalie, {mapped} mappate su un modulo.', 'Inspection {code} of {date}: {defects} anomalies, {mapped} mapped on a module.', 'Inspektion {code} vom {date}: {defects} Auffälligkeiten, {mapped} einem Modul zugeordnet.', 'Inspection {code} du {date} : {defects} anomalies, {mapped} rattachées à un module.'],
            'solarOm.thermography.truncated' => ['La mappa mostra solo i primi moduli: filtra per inverter.', 'The map shows only the first modules: filter by inverter.', 'Die Karte zeigt nur die ersten Module: nach Wechselrichter filtern.', 'La carte n\'affiche que les premiers modules : filtrez par onduleur.'],
            'solarOm.drawer.title' => ['Anomalia termografica', 'Thermal anomaly', 'Thermische Auffälligkeit', 'Anomalie thermique'],
            'solarOm.drawer.thermal' => ['Immagine termica (ΔT)', 'Thermal image (ΔT)', 'Wärmebild (ΔT)', 'Image thermique (ΔT)'],
            'solarOm.drawer.rgb' => ['Immagine visibile', 'Visual image', 'Sichtbild', 'Image visible'],
            'solarOm.drawer.module' => ['Modulo e flash test di fabbrica', 'Module and factory flash test', 'Modul und Werks-Flash-Test', 'Module et flash test d\'usine'],
            'solarOm.drawer.flashTest' => ['Flash test', 'Flash test', 'Flash-Test', 'Flash test'],
            'solarOm.drawer.unmapped' => ['Anomalia non mappata su un modulo del gemello digitale.', 'Anomaly not mapped on a module of the digital twin.', 'Auffälligkeit keinem Modul des digitalen Zwillings zugeordnet.', 'Anomalie non rattachée à un module du jumeau numérique.'],
            'solarOm.drawer.workOrder' => ['Ordine di lavoro', 'Work order', 'Arbeitsauftrag', 'Ordre de travail'],
            'solarOm.drawer.rma' => ['Garanzia costruttore (RMA)', 'Manufacturer warranty (RMA)', 'Herstellergarantie (RMA)', 'Garantie du fabricant (RMA)'],
            'solarOm.import.title' => ['Importa rapporto di termografia con drone', 'Import drone thermography report', 'Drohnen-Thermografiebericht importieren', 'Importer le rapport de thermographie par drone'],
            'solarOm.import.help' => ['Carica il CSV radiometrico (colonne: string_code, table_code, module_position_number, serial_number, defect_type, max_temp_c, delta_t_c, latitude, longitude, thermal_image_url, rgb_image_url).', 'Upload the radiometric CSV (columns: string_code, table_code, module_position_number, serial_number, defect_type, max_temp_c, delta_t_c, latitude, longitude, thermal_image_url, rgb_image_url).', 'Radiometrische CSV hochladen (Spalten: string_code, table_code, module_position_number, serial_number, defect_type, max_temp_c, delta_t_c, latitude, longitude, thermal_image_url, rgb_image_url).', 'Chargez le CSV radiométrique (colonnes : string_code, table_code, module_position_number, serial_number, defect_type, max_temp_c, delta_t_c, latitude, longitude, thermal_image_url, rgb_image_url).'],
            'solarOm.import.file' => ['File CSV', 'CSV file', 'CSV-Datei', 'Fichier CSV'],
            'solarOm.import.csv' => ['Contenuto CSV', 'CSV content', 'CSV-Inhalt', 'Contenu CSV'],
            'solarOm.import.result' => ['Importate {defects} anomalie, {mapped} mappate, {workOrders} ordini di lavoro, {dossiers} dossier RMA.', 'Imported {defects} anomalies, {mapped} mapped, {workOrders} work orders, {dossiers} RMA dossiers.', '{defects} Auffälligkeiten importiert, {mapped} zugeordnet, {workOrders} Arbeitsaufträge, {dossiers} RMA-Dossiers.', '{defects} anomalies importées, {mapped} rattachées, {workOrders} ordres de travail, {dossiers} dossiers RMA.'],
            'solarOm.soiling.breakEven' => ['Il lavaggio è conveniente: la perdita da soiling ha superato il costo di lavaggio.', 'Washing pays off: the soiling loss exceeds the washing cost.', 'Die Reinigung lohnt sich: der Verschmutzungsverlust übersteigt die Reinigungskosten.', 'Le lavage est rentable : la perte par salissure dépasse le coût du lavage.'],
            'solarOm.soiling.breakEvenDetail' => ['Perdita accumulata {loss} {currency} contro un costo di lavaggio di {cost} {currency}.', 'Accumulated loss {loss} {currency} against a washing cost of {cost} {currency}.', 'Aufgelaufener Verlust {loss} {currency} gegenüber Reinigungskosten von {cost} {currency}.', 'Perte cumulée {loss} {currency} pour un coût de lavage de {cost} {currency}.'],
            'solarOm.soiling.projection' => ['Pareggio economico stimato tra {days} giorni.', 'Economic break-even expected in {days} days.', 'Wirtschaftlicher Break-even in etwa {days} Tagen.', 'Seuil de rentabilité estimé dans {days} jours.'],
            'solarOm.soiling.baseline' => ['PR a pannelli puliti', 'Clean panel PR', 'PR bei sauberen Modulen', 'PR à panneaux propres'],
            'solarOm.soiling.current' => ['PR attuale', 'Current PR', 'Aktuelle PR', 'PR actuel'],
            'solarOm.soiling.index' => ['Indice di soiling', 'Soiling index', 'Verschmutzungsindex', 'Indice de salissure'],
            'solarOm.soiling.cumulativeLoss' => ['Perdita economica accumulata', 'Accumulated economic loss', 'Aufgelaufener wirtschaftlicher Verlust', 'Perte économique cumulée'],
            'solarOm.soiling.washingCost' => ['Costo di lavaggio', 'Washing cost', 'Reinigungskosten', 'Coût du lavage'],
            'solarOm.roi.title' => ['Calcolatore ROI del lavaggio', 'Washing ROI calculator', 'ROI-Rechner der Reinigung', 'Calculateur de ROI du lavage'],
            'solarOm.roi.cost' => ['Costo del lavaggio', 'Washing cost', 'Reinigungskosten', 'Coût du lavage'],
            'solarOm.roi.dailyLoss' => ['Perdita giornaliera da soiling', 'Daily soiling loss', 'Täglicher Verschmutzungsverlust', 'Perte quotidienne par salissure'],
            'solarOm.roi.payback' => ['Il lavaggio si ripaga in {days} giorni.', 'The washing pays back in {days} days.', 'Die Reinigung amortisiert sich in {days} Tagen.', 'Le lavage est amorti en {days} jours.'],
            'solarOm.roi.noLoss' => ['Nessuna perdita giornaliera: non c\'è ritorno da calcolare.', 'No daily loss: there is no pay-back to compute.', 'Kein täglicher Verlust: keine Amortisation berechenbar.', 'Aucune perte quotidienne : pas de retour à calculer.'],
            'solarOm.adm.produced' => ['Energia prodotta', 'Energy produced', 'Erzeugte Energie', 'Énergie produite'],
            'solarOm.adm.selfConsumed' => ['Energia autoconsumata', 'Self-consumed energy', 'Eigenverbrauchte Energie', 'Énergie autoconsommée'],
            'solarOm.adm.injected' => ['Energia immessa in rete', 'Energy injected into the grid', 'Ins Netz eingespeiste Energie', 'Énergie injectée dans le réseau'],
            'solarOm.adm.days' => ['Giorni con dati', 'Days with data', 'Tage mit Daten', 'Jours avec données'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'solarOm.plantType.utility_scale' => ['Parco utility-scale', 'Utility-scale park', 'Freiflächenpark (Utility-Scale)', 'Parc utility-scale'],
            'solarOm.plantType.ci_rooftop' => ['Tetto C&I', 'C&I rooftop', 'C&I-Dachanlage', 'Toiture C&I'],
            'solarOm.plantType.bess' => ['BESS', 'BESS', 'BESS', 'BESS'],
            'solarOm.slaStatus.ok' => ['Entro garanzia', 'Within guarantee', 'Innerhalb der Garantie', 'Dans la garantie'],
            'solarOm.slaStatus.below' => ['Sotto garanzia', 'Below guarantee', 'Unter Garantie', 'Sous la garantie'],
            'solarOm.slaStatus.no_data' => ['Senza dati', 'No data', 'Keine Daten', 'Sans données'],
            'solarOm.slaKind.penalty' => ['Penale SLA', 'SLA penalty', 'SLA-Pönale', 'Pénalité SLA'],
            'solarOm.slaKind.bonus' => ['Bonus di performance', 'Performance bonus', 'Leistungsbonus', 'Bonus de performance'],
            'solarOm.slaKind.none' => ['Nessuna liquidazione', 'No settlement', 'Keine Abrechnung', 'Aucun décompte'],
            'solarOm.elementStatus.operational' => ['In servizio', 'Operational', 'In Betrieb', 'En service'],
            'solarOm.elementStatus.fault' => ['Guasto', 'Fault', 'Störung', 'Défaut'],
            'solarOm.elementStatus.curtailed_dso' => ['Limitato dal DSO', 'Curtailed by the DSO', 'Vom DSO abgeregelt', 'Écrêté par le DSO'],
            'solarOm.elementStatus.maintenance' => ['In manutenzione', 'In maintenance', 'In Wartung', 'En maintenance'],
            'solarOm.liveReason.inverter_outage' => ['Inverter fermo', 'Inverter outage', 'Wechselrichterausfall', 'Onduleur à l\'arrêt'],
            'solarOm.liveReason.current_deviation' => ['Corrente inferiore alle stringhe sorelle', 'Current below the sibling strings', 'Strom unter den Schwester-Strings', 'Courant inférieur aux strings voisins'],
            'solarOm.liveReason.open_string' => ['Stringa aperta', 'Open string', 'Offener String', 'String ouvert'],
            'solarOm.moduleState.healthy' => ['Sano', 'Healthy', 'Gesund', 'Sain'],
            'solarOm.moduleState.hot_spot' => ['Hot spot', 'Hot spot', 'Hotspot', 'Point chaud'],
            'solarOm.moduleState.bypass_diode' => ['Diodo di bypass', 'Bypass diode', 'Bypassdiode', 'Diode bypass'],
            'solarOm.moduleState.pid_delamination' => ['PID / delaminazione', 'PID / delamination', 'PID / Delamination', 'PID / délaminage'],
            'solarOm.moduleState.open_string' => ['Stringa aperta', 'Open string', 'Offener String', 'String ouvert'],
            'solarOm.defectType.hot_spot_delta_t_gt_20c' => ['Hot spot (ΔT oltre 20 °C)', 'Hot spot (ΔT above 20 °C)', 'Hotspot (ΔT über 20 °C)', 'Point chaud (ΔT supérieur à 20 °C)'],
            'solarOm.defectType.bypass_diode_short_open_substring' => ['Diodo di bypass in corto / aperto (substring)', 'Bypass diode short / open (substring)', 'Bypassdiode Kurzschluss / offen (Substring)', 'Diode bypass en court-circuit / ouverte (substring)'],
            'solarOm.defectType.junction_box_overheating' => ['Surriscaldamento scatola di giunzione', 'Junction box overheating', 'Überhitzung der Anschlussdose', 'Surchauffe de la boîte de jonction'],
            'solarOm.defectType.broken_glass_delamination_snail_trails' => ['Vetro rotto, delaminazione, snail trails', 'Broken glass, delamination, snail trails', 'Glasbruch, Delamination, Snail Trails', 'Verre brisé, délaminage, snail trails'],
            'solarOm.defectType.pid_potential_induced_degradation' => ['Degradazione indotta dal potenziale (PID)', 'Potential induced degradation (PID)', 'Potenzialinduzierte Degradation (PID)', 'Dégradation induite par le potentiel (PID)'],
            'solarOm.defectType.open_string' => ['Stringa aperta', 'Open string', 'Offener String', 'String ouvert'],
            'solarOm.iecClass.iec_class_1' => ['Classe IEC 1', 'IEC class 1', 'IEC-Klasse 1', 'Classe CEI 1'],
            'solarOm.iecClass.iec_class_2' => ['Classe IEC 2', 'IEC class 2', 'IEC-Klasse 2', 'Classe CEI 2'],
            'solarOm.iecClass.iec_class_3' => ['Classe IEC 3', 'IEC class 3', 'IEC-Klasse 3', 'Classe CEI 3'],
            'solarOm.rmaStatus.none' => ['Nessun dossier', 'No dossier', 'Kein Dossier', 'Aucun dossier'],
            'solarOm.rmaStatus.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'solarOm.rmaStatus.submitted' => ['Inviato al costruttore', 'Sent to the manufacturer', 'An den Hersteller gesendet', 'Envoyé au fabricant'],
            'solarOm.rmaStatus.accepted' => ['Accettato', 'Accepted', 'Akzeptiert', 'Accepté'],
            'solarOm.rmaStatus.rejected' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'solarOm.workOrderStatus.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'solarOm.workOrderStatus.in_progress' => ['In corso', 'In progress', 'In Arbeit', 'En cours'],
            'solarOm.workOrderStatus.done' => ['Chiuso', 'Done', 'Erledigt', 'Terminé'],
            'solarOm.workOrderStatus.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'solarOm.campaignType.panel_washing' => ['Lavaggio moduli', 'Panel washing', 'Modulreinigung', 'Lavage des modules'],
            'solarOm.campaignType.vegetation_mowing' => ['Sfalcio vegetazione', 'Vegetation mowing', 'Vegetationsmahd', 'Fauchage de la végétation'],
            'solarOm.cleaningMethod.ro_water_rotating_brushes' => ['Acqua demineralizzata (osmosi) e spazzole rotanti', 'Demineralised (RO) water and rotating brushes', 'Demineralisiertes Wasser (Osmose) und rotierende Bürsten', 'Eau déminéralisée (osmose) et brosses rotatives'],
            'solarOm.cleaningMethod.autonomous_robot' => ['Robot autonomo', 'Autonomous robot', 'Autonomer Roboter', 'Robot autonome'],
            'solarOm.cleaningMethod.manual_osmosis' => ['Osmosi manuale', 'Manual osmosis', 'Manuelle Osmose', 'Osmose manuelle'],
            'solarOm.campaignStatus.proposed' => ['Proposta', 'Proposed', 'Vorgeschlagen', 'Proposée'],
            'solarOm.campaignStatus.scheduled' => ['Pianificata', 'Scheduled', 'Geplant', 'Planifiée'],
            'solarOm.campaignStatus.executed' => ['Eseguita', 'Executed', 'Durchgeführt', 'Exécutée'],
            'solarOm.campaignStatus.certified' => ['Certificata', 'Certified', 'Zertifiziert', 'Certifiée'],
            'solarOm.campaignStatus.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'solarOm.complianceType.spi_relay_test_5years_cei016_021' => ['Prova relè SPI quinquennale (CEI 0-16 / 0-21)', '5-year SPI relay test (CEI 0-16 / 0-21)', 'SPI-Relaisprüfung alle 5 Jahre (CEI 0-16 / 0-21)', 'Essai quinquennal du relais SPI (CEI 0-16 / 0-21)'],
            'solarOm.complianceType.annual_customs_declaration_adm' => ['Dichiarazione annuale ADM officina elettrica (31 marzo)', 'ADM officina elettrica annual declaration (31 March)', 'Jährliche ADM-Erklärung Officina Elettrica (31. März)', 'Déclaration annuelle ADM officina elettrica (31 mars)'],
            'solarOm.complianceType.customs_license_fee_adm' => ['Diritto di licenza ADM (16 dicembre)', 'ADM licence fee (16 December)', 'ADM-Lizenzgebühr (16. Dezember)', 'Redevance de licence ADM (16 décembre)'],
            'solarOm.complianceType.customs_fiscal_meter_calibration_3years_adm' => ['Taratura triennale contatore fiscale UTF / ADM e TA / TV', '3-year UTF / ADM fiscal meter and CT / VT calibration', 'Dreijährige Eichung Fiskalzähler UTF / ADM und Wandler', 'Étalonnage triennal du compteur fiscal UTF / ADM et TC / TT'],
            'solarOm.complianceType.gse_fuel_mix_and_incentive_compliance' => ['GSE fuel mix e conformità incentivi (Conto Energia / FER)', 'GSE fuel mix and incentive compliance (Conto Energia / FER)', 'GSE Fuel Mix und Förder-Compliance (Conto Energia / FER)', 'Fuel mix GSE et conformité des incitations (Conto Energia / FER)'],
            'solarOm.complianceType.ch_oibt_esti_periodic_inspection' => ['Controllo periodico OIBT / ESTI', 'OIBT / ESTI periodic inspection', 'Periodische Kontrolle NIV / ESTI', 'Contrôle périodique OIBT / ESTI'],
            'solarOm.complianceType.ch_pronovo_ric_ru_compliance' => ['Conformità Pronovo RIC / RU', 'Pronovo RIC / RU compliance', 'Pronovo KEV / EIV Compliance', 'Conformité Pronovo RPC / RU'],
            'solarOm.complianceStatus.compliant' => ['In regola', 'Compliant', 'Konform', 'En règle'],
            'solarOm.complianceStatus.expiring_soon' => ['In scadenza', 'Expiring soon', 'Bald fällig', 'Bientôt échue'],
            'solarOm.complianceStatus.overdue' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            'solarOm.complianceStatus.submitted' => ['Caricata sul portale', 'Uploaded to the portal', 'Auf dem Portal hochgeladen', 'Déposée sur le portail'],
            'solarOm.billing.om_fee' => ['Fattura il canone O&M del periodo (FatturaPA per l\'Italia, QR-bill per la Svizzera).', 'Invoice the O&M fee of the period (FatturaPA for Italy, QR-bill for Switzerland).', 'O&M-Gebühr der Periode fakturieren (FatturaPA für Italien, QR-Rechnung für die Schweiz).', 'Facturer la redevance O&M de la période (FatturaPA pour l\'Italie, QR-facture pour la Suisse).'],
            'solarOm.billing.sla_settlement' => ['Fattura il bonus SLA o emette la nota di credito per la penale del periodo.', 'Invoice the SLA bonus or issue the credit note for the penalty of the period.', 'SLA-Bonus fakturieren oder Gutschrift für die Pönale der Periode ausstellen.', 'Facturer le bonus SLA ou émettre l\'avoir pour la pénalité de la période.'],
            'solarOm.dialog.create' => ['Nuova campagna', 'New campaign', 'Neue Kampagne', 'Nouvelle campagne'],
            'solarOm.dialog.plan' => ['Pianifica la campagna', 'Plan the campaign', 'Kampagne planen', 'Planifier la campagne'],
            'solarOm.dialog.execute' => ['Registro di esecuzione', 'Execution log', 'Durchführungsprotokoll', 'Journal d\'exécution'],
            'solarOm.dialog.invoice' => ['Fattura la campagna', 'Invoice the campaign', 'Kampagne fakturieren', 'Facturer la campagne'],
            'solarOm.dialog.complete' => ['Registra il certificato', 'Record the certificate', 'Zertifikat erfassen', 'Enregistrer le certificat'],
            'solarOm.dialog.submit' => ['Caricamento sul portale', 'Portal upload', 'Portal-Upload', 'Dépôt sur le portail'],
            'solarOm.dialog.adm' => ['Dichiarazione annuale ADM', 'ADM annual declaration', 'Jährliche ADM-Erklärung', 'Déclaration annuelle ADM'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        return [
            'solarOm.error.generic' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
            'solarOm.error.plant_not_found' => ['Impianto non trovato.', 'Plant not found.', 'Anlage nicht gefunden.', 'Centrale introuvable.'],
            'solarOm.error.string_not_found' => ['Stringa non trovata.', 'String not found.', 'String nicht gefunden.', 'String introuvable.'],
            'solarOm.error.thermography_report_empty' => ['Il rapporto non contiene anomalie.', 'The report contains no anomaly.', 'Der Bericht enthält keine Auffälligkeit.', 'Le rapport ne contient aucune anomalie.'],
            'solarOm.error.thermography_defect_type_invalid' => ['Riga {row}: tipo di difetto "{value}" sconosciuto.', 'Row {row}: unknown defect type "{value}".', 'Zeile {row}: unbekannter Defekttyp "{value}".', 'Ligne {row} : type de défaut "{value}" inconnu.'],
            'solarOm.error.defect_not_mapped' => ['L\'anomalia non è mappata su un modulo.', 'The anomaly is not mapped on a module.', 'Die Auffälligkeit ist keinem Modul zugeordnet.', 'L\'anomalie n\'est pas rattachée à un module.'],
            'solarOm.error.defect_not_claimable' => ['Un difetto di tipo {type} non dà diritto a un reclamo in garanzia.', 'A defect of type {type} carries no warranty claim.', 'Ein Defekt vom Typ {type} begründet keinen Garantieanspruch.', 'Un défaut de type {type} ne donne pas droit à une réclamation de garantie.'],
            'solarOm.error.module_out_of_warranty' => ['Il modulo ha {age} anni e la garanzia è di {warranty} anni.', 'The module is {age} years old and its warranty is {warranty} years.', 'Das Modul ist {age} Jahre alt, die Garantie beträgt {warranty} Jahre.', 'Le module a {age} ans et la garantie est de {warranty} ans.'],
            'solarOm.error.defect_work_order_exists' => ['Esiste già un ordine di lavoro per questa anomalia.', 'A work order already exists for this anomaly.', 'Für diese Auffälligkeit besteht bereits ein Arbeitsauftrag.', 'Un ordre de travail existe déjà pour cette anomalie.'],
            'solarOm.error.campaign_not_found' => ['Campagna non trovata.', 'Campaign not found.', 'Kampagne nicht gefunden.', 'Campagne introuvable.'],
            'solarOm.error.campaign_invalid_transition' => ['La campagna non può passare dallo stato {status}.', 'The campaign cannot move from the status {status}.', 'Die Kampagne kann nicht aus dem Status {status} wechseln.', 'La campagne ne peut pas quitter le statut {status}.'],
            'solarOm.error.campaign_not_washing' => ['Solo un lavaggio può essere certificato.', 'Only a washing can be certified.', 'Nur eine Reinigung kann zertifiziert werden.', 'Seul un lavage peut être certifié.'],
            'solarOm.error.campaign_not_executed' => ['Registra prima l\'esecuzione della campagna.', 'Log the execution of the campaign first.', 'Erfassen Sie zuerst die Durchführung der Kampagne.', 'Enregistrez d\'abord l\'exécution de la campagne.'],
            'solarOm.error.campaign_insufficient_data' => ['Giorni comparabili insufficienti prima e dopo il lavaggio.', 'Not enough comparable days before and after the washing.', 'Nicht genügend vergleichbare Tage vor und nach der Reinigung.', 'Pas assez de jours comparables avant et après le lavage.'],
            'solarOm.error.campaign_not_billable' => ['La campagna non è fatturabile (stato {status}, già fatturata o senza costo).', 'The campaign cannot be invoiced (status {status}, already invoiced or without cost).', 'Die Kampagne kann nicht fakturiert werden (Status {status}, bereits fakturiert oder ohne Kosten).', 'La campagne ne peut pas être facturée (statut {status}, déjà facturée ou sans coût).'],
            'solarOm.error.schedule_not_found' => ['Adempimento non trovato.', 'Obligation not found.', 'Pflicht nicht gefunden.', 'Obligation introuvable.'],
            'solarOm.error.schedule_already_completed' => ['L\'adempimento è già completato.', 'The obligation is already completed.', 'Die Pflicht ist bereits erfüllt.', 'L\'obligation est déjà accomplie.'],
            'solarOm.error.schedule_not_completed' => ['Registra il certificato prima di fatturare.', 'Record the certificate before invoicing.', 'Erfassen Sie das Zertifikat vor der Fakturierung.', 'Enregistrez le certificat avant de facturer.'],
            'solarOm.error.customer_contact_required' => ['Scegli il cliente da fatturare.', 'Choose the customer to invoice.', 'Wählen Sie den zu fakturierenden Kunden.', 'Choisissez le client à facturer.'],
            'solarOm.error.already_invoiced' => ['Servizio già fatturato.', 'Service already invoiced.', 'Leistung bereits fakturiert.', 'Prestation déjà facturée.'],
            'solarOm.error.billing_amount_required' => ['Inserisci l\'importo da fatturare.', 'Enter the amount to invoice.', 'Geben Sie den zu fakturierenden Betrag ein.', 'Saisissez le montant à facturer.'],
            'solarOm.error.om_fee_not_configured' => ['L\'impianto non ha un canone O&M mensile.', 'The plant has no monthly O&M fee.', 'Die Anlage hat keine monatliche O&M-Gebühr.', 'La centrale n\'a pas de redevance O&M mensuelle.'],
            'solarOm.error.sla_nothing_to_settle' => ['Disponibilità entro la garanzia: nessun bonus o penale.', 'Availability within the guarantee: no bonus or penalty.', 'Verfügbarkeit innerhalb der Garantie: weder Bonus noch Pönale.', 'Disponibilité dans la garantie : ni bonus ni pénalité.'],
            'solarOm.error.sla_period_required' => ['Inserisci il periodo della liquidazione.', 'Enter the settlement period.', 'Geben Sie die Abrechnungsperiode ein.', 'Saisissez la période du décompte.'],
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
