<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the CMMS module (issue 202) in it / en / de / fr: API errors (CMMS.ERR) and messages (CMMS.MSG), the notifications (CMMS.NOTIFY) and, merged
 * from CmmsUiTranslations, the labels of the Angular screens. Each entry is [it, en, de, fr]. Legal and technical acronyms (CMMS, MTBF, MTTR, LOTO, IoT, MES)
 * stay untranslated. Placeholders are written {name}.
 */
final class CmmsTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            CmmsUiTranslations::definitions(),
            self::errors(),
            self::messages(),
            self::notifications(),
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
    public static function errors(): array
    {
        return [
            'CMMS.ERR.ASSET_IDENTIFIER_REQUIRED' => ['Indicare l’asset con id, codice o codice a barre.', 'Identify the asset by id, code or barcode.', 'Das Asset mit ID, Code oder Barcode angeben.', 'Indiquer l’actif par identifiant, code ou code-barres.'],
            'CMMS.ERR.ASSET_NOT_FOUND' => ['Asset non trovato.', 'Asset not found.', 'Asset nicht gefunden.', 'Actif introuvable.'],
            'CMMS.ERR.ASSET_LEVEL_INVALID' => ['Il livello dell’asset deve essere più profondo di quello del padre nella gerarchia (stabilimento, linea, macchina, sotto-assieme, componente).', 'The level of the asset must be deeper than the level of its parent in the hierarchy (plant, line, machine, sub-assembly, component).', 'Die Ebene des Assets muss tiefer liegen als die Ebene des übergeordneten Assets (Werk, Linie, Maschine, Baugruppe, Komponente).', 'Le niveau de l’actif doit être plus profond que celui de son parent dans la hiérarchie (site, ligne, machine, sous-ensemble, composant).'],
            'CMMS.ERR.ASSET_MOVE_INTO_DESCENDANT' => ['Un asset non può essere spostato sotto se stesso o sotto un suo discendente.', 'An asset cannot be moved under itself or under one of its descendants.', 'Ein Asset kann nicht unter sich selbst oder unter ein untergeordnetes Asset verschoben werden.', 'Un actif ne peut pas être déplacé sous lui-même ni sous l’un de ses descendants.'],
            'CMMS.ERR.ASSET_HAS_CHILDREN' => ['L’asset ha sotto-asset: spostarli o eliminarli prima.', 'The asset has sub-assets: move or delete them first.', 'Das Asset hat untergeordnete Assets: diese zuerst verschieben oder löschen.', 'L’actif a des sous-actifs: les déplacer ou les supprimer d’abord.'],
            'CMMS.ERR.ASSET_HAS_HISTORY' => ['L’asset ha ordini di manutenzione: impostarlo come dismesso invece di eliminarlo.', 'The asset has maintenance work orders: set it as decommissioned instead of deleting it.', 'Das Asset hat Wartungsaufträge: stattdessen als ausgemustert markieren.', 'L’actif a des ordres de maintenance: le déclarer hors service au lieu de le supprimer.'],
            'CMMS.ERR.READING_IN_FUTURE' => ['La data della lettura non può essere nel futuro.', 'The date of the reading cannot be in the future.', 'Das Datum der Ablesung darf nicht in der Zukunft liegen.', 'La date du relevé ne peut pas être dans le futur.'],
            'CMMS.ERR.READING_DECREASING' => ['La lettura {reading} è inferiore alla precedente ({previous}): un contatore non può diminuire.', 'The reading {reading} is lower than the previous one ({previous}): a meter cannot go down.', 'Die Ablesung {reading} liegt unter der vorherigen ({previous}): ein Zähler kann nicht sinken.', 'Le relevé {reading} est inférieur au précédent ({previous}): un compteur ne peut pas diminuer.'],
            'CMMS.ERR.SPARE_PART_DUPLICATE' => ['Il ricambio è già nella distinta di questo asset.', 'The spare part is already in the bill of materials of this asset.', 'Das Ersatzteil ist bereits in der Stückliste dieses Assets.', 'La pièce de rechange figure déjà dans la nomenclature de cet actif.'],
            'CMMS.ERR.REORDER_ALREADY_PENDING' => ['Esiste già una richiesta di riordino in attesa per questo articolo.', 'A reorder request is already pending for this item.', 'Für diesen Artikel liegt bereits eine offene Nachbestellanfrage vor.', 'Une demande de réapprovisionnement est déjà en attente pour cet article.'],
            'CMMS.ERR.REORDER_NOT_PENDING' => ['La richiesta di riordino è già stata decisa.', 'The reorder request has already been decided.', 'Die Nachbestellanfrage wurde bereits entschieden.', 'La demande de réapprovisionnement a déjà été traitée.'],
            'CMMS.ERR.REORDER_NOT_APPROVED' => ['Solo una richiesta approvata può essere convertita in richiesta d’acquisto.', 'Only an approved request can be converted into a purchase requisition.', 'Nur eine genehmigte Anfrage kann in eine Bestellanforderung umgewandelt werden.', 'Seule une demande approuvée peut être convertie en demande d’achat.'],
            'CMMS.ERR.PLAN_HAS_OPEN_WORK_ORDER' => ['Il piano ha già un ordine di manutenzione aperto.', 'The plan already has an open work order.', 'Der Plan hat bereits einen offenen Wartungsauftrag.', 'Le plan a déjà un ordre de maintenance ouvert.'],
            'CMMS.ERR.PLAN_TRIGGER_INCOMPLETE' => ['Il trigger «{trigger}» richiede i dati dell’intervallo (tempo e/o utilizzo).', 'The «{trigger}» trigger needs its interval data (time and / or usage).', 'Der Auslöser «{trigger}» benötigt die Intervalldaten (Zeit und / oder Nutzung).', 'Le déclencheur «{trigger}» requiert les données d’intervalle (temps et / ou utilisation).'],
            'CMMS.ERR.WORK_ORDER_INVALID_INITIAL_STATUS' => ['Un ordine può essere creato solo in bozza o aperto.', 'A work order can only be created as draft or open.', 'Ein Auftrag kann nur als Entwurf oder offen angelegt werden.', 'Un ordre ne peut être créé qu’en brouillon ou ouvert.'],
            'CMMS.ERR.WORK_ORDER_NOT_DRAFT' => ['Solo un ordine in bozza può essere eliminato: annullare gli altri.', 'Only a draft work order can be deleted: cancel the others.', 'Nur ein Entwurfsauftrag kann gelöscht werden: die anderen stornieren.', 'Seul un ordre en brouillon peut être supprimé: annuler les autres.'],
            'CMMS.ERR.WORK_ORDER_INVALID_TRANSITION' => ['Transizione non consentita: da «{from}» a «{to}».', 'Transition not allowed: from «{from}» to «{to}».', 'Übergang nicht erlaubt: von «{from}» nach «{to}».', 'Transition non autorisée: de «{from}» à «{to}».'],
            'CMMS.ERR.WORK_ORDER_RESTORED_BEFORE_FAILURE' => ['Il ripristino non può precedere il guasto.', 'The restoration cannot be before the failure.', 'Die Wiederherstellung kann nicht vor dem Ausfall liegen.', 'Le rétablissement ne peut pas précéder la panne.'],
            'CMMS.ERR.WORK_ORDER_NOT_EDITABLE' => ['L’ordine è «{status}» e non può più essere modificato.', 'The work order is «{status}» and can no longer be changed.', 'Der Auftrag ist «{status}» und kann nicht mehr geändert werden.', 'L’ordre est «{status}» et ne peut plus être modifié.'],
            'CMMS.ERR.WORK_ORDER_CHECKLIST_INCOMPLETE' => ['Mancano {missing} passi obbligatori della checklist.', '{missing} mandatory checklist steps are still open.', 'Es fehlen {missing} obligatorische Checklistenschritte.', 'Il manque {missing} étapes obligatoires de la liste de contrôle.'],
            'CMMS.ERR.TASK_RESULT_REQUIRED' => ['Indicare il risultato del passo della checklist.', 'Enter the result of the checklist step.', 'Das Ergebnis des Checklistenschritts angeben.', 'Indiquer le résultat de l’étape de la liste de contrôle.'],
            'CMMS.ERR.TIMER_ALREADY_RUNNING' => ['Hai già un timer attivo su questo ordine.', 'You already have a running timer on this work order.', 'Auf diesem Auftrag läuft bereits ein Timer von Ihnen.', 'Vous avez déjà un minuteur en cours sur cet ordre.'],
            'CMMS.ERR.TIMER_NOT_RUNNING' => ['Nessun timer attivo da fermare su questo ordine.', 'No running timer to stop on this work order.', 'Auf diesem Auftrag läuft kein Timer, der gestoppt werden könnte.', 'Aucun minuteur en cours à arrêter sur cet ordre.'],
            'CMMS.ERR.TIME_LOG_INVALID_RANGE' => ['La fine non può precedere l’inizio.', 'The end cannot be before the start.', 'Das Ende darf nicht vor dem Beginn liegen.', 'La fin ne peut pas précéder le début.'],
            'CMMS.ERR.PART_QUANTITY_INVALID' => ['Nessuna quantità da consumare.', 'There is no quantity to consume.', 'Es gibt keine zu verbrauchende Menge.', 'Aucune quantité à consommer.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function messages(): array
    {
        return [
            'CMMS.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'CMMS.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'CMMS.MSG.asset_saved' => ['Asset salvato.', 'Asset saved.', 'Asset gespeichert.', 'Actif enregistré.'],
            'CMMS.MSG.asset_deleted' => ['Asset eliminato.', 'Asset deleted.', 'Asset gelöscht.', 'Actif supprimé.'],
            'CMMS.MSG.asset_moved' => ['Asset spostato con i suoi sotto-asset.', 'Asset moved with its sub-assets.', 'Asset samt untergeordneten Assets verschoben.', 'Actif déplacé avec ses sous-actifs.'],
            'CMMS.MSG.reading_saved' => ['Lettura registrata.', 'Reading recorded.', 'Ablesung erfasst.', 'Relevé enregistré.'],
            'CMMS.MSG.batch_processed' => ['Letture elaborate.', 'Readings processed.', 'Ablesungen verarbeitet.', 'Relevés traités.'],
            'CMMS.MSG.spare_part_saved' => ['Ricambio salvato.', 'Spare part saved.', 'Ersatzteil gespeichert.', 'Pièce de rechange enregistrée.'],
            'CMMS.MSG.spare_part_deleted' => ['Ricambio rimosso dalla distinta.', 'Spare part removed from the bill of materials.', 'Ersatzteil aus der Stückliste entfernt.', 'Pièce de rechange retirée de la nomenclature.'],
            'CMMS.MSG.plan_saved' => ['Piano di manutenzione salvato.', 'Maintenance plan saved.', 'Wartungsplan gespeichert.', 'Plan de maintenance enregistré.'],
            'CMMS.MSG.plan_deleted' => ['Piano di manutenzione eliminato.', 'Maintenance plan deleted.', 'Wartungsplan gelöscht.', 'Plan de maintenance supprimé.'],
            'CMMS.MSG.plans_evaluated' => ['Piani valutati: ordini preventivi generati.', 'Plans evaluated: preventive work orders generated.', 'Pläne ausgewertet: präventive Aufträge erzeugt.', 'Plans évalués: ordres préventifs générés.'],
            'CMMS.MSG.work_order_saved' => ['Ordine di manutenzione salvato.', 'Work order saved.', 'Wartungsauftrag gespeichert.', 'Ordre de maintenance enregistré.'],
            'CMMS.MSG.work_order_deleted' => ['Ordine di manutenzione eliminato.', 'Work order deleted.', 'Wartungsauftrag gelöscht.', 'Ordre de maintenance supprimé.'],
            'CMMS.MSG.breakdown_reported' => ['Guasto segnalato: ordine correttivo aperto.', 'Breakdown reported: corrective work order opened.', 'Ausfall gemeldet: Korrekturauftrag eröffnet.', 'Panne signalée: ordre correctif ouvert.'],
            'CMMS.MSG.work_order_transitioned' => ['Stato dell’ordine aggiornato.', 'Work order status updated.', 'Auftragsstatus aktualisiert.', 'Statut de l’ordre mis à jour.'],
            'CMMS.MSG.work_order_assigned' => ['Ordine assegnato.', 'Work order assigned.', 'Auftrag zugewiesen.', 'Ordre assigné.'],
            'CMMS.MSG.task_result_saved' => ['Risultato del passo registrato.', 'Checklist result recorded.', 'Checklistenergebnis erfasst.', 'Résultat de l’étape enregistré.'],
            'CMMS.MSG.timer_started' => ['Timer avviato.', 'Timer started.', 'Timer gestartet.', 'Minuteur démarré.'],
            'CMMS.MSG.timer_stopped' => ['Timer fermato.', 'Timer stopped.', 'Timer gestoppt.', 'Minuteur arrêté.'],
            'CMMS.MSG.time_log_saved' => ['Tempo registrato.', 'Time recorded.', 'Zeit erfasst.', 'Temps enregistré.'],
            'CMMS.MSG.part_saved' => ['Ricambio pianificato sull’ordine.', 'Spare part planned on the work order.', 'Ersatzteil im Auftrag eingeplant.', 'Pièce de rechange planifiée sur l’ordre.'],
            'CMMS.MSG.part_consumed' => ['Ricambio consumato e magazzino aggiornato.', 'Spare part consumed and stock updated.', 'Ersatzteil verbraucht und Lagerbestand aktualisiert.', 'Pièce consommée et stock mis à jour.'],
            'CMMS.MSG.reorder_saved' => ['Richiesta di riordino creata.', 'Reorder request created.', 'Nachbestellanfrage angelegt.', 'Demande de réapprovisionnement créée.'],
            'CMMS.MSG.reorders_evaluated' => ['Scorte verificate: richieste di riordino generate.', 'Stock checked: reorder requests generated.', 'Bestände geprüft: Nachbestellanfragen erzeugt.', 'Stocks vérifiés: demandes de réapprovisionnement générées.'],
            'CMMS.MSG.reorder_approved' => ['Richiesta di riordino approvata.', 'Reorder request approved.', 'Nachbestellanfrage genehmigt.', 'Demande de réapprovisionnement approuvée.'],
            'CMMS.MSG.reorder_rejected' => ['Richiesta di riordino rifiutata.', 'Reorder request rejected.', 'Nachbestellanfrage abgelehnt.', 'Demande de réapprovisionnement rejetée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function notifications(): array
    {
        return [
            'CMMS.NOTIFY.TITLE_REORDER' => ['Ricambio sotto scorta minima', 'Spare part under its reorder point', 'Ersatzteil unter dem Meldebestand', 'Pièce de rechange sous le point de commande'],
            'CMMS.NOTIFY.BODY_REORDER' => ['{product_sku} {product_name}: giacenza {on_hand}, richiesta di riordino {request_number} per {quantity} in attesa di approvazione.', '{product_sku} {product_name}: {on_hand} on hand, reorder request {request_number} for {quantity} waiting for approval.', '{product_sku} {product_name}: Bestand {on_hand}, Nachbestellanfrage {request_number} über {quantity} wartet auf Genehmigung.', '{product_sku} {product_name}: stock {on_hand}, demande de réapprovisionnement {request_number} de {quantity} en attente d’approbation.'],
        ];
    }
}
