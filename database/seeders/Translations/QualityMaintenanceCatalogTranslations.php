<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the integrated quality and maintenance module (Mod 066, issue 199) that the backend owns, in it / en / de / fr: API messages (QMC.MSG),
 * validation errors (QMC.ERR), alert labels of the overview (QMC.ALERT) and the enumeration labels (QMC.V.<ENUM>.<value>). The labels of the Angular screens
 * live in QualityMaintenanceUiFrontendTranslations. Each entry is [it, en, de, fr]. The Italian text serves it-CH and it-IT, the German text de-CH and the
 * French text fr-CH. Standards and technical acronyms (ISO 9001, IATF 16949, GMP, 8D, CAPA, NCR, FMEA, AQL, LOTO, MTBF, MTTR, FPY, COPQ, LSL, USL) stay
 * untranslated. Placeholders are written {name}.
 */
final class QualityMaintenanceCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::messages(),
            self::errors(),
            self::alerts(),
            self::inspectionLabels(),
            self::eightDLabels(),
            self::maintenanceLabels(),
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
    private static function messages(): array
    {
        return [
            'QMC.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'QMC.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'QMC.MSG.plan_saved' => ['Piano salvato.', 'Plan saved.', 'Plan gespeichert.', 'Plan enregistré.'],
            'QMC.MSG.plan_deleted' => ['Piano eliminato.', 'Plan deleted.', 'Plan gelöscht.', 'Plan supprimé.'],
            'QMC.MSG.plan_activated' => ['Piano di controllo attivato.', 'Inspection plan activated.', 'Prüfplan aktiviert.', 'Plan de contrôle activé.'],
            'QMC.MSG.plan_revised' => ['Nuova revisione del piano emessa e attivata.', 'New plan revision issued and activated.', 'Neue Planrevision erstellt und aktiviert.', 'Nouvelle révision du plan émise et activée.'],
            'QMC.MSG.inspection_started' => ['Ispezione avviata.', 'Inspection started.', 'Prüfung gestartet.', 'Inspection démarrée.'],
            'QMC.MSG.results_recorded' => ['Risultati registrati e valutati.', 'Results recorded and evaluated.', 'Ergebnisse erfasst und bewertet.', 'Résultats enregistrés et évalués.'],
            'QMC.MSG.inspection_completed' => ['Ispezione completata.', 'Inspection completed.', 'Prüfung abgeschlossen.', 'Inspection terminée.'],
            'QMC.MSG.ncr_raised' => ['Non conformità aperta.', 'Non-conformity raised.', 'Abweichung erfasst.', 'Non-conformité ouverte.'],
            'QMC.MSG.ncr_saved' => ['Non conformità salvata.', 'Non-conformity saved.', 'Abweichung gespeichert.', 'Non-conformité enregistrée.'],
            'QMC.MSG.ncr_contained' => ['Contenimento registrato.', 'Containment recorded.', 'Eindämmung erfasst.', 'Confinement enregistré.'],
            'QMC.MSG.eight_d_opened' => ['Rapporto 8D aperto.', '8D report opened.', '8D-Bericht eröffnet.', 'Rapport 8D ouvert.'],
            'QMC.MSG.eight_d_saved' => ['Rapporto 8D salvato.', '8D report saved.', '8D-Bericht gespeichert.', 'Rapport 8D enregistré.'],
            'QMC.MSG.eight_d_advanced' => ['Rapporto 8D avanzato alla disciplina successiva.', '8D report moved to the next discipline.', '8D-Bericht in die nächste Disziplin überführt.', 'Rapport 8D avancé à la discipline suivante.'],
            'QMC.MSG.eight_d_action_saved' => ['Azione 8D salvata.', '8D action saved.', '8D-Massnahme gespeichert.', 'Action 8D enregistrée.'],
            'QMC.MSG.eight_d_action_completed' => ['Azione 8D completata.', '8D action completed.', '8D-Massnahme abgeschlossen.', 'Action 8D terminée.'],
            'QMC.MSG.eight_d_effectiveness_checked' => ['Verifica di efficacia registrata.', 'Effectiveness check recorded.', 'Wirksamkeitsprüfung erfasst.', 'Vérification d’efficacité enregistrée.'],
            'QMC.MSG.eight_d_closed' => ['Rapporto 8D approvato e chiuso.', '8D report signed off and closed.', '8D-Bericht freigegeben und geschlossen.', 'Rapport 8D approuvé et clôturé.'],
            'QMC.MSG.eight_d_cancelled' => ['Rapporto 8D annullato.', '8D report cancelled.', '8D-Bericht storniert.', 'Rapport 8D annulé.'],
            'QMC.MSG.asset_saved' => ['Profilo dell’impianto salvato.', 'Plant asset profile saved.', 'Anlagenprofil gespeichert.', 'Profil de l’équipement enregistré.'],
            'QMC.MSG.meter_recorded' => ['Contatori aggiornati.', 'Meters updated.', 'Zähler aktualisiert.', 'Compteurs mis à jour.'],
            'QMC.MSG.rule_saved' => ['Regola di monitoraggio salvata.', 'Monitoring rule saved.', 'Überwachungsregel gespeichert.', 'Règle de surveillance enregistrée.'],
            'QMC.MSG.rule_deleted' => ['Regola di monitoraggio eliminata.', 'Monitoring rule deleted.', 'Überwachungsregel gelöscht.', 'Règle de surveillance supprimée.'],
            'QMC.MSG.readings_recorded' => ['Letture registrate e valutate.', 'Readings recorded and evaluated.', 'Messwerte erfasst und bewertet.', 'Relevés enregistrés et évalués.'],
            'QMC.MSG.work_order_created' => ['Ordine di lavoro aperto.', 'Work order opened.', 'Arbeitsauftrag eröffnet.', 'Ordre de travail ouvert.'],
            'QMC.MSG.work_order_saved' => ['Ordine di lavoro salvato.', 'Work order saved.', 'Arbeitsauftrag gespeichert.', 'Ordre de travail enregistré.'],
            'QMC.MSG.work_order_started' => ['Ordine di lavoro avviato.', 'Work order started.', 'Arbeitsauftrag gestartet.', 'Ordre de travail démarré.'],
            'QMC.MSG.work_order_waiting_parts' => ['Ordine di lavoro in attesa di ricambi.', 'Work order waiting for spare parts.', 'Arbeitsauftrag wartet auf Ersatzteile.', 'Ordre de travail en attente de pièces de rechange.'],
            'QMC.MSG.work_order_completed' => ['Ordine di lavoro completato.', 'Work order completed.', 'Arbeitsauftrag abgeschlossen.', 'Ordre de travail terminé.'],
            'QMC.MSG.work_order_verified' => ['Ordine di lavoro verificato.', 'Work order verified.', 'Arbeitsauftrag verifiziert.', 'Ordre de travail vérifié.'],
            'QMC.MSG.work_order_cancelled' => ['Ordine di lavoro annullato.', 'Work order cancelled.', 'Arbeitsauftrag storniert.', 'Ordre de travail annulé.'],
            'QMC.MSG.task_toggled' => ['Attività aggiornata.', 'Task updated.', 'Aufgabe aktualisiert.', 'Tâche mise à jour.'],
            'QMC.MSG.part_consumed' => ['Ricambio prelevato dal magazzino.', 'Spare part issued from stock.', 'Ersatzteil aus dem Lager entnommen.', 'Pièce de rechange sortie du stock.'],
            'QMC.MSG.downtime_logged' => ['Fermo macchina registrato.', 'Downtime logged.', 'Stillstand erfasst.', 'Arrêt machine enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'QMC.ERR.tolerance_limit_required' => ['Una caratteristica quantitativa richiede almeno un limite LSL o USL.', 'A quantitative characteristic needs at least one limit, LSL or USL.', 'Ein quantitatives Merkmal benötigt mindestens eine Grenze, LSL oder USL.', 'Une caractéristique quantitative exige au moins une limite, LSL ou USL.'],
            'QMC.ERR.tolerance_order' => ['I valori devono rispettare l’ordine LSL ≤ nominale ≤ USL.', 'The values must respect the order LSL ≤ nominal ≤ USL.', 'Die Werte müssen die Reihenfolge LSL ≤ Nennwert ≤ USL einhalten.', 'Les valeurs doivent respecter l’ordre LSL ≤ nominal ≤ USL.'],
            'QMC.ERR.plan_not_draft' => ['Solo un piano in bozza può essere attivato (stato attuale: {status}).', 'Only a draft plan can be activated (current status: {status}).', 'Nur ein Plan im Entwurf kann aktiviert werden (aktueller Status: {status}).', 'Seul un plan en brouillon peut être activé (statut actuel : {status}).'],
            'QMC.ERR.plan_without_items' => ['Il piano non ha caratteristiche da controllare.', 'The plan has no characteristics to inspect.', 'Der Plan enthält keine zu prüfenden Merkmale.', 'Le plan ne comporte aucune caractéristique à contrôler.'],
            'QMC.ERR.plan_not_active' => ['Il piano non è attivo (stato attuale: {status}).', 'The plan is not active (current status: {status}).', 'Der Plan ist nicht aktiv (aktueller Status: {status}).', 'Le plan n’est pas actif (statut actuel : {status}).'],
            'QMC.ERR.plan_locked' => ['Il piano è già stato usato o è obsoleto (stato: {status}): emettere una nuova revisione.', 'The plan was already used or is obsolete (status: {status}): issue a new revision.', 'Der Plan wurde bereits verwendet oder ist veraltet (Status: {status}): erstellen Sie eine neue Revision.', 'Le plan a déjà été utilisé ou est obsolète (statut : {status}) : émettez une nouvelle révision.'],
            'QMC.ERR.plan_has_inspections' => ['Il piano ha già delle ispezioni e non può essere eliminato.', 'The plan already has inspections and cannot be deleted.', 'Der Plan hat bereits Prüfungen und kann nicht gelöscht werden.', 'Le plan comporte déjà des inspections et ne peut pas être supprimé.'],
            'QMC.ERR.instrument_not_found' => ['Strumento di misura non trovato.', 'Measuring instrument not found.', 'Messmittel nicht gefunden.', 'Instrument de mesure introuvable.'],
            'QMC.ERR.instrument_not_calibrated' => ['Lo strumento {code} non è utilizzabile: taratura {status}.', 'Instrument {code} cannot be used: calibration {status}.', 'Das Messmittel {code} darf nicht verwendet werden: Kalibrierung {status}.', 'L’instrument {code} ne peut pas être utilisé : étalonnage {status}.'],
            'QMC.ERR.unknown_characteristic' => ['La caratteristica {code} non appartiene al piano dell’ispezione.', 'Characteristic {code} does not belong to the plan of the inspection.', 'Das Merkmal {code} gehört nicht zum Plan der Prüfung.', 'La caractéristique {code} n’appartient pas au plan de l’inspection.'],
            'QMC.ERR.mandatory_results_missing' => ['Mancano i risultati delle caratteristiche obbligatorie: {codes}.', 'Results are missing for the mandatory characteristics: {codes}.', 'Es fehlen Ergebnisse für die obligatorischen Merkmale: {codes}.', 'Les résultats des caractéristiques obligatoires sont manquants : {codes}.'],
            'QMC.ERR.override_notes_required' => ['Per modificare la disposizione calcolata servono le note di motivazione.', 'Justification notes are required to override the computed disposition.', 'Zum Übersteuern der berechneten Entscheidung sind Begründungsnotizen erforderlich.', 'Des notes de justification sont requises pour modifier la décision calculée.'],
            'QMC.ERR.inspection_closed' => ['L’ispezione è già conclusa (stato: {status}).', 'The inspection is already closed (status: {status}).', 'Die Prüfung ist bereits abgeschlossen (Status: {status}).', 'L’inspection est déjà clôturée (statut : {status}).'],
            'QMC.ERR.inspection_not_completed' => ['L’ispezione non è ancora completata (stato: {status}).', 'The inspection is not completed yet (status: {status}).', 'Die Prüfung ist noch nicht abgeschlossen (Status: {status}).', 'L’inspection n’est pas encore terminée (statut : {status}).'],
            'QMC.ERR.ncr_locked' => ['La non conformità non è più modificabile (stato: {status}).', 'The non-conformity can no longer be changed (status: {status}).', 'Die Abweichung kann nicht mehr geändert werden (Status: {status}).', 'La non-conformité ne peut plus être modifiée (statut : {status}).'],
            'QMC.ERR.ncr_status_not_settable' => ['Lo stato {status} non può essere impostato direttamente: la chiusura e l’annullamento passano dal modulo qualità o dalla chiusura 8D.', 'Status {status} cannot be set directly: closing and cancelling go through the quality module or the 8D closure.', 'Der Status {status} kann nicht direkt gesetzt werden: Schliessen und Stornieren erfolgen über das Qualitätsmodul oder den 8D-Abschluss.', 'Le statut {status} ne peut pas être défini directement : la clôture et l’annulation passent par le module qualité ou la clôture 8D.'],
            'QMC.ERR.ncr_draft_only_open' => ['Solo una non conformità aperta può tornare in bozza.', 'Only an open non-conformity can go back to draft.', 'Nur eine offene Abweichung kann in den Entwurf zurückgesetzt werden.', 'Seule une non-conformité ouverte peut revenir en brouillon.'],
            'QMC.ERR.ncr_verification_needs_capa' => ['La verifica richiede una non conformità con azioni CAPA in corso.', 'Verification requires a non-conformity with CAPA actions in progress.', 'Die Verifizierung setzt eine Abweichung mit laufenden CAPA-Massnahmen voraus.', 'La vérification exige une non-conformité avec des actions CAPA en cours.'],
            'QMC.ERR.eightd_ncr_required' => ['Un rapporto 8D di origine NCR richiede almeno una non conformità.', 'An 8D report of origin NCR needs at least one non-conformity.', 'Ein 8D-Bericht mit Ursprung NCR benötigt mindestens eine Abweichung.', 'Un rapport 8D d’origine NCR exige au moins une non-conformité.'],
            'QMC.ERR.eightd_ncr_not_found' => ['Una o più non conformità non sono state trovate.', 'One or more non-conformities were not found.', 'Eine oder mehrere Abweichungen wurden nicht gefunden.', 'Une ou plusieurs non-conformités sont introuvables.'],
            'QMC.ERR.eightd_not_active' => ['Il rapporto 8D non è attivo (stato: {status}).', 'The 8D report is not active (status: {status}).', 'Der 8D-Bericht ist nicht aktiv (Status: {status}).', 'Le rapport 8D n’est pas actif (statut : {status}).'],
            'QMC.ERR.eightd_discipline_not_reached' => ['La disciplina D{discipline} non è ancora raggiunta: il rapporto è alla D{current}.', 'Discipline D{discipline} has not been reached yet: the report is at D{current}.', 'Die Disziplin D{discipline} ist noch nicht erreicht: der Bericht befindet sich bei D{current}.', 'La discipline D{discipline} n’est pas encore atteinte : le rapport est à D{current}.'],
            'QMC.ERR.eightd_last_discipline' => ['Il rapporto è già alla disciplina D8.', 'The report is already at discipline D8.', 'Der Bericht befindet sich bereits bei Disziplin D8.', 'Le rapport est déjà à la discipline D8.'],
            'QMC.ERR.eightd_d1_incomplete' => ['D1 incompleta: indicare il responsabile del team.', 'D1 is incomplete: name the team leader.', 'D1 ist unvollständig: Teamleiter angeben.', 'D1 incomplète : indiquez le responsable de l’équipe.'],
            'QMC.ERR.eightd_d2_incomplete' => ['D2 incompleta: descrivere il problema e indicare quanti pezzi sono coinvolti.', 'D2 is incomplete: describe the problem and state how many items are affected.', 'D2 ist unvollständig: Problem beschreiben und betroffene Menge angeben.', 'D2 incomplète : décrivez le problème et indiquez le nombre de pièces concernées.'],
            'QMC.ERR.eightd_d3_incomplete' => ['D3 incompleta: serve almeno un’azione di contenimento.', 'D3 is incomplete: at least one containment action is needed.', 'D3 ist unvollständig: mindestens eine Sofortmassnahme ist erforderlich.', 'D3 incomplète : au moins une action de confinement est requise.'],
            'QMC.ERR.eightd_d4_incomplete' => ['D4 incompleta: servono almeno un «perché» e il punto di fuga.', 'D4 is incomplete: at least one “why” and the escape point are needed.', 'D4 ist unvollständig: mindestens ein «Warum» und der Fehlerentstehungspunkt sind erforderlich.', 'D4 incomplète : au moins un « pourquoi » et le point d’échappement sont requis.'],
            'QMC.ERR.eightd_d5_incomplete' => ['D5 incompleta: serve almeno un’azione correttiva.', 'D5 is incomplete: at least one corrective action is needed.', 'D5 ist unvollständig: mindestens eine Korrekturmassnahme ist erforderlich.', 'D5 incomplète : au moins une action corrective est requise.'],
            'QMC.ERR.eightd_d6_incomplete' => ['D6 incompleta: tutte le azioni correttive devono essere eseguite con evidenza.', 'D6 is incomplete: every corrective action must be done with evidence.', 'D6 ist unvollständig: alle Korrekturmassnahmen müssen mit Nachweis umgesetzt sein.', 'D6 incomplète : toutes les actions correctives doivent être réalisées avec preuve.'],
            'QMC.ERR.eightd_d7_incomplete' => ['D7 incompleta: indicare almeno una misura di prevenzione (FMEA, piano di controllo, procedura, formazione).', 'D7 is incomplete: list at least one prevention measure (FMEA, control plan, procedure, training).', 'D7 ist unvollständig: mindestens eine Vorbeugungsmassnahme angeben (FMEA, Prüfplan, Verfahren, Schulung).', 'D7 incomplète : indiquez au moins une mesure de prévention (FMEA, plan de contrôle, procédure, formation).'],
            'QMC.ERR.eightd_action_type_discipline' => ['L’azione di tipo {type} non è ammessa nella disciplina D{discipline}: il contenimento appartiene a D3, le azioni correttive e preventive alle altre.', 'An action of type {type} is not allowed in discipline D{discipline}: containment belongs to D3, corrective and preventive actions to the others.', 'Eine Massnahme vom Typ {type} ist in der Disziplin D{discipline} nicht zulässig: Sofortmassnahmen gehören zu D3, Korrektur- und Vorbeugungsmassnahmen zu den übrigen.', 'Une action de type {type} n’est pas admise dans la discipline D{discipline} : le confinement relève de D3, les actions correctives et préventives des autres.'],
            'QMC.ERR.eightd_action_needs_owner' => ['L’azione richiede un responsabile (assegnatario o responsabile del rapporto).', 'The action needs an owner (assignee or report leader).', 'Die Massnahme benötigt einen Verantwortlichen (Zuständiger oder Berichtsleiter).', 'L’action exige un responsable (assigné ou responsable du rapport).'],
            'QMC.ERR.eightd_action_closed' => ['L’azione non è più modificabile (stato: {status}).', 'The action can no longer be changed (status: {status}).', 'Die Massnahme kann nicht mehr geändert werden (Status: {status}).', 'L’action ne peut plus être modifiée (statut : {status}).'],
            'QMC.ERR.eightd_actions_open' => ['Ci sono ancora {count} azioni aperte: completarle o annullarle prima di chiudere.', 'There are still {count} open actions: complete or cancel them before closing.', 'Es sind noch {count} Massnahmen offen: vor dem Abschluss erledigen oder stornieren.', 'Il reste {count} actions ouvertes : terminez-les ou annulez-les avant la clôture.'],
            'QMC.ERR.eightd_verify_too_early' => ['La verifica di efficacia è possibile solo dalla disciplina D6.', 'The effectiveness check is only possible from discipline D6.', 'Die Wirksamkeitsprüfung ist erst ab Disziplin D6 möglich.', 'La vérification d’efficacité n’est possible qu’à partir de la discipline D6.'],
            'QMC.ERR.eightd_closed_cannot_reopen' => ['Un rapporto già completato non può essere riaperto con un esito negativo.', 'A report that is already completed cannot be reopened with a negative result.', 'Ein bereits abgeschlossener Bericht kann nicht mit einem negativen Ergebnis wieder geöffnet werden.', 'Un rapport déjà terminé ne peut pas être rouvert avec un résultat négatif.'],
            'QMC.ERR.eightd_close_needs_d8' => ['Il rapporto può essere chiuso solo alla disciplina D8.', 'The report can only be closed at discipline D8.', 'Der Bericht kann nur bei Disziplin D8 geschlossen werden.', 'Le rapport ne peut être clôturé qu’à la discipline D8.'],
            'QMC.ERR.meter_lower' => ['Il valore del contatore non può diminuire (valore attuale: {current}).', 'The meter value cannot decrease (current value: {current}).', 'Der Zählerstand darf nicht sinken (aktueller Wert: {current}).', 'La valeur du compteur ne peut pas diminuer (valeur actuelle : {current}).'],
            'QMC.ERR.rule_inactive' => ['La regola di monitoraggio non è attiva.', 'The monitoring rule is not active.', 'Die Überwachungsregel ist nicht aktiv.', 'La règle de surveillance n’est pas active.'],
            'QMC.ERR.thresholds_incoherent' => ['Le soglie non sono coerenti con la direzione {direction}: l’avviso deve essere raggiunto prima della soglia critica.', 'The thresholds do not fit direction {direction}: the warning must be reached before the critical threshold.', 'Die Schwellenwerte passen nicht zur Richtung {direction}: die Warnung muss vor dem kritischen Wert erreicht werden.', 'Les seuils ne sont pas cohérents avec la direction {direction} : l’avertissement doit être atteint avant le seuil critique.'],
            'QMC.ERR.plan_not_of_asset' => ['Il piano di manutenzione non appartiene a questo impianto.', 'The maintenance plan does not belong to this asset.', 'Der Wartungsplan gehört nicht zu dieser Anlage.', 'Le plan de maintenance n’appartient pas à cet équipement.'],
            'QMC.ERR.plan_inactive' => ['Il piano di manutenzione non è attivo.', 'The maintenance plan is not active.', 'Der Wartungsplan ist nicht aktiv.', 'Le plan de maintenance n’est pas actif.'],
            'QMC.ERR.wo_closed' => ['L’ordine di lavoro è già chiuso (stato: {status}).', 'The work order is already closed (status: {status}).', 'Der Arbeitsauftrag ist bereits geschlossen (Status: {status}).', 'L’ordre de travail est déjà clôturé (statut : {status}).'],
            'QMC.ERR.wo_required_tasks_pending' => ['Ci sono ancora {count} attività obbligatorie da eseguire: {titles}.', 'There are still {count} required tasks to do: {titles}.', 'Es sind noch {count} obligatorische Aufgaben offen: {titles}.', 'Il reste {count} tâches obligatoires à réaliser : {titles}.'],
            'QMC.ERR.wo_wait_needs_in_progress' => ['Solo un ordine di lavoro in corso può essere messo in attesa di ricambi (stato: {status}).', 'Only an in-progress work order can wait for spare parts (status: {status}).', 'Nur ein laufender Arbeitsauftrag kann auf Ersatzteile warten (Status: {status}).', 'Seul un ordre de travail en cours peut attendre des pièces de rechange (statut : {status}).'],
            'QMC.ERR.wo_verify_needs_completed' => ['Solo un ordine di lavoro completato e non ancora verificato può essere verificato (stato: {status}).', 'Only a completed work order that is not yet verified can be verified (status: {status}).', 'Nur ein abgeschlossener, noch nicht verifizierter Arbeitsauftrag kann verifiziert werden (Status: {status}).', 'Seul un ordre de travail terminé et pas encore vérifié peut être vérifié (statut : {status}).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function alerts(): array
    {
        return [
            'QMC.ALERT.calibration_overdue' => ['Taratura scaduta', 'Calibration overdue', 'Kalibrierung überfällig', 'Étalonnage échu'],
            'QMC.ALERT.breakdown_open' => ['Guasto aperto', 'Open breakdown', 'Offene Störung', 'Panne ouverte'],
            'QMC.ALERT.capa_overdue' => ['Azione CAPA in ritardo', 'CAPA action overdue', 'CAPA-Massnahme überfällig', 'Action CAPA en retard'],
            'QMC.ALERT.eight_d_overdue' => ['Rapporto 8D in ritardo', '8D report overdue', '8D-Bericht überfällig', 'Rapport 8D en retard'],
            'QMC.ALERT.condition_critical' => ['Lettura critica di monitoraggio', 'Critical monitoring reading', 'Kritischer Überwachungswert', 'Relevé critique de surveillance'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspectionLabels(): array
    {
        return [
            'QMC.V.PLAN_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'QMC.V.PLAN_STATUS.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'QMC.V.PLAN_STATUS.obsolete' => ['Obsoleto', 'Obsolete', 'Veraltet', 'Obsolète'],
            'QMC.V.PLAN_SCOPE.incoming' => ['Controllo in accettazione', 'Incoming inspection', 'Wareneingangsprüfung', 'Contrôle à la réception'],
            'QMC.V.PLAN_SCOPE.in_process' => ['Controllo in corso di produzione', 'In-process inspection', 'Fertigungsbegleitende Prüfung', 'Contrôle en cours de fabrication'],
            'QMC.V.PLAN_SCOPE.final' => ['Collaudo finale', 'Final inspection', 'Endprüfung', 'Contrôle final'],
            'QMC.V.PLAN_SCOPE.periodic' => ['Controllo periodico', 'Periodic inspection', 'Periodische Prüfung', 'Contrôle périodique'],
            'QMC.V.SAMPLING_METHOD.full' => ['Controllo al 100%', '100% inspection', 'Vollprüfung (100 %)', 'Contrôle à 100 %'],
            'QMC.V.SAMPLING_METHOD.fixed' => ['Campione di dimensione fissa', 'Fixed sample size', 'Feste Stichprobengrösse', 'Échantillon de taille fixe'],
            'QMC.V.SAMPLING_METHOD.aql' => ['Piano di campionamento AQL', 'AQL sampling plan', 'AQL-Stichprobenplan', 'Plan d’échantillonnage AQL'],
            'QMC.V.INSPECTION_TYPE.quantitative' => ['Quantitativa (misura)', 'Quantitative (measured)', 'Quantitativ (Messwert)', 'Quantitative (mesure)'],
            'QMC.V.INSPECTION_TYPE.qualitative' => ['Qualitativa (conforme / non conforme)', 'Qualitative (pass / fail)', 'Qualitativ (i. O. / n. i. O.)', 'Qualitative (conforme / non conforme)'],
            'QMC.V.INSPECTION_TYPE.attribute' => ['Per attributi (numero di difetti)', 'Attribute (defect count)', 'Attributiv (Fehleranzahl)', 'Par attributs (nombre de défauts)'],
            'QMC.V.SEVERITY.minor' => ['Minore', 'Minor', 'Gering', 'Mineure'],
            'QMC.V.SEVERITY.major' => ['Maggiore', 'Major', 'Wesentlich', 'Majeure'],
            'QMC.V.SEVERITY.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'QMC.V.INSPECTION_STATUS.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'QMC.V.INSPECTION_STATUS.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'QMC.V.INSPECTION_STATUS.passed' => ['Conforme', 'Passed', 'Bestanden', 'Conforme'],
            'QMC.V.INSPECTION_STATUS.conditionally_approved' => ['Approvata con riserva', 'Conditionally approved', 'Bedingt freigegeben', 'Approuvée sous réserve'],
            'QMC.V.INSPECTION_STATUS.rejected' => ['Respinta', 'Rejected', 'Zurückgewiesen', 'Rejetée'],
            'QMC.V.REFERENCE_TYPE.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'QMC.V.REFERENCE_TYPE.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'QMC.V.REFERENCE_TYPE.production_order' => ['Ordine di produzione', 'Production order', 'Fertigungsauftrag', 'Ordre de fabrication'],
            'QMC.V.REFERENCE_TYPE.purchase_receipt' => ['Ricevimento merci', 'Goods receipt', 'Wareneingang', 'Réception de marchandises'],
            'QMC.V.REFERENCE_TYPE.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'QMC.V.OUTCOME.pass' => ['In tolleranza', 'Within tolerance', 'In Toleranz', 'Dans la tolérance'],
            'QMC.V.OUTCOME.warning_near_limit' => ['Vicino al limite', 'Near the limit', 'Nahe am Grenzwert', 'Proche de la limite'],
            'QMC.V.OUTCOME.fail' => ['Fuori tolleranza', 'Out of tolerance', 'Ausser Toleranz', 'Hors tolérance'],
            'QMC.V.QUALITATIVE_RESULT.pass' => ['Conforme', 'Pass', 'In Ordnung', 'Conforme'],
            'QMC.V.QUALITATIVE_RESULT.fail' => ['Non conforme', 'Fail', 'Nicht in Ordnung', 'Non conforme'],
            'QMC.V.NCR_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'QMC.V.NCR_STATUS.open' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
            'QMC.V.NCR_STATUS.under_investigation' => ['In analisi', 'Under investigation', 'In Untersuchung', 'En cours d’analyse'],
            'QMC.V.NCR_STATUS.containment_applied' => ['Contenimento applicato', 'Containment applied', 'Eindämmung umgesetzt', 'Confinement appliqué'],
            'QMC.V.NCR_STATUS.capa_in_progress' => ['CAPA in corso', 'CAPA in progress', 'CAPA in Bearbeitung', 'CAPA en cours'],
            'QMC.V.NCR_STATUS.verification' => ['In verifica', 'In verification', 'In Verifizierung', 'En vérification'],
            'QMC.V.NCR_STATUS.closed' => ['Chiusa', 'Closed', 'Geschlossen', 'Clôturée'],
            'QMC.V.NCR_STATUS.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'QMC.V.DISPOSITION.quarantine' => ['Quarantena', 'Quarantine', 'Sperrlager', 'Quarantaine'],
            'QMC.V.DISPOSITION.rework' => ['Rilavorazione', 'Rework', 'Nacharbeit', 'Retouche'],
            'QMC.V.DISPOSITION.scrap' => ['Scarto', 'Scrap', 'Ausschuss', 'Rebut'],
            'QMC.V.DISPOSITION.use_as_is' => ['Utilizzo in deroga', 'Use as is', 'Sonderfreigabe (unverändert verwenden)', 'Utilisation en l’état (dérogation)'],
            'QMC.V.DISPOSITION.return_to_supplier' => ['Reso al fornitore', 'Return to supplier', 'Rücksendung an den Lieferanten', 'Retour au fournisseur'],
            'QMC.V.CALIBRATION_STATUS.calibrated' => ['Tarato', 'Calibrated', 'Kalibriert', 'Étalonné'],
            'QMC.V.CALIBRATION_STATUS.due_soon' => ['In scadenza', 'Due soon', 'Bald fällig', 'Échéance proche'],
            'QMC.V.CALIBRATION_STATUS.overdue' => ['Scaduto', 'Overdue', 'Überfällig', 'Échu'],
            'QMC.V.CALIBRATION_STATUS.out_of_service' => ['Fuori servizio', 'Out of service', 'Ausser Betrieb', 'Hors service'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function eightDLabels(): array
    {
        return [
            'QMC.V.EIGHTD_ORIGIN.ncr' => ['Non conformità', 'Non-conformity', 'Abweichung', 'Non-conformité'],
            'QMC.V.EIGHTD_ORIGIN.audit' => ['Audit', 'Audit', 'Audit', 'Audit'],
            'QMC.V.EIGHTD_ORIGIN.compliance' => ['Conformità normativa', 'Compliance', 'Regelkonformität', 'Conformité réglementaire'],
            'QMC.V.EIGHTD_ORIGIN.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'QMC.V.EIGHTD_KIND.corrective' => ['Correttivo', 'Corrective', 'Korrektiv', 'Correctif'],
            'QMC.V.EIGHTD_KIND.preventive' => ['Preventivo', 'Preventive', 'Präventiv', 'Préventif'],
            'QMC.V.EIGHTD_KIND.both' => ['Correttivo e preventivo', 'Corrective and preventive', 'Korrektiv und präventiv', 'Correctif et préventif'],
            'QMC.V.EIGHTD_STATUS.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'QMC.V.EIGHTD_STATUS.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'QMC.V.EIGHTD_STATUS.completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'QMC.V.EIGHTD_STATUS.verified' => ['Verificato', 'Verified', 'Verifiziert', 'Vérifié'],
            'QMC.V.EIGHTD_STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'QMC.V.EFFECTIVENESS.effective' => ['Efficace', 'Effective', 'Wirksam', 'Efficace'],
            'QMC.V.EFFECTIVENESS.not_effective' => ['Non efficace', 'Not effective', 'Nicht wirksam', 'Non efficace'],
            'QMC.V.D7_ITEM_TYPE.fmea' => ['Aggiornamento FMEA', 'FMEA update', 'FMEA-Aktualisierung', 'Mise à jour de la FMEA'],
            'QMC.V.D7_ITEM_TYPE.control_plan' => ['Piano di controllo', 'Control plan', 'Prüfplan', 'Plan de contrôle'],
            'QMC.V.D7_ITEM_TYPE.sop' => ['Procedura operativa', 'Standard operating procedure', 'Arbeitsanweisung', 'Procédure opérationnelle'],
            'QMC.V.D7_ITEM_TYPE.training' => ['Formazione', 'Training', 'Schulung', 'Formation'],
            'QMC.V.D7_ITEM_TYPE.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'QMC.V.ACTION_TYPE.corrective' => ['Correttiva', 'Corrective', 'Korrekturmassnahme', 'Corrective'],
            'QMC.V.ACTION_TYPE.preventive' => ['Preventiva', 'Preventive', 'Vorbeugungsmassnahme', 'Préventive'],
            'QMC.V.ACTION_TYPE.containment' => ['Contenimento', 'Containment', 'Sofortmassnahme', 'Confinement'],
            'QMC.V.ACTION_STATUS.open' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
            'QMC.V.ACTION_STATUS.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'QMC.V.ACTION_STATUS.done' => ['Eseguita', 'Done', 'Erledigt', 'Réalisée'],
            'QMC.V.ACTION_STATUS.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'QMC.V.DISCIPLINE.1' => ['D1 · Team', 'D1 · Team', 'D1 · Team', 'D1 · Équipe'],
            'QMC.V.DISCIPLINE.2' => ['D2 · Descrizione del problema', 'D2 · Problem description', 'D2 · Problembeschreibung', 'D2 · Description du problème'],
            'QMC.V.DISCIPLINE.3' => ['D3 · Contenimento', 'D3 · Containment', 'D3 · Sofortmassnahmen', 'D3 · Confinement'],
            'QMC.V.DISCIPLINE.4' => ['D4 · Causa radice', 'D4 · Root cause', 'D4 · Ursachenanalyse', 'D4 · Cause racine'],
            'QMC.V.DISCIPLINE.5' => ['D5 · Azioni correttive', 'D5 · Corrective actions', 'D5 · Korrekturmassnahmen', 'D5 · Actions correctives'],
            'QMC.V.DISCIPLINE.6' => ['D6 · Implementazione e verifica', 'D6 · Implementation and verification', 'D6 · Umsetzung und Nachweis', 'D6 · Mise en œuvre et vérification'],
            'QMC.V.DISCIPLINE.7' => ['D7 · Prevenzione della ricorrenza', 'D7 · Prevent recurrence', 'D7 · Wiederholung verhindern', 'D7 · Prévention de la récurrence'],
            'QMC.V.DISCIPLINE.8' => ['D8 · Chiusura e riconoscimento del team', 'D8 · Closure and team recognition', 'D8 · Abschluss und Würdigung des Teams', 'D8 · Clôture et reconnaissance de l’équipe'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function maintenanceLabels(): array
    {
        return [
            'QMC.V.CRITICALITY.low' => ['Bassa', 'Low', 'Niedrig', 'Faible'],
            'QMC.V.CRITICALITY.medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'QMC.V.CRITICALITY.high' => ['Alta', 'High', 'Hoch', 'Élevée'],
            'QMC.V.CRITICALITY.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'QMC.V.OPERATIONAL_STATUS.operational' => ['Operativo', 'Operational', 'Betriebsbereit', 'Opérationnel'],
            'QMC.V.OPERATIONAL_STATUS.degraded' => ['Degradato', 'Degraded', 'Eingeschränkt', 'Dégradé'],
            'QMC.V.OPERATIONAL_STATUS.under_maintenance' => ['In manutenzione', 'Under maintenance', 'In Wartung', 'En maintenance'],
            'QMC.V.OPERATIONAL_STATUS.breakdown' => ['Guasto', 'Breakdown', 'Störung', 'En panne'],
            'QMC.V.OPERATIONAL_STATUS.decommissioned' => ['Dismesso', 'Decommissioned', 'Ausser Betrieb genommen', 'Mis hors service'],
            'QMC.V.NODE_TYPE.site' => ['Stabilimento', 'Site', 'Standort', 'Site'],
            'QMC.V.NODE_TYPE.line' => ['Linea', 'Line', 'Linie', 'Ligne'],
            'QMC.V.NODE_TYPE.machine' => ['Macchina', 'Machine', 'Maschine', 'Machine'],
            'QMC.V.NODE_TYPE.sub_assembly' => ['Sottogruppo', 'Sub-assembly', 'Baugruppe', 'Sous-ensemble'],
            'QMC.V.RECURRENCE_UNIT.daily' => ['Giornaliera', 'Daily', 'Täglich', 'Quotidienne'],
            'QMC.V.RECURRENCE_UNIT.weekly' => ['Settimanale', 'Weekly', 'Wöchentlich', 'Hebdomadaire'],
            'QMC.V.RECURRENCE_UNIT.monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
            'QMC.V.RECURRENCE_UNIT.quarterly' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
            'QMC.V.RECURRENCE_UNIT.yearly' => ['Annuale', 'Yearly', 'Jährlich', 'Annuelle'],
            'QMC.V.RECURRENCE_UNIT.custom' => ['Personalizzata (giorni)', 'Custom (days)', 'Benutzerdefiniert (Tage)', 'Personnalisée (jours)'],
            'QMC.V.STRATEGY.preventive' => ['Preventiva', 'Preventive', 'Vorbeugend', 'Préventive'],
            'QMC.V.STRATEGY.predictive' => ['Predittiva', 'Predictive', 'Vorausschauend', 'Prédictive'],
            'QMC.V.TRIGGER_TYPE.time' => ['A scadenza', 'Time based', 'Zeitbasiert', 'Basée sur le temps'],
            'QMC.V.TRIGGER_TYPE.meter' => ['A contatore', 'Meter based', 'Zählerbasiert', 'Basée sur un compteur'],
            'QMC.V.TRIGGER_TYPE.time_or_meter' => ['A scadenza o contatore', 'Time or meter based', 'Zeit- oder zählerbasiert', 'Temps ou compteur'],
            'QMC.V.MAINTENANCE_TYPE.preventive' => ['Preventiva', 'Preventive', 'Vorbeugend', 'Préventive'],
            'QMC.V.MAINTENANCE_TYPE.predictive' => ['Predittiva', 'Predictive', 'Vorausschauend', 'Prédictive'],
            'QMC.V.MAINTENANCE_TYPE.condition_based' => ['Su condizione', 'Condition based', 'Zustandsbasiert', 'Conditionnelle'],
            'QMC.V.MAINTENANCE_TYPE.calibration' => ['Taratura', 'Calibration', 'Kalibrierung', 'Étalonnage'],
            'QMC.V.MAINTENANCE_TYPE.corrective' => ['Correttiva', 'Corrective', 'Korrektiv', 'Corrective'],
            'QMC.V.MAINTENANCE_TYPE.emergency' => ['Emergenza', 'Emergency', 'Notfall', 'Urgence'],
            'QMC.V.MAINTENANCE_TYPE.upgrade' => ['Miglioria', 'Upgrade', 'Aufrüstung', 'Amélioration'],
            'QMC.V.DIRECTION.above' => ['Sopra la soglia', 'Above the threshold', 'Über dem Schwellenwert', 'Au-dessus du seuil'],
            'QMC.V.DIRECTION.below' => ['Sotto la soglia', 'Below the threshold', 'Unter dem Schwellenwert', 'En dessous du seuil'],
            'QMC.V.READING_STATUS.normal' => ['Normale', 'Normal', 'Normal', 'Normal'],
            'QMC.V.READING_STATUS.warning' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
            'QMC.V.READING_STATUS.critical' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'QMC.V.WO_KIND.preventive' => ['Preventiva', 'Preventive', 'Vorbeugend', 'Préventive'],
            'QMC.V.WO_KIND.predictive' => ['Predittiva', 'Predictive', 'Vorausschauend', 'Prédictive'],
            'QMC.V.WO_KIND.corrective' => ['Correttiva', 'Corrective', 'Korrektiv', 'Corrective'],
            'QMC.V.WO_KIND.breakdown' => ['Guasto', 'Breakdown', 'Störung', 'Panne'],
            'QMC.V.WO_KIND.calibration' => ['Taratura', 'Calibration', 'Kalibrierung', 'Étalonnage'],
            'QMC.V.WO_KIND.safety_compliance' => ['Sicurezza e conformità', 'Safety and compliance', 'Sicherheit und Regelkonformität', 'Sécurité et conformité'],
            'QMC.V.WO_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'QMC.V.WO_STATUS.scheduled' => ['Pianificato', 'Scheduled', 'Geplant', 'Planifié'],
            'QMC.V.WO_STATUS.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'QMC.V.WO_STATUS.waiting_parts' => ['In attesa di ricambi', 'Waiting for parts', 'Wartet auf Ersatzteile', 'En attente de pièces'],
            'QMC.V.WO_STATUS.completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'QMC.V.WO_STATUS.verified' => ['Verificato', 'Verified', 'Verifiziert', 'Vérifié'],
            'QMC.V.WO_STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'QMC.V.PRIORITY.low' => ['Bassa', 'Low', 'Niedrig', 'Basse'],
            'QMC.V.PRIORITY.medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'QMC.V.PRIORITY.high' => ['Alta', 'High', 'Hoch', 'Haute'],
            'QMC.V.PRIORITY.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
        ];
    }
}
