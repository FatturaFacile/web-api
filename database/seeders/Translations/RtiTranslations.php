<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the returnable transport items module (Mod 234, issue 480) in it / en / de / fr: API errors (RTI.ERR) and messages (RTI.MSG), the lines and notes of
 * the generated billings and invoices (RTI.DOC), the printed and e-mailed statement (RTI.STATEMENT), the notifications (RTI.NOTIFY), the customer portal (RTI.PORTAL)
 * and, merged from RtiUiTranslations, the labels of the Angular screens. Each entry is [it, en, de, fr]. Legal and technical acronyms (ADR, IBC, KLT, FIFO, CHEP,
 * LPR, IFCO, EPAL, RFID, EPC, QR, IVA, MWST) stay untranslated. Placeholders are written {name}.
 */
final class RtiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            RtiUiTranslations::definitions(),
            self::errors(),
            self::messages(),
            self::documents(),
            self::statement(),
            self::notifications(),
            self::portal(),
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
            'RTI.ERR.BLOCKED_RETURNED_PENDING_SANITATION' => ['Spedizione bloccata: l’unità {serial_number} è in attesa di sanificazione (usi dall’ultimo lavaggio: {cycles_since_last_sanitation}).', 'Dispatch blocked: unit {serial_number} is waiting for sanitation (uses since the last wash: {cycles_since_last_sanitation}).', 'Versand gesperrt: Einheit {serial_number} wartet auf die Reinigung (Nutzungen seit der letzten Wäsche: {cycles_since_last_sanitation}).', 'Expédition bloquée : l’unité {serial_number} attend sa désinfection (utilisations depuis le dernier lavage : {cycles_since_last_sanitation}).'],
            'RTI.ERR.BLOCKED_IN_SANITATION' => ['Spedizione bloccata: l’unità {serial_number} è in sanificazione.', 'Dispatch blocked: unit {serial_number} is being sanitized.', 'Versand gesperrt: Einheit {serial_number} wird gerade gereinigt.', 'Expédition bloquée : l’unité {serial_number} est en cours de désinfection.'],
            'RTI.ERR.BLOCKED_QUARANTINED_INCOMPATIBLE' => ['Spedizione bloccata: l’unità {serial_number} è in quarantena (contaminazione o danno).', 'Dispatch blocked: unit {serial_number} is quarantined (contamination or damage).', 'Versand gesperrt: Einheit {serial_number} steht unter Quarantäne (Kontamination oder Schaden).', 'Expédition bloquée : l’unité {serial_number} est en quarantaine (contamination ou dommage).'],
            'RTI.ERR.BLOCKED_INSPECTION_EXPIRED' => ['Spedizione bloccata: il collaudo periodico ADR dell’unità {serial_number} è scaduto (scadenza {next_inspection_due_at}).', 'Dispatch blocked: the periodic ADR inspection of unit {serial_number} has expired (due {next_inspection_due_at}).', 'Versand gesperrt: die wiederkehrende ADR-Prüfung der Einheit {serial_number} ist abgelaufen (fällig {next_inspection_due_at}).', 'Expédition bloquée : le contrôle périodique ADR de l’unité {serial_number} est expiré (échéance {next_inspection_due_at}).'],
            'RTI.ERR.BLOCKED_SANITATION_OVERDUE' => ['Spedizione bloccata: la sanificazione dell’unità {serial_number} era dovuta il {next_sanitation_due_at}.', 'Dispatch blocked: the sanitation of unit {serial_number} was due on {next_sanitation_due_at}.', 'Versand gesperrt: die Reinigung der Einheit {serial_number} war am {next_sanitation_due_at} fällig.', 'Expédition bloquée : la désinfection de l’unité {serial_number} était due le {next_sanitation_due_at}.'],
            'RTI.ERR.BLOCKED_INCOMPATIBLE_RESIDUE' => ['Spedizione bloccata: i residui dell’ultimo carico dell’unità {serial_number} ({reason}) sono incompatibili con il nuovo prodotto; serve un ciclo di decontaminazione completato.', 'Dispatch blocked: the residue of the last load of unit {serial_number} ({reason}) is incompatible with the new product; a completed decontamination cycle is required.', 'Versand gesperrt: die Rückstände der letzten Ladung der Einheit {serial_number} ({reason}) sind mit dem neuen Produkt unverträglich; ein abgeschlossener Dekontaminationszyklus ist nötig.', 'Expédition bloquée : les résidus de la dernière charge de l’unité {serial_number} ({reason}) sont incompatibles avec le nouveau produit ; un cycle de décontamination terminé est requis.'],
            'RTI.ERR.BLOCKED_MAINTENANCE' => ['Spedizione bloccata: l’unità {serial_number} è in manutenzione.', 'Dispatch blocked: unit {serial_number} is under maintenance.', 'Versand gesperrt: Einheit {serial_number} ist in Wartung.', 'Expédition bloquée : l’unité {serial_number} est en maintenance.'],
            'RTI.ERR.BLOCKED_RETIRED' => ['Spedizione bloccata: l’unità {serial_number} è dismessa o addebitata come persa.', 'Dispatch blocked: unit {serial_number} is scrapped or billed as lost.', 'Versand gesperrt: Einheit {serial_number} ist ausgemustert oder als verloren berechnet.', 'Expédition bloquée : l’unité {serial_number} est mise au rebut ou facturée comme perdue.'],
            'RTI.ERR.UNIT_ALREADY_OUT' => ['L’unità {serial_number} è già fuori sede (stato {status}).', 'Unit {serial_number} is already out of the house (status {status}).', 'Einheit {serial_number} ist bereits ausser Haus (Status {status}).', 'L’unité {serial_number} est déjà sortie (statut {status}).'],
            'RTI.ERR.UNIT_NOT_OUT' => ['L’unità {serial_number} non risulta presso una controparte (stato {status}).', 'Unit {serial_number} is not at a counterparty (status {status}).', 'Einheit {serial_number} befindet sich bei keiner Gegenpartei (Status {status}).', 'L’unité {serial_number} n’est chez aucune contrepartie (statut {status}).'],
            'RTI.ERR.UNIT_NOT_IN_HOUSE' => ['L’unità {serial_number} non è in sede (stato {status}).', 'Unit {serial_number} is not in the house (status {status}).', 'Einheit {serial_number} ist nicht im Haus (Status {status}).', 'L’unité {serial_number} n’est pas dans l’entreprise (statut {status}).'],
            'RTI.ERR.UNIT_NOT_FOUND' => ['Nessuna unità corrisponde al codice {code}.', 'No unit matches the code {code}.', 'Keine Einheit entspricht dem Code {code}.', 'Aucune unité ne correspond au code {code}.'],
            'RTI.ERR.UNIT_NOT_HELD_BY_COUNTERPARTY' => ['L’unità {serial_number} non è in custodia della controparte indicata.', 'Unit {serial_number} is not held by the counterparty given.', 'Einheit {serial_number} liegt nicht bei der angegebenen Gegenpartei.', 'L’unité {serial_number} n’est pas détenue par la contrepartie indiquée.'],
            'RTI.ERR.UNIT_HAS_HISTORY' => ['L’unità {serial_number} ha movimenti o è fuori sede: non si può eliminare.', 'Unit {serial_number} has movements or is out of the house: it cannot be deleted.', 'Einheit {serial_number} hat Bewegungen oder ist ausser Haus: sie kann nicht gelöscht werden.', 'L’unité {serial_number} a des mouvements ou est sortie : elle ne peut pas être supprimée.'],
            'RTI.ERR.INVALID_UNIT_TRANSITION' => ['Transizione di stato non ammessa per l’unità {serial_number}: da {from} a {to}.', 'State transition not allowed for unit {serial_number}: from {from} to {to}.', 'Statusübergang für Einheit {serial_number} nicht erlaubt: von {from} nach {to}.', 'Transition d’état interdite pour l’unité {serial_number} : de {from} à {to}.'],
            'RTI.ERR.STATUS_MANAGED_BY_CUSTODY' => ['Lo stato dell’unità {serial_number} è gestito dai movimenti di custodia.', 'The status of unit {serial_number} is managed by the custody movements.', 'Der Status der Einheit {serial_number} wird über die Verwahrungsbewegungen geführt.', 'Le statut de l’unité {serial_number} est géré par les mouvements de garde.'],
            'RTI.ERR.SERIAL_EXISTS' => ['Il numero di serie {serial_number} esiste già.', 'The serial number {serial_number} already exists.', 'Die Seriennummer {serial_number} existiert bereits.', 'Le numéro de série {serial_number} existe déjà.'],
            'RTI.ERR.QR_EXISTS' => ['Il codice QR {qr_code} è già assegnato.', 'The QR code {qr_code} is already assigned.', 'Der QR-Code {qr_code} ist bereits vergeben.', 'Le code QR {qr_code} est déjà attribué.'],
            'RTI.ERR.RFID_EXISTS' => ['Il tag RFID {rfid_epc} è già assegnato.', 'The RFID tag {rfid_epc} is already assigned.', 'Der RFID-Tag {rfid_epc} ist bereits vergeben.', 'Le tag RFID {rfid_epc} est déjà attribué.'],
            'RTI.ERR.BATCH_SIZE_INVALID' => ['Un lotto genera da 1 a {max} unità.', 'A batch generates from 1 to {max} units.', 'Ein Stapel erzeugt 1 bis {max} Einheiten.', 'Un lot génère de 1 à {max} unités.'],
            'RTI.ERR.TYPE_NOT_FOUND' => ['Tipo di contenitore non trovato.', 'Container type not found.', 'Behältertyp nicht gefunden.', 'Type de contenant introuvable.'],
            'RTI.ERR.TYPE_NOT_SERIALIZED' => ['Il tipo {container_type} non è tracciato per matricola.', 'The type {container_type} is not tracked by serial number.', 'Der Typ {container_type} wird nicht per Seriennummer geführt.', 'Le type {container_type} n’est pas suivi par numéro de série.'],
            'RTI.ERR.TYPE_IS_SERIALIZED' => ['Il tipo {container_type} è tracciato per matricola: indicare le unità, non la quantità.', 'The type {container_type} is tracked by serial number: give the units, not a quantity.', 'Der Typ {container_type} wird per Seriennummer geführt: Einheiten statt Menge angeben.', 'Le type {container_type} est suivi par numéro de série : indiquer les unités, pas une quantité.'],
            'RTI.ERR.TYPE_INACTIVE' => ['Il tipo {container_type} non è attivo.', 'The type {container_type} is not active.', 'Der Typ {container_type} ist nicht aktiv.', 'Le type {container_type} n’est pas actif.'],
            'RTI.ERR.TYPE_IN_USE' => ['Il tipo {container_type} ha unità, movimenti o giacenze presso terzi: non si può eliminare né cambiare la modalità di tracciamento.', 'The type {container_type} has units, movements or stock at third parties: it cannot be deleted and its tracking mode cannot change.', 'Der Typ {container_type} hat Einheiten, Bewegungen oder Bestände bei Dritten: er kann weder gelöscht noch in der Führungsart geändert werden.', 'Le type {container_type} a des unités, des mouvements ou du stock chez des tiers : il ne peut être supprimé ni changer de mode de suivi.'],
            'RTI.ERR.INSPECTION_INTERVAL_REQUIRED' => ['Indicare l’intervallo del collaudo periodico in mesi.', 'Enter the interval of the periodic inspection in months.', 'Das Intervall der wiederkehrenden Prüfung in Monaten angeben.', 'Indiquer l’intervalle du contrôle périodique en mois.'],
            'RTI.ERR.BUYOUT_BEFORE_FREE_DAYS' => ['La soglia di riscatto deve superare la franchigia e i giorni di tolleranza.', 'The buyout threshold must exceed the free days and the grace days.', 'Die Rückkaufschwelle muss die Freitage und die Karenztage übersteigen.', 'Le seuil de rachat doit dépasser la franchise et les jours de grâce.'],
            'RTI.ERR.RULE_WINDOW_INVALID' => ['La data di fine validità precede quella di inizio.', 'The end of validity is before its start.', 'Das Ende der Gültigkeit liegt vor dem Beginn.', 'La fin de validité précède son début.'],
            'RTI.ERR.NO_ITEMS' => ['Indicare almeno una riga.', 'Enter at least one line.', 'Mindestens eine Zeile angeben.', 'Indiquer au moins une ligne.'],
            'RTI.ERR.QUANTITY_POSITIVE' => ['La quantità deve essere diversa da zero e positiva.', 'The quantity must be positive and not zero.', 'Die Menge muss positiv und ungleich null sein.', 'La quantité doit être positive et non nulle.'],
            'RTI.ERR.COUNTERPARTY_REQUIRED' => ['Indicare la controparte.', 'Select the counterparty.', 'Die Gegenpartei angeben.', 'Indiquer la contrepartie.'],
            'RTI.ERR.COUNTERPARTY_HAS_NO_EMAIL' => ['La controparte non ha un indirizzo e-mail: impossibile inviare l’estratto.', 'The counterparty has no e-mail address: the statement cannot be sent.', 'Die Gegenpartei hat keine E-Mail-Adresse: der Auszug kann nicht gesendet werden.', 'La contrepartie n’a pas d’adresse e-mail : le relevé ne peut pas être envoyé.'],
            'RTI.ERR.NO_OPEN_CUSTODY' => ['L’unità {serial_number} non ha una custodia aperta nel registro.', 'Unit {serial_number} has no open custody in the ledger.', 'Einheit {serial_number} hat keine offene Verwahrung im Register.', 'L’unité {serial_number} n’a pas de garde ouverte dans le registre.'],
            'RTI.ERR.RETURN_EXCEEDS_CUSTODY' => ['Reso di {requested} {container_type} superiore alla giacenza presso la controparte ({in_custody}).', 'Return of {requested} {container_type} exceeds what the counterparty holds ({in_custody}).', 'Rückgabe von {requested} {container_type} übersteigt den Bestand der Gegenpartei ({in_custody}).', 'Retour de {requested} {container_type} supérieur au stock de la contrepartie ({in_custody}).'],
            'RTI.ERR.RETURN_BEFORE_OUTBOUND' => ['Il reso precede la spedizione {movement_number} del {outbound_at}.', 'The return is dated before the dispatch {movement_number} of {outbound_at}.', 'Die Rückgabe liegt vor dem Versand {movement_number} vom {outbound_at}.', 'Le retour précède l’expédition {movement_number} du {outbound_at}.'],
            'RTI.ERR.CYCLE_ALREADY_OPEN' => ['L’unità {serial_number} ha già un ciclo aperto.', 'Unit {serial_number} already has an open cycle.', 'Einheit {serial_number} hat bereits einen offenen Zyklus.', 'L’unité {serial_number} a déjà un cycle ouvert.'],
            'RTI.ERR.CYCLE_NOT_OPEN' => ['Il ciclo non è aperto (stato {status}).', 'The cycle is not open (status {status}).', 'Der Zyklus ist nicht offen (Status {status}).', 'Le cycle n’est pas ouvert (statut {status}).'],
            'RTI.ERR.CERTIFICATE_REQUIRED' => ['Il collaudo ADR richiede il numero del certificato.', 'The ADR inspection requires the certificate number.', 'Die ADR-Prüfung verlangt die Zertifikatsnummer.', 'Le contrôle ADR exige le numéro du certificat.'],
            'RTI.ERR.BILLING_NOT_DRAFT' => ['Solo una fatturazione in bozza si può approvare (stato {status}).', 'Only a draft billing can be approved (status {status}).', 'Nur eine Abrechnung im Entwurf kann genehmigt werden (Status {status}).', 'Seule une facturation en brouillon peut être approuvée (statut {status}).'],
            'RTI.ERR.BILLING_NOT_APPROVED' => ['Solo una fatturazione approvata si può trasformare in fattura (stato {status}).', 'Only an approved billing can be turned into an invoice (status {status}).', 'Nur eine genehmigte Abrechnung kann in eine Rechnung umgewandelt werden (Status {status}).', 'Seule une facturation approuvée peut devenir une facture (statut {status}).'],
            'RTI.ERR.BILLING_NOT_CANCELLABLE' => ['La fatturazione non si può annullare (stato {status}).', 'The billing cannot be cancelled (status {status}).', 'Die Abrechnung kann nicht storniert werden (Status {status}).', 'La facturation ne peut pas être annulée (statut {status}).'],
            'RTI.ERR.PICKUP_NOT_FOUND' => ['Richiesta di ritiro non trovata.', 'Pickup request not found.', 'Abholauftrag nicht gefunden.', 'Demande d’enlèvement introuvable.'],
            'RTI.ERR.PICKUP_NOT_OPEN' => ['La richiesta di ritiro non è aperta (stato {status}).', 'The pickup request is not open (status {status}).', 'Der Abholauftrag ist nicht offen (Status {status}).', 'La demande d’enlèvement n’est pas ouverte (statut {status}).'],
            'RTI.ERR.PICKUP_EXCEEDS_CUSTODY' => ['Ritiro di {requested} {container_type} superiore a quanto detenuto ({in_custody}).', 'Pickup of {requested} {container_type} exceeds what is held ({in_custody}).', 'Abholung von {requested} {container_type} übersteigt den Bestand ({in_custody}).', 'Enlèvement de {requested} {container_type} supérieur au stock détenu ({in_custody}).'],
            'RTI.ERR.PICKUP_SERIAL_NOT_HELD' => ['Alcune matricole indicate per {container_type} non risultano presso di voi.', 'Some of the serial numbers given for {container_type} are not at your premises.', 'Einige der für {container_type} angegebenen Seriennummern befinden sich nicht bei Ihnen.', 'Certains numéros de série indiqués pour {container_type} ne sont pas chez vous.'],
            'RTI.ERR.PORTAL_LINK_INVALID' => ['Il link non è valido.', 'The link is not valid.', 'Der Link ist nicht gültig.', 'Le lien n’est pas valide.'],
            'RTI.ERR.PORTAL_LINK_EXPIRED' => ['Il link è scaduto: chiedere un nuovo estratto.', 'The link has expired: ask for a new statement.', 'Der Link ist abgelaufen: einen neuen Auszug anfordern.', 'Le lien a expiré : demander un nouveau relevé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'RTI.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'RTI.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'RTI.MSG.type_saved' => ['Tipo di contenitore salvato.', 'Container type saved.', 'Behältertyp gespeichert.', 'Type de contenant enregistré.'],
            'RTI.MSG.type_deleted' => ['Tipo di contenitore eliminato.', 'Container type deleted.', 'Behältertyp gelöscht.', 'Type de contenant supprimé.'],
            'RTI.MSG.rule_saved' => ['Regola di franchigia salvata.', 'Free-days rule saved.', 'Freitage-Regel gespeichert.', 'Règle de franchise enregistrée.'],
            'RTI.MSG.rule_deleted' => ['Regola di franchigia eliminata.', 'Free-days rule deleted.', 'Freitage-Regel gelöscht.', 'Règle de franchise supprimée.'],
            'RTI.MSG.unit_saved' => ['Unità salvata.', 'Unit saved.', 'Einheit gespeichert.', 'Unité enregistrée.'],
            'RTI.MSG.units_generated' => ['Unità generate.', 'Units generated.', 'Einheiten erzeugt.', 'Unités générées.'],
            'RTI.MSG.unit_deleted' => ['Unità eliminata.', 'Unit deleted.', 'Einheit gelöscht.', 'Unité supprimée.'],
            'RTI.MSG.dispatched' => ['Spedizione registrata.', 'Dispatch recorded.', 'Versand erfasst.', 'Expédition enregistrée.'],
            'RTI.MSG.returned' => ['Reso registrato.', 'Return recorded.', 'Rückgabe erfasst.', 'Retour enregistré.'],
            'RTI.MSG.transferred' => ['Trasferimento registrato.', 'Transfer recorded.', 'Umlagerung erfasst.', 'Transfert enregistré.'],
            'RTI.MSG.adjusted' => ['Rettifica registrata.', 'Adjustment recorded.', 'Korrektur erfasst.', 'Ajustement enregistré.'],
            'RTI.MSG.buyout_prepared' => ['Perdita registrata: fatturazione di riscatto in bozza.', 'Loss recorded: buyout billing prepared as a draft.', 'Verlust erfasst: Rückkaufabrechnung im Entwurf erstellt.', 'Perte enregistrée : facturation de rachat préparée en brouillon.'],
            'RTI.MSG.cycle_opened' => ['Ciclo aperto.', 'Cycle opened.', 'Zyklus eröffnet.', 'Cycle ouvert.'],
            'RTI.MSG.cycle_started' => ['Ciclo avviato.', 'Cycle started.', 'Zyklus gestartet.', 'Cycle démarré.'],
            'RTI.MSG.cycle_completed' => ['Ciclo chiuso.', 'Cycle completed.', 'Zyklus abgeschlossen.', 'Cycle terminé.'],
            'RTI.MSG.billing_previewed' => ['Anteprima calcolata.', 'Preview calculated.', 'Vorschau berechnet.', 'Aperçu calculé.'],
            'RTI.MSG.billing_generated' => ['Fatturazioni in bozza generate.', 'Draft billings generated.', 'Abrechnungsentwürfe erzeugt.', 'Facturations en brouillon générées.'],
            'RTI.MSG.billing_approved' => ['Fatturazione approvata.', 'Billing approved.', 'Abrechnung genehmigt.', 'Facturation approuvée.'],
            'RTI.MSG.billing_cancelled' => ['Fatturazione annullata.', 'Billing cancelled.', 'Abrechnung storniert.', 'Facturation annulée.'],
            'RTI.MSG.billing_invoiced' => ['Fattura in bozza creata.', 'Draft invoice created.', 'Rechnungsentwurf erstellt.', 'Facture en brouillon créée.'],
            'RTI.MSG.pickup_saved' => ['Richiesta di ritiro registrata.', 'Pickup request recorded.', 'Abholauftrag erfasst.', 'Demande d’enlèvement enregistrée.'],
            'RTI.MSG.pickup_scheduled' => ['Ritiro pianificato sul giro.', 'Pickup scheduled on a route.', 'Abholung auf der Tour eingeplant.', 'Enlèvement planifié sur la tournée.'],
            'RTI.MSG.pickup_completed' => ['Ritiro completato.', 'Pickup completed.', 'Abholung abgeschlossen.', 'Enlèvement terminé.'],
            'RTI.MSG.pickup_cancelled' => ['Richiesta di ritiro annullata.', 'Pickup request cancelled.', 'Abholauftrag storniert.', 'Demande d’enlèvement annulée.'],
            'RTI.MSG.statement_sent' => ['Estratto inviato.', 'Statement sent.', 'Auszug gesendet.', 'Relevé envoyé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function documents(): array
    {
        return [
            'RTI.DOC.LINE_OPEN' => ['Sosta {type} ({movement}): {days} giorni fuori, {free} di franchigia, {billable} giorni addebitati', 'Demurrage {type} ({movement}): {days} days out, {free} free, {billable} days charged', 'Standgeld {type} ({movement}): {days} Tage ausser Haus, {free} frei, {billable} Tage berechnet', 'Surestarie {type} ({movement}) : {days} jours dehors, {free} de franchise, {billable} jours facturés'],
            'RTI.DOC.LINE_RETURNED' => ['Sosta {type} ({movement}) restituito: {days} giorni fuori, {free} di franchigia, {billable} giorni addebitati', 'Demurrage {type} ({movement}) returned: {days} days out, {free} free, {billable} days charged', 'Standgeld {type} ({movement}) zurückgegeben: {days} Tage ausser Haus, {free} frei, {billable} Tage berechnet', 'Surestarie {type} ({movement}) restitué : {days} jours dehors, {free} de franchise, {billable} jours facturés'],
            'RTI.DOC.LINE_BUYOUT' => ['Riscatto contenitore non restituito: {type} {serial}', 'Buyout of the container not returned: {type} {serial}', 'Rückkauf des nicht zurückgegebenen Behälters: {type} {serial}', 'Rachat du contenant non restitué : {type} {serial}'],
            'RTI.DOC.LINE_DEPOSIT_APPLIED' => ['Cauzione già versata dedotta: {type} (rif. {number})', 'Deposit already paid, deducted: {type} (ref. {number})', 'Bereits bezahltes Pfand, abgezogen: {type} (Ref. {number})', 'Consigne déjà versée, déduite : {type} (réf. {number})'],
            'RTI.DOC.AUTO_BUYOUT_NOTE' => ['Riscatto automatico: superata la soglia di giorni oltre la franchigia.', 'Automatic buyout: the threshold of days past the free period was exceeded.', 'Automatischer Rückkauf: die Schwelle der Tage nach der Freizeit wurde überschritten.', 'Rachat automatique : le seuil de jours après la franchise a été dépassé.'],
            'RTI.DOC.INVOICE_NOTE_DEMURRAGE' => ['Noleggio e sosta contenitori riutilizzabili, periodo dal {from} al {to} (rif. {number}).', 'Rental and demurrage of returnable containers, period {from} to {to} (ref. {number}).', 'Miete und Standgeld für Mehrwegbehälter, Zeitraum {from} bis {to} (Ref. {number}).', 'Location et surestarie de contenants réutilisables, période du {from} au {to} (réf. {number}).'],
            'RTI.DOC.INVOICE_NOTE_BUYOUT' => ['Riscatto di contenitori riutilizzabili non restituiti (rif. {number}).', 'Buyout of returnable containers that were not returned (ref. {number}).', 'Rückkauf nicht zurückgegebener Mehrwegbehälter (Ref. {number}).', 'Rachat de contenants réutilisables non restitués (réf. {number}).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function statement(): array
    {
        return [
            'RTI.STATEMENT.TITLE' => ['Estratto conto contenitori in custodia', 'Statement of containers in custody', 'Auszug der Behälter in Verwahrung', 'Relevé des contenants en garde'],
            'RTI.STATEMENT.AS_OF' => ['al', 'as of', 'per', 'au'],
            'RTI.STATEMENT.SECTION_SUMMARY' => ['Riepilogo per tipo', 'Summary by type', 'Übersicht nach Typ', 'Récapitulatif par type'],
            'RTI.STATEMENT.SECTION_DETAIL' => ['Dettaglio (dal più vecchio, FIFO)', 'Detail (oldest first, FIFO)', 'Detail (älteste zuerst, FIFO)', 'Détail (le plus ancien d’abord, FIFO)'],
            'RTI.STATEMENT.SECTION_AGING' => ['Anzianità della giacenza', 'Aging of the stock', 'Altersstruktur des Bestands', 'Ancienneté du stock'],
            'RTI.STATEMENT.COL_TYPE' => ['Tipo', 'Type', 'Typ', 'Type'],
            'RTI.STATEMENT.COL_MOVEMENT' => ['Movimento', 'Movement', 'Bewegung', 'Mouvement'],
            'RTI.STATEMENT.COL_SERIAL' => ['Matricola', 'Serial', 'Seriennummer', 'N° de série'],
            'RTI.STATEMENT.COL_QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'RTI.STATEMENT.COL_OVERDUE_QUANTITY' => ['Oltre franchigia', 'Beyond free days', 'Über Freitage', 'Au-delà de la franchise'],
            'RTI.STATEMENT.COL_SINCE' => ['Dal', 'Since', 'Seit', 'Depuis'],
            'RTI.STATEMENT.COL_FREE_UNTIL' => ['Franchigia fino al', 'Free until', 'Frei bis', 'Franchise jusqu’au'],
            'RTI.STATEMENT.COL_DAYS_LEFT' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'RTI.STATEMENT.COL_ACCRUED' => ['Sosta maturata', 'Accrued demurrage', 'Aufgelaufenes Standgeld', 'Surestarie accumulée'],
            'RTI.STATEMENT.BUCKET_WITHIN_FREE' => ['In franchigia', 'Within free days', 'In den Freitagen', 'En franchise'],
            'RTI.STATEMENT.BUCKET_OVERDUE_1_30' => ['Oltre 1-30 gg', 'Overdue 1-30 d', 'Überfällig 1-30 T', 'Dépassé 1-30 j'],
            'RTI.STATEMENT.BUCKET_OVERDUE_31_60' => ['Oltre 31-60 gg', 'Overdue 31-60 d', 'Überfällig 31-60 T', 'Dépassé 31-60 j'],
            'RTI.STATEMENT.BUCKET_OVERDUE_61_90' => ['Oltre 61-90 gg', 'Overdue 61-90 d', 'Überfällig 61-90 T', 'Dépassé 61-90 j'],
            'RTI.STATEMENT.BUCKET_OVERDUE_OVER_90' => ['Oltre 90 gg', 'Overdue over 90 d', 'Überfällig über 90 T', 'Dépassé plus de 90 j'],
            'RTI.STATEMENT.NOTE' => ['Gli importi di sosta sono indicativi fino alla fatturazione mensile. Per concordare il ritiro dei vuoti usate il link del portale.', 'Demurrage amounts are indicative until the monthly billing. Use the portal link to arrange the pickup of the empties.', 'Die Standgeldbeträge sind bis zur Monatsabrechnung indikativ. Für die Abholung der Leergebinde den Portal-Link verwenden.', 'Les montants de surestarie sont indicatifs jusqu’à la facturation mensuelle. Utilisez le lien du portail pour convenir de l’enlèvement des vides.'],
            'RTI.STATEMENT.MAIL_SUBJECT' => ['Estratto conto contenitori riutilizzabili', 'Statement of returnable containers', 'Auszug Ihrer Mehrwegbehälter', 'Relevé de vos contenants réutilisables'],
            'RTI.STATEMENT.MAIL_GREETING' => ['Gentile {name},', 'Dear {name},', 'Guten Tag {name}', 'Bonjour {name},'],
            'RTI.STATEMENT.MAIL_BODY' => ['In allegato l’estratto dei nostri contenitori riutilizzabili presso di voi, con i giorni di franchigia residui. Dal portale potete richiedere il ritiro dei vuoti sul prossimo giro.', 'Attached is the statement of our returnable containers at your premises, with the free days left. From the portal you can request the pickup of the empties on the next route.', 'Anbei der Auszug unserer Mehrwegbehälter bei Ihnen mit den verbleibenden Freitagen. Im Portal können Sie die Abholung der Leergebinde auf der nächsten Tour anfordern.', 'Ci-joint le relevé de nos contenants réutilisables chez vous, avec les jours de franchise restants. Depuis le portail, vous pouvez demander l’enlèvement des vides sur la prochaine tournée.'],
            'RTI.STATEMENT.MAIL_ACTION' => ['Apri il portale', 'Open the portal', 'Portal öffnen', 'Ouvrir le portail'],
            'RTI.STATEMENT.MAIL_EXPIRES' => ['Il link è valido fino al {date}.', 'The link is valid until {date}.', 'Der Link ist gültig bis {date}.', 'Le lien est valable jusqu’au {date}.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notifications(): array
    {
        return [
            'RTI.NOTIFY.TITLE_PICKUP_REQUESTED' => ['Richiesta di ritiro vuoti', 'Empty pickup requested', 'Abholung von Leergut angefragt', 'Enlèvement de vides demandé'],
            'RTI.NOTIFY.BODY_PICKUP_REQUESTED' => ['{counterparty_name} chiede il ritiro di {quantity} contenitori il {requested_pickup_date} ({request_number}).', '{counterparty_name} asks for the pickup of {quantity} containers on {requested_pickup_date} ({request_number}).', '{counterparty_name} bittet am {requested_pickup_date} um die Abholung von {quantity} Behältern ({request_number}).', '{counterparty_name} demande l’enlèvement de {quantity} contenants le {requested_pickup_date} ({request_number}).'],
        ];
    }

    /**
     * Texts of the customer portal (public page, served by GET /api/v1/public/rti-portal/dictionary).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function portal(): array
    {
        return [
            'RTI.PORTAL.TITLE' => ['Contenitori riutilizzabili presso di voi', 'Returnable containers at your premises', 'Mehrwegbehälter bei Ihnen', 'Contenants réutilisables chez vous'],
            'RTI.PORTAL.SUBTITLE' => ['Situazione aggiornata, giorni di franchigia e richiesta di ritiro dei vuoti.', 'Current situation, free days and pickup request for the empties.', 'Aktueller Stand, Freitage und Abholanfrage für Leergut.', 'Situation actuelle, jours de franchise et demande d’enlèvement des vides.'],
            'RTI.PORTAL.LOADING' => ['Caricamento…', 'Loading…', 'Wird geladen…', 'Chargement…'],
            'RTI.PORTAL.INVALID' => ['Il link non è valido.', 'The link is not valid.', 'Der Link ist nicht gültig.', 'Le lien n’est pas valide.'],
            'RTI.PORTAL.EXPIRED' => ['Il link è scaduto: chiedete un nuovo estratto al vostro fornitore.', 'The link has expired: ask your supplier for a new statement.', 'Der Link ist abgelaufen: bitten Sie Ihren Lieferanten um einen neuen Auszug.', 'Le lien a expiré : demandez un nouveau relevé à votre fournisseur.'],
            'RTI.PORTAL.AS_OF' => ['Situazione al', 'Situation as of', 'Stand per', 'Situation au'],
            'RTI.PORTAL.EMPTY' => ['Nessun contenitore in custodia.', 'No containers in custody.', 'Keine Behälter in Verwahrung.', 'Aucun contenant en garde.'],
            'RTI.PORTAL.SUMMARY' => ['Riepilogo', 'Summary', 'Übersicht', 'Récapitulatif'],
            'RTI.PORTAL.DETAIL' => ['Dettaglio', 'Detail', 'Detail', 'Détail'],
            'RTI.PORTAL.AGING' => ['Anzianità', 'Aging', 'Altersstruktur', 'Ancienneté'],
            'RTI.PORTAL.COL_TYPE' => ['Tipo', 'Type', 'Typ', 'Type'],
            'RTI.PORTAL.COL_SERIAL' => ['Matricola', 'Serial', 'Seriennummer', 'N° de série'],
            'RTI.PORTAL.COL_QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'RTI.PORTAL.COL_SINCE' => ['Dal', 'Since', 'Seit', 'Depuis'],
            'RTI.PORTAL.COL_FREE_UNTIL' => ['Franchigia fino al', 'Free until', 'Frei bis', 'Franchise jusqu’au'],
            'RTI.PORTAL.COL_DAYS_LEFT' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'RTI.PORTAL.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'RTI.PORTAL.COL_ACCRUED' => ['Sosta maturata', 'Accrued demurrage', 'Aufgelaufenes Standgeld', 'Surestarie accumulée'],
            'RTI.PORTAL.STATUS_WITHIN_FREE' => ['In franchigia', 'Within free days', 'In den Freitagen', 'En franchise'],
            'RTI.PORTAL.STATUS_OVERDUE' => ['Oltre franchigia', 'Overdue', 'Überfällig', 'Dépassé'],
            'RTI.PORTAL.REQUEST_TITLE' => ['Richiedi il ritiro dei vuoti sul prossimo giro', 'Request an empty pickup on the next truck route', 'Abholung des Leerguts auf der nächsten Tour anfordern', 'Demander l’enlèvement des vides sur la prochaine tournée'],
            'RTI.PORTAL.REQUEST_BUTTON' => ['Richiedi ritiro', 'Request pickup', 'Abholung anfordern', 'Demander l’enlèvement'],
            'RTI.PORTAL.FIELD_DATE' => ['Data desiderata', 'Preferred date', 'Wunschdatum', 'Date souhaitée'],
            'RTI.PORTAL.FIELD_WINDOW' => ['Fascia oraria', 'Time window', 'Zeitfenster', 'Plage horaire'],
            'RTI.PORTAL.FIELD_NOTES' => ['Note per l’autista', 'Notes for the driver', 'Hinweise für den Fahrer', 'Notes pour le chauffeur'],
            'RTI.PORTAL.FIELD_QUANTITY' => ['Quantità da ritirare', 'Quantity to collect', 'Abzuholende Menge', 'Quantité à enlever'],
            'RTI.PORTAL.FIELD_SERIALS' => ['Matricole da ritirare', 'Serial numbers to collect', 'Abzuholende Seriennummern', 'Numéros de série à enlever'],
            'RTI.PORTAL.SUBMIT' => ['Invia richiesta', 'Send request', 'Anfrage senden', 'Envoyer la demande'],
            'RTI.PORTAL.SUCCESS' => ['Richiesta inviata: la logistica la inserirà sul prossimo giro.', 'Request sent: logistics will put it on the next route.', 'Anfrage gesendet: die Logistik plant sie auf der nächsten Tour ein.', 'Demande envoyée : la logistique l’ajoutera à la prochaine tournée.'],
            'RTI.PORTAL.MY_REQUESTS' => ['Le vostre richieste di ritiro', 'Your pickup requests', 'Ihre Abholaufträge', 'Vos demandes d’enlèvement'],
            'RTI.PORTAL.REQUEST_STATUS_PENDING' => ['In attesa', 'Pending', 'Offen', 'En attente'],
            'RTI.PORTAL.REQUEST_STATUS_SCHEDULED_ON_ROUTE' => ['Pianificato sul giro', 'Scheduled on a route', 'Auf Tour eingeplant', 'Planifié sur une tournée'],
            'RTI.PORTAL.REQUEST_STATUS_COMPLETED' => ['Ritirato', 'Collected', 'Abgeholt', 'Enlevé'],
            'RTI.PORTAL.REQUEST_STATUS_CANCELLED' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
        ];
    }
}
