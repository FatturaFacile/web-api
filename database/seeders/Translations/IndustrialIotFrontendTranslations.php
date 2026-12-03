<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the industrial IoT connector, OEE and Andon board (Mod 163): the Andon board with the OEE gauges and the stop reason dialog, the recipe
 * dispatch drawer, the downtime Pareto, the energy and compliance dashboard (Industria 4.0 / Transizione 5.0 for Italy, EnAW / IEC 62443 for Switzerland),
 * the gateway and node mapping configuration, and the codes the API reports (statuses, protocols, reasons, errors).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (OEE, OPC-UA, MQTT, PLC, CNC, EnAW, IEC 62443, MIMIT) stay untranslated.
 */
final class IndustrialIotFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::labels(),
            self::screens(),
            self::enums(),
            self::codes(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.IOT_ANDON' => ['IoT industriale e Andon', 'Industrial IoT and Andon', 'Industrielles IoT und Andon', 'IoT industriel et Andon'],
            'NAV.IOT_ANDON_BOARD' => ['Andon board', 'Andon board', 'Andon-Board', 'Tableau Andon'],
            'NAV.IOT_ANDON_DOWNTIME' => ['Fermi macchina', 'Machine downtime', 'Maschinenstillstände', 'Arrêts machine'],
            'NAV.IOT_ANDON_ENERGY' => ['Energia e conformità', 'Energy and compliance', 'Energie und Compliance', 'Énergie et conformité'],
            'NAV.IOT_ANDON_GATEWAYS' => ['Gateway e mappatura nodi', 'Gateways and node mapping', 'Gateways und Knotenzuordnung', 'Passerelles et mappage des nœuds'],
            'PAGE_TITLE.IOT_ANDON' => ['Connettore IoT industriale, OEE e Andon', 'Industrial IoT connector, OEE and Andon', 'Industrieller IoT-Konnektor, OEE und Andon', 'Connecteur IoT industriel, OEE et Andon'],
            'PAGE_TITLE.IOT_ANDON_BOARD' => ['Andon board di reparto', 'Shop-floor Andon board', 'Andon-Board der Fertigung', 'Tableau Andon de l’atelier'],
            'PAGE_TITLE.IOT_ANDON_DOWNTIME' => ['Analisi Pareto dei fermi', 'Downtime Pareto analysis', 'Pareto-Analyse der Stillstände', 'Analyse Pareto des arrêts'],
            'PAGE_TITLE.IOT_ANDON_ENERGY' => ['Consumi energetici e conformità Industria 4.0', 'Energy consumption and Industry 4.0 compliance', 'Energieverbrauch und Industrie-4.0-Compliance', 'Consommation d’énergie et conformité Industrie 4.0'],
            'PAGE_TITLE.IOT_ANDON_GATEWAYS' => ['Gateway IoT e mappatura nodi PLC', 'IoT gateways and PLC node mapping', 'IoT-Gateways und SPS-Knotenzuordnung', 'Passerelles IoT et mappage des nœuds PLC'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'iot.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'iot.action.kiosk' => ['Modalità TV / kiosk', 'TV / kiosk mode', 'TV-/Kiosk-Modus', 'Mode TV / kiosque'],
            'iot.action.exitKiosk' => ['Esci dalla modalità kiosk', 'Exit kiosk mode', 'Kiosk-Modus beenden', 'Quitter le mode kiosque'],
            'iot.action.assignReason' => ['Assegna causale', 'Assign reason', 'Grund zuweisen', 'Attribuer un motif'],
            'iot.action.dispatchRecipe' => ['Invia ricetta', 'Send recipe', 'Rezept senden', 'Envoyer la recette'],
            'iot.action.dispatch' => ['Invia alla macchina', 'Send to machine', 'An Maschine senden', 'Envoyer à la machine'],
            'iot.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'iot.action.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'iot.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'iot.action.newGateway' => ['Nuovo gateway', 'New gateway', 'Neues Gateway', 'Nouvelle passerelle'],
            'iot.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'iot.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'iot.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'iot.action.validateMappings' => ['Valida mappatura', 'Validate mapping', 'Zuordnung prüfen', 'Valider le mappage'],
            'iot.action.testConnection' => ['Test connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],

            'iot.field.partProgram' => ['Part-program', 'Part program', 'Teileprogramm', 'Programme pièce'],
            'iot.field.alarm' => ['Allarme', 'Alarm', 'Alarm', 'Alarme'],
            'iot.field.workOrder' => ['Ordine di produzione', 'Work order', 'Fertigungsauftrag', 'Ordre de fabrication'],
            'iot.field.phase' => ['Fase', 'Phase', 'Phase', 'Phase'],
            'iot.field.targetQuantity' => ['Quantità obiettivo', 'Target quantity', 'Zielmenge', 'Quantité cible'],
            'iot.field.workCenter' => ['Centro di lavoro', 'Work center', 'Arbeitsplatz', 'Poste de travail'],
            'iot.field.shift' => ['Turno', 'Shift', 'Schicht', 'Équipe'],
            'iot.field.stopCategory' => ['Categoria di fermo', 'Stop category', 'Stillstandskategorie', 'Catégorie d’arrêt'],
            'iot.field.protocol' => ['Protocollo', 'Protocol', 'Protokoll', 'Protocole'],
            'iot.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'iot.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'iot.field.heartbeat' => ['Heartbeat', 'Heartbeat', 'Heartbeat', 'Heartbeat'],
            'iot.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'iot.field.endpoint' => ['Endpoint o topic', 'Endpoint or topic', 'Endpunkt oder Topic', 'Point d’accès ou topic'],
            'iot.field.authUser' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'iot.field.authSecret' => ['Segreto / password', 'Secret / password', 'Geheimnis / Passwort', 'Secret / mot de passe'],
            'iot.field.microStopThreshold' => ['Soglia micro-fermo (secondi)', 'Micro-stop threshold (seconds)', 'Mikrostopp-Schwelle (Sekunden)', 'Seuil de micro-arrêt (secondes)'],
            'iot.field.nominalCycleTime' => ['Tempo ciclo nominale (secondi)', 'Nominal cycle time (seconds)', 'Nenn-Zykluszeit (Sekunden)', 'Temps de cycle nominal (secondes)'],
            'iot.field.kwhRate' => ['Costo per kWh', 'Cost per kWh', 'Kosten pro kWh', 'Coût par kWh'],
            'iot.field.dispatchedAt' => ['Inviato il', 'Dispatched at', 'Gesendet am', 'Envoyé le'],
            'iot.field.recordedAt' => ['Rilevato il', 'Recorded at', 'Erfasst am', 'Relevé le'],
            'iot.field.status' => ['Stato', 'Status', 'Status', 'Statut'],

            'iot.metric.oee' => ['OEE', 'OEE', 'OEE', 'OEE'],
            'iot.metric.availability' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'iot.metric.performance' => ['Prestazione', 'Performance', 'Leistung', 'Performance'],
            'iot.metric.quality' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],
            'iot.metric.goodParts' => ['Pezzi buoni', 'Good parts', 'Gutteile', 'Pièces bonnes'],
            'iot.metric.scrapParts' => ['Scarti', 'Scrap', 'Ausschuss', 'Rebuts'],
            'iot.metric.power' => ['Potenza (kW)', 'Power (kW)', 'Leistung (kW)', 'Puissance (kW)'],
            'iot.metric.kwhPerUnit' => ['kWh / pezzo', 'kWh / unit', 'kWh / Stück', 'kWh / pièce'],

            'iot.common.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'iot.common.no' => ['No', 'No', 'Nein', 'Non'],

            'iot.mapping.machine_state_node' => ['Nodo stato macchina', 'Machine state node', 'Knoten Maschinenstatus', 'Nœud d’état machine'],
            'iot.mapping.good_parts_counter_node' => ['Nodo contatore pezzi buoni', 'Good parts counter node', 'Knoten Gutteilzähler', 'Nœud compteur de pièces bonnes'],
            'iot.mapping.scrap_counter_node' => ['Nodo contatore scarti', 'Scrap counter node', 'Knoten Ausschusszähler', 'Nœud compteur de rebuts'],
            'iot.mapping.part_program_recipe_node' => ['Nodo part-program / ricetta', 'Part program / recipe node', 'Knoten Teileprogramm / Rezept', 'Nœud programme pièce / recette'],
            'iot.mapping.target_quantity_node' => ['Nodo quantità obiettivo', 'Target quantity node', 'Knoten Zielmenge', 'Nœud quantité cible'],
            'iot.mapping.work_order_number_node' => ['Nodo numero ordine', 'Work order number node', 'Knoten Auftragsnummer', 'Nœud numéro d’ordre'],
            'iot.mapping.active_power_kw_node' => ['Nodo potenza attiva (kW)', 'Active power node (kW)', 'Knoten Wirkleistung (kW)', 'Nœud puissance active (kW)'],
            'iot.mapping.cumulative_energy_kwh_node' => ['Nodo energia cumulata (kWh)', 'Cumulative energy node (kWh)', 'Knoten kumulierte Energie (kWh)', 'Nœud énergie cumulée (kWh)'],
            'iot.mapping.alarm_code_node' => ['Nodo codice allarme', 'Alarm code node', 'Knoten Alarmcode', 'Nœud code d’alarme'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'iot.board.stopBanner' => ['Fermi in attesa della causale operatore', 'Stops waiting for the operator reason', 'Stillstände ohne Bedienergrund', 'Arrêts en attente du motif opérateur'],
            'iot.board.empty' => ['Nessuna macchina collegata', 'No machine connected', 'Keine Maschine verbunden', 'Aucune machine connectée'],
            'iot.board.microStop' => ['Micro-fermo', 'Micro-stop', 'Mikrostopp', 'Micro-arrêt'],
            'iot.board.reasonTitle' => ['Causale del fermo', 'Stop reason', 'Stillstandsgrund', 'Motif de l’arrêt'],
            'iot.board.reasonHint' => ['Seleziona la causale: viene salvata con un solo clic.', 'Select the reason: it is saved with one click.', 'Grund wählen: er wird mit einem Klick gespeichert.', 'Sélectionnez le motif : il est enregistré en un clic.'],

            'iot.dispatch.title' => ['Invio ricetta e part-program', 'Recipe and part program dispatch', 'Rezept- und Teileprogramm-Übertragung', 'Envoi de recette et de programme pièce'],
            'iot.dispatch.parameters' => ['Parametri ricetta', 'Recipe parameters', 'Rezeptparameter', 'Paramètres de recette'],
            'iot.dispatch.paramKey' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'iot.dispatch.paramValue' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'iot.dispatch.addParameter' => ['Aggiungi parametro', 'Add parameter', 'Parameter hinzufügen', 'Ajouter un paramètre'],
            'iot.dispatch.result' => ['Esito e conferma della macchina', 'Result and machine acknowledgment', 'Ergebnis und Quittung der Maschine', 'Résultat et accusé de réception de la machine'],

            'iot.downtime.empty' => ['Nessun fermo nel periodo', 'No stops in the period', 'Keine Stillstände im Zeitraum', 'Aucun arrêt sur la période'],
            'iot.downtime.total' => ['Tempo di fermo totale', 'Total downtime', 'Gesamte Stillstandszeit', 'Temps d’arrêt total'],
            'iot.downtime.microStops' => ['Micro-fermi', 'Micro-stops', 'Mikrostopps', 'Micro-arrêts'],
            'iot.downtime.prolongedStops' => ['Fermi prolungati', 'Prolonged stops', 'Lange Stillstände', 'Arrêts prolongés'],
            'iot.downtime.chart' => ['Grafico di Pareto dei fermi', 'Downtime Pareto chart', 'Pareto-Diagramm der Stillstände', 'Diagramme de Pareto des arrêts'],
            'iot.downtime.duration' => ['Durata', 'Duration', 'Dauer', 'Durée'],
            'iot.downtime.count' => ['Eventi', 'Events', 'Ereignisse', 'Événements'],
            'iot.downtime.cumulative' => ['% cumulata', 'Cumulative %', 'Kumulierte %', '% cumulé'],

            'iot.energy.totalKwh' => ['Energia totale (kWh)', 'Total energy (kWh)', 'Gesamtenergie (kWh)', 'Énergie totale (kWh)'],
            'iot.energy.cost' => ['Costo energia allocato', 'Allocated energy cost', 'Zugeordnete Energiekosten', 'Coût d’énergie alloué'],
            'iot.energy.avgKw' => ['Carico medio (kW)', 'Average load (kW)', 'Mittlere Last (kW)', 'Charge moyenne (kW)'],
            'iot.energy.peakKw' => ['Picco (kW)', 'Peak (kW)', 'Spitze (kW)', 'Pointe (kW)'],
            'iot.energy.loadTrend' => ['Andamento del carico (kW)', 'Load trend (kW)', 'Lastverlauf (kW)', 'Évolution de la charge (kW)'],
            'iot.energy.empty' => ['Nessun dato di consumo nel periodo', 'No consumption data in the period', 'Keine Verbrauchsdaten im Zeitraum', 'Aucune donnée de consommation sur la période'],
            'iot.energy.baseline' => ['Confronto ex-ante / ex-post', 'Ex-ante vs. ex-post comparison', 'Vergleich Ex-ante / Ex-post', 'Comparaison ex-ante / ex-post'],
            'iot.energy.exAnte' => ['kWh / pezzo ex-ante', 'kWh / unit ex-ante', 'kWh / Stück ex-ante', 'kWh / pièce ex-ante'],
            'iot.energy.exPost' => ['kWh / pezzo ex-post', 'kWh / unit ex-post', 'kWh / Stück ex-post', 'kWh / pièce ex-post'],
            'iot.energy.reduction' => ['Riduzione consumo specifico', 'Specific energy reduction', 'Reduktion des spezifischen Verbrauchs', 'Réduction de la consommation spécifique'],
            'iot.energy.perWorkOrder' => ['Consumi per ordine di produzione', 'Consumption per work order', 'Verbrauch pro Fertigungsauftrag', 'Consommation par ordre de fabrication'],

            'iot.compliance.title.IT' => ['Dossier di interconnessione Industria 4.0 / Transizione 5.0', 'Industria 4.0 / Transition 5.0 interconnection dossier', 'Industria-4.0-/Transizione-5.0-Vernetzungsdossier', 'Dossier d’interconnexion Industria 4.0 / Transizione 5.0'],
            'iot.compliance.title.CH' => ['Rapporto Smart Factory EnAW / IEC 62443', 'EnAW / IEC 62443 smart factory report', 'Smart-Factory-Bericht EnAW / IEC 62443', 'Rapport Smart Factory EnAW / IEC 62443'],
            'iot.compliance.hint.IT' => ['Prova di interconnessione bidirezionale e confronto dei consumi ex-ante / ex-post per la perizia tecnica asseverata (Allegato A L. 232/2016, DL 19/2024).', 'Bidirectional interconnection proof and ex-ante / ex-post energy comparison for the sworn technical appraisal (Annex A Law 232/2016, DL 19/2024).', 'Nachweis der bidirektionalen Vernetzung und Ex-ante-/Ex-post-Energievergleich für das beeidete technische Gutachten (Anhang A G. 232/2016, DL 19/2024).', 'Preuve d’interconnexion bidirectionnelle et comparaison énergétique ex-ante / ex-post pour l’expertise technique assermentée (Annexe A L. 232/2016, DL 19/2024).'],
            'iot.compliance.hint.CH' => ['Efficienza energetica specifica rispetto agli obiettivi EnAW e traccia di audit OT/IT secondo IEC 62443.', 'Specific energy efficiency against the EnAW targets and OT/IT audit trail according to IEC 62443.', 'Spezifische Energieeffizienz gegenüber den EnAW-Zielen und OT/IT-Audit-Trail nach IEC 62443.', 'Efficacité énergétique spécifique par rapport aux objectifs EnAW et piste d’audit OT/IT selon IEC 62443.'],
            'iot.compliance.export.IT' => ['Esporta perizia Industria 4.0 / 5.0', 'Export Industria 4.0 / 5.0 appraisal log', 'Industria-4.0-/5.0-Gutachten exportieren', 'Exporter l’expertise Industria 4.0 / 5.0'],
            'iot.compliance.export.CH' => ['Esporta rapporto EnAW / IEC 62443', 'Export EnAW / IEC 62443 report', 'EnAW-/IEC-62443-Bericht exportieren', 'Exporter le rapport EnAW / IEC 62443'],
            'iot.compliance.summary.interconnection_pairs_count' => ['Coppie downlink / uplink provate', 'Proven downlink / uplink pairs', 'Nachgewiesene Downlink-/Uplink-Paare', 'Paires downlink / uplink prouvées'],
            'iot.compliance.summary.baseline_kwh_per_unit' => ['kWh / pezzo di riferimento (ex-ante)', 'Baseline kWh / unit (ex-ante)', 'Referenz-kWh / Stück (Ex-ante)', 'kWh / pièce de référence (ex-ante)'],
            'iot.compliance.summary.current_kwh_per_unit' => ['kWh / pezzo attuale (ex-post)', 'Current kWh / unit (ex-post)', 'Aktuelle kWh / Stück (Ex-post)', 'kWh / pièce actuel (ex-post)'],
            'iot.compliance.summary.energy_reduction_pct' => ['Riduzione dei consumi (%)', 'Energy reduction (%)', 'Energiereduktion (%)', 'Réduction de la consommation (%)'],
            'iot.compliance.summary.tax_credit_bracket_pct' => ['Aliquota credito d’imposta Transizione 5.0 (%)', 'Transition 5.0 tax credit rate (%)', 'Steuergutschriftssatz Transizione 5.0 (%)', 'Taux de crédit d’impôt Transizione 5.0 (%)'],
            'iot.compliance.summary.total_kwh' => ['Energia totale (kWh)', 'Total energy (kWh)', 'Gesamtenergie (kWh)', 'Énergie totale (kWh)'],
            'iot.compliance.summary.downlink_count' => ['Comandi inviati alle macchine', 'Commands sent to machines', 'An Maschinen gesendete Befehle', 'Commandes envoyées aux machines'],
            'iot.compliance.summary.uplink_count' => ['Telemetrie ricevute', 'Telemetry records received', 'Empfangene Telemetriedaten', 'Télémétries reçues'],
            'iot.compliance.summary.kwh_per_unit' => ['kWh / pezzo', 'kWh / unit', 'kWh / Stück', 'kWh / pièce'],
            'iot.compliance.summary.kwh_per_shift_avg' => ['kWh / turno (media)', 'kWh / shift (average)', 'kWh / Schicht (Mittel)', 'kWh / équipe (moyenne)'],
            'iot.compliance.summary.target_kwh_per_unit' => ['Obiettivo kWh / pezzo (EnAW)', 'kWh / unit target (EnAW)', 'Ziel kWh / Stück (EnAW)', 'Objectif kWh / pièce (EnAW)'],
            'iot.compliance.summary.target_attained' => ['Obiettivo raggiunto', 'Target attained', 'Ziel erreicht', 'Objectif atteint'],
            'iot.compliance.summary.iec62443_gateways_total' => ['Gateway IEC 62443 totali', 'IEC 62443 gateways total', 'Gateways IEC 62443 gesamt', 'Passerelles IEC 62443 au total'],
            'iot.compliance.summary.iec62443_gateways_encrypted' => ['Gateway con endpoint cifrato', 'Gateways with encrypted endpoint', 'Gateways mit verschlüsseltem Endpunkt', 'Passerelles avec point d’accès chiffré'],
            'iot.compliance.summary.command_audit_entries' => ['Voci del registro audit dei comandi', 'Command audit log entries', 'Einträge im Befehls-Audit-Log', 'Entrées du journal d’audit des commandes'],

            'iot.gateway.new' => ['Nuovo gateway IoT', 'New IoT gateway', 'Neues IoT-Gateway', 'Nouvelle passerelle IoT'],
            'iot.gateway.edit' => ['Modifica gateway IoT', 'Edit IoT gateway', 'IoT-Gateway bearbeiten', 'Modifier la passerelle IoT'],
            'iot.gateway.authKept' => ['Lascia vuoto per mantenere le credenziali salvate', 'Leave empty to keep the stored credentials', 'Leer lassen, um die gespeicherten Zugangsdaten zu behalten', 'Laisser vide pour conserver les identifiants enregistrés'],
            'iot.gateway.authNone' => ['Nessuna credenziale salvata', 'No credentials stored', 'Keine Zugangsdaten gespeichert', 'Aucun identifiant enregistré'],
            'iot.gateway.mappings' => ['Mappatura nodi / registri', 'Node / register mapping', 'Knoten-/Registerzuordnung', 'Mappage des nœuds / registres'],
            'iot.gateway.mappingsValid' => ['La mappatura è valida', 'The mapping is valid', 'Die Zuordnung ist gültig', 'Le mappage est valide'],
            'iot.gateway.mappingsInvalid' => ['La mappatura contiene errori', 'The mapping contains errors', 'Die Zuordnung enthält Fehler', 'Le mappage contient des erreurs'],
            'iot.gateway.reachable' => ['Gateway raggiungibile', 'Gateway reachable', 'Gateway erreichbar', 'Passerelle joignable'],
            'iot.gateway.unreachable' => ['Gateway non raggiungibile', 'Gateway unreachable', 'Gateway nicht erreichbar', 'Passerelle injoignable'],
            'iot.gateway.downlinks' => ['Ultimi invii alla macchina (downlink)', 'Recent dispatches to the machine (downlink)', 'Letzte Sendungen an die Maschine (Downlink)', 'Derniers envois à la machine (downlink)'],
            'iot.gateway.uplinks' => ['Ultime telemetrie (uplink)', 'Recent telemetry (uplink)', 'Letzte Telemetrie (Uplink)', 'Dernière télémétrie (uplink)'],

            'iot.message.reasonSaved' => ['Causale del fermo salvata', 'Stop reason saved', 'Stillstandsgrund gespeichert', 'Motif de l’arrêt enregistré'],
            'iot.message.dispatched' => ['Ricetta inviata alla macchina', 'Recipe sent to the machine', 'Rezept an die Maschine gesendet', 'Recette envoyée à la machine'],
            'iot.message.exported' => ['Report esportato', 'Report exported', 'Bericht exportiert', 'Rapport exporté'],
            'iot.message.tested' => ['Test di connessione eseguito', 'Connection test done', 'Verbindungstest durchgeführt', 'Test de connexion effectué'],
            'iot.message.gatewaySaved' => ['Gateway salvato', 'Gateway saved', 'Gateway gespeichert', 'Passerelle enregistrée'],
            'iot.message.gatewayDeleted' => ['Gateway eliminato', 'Gateway deleted', 'Gateway gelöscht', 'Passerelle supprimée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return [
            'iot.enum.status.RUNNING_PRODUCTION' => ['In produzione', 'Running', 'In Produktion', 'En production'],
            'iot.enum.status.SETUP' => ['Attrezzaggio', 'Setup', 'Rüsten', 'Réglage'],
            'iot.enum.status.IDLE_STARVED' => ['In attesa / senza materiale', 'Idle / starved', 'Wartend / ohne Material', 'En attente / sans matière'],
            'iot.enum.status.UNPLANNED_BREAKDOWN' => ['Guasto non pianificato', 'Unplanned breakdown', 'Ungeplante Störung', 'Panne non planifiée'],
            'iot.enum.status.PLANNED_MAINTENANCE' => ['Manutenzione pianificata', 'Planned maintenance', 'Geplante Wartung', 'Maintenance planifiée'],
            'iot.enum.status.OFFLINE' => ['Offline', 'Offline', 'Offline', 'Hors ligne'],

            'iot.enum.stopCategory.UNPLANNED_BREAKDOWN' => ['Guasto non pianificato', 'Unplanned breakdown', 'Ungeplante Störung', 'Panne non planifiée'],
            'iot.enum.stopCategory.IDLE_STARVED' => ['In attesa / senza materiale', 'Idle / starved', 'Wartend / ohne Material', 'En attente / sans matière'],
            'iot.enum.stopCategory.SETUP' => ['Attrezzaggio', 'Setup', 'Rüsten', 'Réglage'],
            'iot.enum.stopCategory.PLANNED_MAINTENANCE' => ['Manutenzione pianificata', 'Planned maintenance', 'Geplante Wartung', 'Maintenance planifiée'],

            'iot.enum.protocol.OPC_UA' => ['OPC-UA', 'OPC-UA', 'OPC-UA', 'OPC-UA'],
            'iot.enum.protocol.MQTT_SPARKPLUG_B' => ['MQTT Sparkplug B', 'MQTT Sparkplug B', 'MQTT Sparkplug B', 'MQTT Sparkplug B'],
            'iot.enum.protocol.MODBUS_TCP' => ['Modbus TCP', 'Modbus TCP', 'Modbus TCP', 'Modbus TCP'],
            'iot.enum.protocol.MTCONNECT' => ['MTConnect', 'MTConnect', 'MTConnect', 'MTConnect'],

            'iot.enum.dispatchStatus.QUEUED' => ['In coda', 'Queued', 'In Warteschlange', 'En file'],
            'iot.enum.dispatchStatus.ACKNOWLEDGED' => ['Confermato dalla macchina', 'Acknowledged by the machine', 'Von der Maschine quittiert', 'Acquitté par la machine'],
            'iot.enum.dispatchStatus.FAILED' => ['Fallito', 'Failed', 'Fehlgeschlagen', 'Échoué'],

            'iot.enum.heartbeat.ONLINE' => ['Online', 'Online', 'Online', 'En ligne'],
            'iot.enum.heartbeat.OFFLINE' => ['Offline', 'Offline', 'Offline', 'Hors ligne'],
            'iot.enum.heartbeat.DEGRADED' => ['Degradato', 'Degraded', 'Eingeschränkt', 'Dégradé'],

            'iot.enum.reason.MATERIAL_SHORTAGE' => ['Mancanza materiale', 'Material shortage', 'Materialmangel', 'Manque de matière'],
            'iot.enum.reason.TOOL_CHANGE' => ['Cambio utensile', 'Tool change', 'Werkzeugwechsel', 'Changement d’outil'],
            'iot.enum.reason.OPERATOR_ABSENT' => ['Operatore assente', 'Operator absent', 'Bediener abwesend', 'Opérateur absent'],
            'iot.enum.reason.MECHANICAL_FAILURE' => ['Guasto meccanico', 'Mechanical failure', 'Mechanischer Defekt', 'Panne mécanique'],
            'iot.enum.reason.ELECTRICAL_FAILURE' => ['Guasto elettrico', 'Electrical failure', 'Elektrischer Defekt', 'Panne électrique'],
            'iot.enum.reason.QUALITY_ISSUE' => ['Problema di qualità', 'Quality issue', 'Qualitätsproblem', 'Problème de qualité'],
            'iot.enum.reason.NO_ORDER' => ['Nessun ordine', 'No order', 'Kein Auftrag', 'Aucun ordre'],
            'iot.enum.reason.CLEANING' => ['Pulizia', 'Cleaning', 'Reinigung', 'Nettoyage'],
            'iot.enum.reason.OTHER' => ['Altro', 'Other', 'Sonstiges', 'Autre'],

            'iot.enum.exportFormat.json' => ['JSON', 'JSON', 'JSON', 'JSON'],
            'iot.enum.exportFormat.csv' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'iot.enum.exportFormat.pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
        ];
    }

    /**
     * Error, connection issue and mapping error codes the API reports.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        return [
            'iot.error.generic' => ['Operazione non riuscita', 'The operation failed', 'Der Vorgang ist fehlgeschlagen', 'L’opération a échoué'],
            'iot.error.gateway_not_found' => ['Gateway non trovato', 'Gateway not found', 'Gateway nicht gefunden', 'Passerelle introuvable'],
            'iot.error.stop_event_not_found' => ['Evento di fermo non trovato', 'Stop event not found', 'Stillstandsereignis nicht gefunden', 'Événement d’arrêt introuvable'],
            'iot.error.work_order_not_found' => ['Ordine di produzione non trovato', 'Work order not found', 'Fertigungsauftrag nicht gefunden', 'Ordre de fabrication introuvable'],
            'iot.error.gateway_inactive' => ['Il gateway non è attivo', 'The gateway is not active', 'Das Gateway ist nicht aktiv', 'La passerelle n’est pas active'],
            'iot.error.invalid_node_mapping' => ['Mappatura nodi non valida', 'Invalid node mapping', 'Ungültige Knotenzuordnung', 'Mappage des nœuds invalide'],
            'iot.error.dispatch_failed' => ['Invio alla macchina non riuscito', 'Dispatch to the machine failed', 'Übertragung an die Maschine fehlgeschlagen', 'L’envoi à la machine a échoué'],
            'iot.error.duplicate_code' => ['Codice già utilizzato', 'Code already in use', 'Code bereits vergeben', 'Code déjà utilisé'],
            'iot.error.validation_failed' => ['Dati non validi', 'Invalid data', 'Ungültige Daten', 'Données invalides'],

            'iot.issue.endpoint_missing' => ['Endpoint mancante', 'Endpoint missing', 'Endpunkt fehlt', 'Point d’accès manquant'],
            'iot.issue.endpoint_invalid' => ['Endpoint non valido', 'Invalid endpoint', 'Ungültiger Endpunkt', 'Point d’accès invalide'],
            'iot.issue.unreachable' => ['Host non raggiungibile', 'Host unreachable', 'Host nicht erreichbar', 'Hôte injoignable'],
            'iot.issue.timeout' => ['Tempo scaduto', 'Timed out', 'Zeitüberschreitung', 'Délai dépassé'],
            'iot.issue.auth_failed' => ['Autenticazione fallita', 'Authentication failed', 'Authentifizierung fehlgeschlagen', 'Échec de l’authentification'],
            'iot.issue.no_mappings' => ['Nessun nodo mappato', 'No node mapped', 'Kein Knoten zugeordnet', 'Aucun nœud mappé'],
            'iot.issue.gateway_inactive' => ['Gateway disattivato', 'Gateway deactivated', 'Gateway deaktiviert', 'Passerelle désactivée'],

            'iot.error.work_order_not_open' => ['L’ordine di produzione non è aperto', 'The work order is not open', 'Der Fertigungsauftrag ist nicht offen', 'L’ordre de fabrication n’est pas ouvert'],
            'iot.error.work_order_phase_mismatch' => ['La fase non appartiene all’ordine', 'The phase does not belong to the work order', 'Die Phase gehört nicht zum Auftrag', 'La phase n’appartient pas à l’ordre'],
            'iot.error.dispatch_not_found' => ['Comando non trovato', 'Command not found', 'Befehl nicht gefunden', 'Commande introuvable'],
            'iot.error.dispatch_already_closed' => ['Il comando è già chiuso', 'The command is already closed', 'Der Befehl ist bereits abgeschlossen', 'La commande est déjà clôturée'],
            'iot.error.modbus_part_program_must_be_numeric' => ['Su Modbus il codice programma deve essere numerico', 'On Modbus the part program code must be numeric', 'Bei Modbus muss der Programmcode numerisch sein', 'Sur Modbus le code programme doit être numérique'],
            'iot.error.modbus_parameter_not_a_register' => ['Il parametro non è un registro Modbus numerico', 'The parameter is not a numeric Modbus register', 'Der Parameter ist kein numerisches Modbus-Register', 'Le paramètre n’est pas un registre Modbus numérique'],
            'iot.error.sparkplug_topic_invalid' => ['Topic Sparkplug B non valido', 'Invalid Sparkplug B topic', 'Ungültiges Sparkplug-B-Topic', 'Topic Sparkplug B invalide'],
            'iot.error.stop_reason_not_allowed' => ['Il fermo non richiede un motivo', 'The stop does not need a reason', 'Der Stillstand benötigt keinen Grund', 'L’arrêt ne nécessite pas de motif'],

            'iot.issue.endpoint_not_encrypted' => ['Endpoint non cifrato (TLS)', 'Endpoint not encrypted (TLS)', 'Endpunkt nicht verschlüsselt (TLS)', 'Point d’accès non chiffré (TLS)'],
            'iot.issue.auth_not_configured' => ['Credenziali non configurate', 'Credentials not configured', 'Zugangsdaten nicht konfiguriert', 'Identifiants non configurés'],
            'iot.issue.node_mapping_invalid' => ['Mappatura nodi non valida', 'Invalid node mapping', 'Ungültige Knotenzuordnung', 'Mappage des nœuds invalide'],
            'iot.issue.no_recent_heartbeat' => ['Nessun heartbeat recente dal collector', 'No recent heartbeat from the collector', 'Kein aktueller Heartbeat vom Collector', 'Aucun heartbeat récent du collecteur'],

            'iot.mappingError.required' => ['Campo obbligatorio', 'Required', 'Pflichtfeld', 'Obligatoire'],
            'iot.mappingError.invalid_format' => ['Formato non valido per il protocollo', 'Invalid format for the protocol', 'Ungültiges Format für das Protokoll', 'Format invalide pour le protocole'],
            'iot.mappingError.invalid_node_id' => ['NodeId OPC-UA non valido', 'Invalid OPC-UA NodeId', 'Ungültige OPC-UA-NodeId', 'NodeId OPC-UA invalide'],
            'iot.mappingError.invalid_topic' => ['Topic Sparkplug B non valido', 'Invalid Sparkplug B topic', 'Ungültiges Sparkplug-B-Topic', 'Topic Sparkplug B invalide'],
            'iot.mappingError.invalid_register' => ['Registro Modbus non valido', 'Invalid Modbus register', 'Ungültiges Modbus-Register', 'Registre Modbus invalide'],
            'iot.mappingError.duplicate' => ['Nodo già usato da un altro campo', 'Node already used by another field', 'Knoten bereits von einem anderen Feld verwendet', 'Nœud déjà utilisé par un autre champ'],
            'iot.mappingError.unknown_key' => ['Campo di mappatura sconosciuto', 'Unknown mapping field', 'Unbekanntes Zuordnungsfeld', 'Champ de mappage inconnu'],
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
