<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the industrial EAM module (Mod 149) in it / en / de / fr: API errors (EAM.ERR) and messages (EAM.MSG), the notifications (EAM.NOTIFY), the labels
 * of the enumerations (EAM.ENUM), the safety register and its PDF export (EAM.REG) and, merged from EamCatalogTranslations (ISO 14224, SUVA / EKAS and D.Lgs.
 * 81/08 checklists) and EamUiTranslations (the Angular screens, navigation and page titles), the rest. Each entry is [it, en, de, fr]. Legal and technical
 * acronyms (EAM, CMMS, MTBF, MTTR, LOTO, SUVA, EKAS, INAIL, ARPA, ASL, ISO 14224) stay untranslated. Placeholders are written {name}.
 */
final class EamTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            EamUiTranslations::definitions(),
            EamCatalogTranslations::definitions(),
            self::errors(),
            self::messages(),
            self::notifications(),
            self::enums(),
            self::register(),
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
    private static function errors(): array
    {
        return [
            'EAM.ERR.asset_not_found' => ['Nessun impianto corrisponde al codice letto ({tag}).', 'No asset matches the scanned code ({tag}).', 'Keine Anlage entspricht dem gelesenen Code ({tag}).', 'Aucun équipement ne correspond au code lu ({tag}).'],
            'EAM.ERR.parent_not_found' => ['L’impianto padre non esiste.', 'The parent asset does not exist.', 'Die übergeordnete Anlage existiert nicht.', 'L’équipement parent n’existe pas.'],
            'EAM.ERR.parent_level_invalid' => ['Un impianto deve stare sotto il suo padre nella gerarchia (stabilimento, reparto, linea, macchina, sottogruppo): {level} non può stare sotto {parent_level}.', 'An asset must sit below its parent in the hierarchy (plant, department, line, machine, sub-assembly): {level} cannot sit under {parent_level}.', 'Eine Anlage muss in der Hierarchie unter ihrer übergeordneten stehen (Werk, Abteilung, Linie, Maschine, Untergruppe): {level} kann nicht unter {parent_level} stehen.', 'Un équipement doit se trouver sous son parent dans la hiérarchie (site, atelier, ligne, machine, sous-ensemble) : {level} ne peut pas être sous {parent_level}.'],
            'EAM.ERR.parent_cycle' => ['L’impianto non può essere padre di se stesso o dei suoi superiori.', 'An asset cannot be the parent of itself or of its ancestors.', 'Eine Anlage kann nicht ihr eigenes übergeordnetes Element oder das ihrer Vorgänger sein.', 'Un équipement ne peut pas être son propre parent ni celui de ses ascendants.'],
            'EAM.ERR.asset_has_children' => ['L’impianto ha sottogruppi: spostali o eliminali prima.', 'The asset has sub-levels: move or delete them first.', 'Die Anlage hat untergeordnete Elemente: zuerst verschieben oder löschen.', 'L’équipement a des sous-niveaux : déplacez-les ou supprimez-les d’abord.'],
            'EAM.ERR.asset_has_open_work_orders' => ['L’impianto ha ordini di lavoro aperti: chiudili o annullali prima.', 'The asset has open work orders: close or cancel them first.', 'Die Anlage hat offene Arbeitsaufträge: zuerst abschliessen oder stornieren.', 'L’équipement a des ordres de travail ouverts : clôturez-les ou annulez-les d’abord.'],
            'EAM.ERR.asset_decommissioned' => ['L’impianto è dismesso: non si possono aprire interventi.', 'The asset is decommissioned: no work can be opened.', 'Die Anlage ist ausser Betrieb: es können keine Aufträge eröffnet werden.', 'L’équipement est mis hors service : aucune intervention ne peut être ouverte.'],
            'EAM.ERR.asset_required' => ['Indica l’impianto: leggi il codice QR o scegli la macchina.', 'Specify the asset: scan the QR code or pick the machine.', 'Anlage angeben: QR-Code scannen oder Maschine wählen.', 'Indiquez l’équipement : scannez le code QR ou choisissez la machine.'],
            'EAM.ERR.counter_decrease' => ['Il contatore {counter} non può diminuire (attuale {current}, indicato {given}).', 'The {counter} counter cannot go back (current {current}, given {given}).', 'Der Zähler {counter} kann nicht zurückgehen (aktuell {current}, angegeben {given}).', 'Le compteur {counter} ne peut pas diminuer (actuel {current}, indiqué {given}).'],
            'EAM.ERR.breakdown_already_open' => ['Esiste già un guasto aperto su questo impianto ({work_order_number}).', 'A breakdown is already open on this asset ({work_order_number}).', 'Für diese Anlage ist bereits eine Störung offen ({work_order_number}).', 'Une panne est déjà ouverte sur cet équipement ({work_order_number}).'],
            'EAM.ERR.failure_code_unknown' => ['Il codice guasto ISO 14224 {code} non esiste nel catalogo.', 'The ISO 14224 failure code {code} is not in the catalog.', 'Der ISO-14224-Ausfallcode {code} ist nicht im Katalog.', 'Le code de défaillance ISO 14224 {code} n’existe pas dans le catalogue.'],
            'EAM.ERR.failure_code_required' => ['Per chiudere un guasto serve il codice ISO 14224 (modo di guasto).', 'Closing a breakdown needs the ISO 14224 failure code (failure mode).', 'Zum Abschliessen einer Störung ist der ISO-14224-Code (Ausfallart) nötig.', 'La clôture d’une panne exige le code ISO 14224 (mode de défaillance).'],
            'EAM.ERR.invalid_transition' => ['L’ordine di lavoro non può passare da {from} a {to}.', 'The work order cannot move from {from} to {to}.', 'Der Arbeitsauftrag kann nicht von {from} nach {to} wechseln.', 'L’ordre de travail ne peut pas passer de {from} à {to}.'],
            'EAM.ERR.loto_not_required' => ['Questo ordine di lavoro non richiede il permesso LOTO.', 'This work order does not require the LOTO permit.', 'Dieser Arbeitsauftrag erfordert keine LOTO-Freigabe.', 'Cet ordre de travail n’exige pas le permis LOTO.'],
            'EAM.ERR.loto_steps_incomplete' => ['Il permesso LOTO richiede tutte le fasi: mancano le fasi {missing_steps}.', 'The LOTO permit needs every step: steps {missing_steps} are missing.', 'Die LOTO-Freigabe verlangt alle Schritte: es fehlen die Schritte {missing_steps}.', 'Le permis LOTO exige toutes les étapes : les étapes {missing_steps} manquent.'],
            'EAM.ERR.loto_permit_required' => ['Il lavoro non può iniziare: serve il permesso di sicurezza LOTO firmato.', 'The work cannot start: the signed LOTO safety permit is required.', 'Die Arbeit kann nicht beginnen: die unterzeichnete LOTO-Sicherheitsfreigabe ist erforderlich.', 'Le travail ne peut pas commencer : le permis de sécurité LOTO signé est requis.'],
            'EAM.ERR.assignee_required' => ['Indica un tecnico interno o un fornitore esterno.', 'Specify an internal technician or an external vendor.', 'Internen Techniker oder externen Lieferanten angeben.', 'Indiquez un technicien interne ou un fournisseur externe.'],
            'EAM.ERR.work_order_closed' => ['L’ordine di lavoro è chiuso e non si può modificare.', 'The work order is closed and cannot be changed.', 'Der Arbeitsauftrag ist abgeschlossen und kann nicht geändert werden.', 'L’ordre de travail est clôturé et ne peut pas être modifié.'],
            'EAM.ERR.work_order_not_in_progress' => ['I ricambi si registrano mentre il lavoro è in corso (stato attuale {status}).', 'Spare parts are recorded while the work is in progress (current status {status}).', 'Ersatzteile werden während der laufenden Arbeit erfasst (aktueller Status {status}).', 'Les pièces se saisissent pendant les travaux (statut actuel {status}).'],
            'EAM.ERR.restart_before_stop' => ['Il riavvio non può precedere il fermo macchina.', 'The restart cannot be earlier than the machine stop.', 'Der Wiederanlauf kann nicht vor dem Maschinenstopp liegen.', 'Le redémarrage ne peut pas précéder l’arrêt de la machine.'],
            'EAM.ERR.trigger_parameters_missing' => ['Per il trigger {trigger} manca l’intervallo o la soglia.', 'The interval or threshold of the {trigger} trigger is missing.', 'Für den Auslöser {trigger} fehlt das Intervall oder der Schwellenwert.', 'L’intervalle ou le seuil du déclencheur {trigger} est manquant.'],
            'EAM.ERR.plan_has_open_work_orders' => ['Il piano ha ordini di lavoro aperti: chiudili prima di eliminarlo.', 'The plan has open work orders: close them before deleting it.', 'Der Plan hat offene Arbeitsaufträge: vor dem Löschen abschliessen.', 'Le plan a des ordres de travail ouverts : clôturez-les avant de le supprimer.'],
            'EAM.ERR.spare_not_found' => ['Ricambio critico non trovato.', 'Critical spare part not found.', 'Kritisches Ersatzteil nicht gefunden.', 'Pièce de rechange critique introuvable.'],
            'EAM.ERR.spare_already_configured' => ['Questo ricambio è già configurato per l’impianto.', 'This spare part is already configured for the asset.', 'Dieses Ersatzteil ist für die Anlage bereits konfiguriert.', 'Cette pièce est déjà configurée pour l’équipement.'],
            'EAM.ERR.interval_required' => ['Indica l’intervallo in mesi: per questo tipo di verifica non c’è un valore predefinito.', 'Give the interval in months: this inspection type has no default.', 'Intervall in Monaten angeben: für diese Prüfart gibt es keinen Standardwert.', 'Indiquez l’intervalle en mois : ce type de contrôle n’a pas de valeur par défaut.'],
            'EAM.ERR.schedule_exists' => ['Per questo impianto esiste già una scadenza per questo tipo di verifica.', 'A schedule for this inspection type already exists for the asset.', 'Für diese Anlage besteht bereits ein Termin für diese Prüfart.', 'Une échéance existe déjà pour ce type de contrôle sur cet équipement.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'EAM.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'EAM.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'EAM.MSG.asset_saved' => ['Impianto salvato.', 'Asset saved.', 'Anlage gespeichert.', 'Équipement enregistré.'],
            'EAM.MSG.asset_deleted' => ['Impianto eliminato.', 'Asset deleted.', 'Anlage gelöscht.', 'Équipement supprimé.'],
            'EAM.MSG.counters_saved' => ['Contatori aggiornati.', 'Counters updated.', 'Zähler aktualisiert.', 'Compteurs mis à jour.'],
            'EAM.MSG.plan_saved' => ['Piano di manutenzione salvato.', 'Maintenance plan saved.', 'Wartungsplan gespeichert.', 'Plan de maintenance enregistré.'],
            'EAM.MSG.plan_deleted' => ['Piano di manutenzione eliminato.', 'Maintenance plan deleted.', 'Wartungsplan gelöscht.', 'Plan de maintenance supprimé.'],
            'EAM.MSG.plans_evaluated' => ['Piani valutati.', 'Plans evaluated.', 'Pläne bewertet.', 'Plans évalués.'],
            'EAM.MSG.work_order_created' => ['Ordine di lavoro creato.', 'Work order created.', 'Arbeitsauftrag erstellt.', 'Ordre de travail créé.'],
            'EAM.MSG.breakdown_reported' => ['Guasto segnalato: la macchina è ferma e il team è stato avvisato.', 'Breakdown reported: the machine is stopped and the team has been alerted.', 'Störung gemeldet: die Maschine steht und das Team wurde alarmiert.', 'Panne signalée : la machine est arrêtée et l’équipe a été alertée.'],
            'EAM.MSG.work_order_saved' => ['Ordine di lavoro salvato.', 'Work order saved.', 'Arbeitsauftrag gespeichert.', 'Ordre de travail enregistré.'],
            'EAM.MSG.work_order_assigned' => ['Ordine di lavoro assegnato.', 'Work order assigned.', 'Arbeitsauftrag zugewiesen.', 'Ordre de travail attribué.'],
            'EAM.MSG.loto_signed' => ['Permesso LOTO firmato: la macchina è bloccata.', 'LOTO permit signed: the machine is locked out.', 'LOTO-Freigabe unterzeichnet: die Maschine ist gesperrt.', 'Permis LOTO signé : la machine est consignée.'],
            'EAM.MSG.work_order_started' => ['Lavoro avviato.', 'Work started.', 'Arbeit gestartet.', 'Travaux démarrés.'],
            'EAM.MSG.work_order_pending_parts' => ['Ordine di lavoro in attesa di ricambi.', 'Work order waiting for spare parts.', 'Arbeitsauftrag wartet auf Ersatzteile.', 'Ordre de travail en attente de pièces.'],
            'EAM.MSG.parts_recorded' => ['Ricambi registrati.', 'Spare parts recorded.', 'Ersatzteile erfasst.', 'Pièces enregistrées.'],
            'EAM.MSG.work_order_completed' => ['Lavoro completato, firmato e registrato nel registro di sicurezza.', 'Work completed, signed and entered in the safety register.', 'Arbeit abgeschlossen, unterzeichnet und im Sicherheitsregister eingetragen.', 'Travaux terminés, signés et consignés dans le registre de sécurité.'],
            'EAM.MSG.work_order_closed' => ['Ordine di lavoro verificato e chiuso.', 'Work order verified and closed.', 'Arbeitsauftrag geprüft und abgeschlossen.', 'Ordre de travail vérifié et clôturé.'],
            'EAM.MSG.work_order_cancelled' => ['Ordine di lavoro annullato.', 'Work order cancelled.', 'Arbeitsauftrag storniert.', 'Ordre de travail annulé.'],
            'EAM.MSG.spare_saved' => ['Ricambio critico salvato.', 'Critical spare part saved.', 'Kritisches Ersatzteil gespeichert.', 'Pièce critique enregistrée.'],
            'EAM.MSG.spare_deleted' => ['Ricambio critico rimosso.', 'Critical spare part removed.', 'Kritisches Ersatzteil entfernt.', 'Pièce critique retirée.'],
            'EAM.MSG.inspection_recorded' => ['Verifica registrata nel registro di sicurezza.', 'Inspection entered in the safety register.', 'Prüfung im Sicherheitsregister eingetragen.', 'Contrôle consigné dans le registre de sécurité.'],
            'EAM.MSG.schedule_saved' => ['Scadenza di verifica salvata.', 'Inspection schedule saved.', 'Prüftermin gespeichert.', 'Échéance de contrôle enregistrée.'],
            'EAM.MSG.schedule_deleted' => ['Scadenza di verifica eliminata.', 'Inspection schedule deleted.', 'Prüftermin gelöscht.', 'Échéance de contrôle supprimée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notifications(): array
    {
        return [
            'EAM.NOTIFY.TITLE_BREAKDOWN' => ['Guasto bordo linea {number}', 'Line breakdown {number}', 'Störung an der Linie {number}', 'Panne en bord de ligne {number}'],
            'EAM.NOTIFY.BODY_BREAKDOWN' => ['La macchina {asset} è ferma. Intervento urgente richiesto (ordine {number}).', 'The machine {asset} is stopped. Urgent intervention required (order {number}).', 'Die Maschine {asset} steht. Dringender Einsatz erforderlich (Auftrag {number}).', 'La machine {asset} est arrêtée. Intervention urgente requise (ordre {number}).'],
            'EAM.NOTIFY.TITLE_LOW_STOCK' => ['Ricambio critico sotto scorta minima', 'Critical spare part below minimum stock', 'Kritisches Ersatzteil unter Mindestbestand', 'Pièce critique sous le stock minimum'],
            'EAM.NOTIFY.BODY_LOW_STOCK' => ['Il ricambio è sotto la scorta minima: valutare il riordino.', 'The spare part is below its minimum stock: consider reordering.', 'Das Ersatzteil liegt unter dem Mindestbestand: Nachbestellung prüfen.', 'La pièce est sous son stock minimum : envisager le réapprovisionnement.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return [
            'EAM.ENUM.ASSET_STATUS.operational' => ['Operativo', 'Operational', 'In Betrieb', 'Opérationnel'],
            'EAM.ENUM.ASSET_STATUS.under_maintenance' => ['In manutenzione', 'Under maintenance', 'In Wartung', 'En maintenance'],
            'EAM.ENUM.ASSET_STATUS.breakdown_stopped' => ['Fermo per guasto', 'Stopped by breakdown', 'Störungsbedingt gestoppt', 'Arrêté pour panne'],
            'EAM.ENUM.ASSET_STATUS.decommissioned' => ['Dismesso', 'Decommissioned', 'Ausser Betrieb', 'Mis hors service'],
            'EAM.ENUM.CRITICALITY.A_CriticalBottleneck' => ['A — Collo di bottiglia critico', 'A — Critical bottleneck', 'A — Kritischer Engpass', 'A — Goulot critique'],
            'EAM.ENUM.CRITICALITY.B_Important' => ['B — Importante', 'B — Important', 'B — Wichtig', 'B — Important'],
            'EAM.ENUM.CRITICALITY.C_Standard' => ['C — Standard', 'C — Standard', 'C — Standard', 'C — Standard'],
            'EAM.ENUM.HIERARCHY_LEVEL.plant' => ['Stabilimento', 'Plant', 'Werk', 'Site'],
            'EAM.ENUM.HIERARCHY_LEVEL.department' => ['Reparto', 'Department', 'Abteilung', 'Atelier'],
            'EAM.ENUM.HIERARCHY_LEVEL.line' => ['Linea', 'Line', 'Linie', 'Ligne'],
            'EAM.ENUM.HIERARCHY_LEVEL.machine' => ['Macchina', 'Machine', 'Maschine', 'Machine'],
            'EAM.ENUM.HIERARCHY_LEVEL.subassembly' => ['Sottogruppo', 'Sub-assembly', 'Untergruppe', 'Sous-ensemble'],
            'EAM.ENUM.TRIGGER_TYPE.CalendarDays' => ['Calendario (giorni)', 'Calendar (days)', 'Kalender (Tage)', 'Calendrier (jours)'],
            'EAM.ENUM.TRIGGER_TYPE.RunningHoursInterval' => ['Ore di funzionamento', 'Running hours', 'Betriebsstunden', 'Heures de fonctionnement'],
            'EAM.ENUM.TRIGGER_TYPE.ProductionStrokesInterval' => ['Cicli / colpi di produzione', 'Production cycles / strokes', 'Produktionszyklen / Hübe', 'Cycles / coups de production'],
            'EAM.ENUM.TRIGGER_TYPE.IoTThreshold_Mod163' => ['Soglia IoT (Mod 163)', 'IoT threshold (Mod 163)', 'IoT-Schwellenwert (Mod 163)', 'Seuil IoT (Mod 163)'],
            'EAM.ENUM.MAINTENANCE_TYPE.Preventive' => ['Preventiva', 'Preventive', 'Vorbeugend', 'Préventive'],
            'EAM.ENUM.MAINTENANCE_TYPE.Predictive' => ['Predittiva', 'Predictive', 'Vorausschauend', 'Prédictive'],
            'EAM.ENUM.MAINTENANCE_TYPE.CorrectiveBreakdown' => ['Correttiva (guasto)', 'Corrective (breakdown)', 'Korrektiv (Störung)', 'Corrective (panne)'],
            'EAM.ENUM.MAINTENANCE_TYPE.SafetyInspection' => ['Verifica di sicurezza', 'Safety inspection', 'Sicherheitsprüfung', 'Contrôle de sécurité'],
            'EAM.ENUM.PRIORITY.Low' => ['Bassa', 'Low', 'Niedrig', 'Basse'],
            'EAM.ENUM.PRIORITY.Medium' => ['Media', 'Medium', 'Mittel', 'Moyenne'],
            'EAM.ENUM.PRIORITY.High' => ['Alta', 'High', 'Hoch', 'Haute'],
            'EAM.ENUM.PRIORITY.CriticalLineStop' => ['Critica — linea ferma', 'Critical — line stopped', 'Kritisch — Linie steht', 'Critique — ligne arrêtée'],
            'EAM.ENUM.WO_STATUS.Open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'EAM.ENUM.WO_STATUS.Assigned' => ['Assegnato', 'Assigned', 'Zugewiesen', 'Attribué'],
            'EAM.ENUM.WO_STATUS.LotoLocked' => ['LOTO applicato', 'LOTO applied', 'LOTO angewendet', 'LOTO appliqué'],
            'EAM.ENUM.WO_STATUS.InProgress' => ['In corso', 'In progress', 'In Arbeit', 'En cours'],
            'EAM.ENUM.WO_STATUS.PendingParts' => ['In attesa ricambi', 'Pending parts', 'Wartet auf Ersatzteile', 'En attente de pièces'],
            'EAM.ENUM.WO_STATUS.Completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'EAM.ENUM.WO_STATUS.VerifiedClosed' => ['Verificato e chiuso', 'Verified and closed', 'Geprüft und geschlossen', 'Vérifié et clôturé'],
            'EAM.ENUM.WO_STATUS.Cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'EAM.ENUM.JURISDICTION.CH_SUVA' => ['CH — SUVA / CFSL / OMacch', 'CH — SUVA / CFSL / OMacch', 'CH — SUVA / EKAS / MaschV', 'CH — SUVA / CFST / OMach'],
            'EAM.ENUM.JURISDICTION.IT_DLGS81' => ['IT — D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0', 'IT — D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0', 'IT — D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0', 'IT — D.Lgs. 81/08 Art. 71 / INAIL / Transizione 5.0'],
            'EAM.ENUM.OUTCOME.Compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'EAM.ENUM.OUTCOME.CompliantWithNotes' => ['Conforme con osservazioni', 'Compliant with notes', 'Konform mit Bemerkungen', 'Conforme avec remarques'],
            'EAM.ENUM.OUTCOME.NonCompliantBlocked' => ['Non conforme — macchina bloccata', 'Non-compliant — machine blocked', 'Nicht konform — Maschine gesperrt', 'Non conforme — machine bloquée'],
            'EAM.ENUM.TAX_CREDIT.none' => ['Nessuno', 'None', 'Keiner', 'Aucun'],
            'EAM.ENUM.TAX_CREDIT.industria_4_0' => ['Industria 4.0', 'Industria 4.0', 'Industria 4.0', 'Industria 4.0'],
            'EAM.ENUM.TAX_CREDIT.transizione_5_0' => ['Transizione 5.0', 'Transizione 5.0', 'Transizione 5.0', 'Transizione 5.0'],
            'EAM.ENUM.COUNTER_SOURCE.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'EAM.ENUM.COUNTER_SOURCE.mes' => ['MES', 'MES', 'MES', 'MES'],
            'EAM.ENUM.COUNTER_SOURCE.iot' => ['IoT', 'IoT', 'IoT', 'IoT'],
            'EAM.ENUM.COUNTER_SOURCE.api' => ['API', 'API', 'API', 'API'],
            'EAM.ENUM.SPARE_HEALTH.ok' => ['Scorta ok', 'Stock ok', 'Bestand ok', 'Stock ok'],
            'EAM.ENUM.SPARE_HEALTH.low' => ['Sotto scorta minima', 'Below minimum', 'Unter Mindestbestand', 'Sous le minimum'],
            'EAM.ENUM.SPARE_HEALTH.out' => ['Esaurito', 'Out of stock', 'Nicht vorrätig', 'Épuisé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function register(): array
    {
        return [
            'EAM.REG.TITLE.CH_SUVA' => ['Registro di sicurezza macchine — SUVA / CFSL / OMacch', 'Machine safety register — SUVA / CFSL / OMacch', 'Maschinensicherheitsregister — SUVA / EKAS / MaschV', 'Registre de sécurité des machines — SUVA / CFST / OMach'],
            'EAM.REG.TITLE.IT_DLGS81' => ['Registro di controllo delle macchine e attrezzature di lavoro — D.Lgs. 81/08 Art. 71, Allegato VI', 'Control register of machines and work equipment — D.Lgs. 81/08 Art. 71, Annex VI', 'Kontrollregister der Maschinen und Arbeitsmittel — D.Lgs. 81/08 Art. 71, Anhang VI', 'Registre de contrôle des machines et équipements de travail — D.Lgs. 81/08 art. 71, annexe VI'],
            'EAM.REG.REGULATION' => ['Riferimenti normativi', 'Regulatory references', 'Rechtsgrundlagen', 'Références réglementaires'],
            'EAM.REG.AUTHORITIES' => ['Organismi competenti', 'Competent bodies', 'Zuständige Stellen', 'Organismes compétents'],
            'EAM.REG.GENERATED' => ['Generato il', 'Generated on', 'Erstellt am', 'Généré le'],
            'EAM.REG.CHAIN_VALID' => ['Integrità del registro verificata: la catena di firme è intatta.', 'Register integrity verified: the signature chain is intact.', 'Registerintegrität geprüft: die Signaturkette ist intakt.', 'Intégrité du registre vérifiée : la chaîne de signatures est intacte.'],
            'EAM.REG.CHAIN_BROKEN' => ['ATTENZIONE: la catena di firme del registro è interrotta.', 'WARNING: the signature chain of the register is broken.', 'ACHTUNG: die Signaturkette des Registers ist unterbrochen.', 'ATTENTION : la chaîne de signatures du registre est rompue.'],
            'EAM.REG.SECTION_ENTRIES' => ['Registrazioni firmate', 'Signed entries', 'Unterzeichnete Einträge', 'Inscriptions signées'],
            'EAM.REG.SECTION_DUE' => ['Verifiche periodiche obbligatorie', 'Mandatory periodic inspections', 'Obligatorische periodische Prüfungen', 'Contrôles périodiques obligatoires'],
            'EAM.REG.SECTION_TAX_CREDIT' => ['Beni con credito d’imposta Industria 4.0 / Transizione 5.0', 'Assets with Industria 4.0 / Transizione 5.0 tax credit', 'Güter mit Steuergutschrift Industria 4.0 / Transizione 5.0', 'Biens avec crédit d’impôt Industria 4.0 / Transizione 5.0'],
            'EAM.REG.COL_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'EAM.REG.COL_ASSET' => ['Impianto', 'Asset', 'Anlage', 'Équipement'],
            'EAM.REG.COL_TYPE' => ['Tipo di verifica', 'Inspection type', 'Prüfart', 'Type de contrôle'],
            'EAM.REG.COL_REFERENCE' => ['Riferimento normativo', 'Regulatory reference', 'Rechtsgrundlage', 'Référence réglementaire'],
            'EAM.REG.COL_OUTCOME' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'EAM.REG.COL_INSPECTOR' => ['Ispettore', 'Inspector', 'Inspektor', 'Inspecteur'],
            'EAM.REG.COL_NEXT' => ['Prossima verifica', 'Next inspection', 'Nächste Prüfung', 'Prochain contrôle'],
            'EAM.REG.COL_HASH' => ['Impronta', 'Hash', 'Prüfsumme', 'Empreinte'],
            'EAM.REG.COL_BODY' => ['Organismo', 'Body', 'Stelle', 'Organisme'],
            'EAM.REG.COL_DUE' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'EAM.REG.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'EAM.REG.COL_PROGRAM' => ['Programma', 'Programme', 'Programm', 'Programme'],
            'EAM.REG.COL_APPRAISAL' => ['Perizia giurata', 'Sworn appraisal', 'Eidesstattliches Gutachten', 'Expertise assermentée'],
            'EAM.REG.APPRAISAL_OK' => ['Perizia presente', 'Appraisal on file', 'Gutachten vorhanden', 'Expertise au dossier'],
            'EAM.REG.DUE_STATUS.overdue' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            'EAM.REG.DUE_STATUS.due_soon' => ['In scadenza', 'Due soon', 'Bald fällig', 'Bientôt échue'],
            'EAM.REG.DUE_STATUS.ok' => ['In regola', 'Up to date', 'In Ordnung', 'À jour'],
            'EAM.REG.FINDING.missing_appraisal' => ['Manca la perizia giurata: il credito d’imposta Industria 4.0 / 5.0 è a rischio', 'Sworn appraisal missing: the Industria 4.0 / 5.0 tax credit is at risk', 'Eidesstattliches Gutachten fehlt: die Steuergutschrift Industria 4.0 / 5.0 ist gefährdet', 'Expertise assermentée manquante : le crédit d’impôt Industria 4.0 / 5.0 est menacé'],
            'EAM.REG.TYPE.pressure_vessel' => ['Recipienti a pressione', 'Pressure vessels', 'Druckbehälter', 'Récipients sous pression'],
            'EAM.REG.TYPE.lifting_equipment' => ['Apparecchi di sollevamento e gru', 'Lifting equipment and cranes', 'Hebezeuge und Krane', 'Appareils de levage et grues'],
            'EAM.REG.TYPE.forklift' => ['Carrelli elevatori', 'Forklift trucks', 'Gabelstapler', 'Chariots élévateurs'],
            'EAM.REG.TYPE.machine_safety' => ['Sicurezza della macchina', 'Machine safety', 'Maschinensicherheit', 'Sécurité de la machine'],
            'EAM.REG.TYPE.lifting_crane' => ['Gru e apparecchi di sollevamento', 'Cranes and lifting appliances', 'Krane und Hebezeuge', 'Grues et appareils de levage'],
            'EAM.REG.TYPE.pressure_equipment' => ['Attrezzature a pressione', 'Pressure equipment', 'Druckgeräte', 'Équipements sous pression'],
            'EAM.REG.TYPE.grounding' => ['Impianto di messa a terra (DPR 462/01)', 'Earthing installation (DPR 462/01)', 'Erdungsanlage (DPR 462/01)', 'Installation de mise à la terre (DPR 462/01)'],
            'EAM.REG.TYPE.machine_register' => ['Registro di controllo della macchina', 'Machine control register', 'Maschinen-Kontrollregister', 'Registre de contrôle de la machine'],
            'EAM.REG.TYPE.safety_inspection' => ['Verifica di sicurezza', 'Safety inspection', 'Sicherheitsprüfung', 'Contrôle de sécurité'],
            'EAM.REG.TYPE.maintenance_intervention' => ['Intervento di manutenzione', 'Maintenance intervention', 'Instandhaltungseinsatz', 'Intervention de maintenance'],
        ];
    }
}
