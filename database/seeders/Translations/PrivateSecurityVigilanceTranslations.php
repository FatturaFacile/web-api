<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the private security and vigilance vertical (Mod 282): navigation and page titles, the central operations room, the guard roster and
 * credential ledger, the shift planner, the NFC / GPS patrols, the alarm intervention reports, the contracts and the billing wizard, the labels of every
 * enumeration (PRIVATE_SECURITY.V.<enum>.<value>), the reasons of a compliance block (PRIVATE_SECURITY.VIOLATION.*) and the titles of the alerts raised by
 * the API (PRIVATE_SECURITY.ALERT.*).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (GPG, DM 269/2010, VSSU, CCL, SLA, NFC, GPS, QR, TSN) stay untranslated. Placeholders are written {name}.
 */
final class PrivateSecurityVigilanceTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::operations(),
            self::guards(),
            self::shifts(),
            self::patrols(),
            self::alarms(),
            self::contracts(),
            self::billing(),
            self::enumerations(),
            self::violations(),
            self::alerts(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.PRIVATE_SECURITY' => ['Vigilanza privata e sicurezza', 'Private security and vigilance', 'Privatsicherheit und Bewachung', 'Sécurité privée et surveillance'],
            'NAV.PRIVATE_SECURITY_OPERATIONS' => ['Centrale operativa', 'Operations room', 'Einsatzzentrale', 'Centrale opérationnelle'],
            'NAV.PRIVATE_SECURITY_GUARDS' => ['Guardie e scadenzario porto d\'armi', 'Guards and firearm expiry ledger', 'Wachleute und Waffenschein-Fristen', 'Gardes et échéancier du port d\'arme'],
            'NAV.PRIVATE_SECURITY_SHIFTS' => ['Pianificazione turni', 'Shift planning', 'Schichtplanung', 'Planification des postes'],
            'NAV.PRIVATE_SECURITY_PATROLS' => ['Ronde ispettive NFC/GPS', 'NFC/GPS patrol tours', 'NFC/GPS-Kontrollrunden', 'Rondes NFC/GPS'],
            'NAV.PRIVATE_SECURITY_ALARMS' => ['Verbali pronto intervento allarme', 'Alarm intervention reports', 'Alarm-Einsatzberichte', 'Rapports d\'intervention sur alarme'],
            'NAV.PRIVATE_SECURITY_CONTRACTS' => ['Contratti di vigilanza', 'Vigilance contracts', 'Bewachungsverträge', 'Contrats de surveillance'],
            'NAV.PRIVATE_SECURITY_BILLING' => ['Fatturazione canoni ed extra-franchigia', 'Fee and extra callout billing', 'Abrechnung Gebühren und Zusatzeinsätze', 'Facturation des redevances et interventions hors franchise'],
            'PAGE_TITLE.PRIVATE_SECURITY_OPERATIONS' => ['Centrale operativa: allarmi, turni e ronde in tempo reale', 'Operations room: alarms, shifts and patrols in real time', 'Einsatzzentrale: Alarme, Schichten und Runden in Echtzeit', 'Centrale opérationnelle : alarmes, postes et rondes en temps réel'],
            'PAGE_TITLE.PRIVATE_SECURITY_GUARDS' => ['Guardie giurate e scadenzario di decreti e porto d\'armi', 'Sworn guards and the decree and firearm licence expiry ledger', 'Vereidigte Wachleute und Fristen für Dekrete und Waffenscheine', 'Gardes assermentés et échéancier des décrets et ports d\'arme'],
            'PAGE_TITLE.PRIVATE_SECURITY_SHIFTS' => ['Pianificazione turni H24/365', 'H24/365 shift planning', 'Schichtplanung H24/365', 'Planification des postes H24/365'],
            'PAGE_TITLE.PRIVATE_SECURITY_PATROLS' => ['Ronde ispettive con checkpoint NFC e GPS', 'Patrol tours with NFC and GPS checkpoints', 'Kontrollrunden mit NFC- und GPS-Kontrollpunkten', 'Rondes avec points de contrôle NFC et GPS'],
            'PAGE_TITLE.PRIVATE_SECURITY_ALARMS' => ['Interventi su allarme e verbali digitali', 'Alarm interventions and digital reports', 'Alarmeinsätze und digitale Berichte', 'Interventions sur alarme et rapports numériques'],
            'PAGE_TITLE.PRIVATE_SECURITY_CONTRACTS' => ['Contratti di vigilanza e siti protetti', 'Vigilance contracts and protected sites', 'Bewachungsverträge und geschützte Standorte', 'Contrats de surveillance et sites protégés'],
            'PAGE_TITLE.PRIVATE_SECURITY_BILLING' => ['Fatturazione periodica dei contratti di vigilanza', 'Periodic billing of the vigilance contracts', 'Periodische Abrechnung der Bewachungsverträge', 'Facturation périodique des contrats de surveillance'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'PRIVATE_SECURITY.UI.action.acknowledge' => ['Prendi in carico', 'Acknowledge', 'Bestätigen', 'Prendre en charge'],
            'PRIVATE_SECURITY.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PRIVATE_SECURITY.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'PRIVATE_SECURITY.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'PRIVATE_SECURITY.UI.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'PRIVATE_SECURITY.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'PRIVATE_SECURITY.UI.confirm.delete' => ['Confermi l\'eliminazione?', 'Confirm the deletion?', 'Löschen bestätigen?', 'Confirmer la suppression ?'],
            'PRIVATE_SECURITY.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L\'opération a échoué. Réessayez.'],
            'PRIVATE_SECURITY.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'PRIVATE_SECURITY.UI.filter.search' => ['Cerca per nome o matricola', 'Search by name or badge', 'Nach Name oder Ausweis suchen', 'Rechercher par nom ou matricule'],
            'PRIVATE_SECURITY.UI.column.alarmType' => ['Tipo di allarme', 'Alarm type', 'Alarmtyp', 'Type d\'alarme'],
            'PRIVATE_SECURITY.UI.column.alert' => ['Allerta', 'Alert', 'Meldung', 'Alerte'],
            'PRIVATE_SECURITY.UI.column.availability' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'PRIVATE_SECURITY.UI.column.badge' => ['Matricola', 'Badge', 'Ausweisnummer', 'Matricule'],
            'PRIVATE_SECURITY.UI.column.compliance' => ['Conformità', 'Compliance', 'Konformität', 'Conformité'],
            'PRIVATE_SECURITY.UI.column.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'PRIVATE_SECURITY.UI.column.daysLeft' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'PRIVATE_SECURITY.UI.column.detail' => ['Dettaglio', 'Detail', 'Detail', 'Détail'],
            'PRIVATE_SECURITY.UI.column.document' => ['Documento', 'Document', 'Dokument', 'Document'],
            'PRIVATE_SECURITY.UI.column.expiry' => ['Scadenza', 'Expiry', 'Ablaufdatum', 'Échéance'],
            'PRIVATE_SECURITY.UI.column.from' => ['Dal', 'From', 'Von', 'Du'],
            'PRIVATE_SECURITY.UI.column.guard' => ['Guardia', 'Guard', 'Wachmann', 'Garde'],
            'PRIVATE_SECURITY.UI.column.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'PRIVATE_SECURITY.UI.column.patrol' => ['Ronda', 'Patrol', 'Runde', 'Ronde'],
            'PRIVATE_SECURITY.UI.column.profile' => ['Profilo normativo', 'Regulatory profile', 'Rechtsprofil', 'Profil réglementaire'],
            'PRIVATE_SECURITY.UI.column.qualification' => ['Qualifica', 'Qualification', 'Qualifikation', 'Qualification'],
            'PRIVATE_SECURITY.UI.column.raisedAt' => ['Segnalata il', 'Raised at', 'Gemeldet am', 'Signalée le'],
            'PRIVATE_SECURITY.UI.column.service' => ['Servizio', 'Service', 'Dienst', 'Service'],
            'PRIVATE_SECURITY.UI.column.severity' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'PRIVATE_SECURITY.UI.column.site' => ['Sito protetto', 'Protected site', 'Geschützter Standort', 'Site protégé'],
            'PRIVATE_SECURITY.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'PRIVATE_SECURITY.UI.column.until' => ['Al', 'Until', 'Bis', 'Au'],
            'PRIVATE_SECURITY.UI.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'PRIVATE_SECURITY.UI.field.address' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'PRIVATE_SECURITY.UI.field.city' => ['Città', 'City', 'Ort', 'Ville'],
            'PRIVATE_SECURITY.UI.field.fullName' => ['Nome e cognome', 'Full name', 'Vor- und Nachname', 'Nom et prénom'],
            'PRIVATE_SECURITY.UI.field.graceDays' => ['Giorni di tolleranza', 'Grace days', 'Toleranztage', 'Jours de tolérance'],
            'PRIVATE_SECURITY.UI.field.issueDate' => ['Data di rilascio', 'Issue date', 'Ausstellungsdatum', 'Date de délivrance'],
            'PRIVATE_SECURITY.UI.field.issuingAuthority' => ['Autorità emittente', 'Issuing authority', 'Ausstellende Behörde', 'Autorité émettrice'],
            'PRIVATE_SECURITY.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'PRIVATE_SECURITY.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'PRIVATE_SECURITY.UI.field.radioTerminal' => ['ID terminale radio', 'Radio terminal ID', 'Funkgerät-ID', 'ID du terminal radio'],
            'PRIVATE_SECURITY.UI.field.resolutionNotes' => ['Note di risoluzione', 'Resolution notes', 'Lösungsnotizen', 'Notes de résolution'],
            'PRIVATE_SECURITY.UI.field.tourCode' => ['Codice ronda', 'Tour code', 'Rundencode', 'Code de la ronde'],
            'PRIVATE_SECURITY.UI.field.vehicleCode' => ['Codice veicolo', 'Vehicle code', 'Fahrzeugcode', 'Code du véhicule'],
            'PRIVATE_SECURITY.UI.field.weaponCaliber' => ['Calibro arma', 'Weapon caliber', 'Waffenkaliber', 'Calibre de l\'arme'],
            'PRIVATE_SECURITY.UI.field.weaponSerial' => ['Matricola arma', 'Weapon serial number', 'Waffen-Seriennummer', 'Numéro de série de l\'arme'],
            'PRIVATE_SECURITY.UI.signature.canvas' => ['Area di firma del cliente', 'Customer signature area', 'Unterschriftsfeld des Kunden', 'Zone de signature du client'],
            'PRIVATE_SECURITY.UI.signature.clear' => ['Cancella', 'Clear', 'Löschen', 'Effacer'],
            'PRIVATE_SECURITY.UI.signature.confirm' => ['Conferma firma', 'Confirm signature', 'Unterschrift bestätigen', 'Confirmer la signature'],
            'PRIVATE_SECURITY.UI.violation.expiredOn' => ['scaduto il {date}, {days} giorni fa', 'expired on {date}, {days} days ago', 'abgelaufen am {date}, vor {days} Tagen', 'expiré le {date}, il y a {days} jours'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function operations(): array
    {
        return [
            'PRIVATE_SECURITY.UI.operations.subtitle' => ['Allarmi, turni attivi e ronde della sala operativa H24, aggiornati ogni 30 secondi.', 'Alarms, active shifts and patrols of the H24 operations room, refreshed every 30 seconds.', 'Alarme, aktive Schichten und Runden der H24-Einsatzzentrale, alle 30 Sekunden aktualisiert.', 'Alarmes, postes actifs et rondes de la salle opérationnelle H24, actualisés toutes les 30 secondes.'],
            'PRIVATE_SECURITY.UI.operations.alertFeed' => ['Allerte operative', 'Operational alerts', 'Betriebsmeldungen', 'Alertes opérationnelles'],
            'PRIVATE_SECURITY.UI.operations.activeShifts' => ['Turni in corso e avanzamento ronde', 'Active shifts and patrol progress', 'Laufende Schichten und Rundenfortschritt', 'Postes en cours et avancement des rondes'],
            'PRIVATE_SECURITY.UI.operations.manDown' => ['EMERGENZA UOMO A TERRA: {guard} presso {site}', 'MAN-DOWN EMERGENCY: {guard} at {site}', 'MAN-DOWN-NOTFALL: {guard} bei {site}', 'URGENCE HOMME À TERRE : {guard} sur {site}'],
            'PRIVATE_SECURITY.UI.operations.ackTitle' => ['Prendi in carico l\'allerta', 'Acknowledge the alert', 'Meldung bestätigen', 'Prendre l\'alerte en charge'],
            'PRIVATE_SECURITY.UI.operations.acknowledged' => ['L\'allerta è stata presa in carico.', 'The alert was acknowledged.', 'Die Meldung wurde bestätigt.', 'L\'alerte a été prise en charge.'],
            'PRIVATE_SECURITY.UI.operations.patrolProgress' => ['{scanned}/{total} checkpoint, {missed} mancati', '{scanned}/{total} checkpoints, {missed} missed', '{scanned}/{total} Kontrollpunkte, {missed} verpasst', '{scanned}/{total} points de contrôle, {missed} manqués'],
            'PRIVATE_SECURITY.UI.kpi.activeShifts' => ['Turni H24 attivi', 'Active H24 shifts', 'Aktive H24-Schichten', 'Postes H24 actifs'],
            'PRIVATE_SECURITY.UI.kpi.activePatrols' => ['Ronde notturne attive', 'Active night patrols', 'Aktive Nachtrunden', 'Rondes de nuit actives'],
            'PRIVATE_SECURITY.UI.kpi.openAlarms' => ['Interventi su allarme aperti', 'Open alarm dispatches', 'Offene Alarmeinsätze', 'Interventions sur alarme ouvertes'],
            'PRIVATE_SECURITY.UI.kpi.slaCompliance' => ['SLA rispettato (30 giorni)', 'SLA on time (30 days)', 'SLA eingehalten (30 Tage)', 'SLA respecté (30 jours)'],
            'PRIVATE_SECURITY.UI.kpi.credentials' => ['Credenziali in scadenza o scadute', 'Expiring or expired credentials', 'Ablaufende oder abgelaufene Nachweise', 'Titres expirant ou expirés'],
            'PRIVATE_SECURITY.UI.kpi.credentialsDetail' => ['{expiring} in scadenza, {expired} scadute', '{expiring} expiring, {expired} expired', '{expiring} laufen ab, {expired} abgelaufen', '{expiring} bientôt expirés, {expired} expirés'],
            'PRIVATE_SECURITY.UI.kpi.blockedGuards' => ['Guardie bloccate', 'Blocked guards', 'Gesperrte Wachleute', 'Gardes bloqués'],
            'PRIVATE_SECURITY.UI.kpi.unacknowledgedAlerts' => ['Allerte da prendere in carico', 'Unacknowledged alerts', 'Unbestätigte Meldungen', 'Alertes à prendre en charge'],
            'PRIVATE_SECURITY.UI.empty.alerts' => ['Nessuna allerta aperta.', 'No open alerts.', 'Keine offenen Meldungen.', 'Aucune alerte ouverte.'],
            'PRIVATE_SECURITY.UI.empty.activeShifts' => ['Nessun turno in corso.', 'No shift in progress.', 'Keine laufende Schicht.', 'Aucun poste en cours.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function guards(): array
    {
        return [
            'PRIVATE_SECURITY.UI.guards.subtitle' => ['Una guardia con un documento obbligatorio scaduto è bloccata e non può essere assegnata a nessun turno armato.', 'A guard with an expired mandatory document is blocked and cannot be assigned to any armed shift.', 'Ein Wachmann mit einem abgelaufenen Pflichtdokument ist gesperrt und kann keiner bewaffneten Schicht zugeteilt werden.', 'Un garde dont un document obligatoire a expiré est bloqué et ne peut être affecté à aucun poste armé.'],
            'PRIVATE_SECURITY.UI.guards.roster' => ['Elenco guardie', 'Roster', 'Wachpersonal', 'Effectif'],
            'PRIVATE_SECURITY.UI.guards.matrix' => ['Matrice delle scadenze', 'Expiry matrix', 'Fristenmatrix', 'Matrice des échéances'],
            'PRIVATE_SECURITY.UI.guards.newGuard' => ['Nuova guardia', 'New guard', 'Neuer Wachmann', 'Nouveau garde'],
            'PRIVATE_SECURITY.UI.guards.guardForm' => ['Scheda guardia', 'Guard record', 'Wachmann-Stammblatt', 'Fiche du garde'],
            'PRIVATE_SECURITY.UI.guards.documents' => ['Documenti', 'Documents', 'Dokumente', 'Documents'],
            'PRIVATE_SECURITY.UI.guards.saved' => ['La guardia è stata salvata.', 'The guard was saved.', 'Der Wachmann wurde gespeichert.', 'Le garde a été enregistré.'],
            'PRIVATE_SECURITY.UI.guards.blockedTitle' => ['BLOCCATA — credenziale scaduta o mancante', 'BLOCKED — expired or missing credential', 'GESPERRT — abgelaufener oder fehlender Nachweis', 'BLOQUÉ — titre expiré ou manquant'],
            'PRIVATE_SECURITY.UI.guards.blockedHelp' => ['Rinnova il documento per sbloccare la guardia: finché è scaduto il sistema rifiuta ogni assegnazione armata.', 'Renew the document to unblock the guard: while it is expired the system refuses every armed assignment.', 'Das Dokument erneuern, um den Wachmann freizugeben: solange es abgelaufen ist, lehnt das System jede bewaffnete Einteilung ab.', 'Renouvelez le document pour débloquer le garde : tant qu\'il est expiré, le système refuse toute affectation armée.'],
            'PRIVATE_SECURITY.UI.guards.addDocument' => ['Registra o rinnova un documento', 'Register or renew a document', 'Dokument erfassen oder erneuern', 'Enregistrer ou renouveler un document'],
            'PRIVATE_SECURITY.UI.guards.editDocument' => ['Modifica documento', 'Edit document', 'Dokument bearbeiten', 'Modifier le document'],
            'PRIVATE_SECURITY.UI.guards.documentSaved' => ['Il documento è stato salvato.', 'The document was saved.', 'Das Dokument wurde gespeichert.', 'Le document a été enregistré.'],
            'PRIVATE_SECURITY.UI.guards.documentRemoved' => ['Il documento è stato rimosso.', 'The document was removed.', 'Das Dokument wurde entfernt.', 'Le document a été supprimé.'],
            'PRIVATE_SECURITY.UI.guards.daysLeft' => ['{days} giorni', '{days} days', '{days} Tage', '{days} jours'],
            'PRIVATE_SECURITY.UI.empty.guards' => ['Nessuna guardia trovata.', 'No guard found.', 'Kein Wachmann gefunden.', 'Aucun garde trouvé.'],
            'PRIVATE_SECURITY.UI.empty.documents' => ['Nessun documento registrato.', 'No document registered.', 'Kein Dokument erfasst.', 'Aucun document enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function shifts(): array
    {
        return [
            'PRIVATE_SECURITY.UI.shifts.subtitle' => ['Turni per sito, guardia e tipo di servizio. L\'assegnazione di una guardia con credenziali scadute è bloccata.', 'Shifts by site, guard and service type. Assigning a guard with expired credentials is blocked.', 'Schichten nach Standort, Wachmann und Diensttyp. Die Einteilung eines Wachmanns mit abgelaufenen Nachweisen ist gesperrt.', 'Postes par site, garde et type de service. L\'affectation d\'un garde aux titres expirés est bloquée.'],
            'PRIVATE_SECURITY.UI.shifts.view' => ['Vista', 'View', 'Ansicht', 'Vue'],
            'PRIVATE_SECURITY.UI.shifts.timeline' => ['Timeline settimanale', 'Weekly timeline', 'Wochenverlauf', 'Chronologie hebdomadaire'],
            'PRIVATE_SECURITY.UI.shifts.table' => ['Tabella', 'Table', 'Tabelle', 'Tableau'],
            'PRIVATE_SECURITY.UI.shifts.newShift' => ['Nuovo turno', 'New shift', 'Neue Schicht', 'Nouveau poste'],
            'PRIVATE_SECURITY.UI.shifts.shiftForm' => ['Assegnazione turno', 'Shift assignment', 'Schichteinteilung', 'Affectation du poste'],
            'PRIVATE_SECURITY.UI.shifts.tour' => ['Ronda collegata', 'Linked patrol tour', 'Verknüpfte Runde', 'Ronde associée'],
            'PRIVATE_SECURITY.UI.shifts.requiresArmed' => ['Guardia armata richiesta', 'Armed guard required', 'Bewaffneter Wachmann erforderlich', 'Garde armé requis'],
            'PRIVATE_SECURITY.UI.shifts.armed' => ['Armato', 'Armed', 'Bewaffnet', 'Armé'],
            'PRIVATE_SECURITY.UI.shifts.eligible' => ['La guardia è idonea per questo turno.', 'The guard is eligible for this shift.', 'Der Wachmann ist für diese Schicht geeignet.', 'Le garde est apte pour ce poste.'],
            'PRIVATE_SECURITY.UI.shifts.notEligible' => ['Assegnazione bloccata: la guardia non è idonea.', 'Assignment blocked: the guard is not eligible.', 'Einteilung gesperrt: Der Wachmann ist nicht geeignet.', 'Affectation bloquée : le garde n\'est pas apte.'],
            'PRIVATE_SECURITY.UI.shifts.saved' => ['Il turno è stato salvato.', 'The shift was saved.', 'Die Schicht wurde gespeichert.', 'Le poste a été enregistré.'],
            'PRIVATE_SECURITY.UI.shifts.statusChanged' => ['Lo stato del turno è stato aggiornato.', 'The shift status was updated.', 'Der Schichtstatus wurde aktualisiert.', 'Le statut du poste a été mis à jour.'],
            'PRIVATE_SECURITY.UI.shifts.manDown' => ['Uomo a terra', 'Man down', 'Man-Down', 'Homme à terre'],
            'PRIVATE_SECURITY.UI.shifts.manDownConfirm' => ['Inviare l\'allarme uomo a terra alla centrale operativa?', 'Send the man-down alert to the operations room?', 'Man-Down-Alarm an die Einsatzzentrale senden?', 'Envoyer l\'alerte homme à terre à la centrale opérationnelle ?'],
            'PRIVATE_SECURITY.UI.shifts.manDownSent' => ['Allarme uomo a terra inviato.', 'Man-down alert sent.', 'Man-Down-Alarm gesendet.', 'Alerte homme à terre envoyée.'],
            'PRIVATE_SECURITY.UI.shifts.manDownAcknowledged' => ['L\'allarme uomo a terra è stato preso in carico.', 'The man-down alert was acknowledged.', 'Der Man-Down-Alarm wurde bestätigt.', 'L\'alerte homme à terre a été prise en charge.'],
            'PRIVATE_SECURITY.UI.shifts.to.confirmed' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'PRIVATE_SECURITY.UI.shifts.to.in_progress' => ['Inizia', 'Start', 'Starten', 'Démarrer'],
            'PRIVATE_SECURITY.UI.shifts.to.completed' => ['Termina', 'Complete', 'Beenden', 'Terminer'],
            'PRIVATE_SECURITY.UI.shifts.to.missed' => ['Segna come mancato', 'Mark as missed', 'Als verpasst markieren', 'Marquer comme manqué'],
            'PRIVATE_SECURITY.UI.shifts.to.cancelled' => ['Annulla turno', 'Cancel shift', 'Schicht stornieren', 'Annuler le poste'],
            'PRIVATE_SECURITY.UI.empty.shifts' => ['Nessun turno nella settimana.', 'No shift this week.', 'Keine Schicht in dieser Woche.', 'Aucun poste cette semaine.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function patrols(): array
    {
        return [
            'PRIVATE_SECURITY.UI.patrols.subtitle' => ['Ronde con checkpoint NFC ordinati, geofence GPS e finestra di tolleranza; ogni scansione è registrata in un log immutabile.', 'Tours with ordered NFC checkpoints, GPS geofence and a tolerance window; every scan goes to an immutable log.', 'Runden mit geordneten NFC-Kontrollpunkten, GPS-Geofence und Toleranzfenster; jeder Scan wird in einem unveränderlichen Protokoll erfasst.', 'Rondes avec points de contrôle NFC ordonnés, géorepérage GPS et fenêtre de tolérance ; chaque scan est consigné dans un journal immuable.'],
            'PRIVATE_SECURITY.UI.patrols.tours' => ['Ronde', 'Tours', 'Runden', 'Rondes'],
            'PRIVATE_SECURITY.UI.patrols.scanLog' => ['Registro scansioni', 'Scan log', 'Scan-Protokoll', 'Journal des scans'],
            'PRIVATE_SECURITY.UI.patrols.newTour' => ['Nuova ronda', 'New tour', 'Neue Runde', 'Nouvelle ronde'],
            'PRIVATE_SECURITY.UI.patrols.tourForm' => ['Ronda e checkpoint', 'Tour and checkpoints', 'Runde und Kontrollpunkte', 'Ronde et points de contrôle'],
            'PRIVATE_SECURITY.UI.patrols.startTime' => ['Ora di inizio', 'Start time', 'Startzeit', 'Heure de début'],
            'PRIVATE_SECURITY.UI.patrols.duration' => ['Durata prevista (minuti)', 'Expected duration (minutes)', 'Erwartete Dauer (Minuten)', 'Durée prévue (minutes)'],
            'PRIVATE_SECURITY.UI.patrols.recurrence' => ['Ricorrenza', 'Recurrence', 'Wiederholung', 'Récurrence'],
            'PRIVATE_SECURITY.UI.patrols.tolerance' => ['Tolleranza (minuti)', 'Tolerance (minutes)', 'Toleranz (Minuten)', 'Tolérance (minutes)'],
            'PRIVATE_SECURITY.UI.patrols.routeDescription' => ['Descrizione del percorso', 'Route description', 'Routenbeschreibung', 'Description du parcours'],
            'PRIVATE_SECURITY.UI.patrols.checkpoints' => ['Checkpoint', 'Checkpoints', 'Kontrollpunkte', 'Points de contrôle'],
            'PRIVATE_SECURITY.UI.patrols.checkpoint' => ['Checkpoint', 'Checkpoint', 'Kontrollpunkt', 'Point de contrôle'],
            'PRIVATE_SECURITY.UI.patrols.checkpointName' => ['Nome del checkpoint', 'Checkpoint name', 'Name des Kontrollpunkts', 'Nom du point de contrôle'],
            'PRIVATE_SECURITY.UI.patrols.nfcUid' => ['UID tag NFC', 'NFC tag UID', 'NFC-Tag-UID', 'UID du tag NFC'],
            'PRIVATE_SECURITY.UI.patrols.latitude' => ['Latitudine', 'Latitude', 'Breitengrad', 'Latitude'],
            'PRIVATE_SECURITY.UI.patrols.longitude' => ['Longitudine', 'Longitude', 'Längengrad', 'Longitude'],
            'PRIVATE_SECURITY.UI.patrols.radius' => ['Raggio geofence (m)', 'Geofence radius (m)', 'Geofence-Radius (m)', 'Rayon du géorepérage (m)'],
            'PRIVATE_SECURITY.UI.patrols.offset' => ['Scostamento atteso (min)', 'Expected offset (min)', 'Erwarteter Versatz (Min.)', 'Décalage attendu (min)'],
            'PRIVATE_SECURITY.UI.patrols.photo' => ['Foto', 'Photo', 'Foto', 'Photo'],
            'PRIVATE_SECURITY.UI.patrols.addCheckpoint' => ['Aggiungi checkpoint', 'Add checkpoint', 'Kontrollpunkt hinzufügen', 'Ajouter un point de contrôle'],
            'PRIVATE_SECURITY.UI.patrols.saved' => ['La ronda è stata salvata.', 'The tour was saved.', 'Die Runde wurde gespeichert.', 'La ronde a été enregistrée.'],
            'PRIVATE_SECURITY.UI.patrols.removed' => ['La ronda è stata rimossa.', 'The tour was removed.', 'Die Runde wurde entfernt.', 'La ronde a été supprimée.'],
            'PRIVATE_SECURITY.UI.patrols.scannedAt' => ['Scansione', 'Scanned at', 'Gescannt am', 'Scanné le'],
            'PRIVATE_SECURITY.UI.patrols.sequence' => ['Sequenza', 'Sequence', 'Reihenfolge', 'Séquence'],
            'PRIVATE_SECURITY.UI.patrols.timeWindow' => ['Finestra oraria', 'Time window', 'Zeitfenster', 'Fenêtre horaire'],
            'PRIVATE_SECURITY.UI.patrols.gpsDistance' => ['Distanza GPS', 'GPS distance', 'GPS-Abstand', 'Distance GPS'],
            'PRIVATE_SECURITY.UI.patrols.expectedAt' => ['Atteso alle', 'Expected at', 'Erwartet um', 'Attendu à'],
            'PRIVATE_SECURITY.UI.patrols.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'PRIVATE_SECURITY.UI.patrols.liveProgress' => ['Avanzamento in tempo reale', 'Live progress', 'Live-Fortschritt', 'Avancement en direct'],
            'PRIVATE_SECURITY.UI.patrols.chooseShift' => ['Scegli un turno con ronda', 'Choose a shift with a tour', 'Schicht mit Runde wählen', 'Choisir un poste avec ronde'],
            'PRIVATE_SECURITY.UI.patrols.runMissedCheck' => ['Verifica checkpoint mancati', 'Run missed checkpoint check', 'Verpasste Kontrollpunkte prüfen', 'Vérifier les points manqués'],
            'PRIVATE_SECURITY.UI.patrols.noMissed' => ['Nessun checkpoint mancato.', 'No missed checkpoint.', 'Kein verpasster Kontrollpunkt.', 'Aucun point de contrôle manqué.'],
            'PRIVATE_SECURITY.UI.patrols.missedFound' => ['Checkpoint mancati segnalati alla centrale operativa.', 'Missed checkpoints were reported to the operations room.', 'Verpasste Kontrollpunkte wurden der Einsatzzentrale gemeldet.', 'Les points de contrôle manqués ont été signalés à la centrale opérationnelle.'],
            'PRIVATE_SECURITY.UI.empty.tours' => ['Nessuna ronda definita.', 'No tour defined.', 'Keine Runde definiert.', 'Aucune ronde définie.'],
            'PRIVATE_SECURITY.UI.empty.scans' => ['Nessuna scansione.', 'No scan.', 'Kein Scan.', 'Aucun scan.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function alarms(): array
    {
        return [
            'PRIVATE_SECURITY.UI.alarms.subtitle' => ['Ricezione allarmi, invio della guardia, arrivo, chiusura e firma del cliente con misura automatica dello SLA.', 'Alarm reception, guard dispatch, arrival, closing and customer signature with automatic SLA measurement.', 'Alarmeingang, Entsendung, Ankunft, Abschluss und Kundenunterschrift mit automatischer SLA-Messung.', 'Réception de l\'alarme, envoi du garde, arrivée, clôture et signature du client avec mesure automatique du SLA.'],
            'PRIVATE_SECURITY.UI.alarms.newAlarm' => ['Nuovo allarme', 'New alarm', 'Neuer Alarm', 'Nouvelle alarme'],
            'PRIVATE_SECURITY.UI.alarms.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'PRIVATE_SECURITY.UI.alarms.closed' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clôturé'],
            'PRIVATE_SECURITY.UI.alarms.reportNumber' => ['N. verbale', 'Report no.', 'Bericht-Nr.', 'N° de rapport'],
            'PRIVATE_SECURITY.UI.alarms.receivedAt' => ['Allarme ricevuto', 'Alarm received', 'Alarm eingegangen', 'Alarme reçue'],
            'PRIVATE_SECURITY.UI.alarms.dispatchedAt' => ['Guardia inviata', 'Guard dispatched', 'Wachmann entsendet', 'Garde dépêché'],
            'PRIVATE_SECURITY.UI.alarms.arrivedAt' => ['Arrivo sul posto', 'Arrived on site', 'Ankunft vor Ort', 'Arrivée sur place'],
            'PRIVATE_SECURITY.UI.alarms.closedAt' => ['Intervento chiuso', 'Intervention closed', 'Einsatz abgeschlossen', 'Intervention clôturée'],
            'PRIVATE_SECURITY.UI.alarms.zone' => ['Zona di allarme', 'Alarm zone', 'Alarmzone', 'Zone d\'alarme'],
            'PRIVATE_SECURITY.UI.alarms.dispatchGuard' => ['Guardia da inviare', 'Guard to dispatch', 'Zu entsendender Wachmann', 'Garde à dépêcher'],
            'PRIVATE_SECURITY.UI.alarms.saved' => ['Il verbale è stato salvato.', 'The report was saved.', 'Der Bericht wurde gespeichert.', 'Le rapport a été enregistré.'],
            'PRIVATE_SECURITY.UI.alarms.report' => ['Verbale', 'Report', 'Bericht', 'Rapport'],
            'PRIVATE_SECURITY.UI.alarms.outcome' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'PRIVATE_SECURITY.UI.alarms.extraCallout' => ['Uscita extra-franchigia', 'Extra callout', 'Zusatzeinsatz', 'Intervention hors franchise'],
            'PRIVATE_SECURITY.UI.alarms.billed' => ['Fatturato', 'Billed', 'Abgerechnet', 'Facturé'],
            'PRIVATE_SECURITY.UI.alarms.sealed' => ['Firmato e sigillato', 'Signed and sealed', 'Unterschrieben und versiegelt', 'Signé et scellé'],
            'PRIVATE_SECURITY.UI.alarms.slaMet' => ['SLA rispettato ({minutes} min)', 'SLA met ({minutes} min)', 'SLA eingehalten ({minutes} Min.)', 'SLA respecté ({minutes} min)'],
            'PRIVATE_SECURITY.UI.alarms.slaBreached' => ['SLA superato ({minutes} min)', 'SLA breached ({minutes} min)', 'SLA verletzt ({minutes} Min.)', 'SLA dépassé ({minutes} min)'],
            'PRIVATE_SECURITY.UI.alarms.slaMetShort' => ['SLA rispettato', 'SLA met', 'SLA eingehalten', 'SLA respecté'],
            'PRIVATE_SECURITY.UI.alarms.slaBreachedShort' => ['SLA superato', 'SLA breached', 'SLA verletzt', 'SLA dépassé'],
            'PRIVATE_SECURITY.UI.alarms.dispatchReaction' => ['Reazione della centrale (m:ss)', 'Dispatch reaction (m:ss)', 'Reaktion der Zentrale (m:ss)', 'Réaction de la centrale (m:ss)'],
            'PRIVATE_SECURITY.UI.alarms.travel' => ['Tempo di percorrenza (m:ss)', 'Travel time (m:ss)', 'Anfahrtszeit (m:ss)', 'Temps de trajet (m:ss)'],
            'PRIVATE_SECURITY.UI.alarms.totalResponse' => ['Risposta totale (minuti)', 'Total response (minutes)', 'Gesamtreaktion (Minuten)', 'Réponse totale (minutes)'],
            'PRIVATE_SECURITY.UI.alarms.slaTarget' => ['Obiettivo SLA (minuti)', 'SLA target (minutes)', 'SLA-Ziel (Minuten)', 'Objectif SLA (minutes)'],
            'PRIVATE_SECURITY.UI.alarms.dispatchStep' => ['Invio della guardia', 'Guard dispatch', 'Entsendung des Wachmanns', 'Envoi du garde'],
            'PRIVATE_SECURITY.UI.alarms.dispatch' => ['Invia la guardia', 'Dispatch the guard', 'Wachmann entsenden', 'Dépêcher le garde'],
            'PRIVATE_SECURITY.UI.alarms.dispatched' => ['La guardia è stata inviata.', 'The guard was dispatched.', 'Der Wachmann wurde entsendet.', 'Le garde a été dépêché.'],
            'PRIVATE_SECURITY.UI.alarms.arrivalStep' => ['Arrivo sul posto', 'Arrival on site', 'Ankunft vor Ort', 'Arrivée sur place'],
            'PRIVATE_SECURITY.UI.alarms.markArrived' => ['Segna l\'arrivo', 'Mark as arrived', 'Ankunft erfassen', 'Marquer l\'arrivée'],
            'PRIVATE_SECURITY.UI.alarms.arrived' => ['L\'arrivo è stato registrato.', 'The arrival was recorded.', 'Die Ankunft wurde erfasst.', 'L\'arrivée a été enregistrée.'],
            'PRIVATE_SECURITY.UI.alarms.closeStep' => ['Chiusura dell\'intervento', 'Closing the intervention', 'Abschluss des Einsatzes', 'Clôture de l\'intervention'],
            'PRIVATE_SECURITY.UI.alarms.policeNotified' => ['Forze dell\'ordine avvisate', 'Police notified', 'Polizei benachrichtigt', 'Police avertie'],
            'PRIVATE_SECURITY.UI.alarms.policeCase' => ['Numero pratica forze dell\'ordine', 'Police case number', 'Polizei-Aktenzeichen', 'Numéro de dossier de police'],
            'PRIVATE_SECURITY.UI.alarms.findings' => ['Rilievi e azioni svolte', 'Findings and actions taken', 'Feststellungen und getroffene Massnahmen', 'Constatations et actions menées'],
            'PRIVATE_SECURITY.UI.alarms.photos' => ['Foto di evidenza', 'Photo evidence', 'Foto-Beweise', 'Photos de preuve'],
            'PRIVATE_SECURITY.UI.alarms.photoPath' => ['Percorso della foto', 'Photo path', 'Pfad des Fotos', 'Chemin de la photo'],
            'PRIVATE_SECURITY.UI.alarms.addPhoto' => ['Aggiungi foto', 'Add photo', 'Foto hinzufügen', 'Ajouter la photo'],
            'PRIVATE_SECURITY.UI.alarms.closeIntervention' => ['Chiudi l\'intervento', 'Close the intervention', 'Einsatz abschliessen', 'Clôturer l\'intervention'],
            'PRIVATE_SECURITY.UI.alarms.closedMessage' => ['L\'intervento è stato chiuso.', 'The intervention was closed.', 'Der Einsatz wurde abgeschlossen.', 'L\'intervention a été clôturée.'],
            'PRIVATE_SECURITY.UI.alarms.signatureStep' => ['Firma del cliente', 'Customer signature', 'Kundenunterschrift', 'Signature du client'],
            'PRIVATE_SECURITY.UI.alarms.signerName' => ['Nome del firmatario', 'Signer name', 'Name des Unterzeichners', 'Nom du signataire'],
            'PRIVATE_SECURITY.UI.alarms.signReport' => ['Firma e sigilla il verbale', 'Sign and seal the report', 'Bericht unterschreiben und versiegeln', 'Signer et sceller le rapport'],
            'PRIVATE_SECURITY.UI.alarms.signedMessage' => ['Il verbale è stato firmato dal cliente.', 'The report was signed by the customer.', 'Der Bericht wurde vom Kunden unterschrieben.', 'Le rapport a été signé par le client.'],
            'PRIVATE_SECURITY.UI.empty.alarms' => ['Nessun intervento su allarme.', 'No alarm intervention.', 'Kein Alarmeinsatz.', 'Aucune intervention sur alarme.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function contracts(): array
    {
        return [
            'PRIVATE_SECURITY.UI.contracts.subtitle' => ['Canone ricorrente, uscite incluse nella franchigia, prezzo delle uscite extra e SLA per ogni contratto di vigilanza.', 'Recurring fee, callouts included in the allowance, extra callout price and SLA of every vigilance contract.', 'Wiederkehrende Gebühr, inbegriffene Einsätze, Preis der Zusatzeinsätze und SLA jedes Bewachungsvertrags.', 'Redevance récurrente, interventions incluses dans la franchise, prix des interventions supplémentaires et SLA de chaque contrat de surveillance.'],
            'PRIVATE_SECURITY.UI.contracts.contracts' => ['Contratti', 'Contracts', 'Verträge', 'Contrats'],
            'PRIVATE_SECURITY.UI.contracts.sites' => ['Siti protetti', 'Protected sites', 'Geschützte Standorte', 'Sites protégés'],
            'PRIVATE_SECURITY.UI.contracts.newContract' => ['Nuovo contratto', 'New contract', 'Neuer Vertrag', 'Nouveau contrat'],
            'PRIVATE_SECURITY.UI.contracts.newSite' => ['Nuovo sito', 'New site', 'Neuer Standort', 'Nouveau site'],
            'PRIVATE_SECURITY.UI.contracts.contractForm' => ['Contratto di vigilanza', 'Vigilance contract', 'Bewachungsvertrag', 'Contrat de surveillance'],
            'PRIVATE_SECURITY.UI.contracts.siteForm' => ['Sito protetto', 'Protected site', 'Geschützter Standort', 'Site protégé'],
            'PRIVATE_SECURITY.UI.contracts.code' => ['Codice contratto', 'Contract code', 'Vertragscode', 'Code du contrat'],
            'PRIVATE_SECURITY.UI.contracts.siteCode' => ['Codice sito', 'Site code', 'Standortcode', 'Code du site'],
            'PRIVATE_SECURITY.UI.contracts.category' => ['Categoria di servizio', 'Service category', 'Dienstkategorie', 'Catégorie de service'],
            'PRIVATE_SECURITY.UI.contracts.startDate' => ['Data di inizio', 'Start date', 'Startdatum', 'Date de début'],
            'PRIVATE_SECURITY.UI.contracts.endDate' => ['Data di fine', 'End date', 'Enddatum', 'Date de fin'],
            'PRIVATE_SECURITY.UI.contracts.billingCycle' => ['Ciclo di fatturazione', 'Billing cycle', 'Abrechnungszyklus', 'Cycle de facturation'],
            'PRIVATE_SECURITY.UI.contracts.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'PRIVATE_SECURITY.UI.contracts.fee' => ['Canone ricorrente', 'Recurring fee', 'Wiederkehrende Gebühr', 'Redevance récurrente'],
            'PRIVATE_SECURITY.UI.contracts.vatRate' => ['Aliquota IVA (%)', 'VAT rate (%)', 'MWST-Satz (%)', 'Taux de TVA (%)'],
            'PRIVATE_SECURITY.UI.contracts.freeCallouts' => ['Uscite gratuite per periodo', 'Free callouts per period', 'Gratiseinsätze pro Periode', 'Interventions gratuites par période'],
            'PRIVATE_SECURITY.UI.contracts.extraPrice' => ['Prezzo uscita extra', 'Extra callout price', 'Preis Zusatzeinsatz', 'Prix de l\'intervention supplémentaire'],
            'PRIVATE_SECURITY.UI.contracts.falseAlarmSurcharge' => ['Supplemento falso allarme', 'False alarm surcharge', 'Fehlalarm-Zuschlag', 'Supplément fausse alarme'],
            'PRIVATE_SECURITY.UI.contracts.slaTarget' => ['Obiettivo SLA (minuti)', 'SLA target (minutes)', 'SLA-Ziel (Minuten)', 'Objectif SLA (minutes)'],
            'PRIVATE_SECURITY.UI.contracts.saved' => ['Il contratto è stato salvato.', 'The contract was saved.', 'Der Vertrag wurde gespeichert.', 'Le contrat a été enregistré.'],
            'PRIVATE_SECURITY.UI.contracts.removed' => ['Il contratto è stato rimosso.', 'The contract was removed.', 'Der Vertrag wurde entfernt.', 'Le contrat a été supprimé.'],
            'PRIVATE_SECURITY.UI.contracts.siteSaved' => ['Il sito è stato salvato.', 'The site was saved.', 'Der Standort wurde gespeichert.', 'Le site a été enregistré.'],
            'PRIVATE_SECURITY.UI.empty.contracts' => ['Nessun contratto.', 'No contract.', 'Kein Vertrag.', 'Aucun contrat.'],
            'PRIVATE_SECURITY.UI.empty.sites' => ['Nessun sito protetto.', 'No protected site.', 'Kein geschützter Standort.', 'Aucun site protégé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function billing(): array
    {
        return [
            'PRIVATE_SECURITY.UI.billing.subtitle' => ['Scegli il periodo, controlla canoni e uscite extra-franchigia e genera le fatture in un clic.', 'Choose the period, check the fees and the extra callouts and generate the invoices in one click.', 'Periode wählen, Gebühren und Zusatzeinsätze prüfen und die Rechnungen mit einem Klick erstellen.', 'Choisissez la période, contrôlez les redevances et les interventions hors franchise et générez les factures en un clic.'],
            'PRIVATE_SECURITY.UI.billing.stepPeriod' => ['Periodo', 'Period', 'Periode', 'Période'],
            'PRIVATE_SECURITY.UI.billing.stepPreview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'PRIVATE_SECURITY.UI.billing.stepInvoices' => ['Fatture', 'Invoices', 'Rechnungen', 'Factures'],
            'PRIVATE_SECURITY.UI.billing.period' => ['Mese di fatturazione', 'Billing month', 'Abrechnungsmonat', 'Mois de facturation'],
            'PRIVATE_SECURITY.UI.billing.contract' => ['Contratto', 'Contract', 'Vertrag', 'Contrat'],
            'PRIVATE_SECURITY.UI.billing.allContracts' => ['Tutti i contratti attivi', 'All active contracts', 'Alle aktiven Verträge', 'Tous les contrats actifs'],
            'PRIVATE_SECURITY.UI.billing.preview' => ['Anteprima fatturazione', 'Preview billing', 'Abrechnung in der Vorschau', 'Aperçu de la facturation'],
            'PRIVATE_SECURITY.UI.billing.recurringFee' => ['Canone', 'Recurring fee', 'Wiederkehrende Gebühr', 'Redevance'],
            'PRIVATE_SECURITY.UI.billing.callouts' => ['Uscite del periodo', 'Callouts of the period', 'Einsätze der Periode', 'Interventions de la période'],
            'PRIVATE_SECURITY.UI.billing.calloutsDetail' => ['{total} uscite, franchigia {free}', '{total} callouts, allowance {free}', '{total} Einsätze, Kontingent {free}', '{total} interventions, franchise {free}'],
            'PRIVATE_SECURITY.UI.billing.extraCallouts' => ['Uscite extra-franchigia', 'Extra callouts', 'Zusatzeinsätze', 'Interventions hors franchise'],
            'PRIVATE_SECURITY.UI.billing.surcharges' => ['{count} supplementi falso allarme', '{count} false alarm surcharges', '{count} Fehlalarm-Zuschläge', '{count} suppléments fausse alarme'],
            'PRIVATE_SECURITY.UI.billing.net' => ['Imponibile', 'Net', 'Netto', 'Net'],
            'PRIVATE_SECURITY.UI.billing.gross' => ['Totale', 'Gross', 'Brutto', 'Total TTC'],
            'PRIVATE_SECURITY.UI.billing.ready' => ['Pronto', 'Ready', 'Bereit', 'Prêt'],
            'PRIVATE_SECURITY.UI.billing.total' => ['Totale: {net} netto, {gross} lordo, {count} fatture', 'Total: {net} net, {gross} gross, {count} invoices', 'Total: {net} netto, {gross} brutto, {count} Rechnungen', 'Total : {net} net, {gross} TTC, {count} factures'],
            'PRIVATE_SECURITY.UI.billing.generate' => ['Genera le fatture', 'Generate invoices', 'Rechnungen erstellen', 'Générer les factures'],
            'PRIVATE_SECURITY.UI.billing.generated' => ['{count} fatture generate.', '{count} invoices generated.', '{count} Rechnungen erstellt.', '{count} factures générées.'],
            'PRIVATE_SECURITY.UI.billing.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'PRIVATE_SECURITY.UI.billing.skip.not_billing_month' => ['Non si fattura in questo mese', 'Not billed this month', 'Wird in diesem Monat nicht abgerechnet', 'Non facturé ce mois'],
            'PRIVATE_SECURITY.UI.billing.skip.contract_not_in_force' => ['Contratto non in vigore nel periodo', 'Contract not in force in the period', 'Vertrag in der Periode nicht in Kraft', 'Contrat non en vigueur sur la période'],
            'PRIVATE_SECURITY.UI.billing.skip.nothing_to_bill' => ['Niente da fatturare', 'Nothing to bill', 'Nichts abzurechnen', 'Rien à facturer'],
            'PRIVATE_SECURITY.UI.billing.skip.already_billed' => ['Già fatturato', 'Already billed', 'Bereits abgerechnet', 'Déjà facturé'],
            'PRIVATE_SECURITY.UI.billing.skip.skipped' => ['Saltato', 'Skipped', 'Übersprungen', 'Ignoré'],
            'PRIVATE_SECURITY.UI.billing.skip.invoiced' => ['Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'],
            'PRIVATE_SECURITY.UI.empty.billing' => ['Nessun contratto attivo da fatturare.', 'No active contract to bill.', 'Kein aktiver Vertrag zur Abrechnung.', 'Aucun contrat actif à facturer.'],
        ];
    }

    /**
     * Labels of the enumerations: PRIVATE_SECURITY.V.<enum>.<value>.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        $groups = [
            'qualification' => [
                'armed_gpg' => ['Guardia Particolare Giurata armata (GPG)', 'Armed sworn guard (GPG)', 'Bewaffneter vereidigter Wachmann (GPG)', 'Garde assermenté armé (GPG)'],
                'unarmed_security' => ['Sicurezza sussidiaria / portierato fiduciario', 'Unarmed security / fiduciary concierge', 'Unbewaffneter Sicherheitsdienst / Empfangsdienst', 'Sécurité non armée / conciergerie de confiance'],
                'patrol_driver' => ['Autista di pattuglia', 'Patrol driver', 'Streifenfahrer', 'Conducteur de patrouille'],
                'control_room_operator' => ['Operatore di centrale operativa', 'Control room operator', 'Einsatzzentralen-Operator', 'Opérateur de centrale opérationnelle'],
            ],
            'jurisdiction_profile' => [
                'IT_DM_269_2010' => ['Italia — DM 269/2010', 'Italy — DM 269/2010', 'Italien — DM 269/2010', 'Italie — DM 269/2010'],
                'CH_VSSU_CCL' => ['Svizzera — VSSU / CCL', 'Switzerland — VSSU / CLA', 'Schweiz — VSSU / GAV', 'Suisse — VSSU / CCT'],
            ],
            'availability_status' => [
                'available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
                'on_duty' => ['In servizio', 'On duty', 'Im Dienst', 'En service'],
                'off_duty' => ['Fuori servizio', 'Off duty', 'Dienstfrei', 'Hors service'],
                'on_leave' => ['In congedo', 'On leave', 'Im Urlaub', 'En congé'],
            ],
            'document_type' => [
                'prefectural_decree' => ['Decreto prefettizio di nomina a GPG / autorizzazione cantonale', 'Prefectural decree of GPG appointment / cantonal authorisation', 'Präfekturdekret zur GPG-Ernennung / kantonale Bewilligung', 'Décret préfectoral de nomination GPG / autorisation cantonale'],
                'firearm_carry_license' => ['Licenza di porto d\'armi', 'Firearm carry licence', 'Waffentragbewilligung', 'Permis de port d\'arme'],
                'medical_fitness_certificate' => ['Certificato di idoneità psicofisica', 'Medical fitness certificate', 'Ärztliches Eignungszeugnis', 'Certificat d\'aptitude médicale'],
                'shooting_range_qualification' => ['Idoneità al tiro a segno (TSN)', 'Shooting range qualification (TSN)', 'Schiessnachweis (TSN)', 'Qualification de tir (TSN)'],
                'criminal_record_clearance' => ['Certificato del casellario giudiziale', 'Criminal record clearance', 'Strafregisterauszug', 'Extrait du casier judiciaire'],
                'vssu_training_certificate' => ['Attestato di formazione VSSU', 'VSSU training certificate', 'VSSU-Ausbildungsnachweis', 'Attestation de formation VSSU'],
            ],
            'verification_status' => [
                'valid' => ['Valido', 'Valid', 'Gültig', 'Valide'],
                'expiring_soon' => ['In scadenza', 'Expiring soon', 'Läuft bald ab', 'Bientôt expiré'],
                'expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
                'suspended' => ['Sospeso', 'Suspended', 'Suspendiert', 'Suspendu'],
                'revoked' => ['Revocato', 'Revoked', 'Widerrufen', 'Révoqué'],
            ],
            'service_type' => [
                'fixed_guarding' => ['Piantonamento fisso', 'Fixed guarding', 'Stationäre Bewachung', 'Gardiennage fixe'],
                'mobile_patrol' => ['Pattuglia stradale / radiomobile', 'Mobile patrol', 'Mobile Streife', 'Patrouille mobile'],
                'unarmed_concierge' => ['Portierato fiduciario / custodia', 'Fiduciary concierge / custody', 'Empfangs- und Verwahrungsdienst', 'Conciergerie de confiance / garde'],
                'control_room_watch' => ['Centrale operativa / televigilanza', 'Control room / remote monitoring', 'Einsatzzentrale / Fernüberwachung', 'Centrale opérationnelle / télésurveillance'],
                'alarm_standby' => ['Pronto intervento su allarme', 'Alarm response standby', 'Alarmbereitschaft', 'Intervention sur alarme'],
            ],
            'shift_status' => [
                'planned' => ['Pianificato', 'Planned', 'Geplant', 'Planifié'],
                'confirmed' => ['Confermato', 'Confirmed', 'Bestätigt', 'Confirmé'],
                'in_progress' => ['In corso', 'In progress', 'Laufend', 'En cours'],
                'completed' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
                'missed' => ['Mancato', 'Missed', 'Verpasst', 'Manqué'],
                'cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            ],
            'scan_status' => [
                'on_time' => ['Nei tempi', 'On time', 'Pünktlich', 'À l\'heure'],
                'early' => ['In anticipo', 'Early', 'Zu früh', 'En avance'],
                'late' => ['In ritardo', 'Late', 'Zu spät', 'En retard'],
                'out_of_sequence' => ['Fuori sequenza', 'Out of sequence', 'Falsche Reihenfolge', 'Hors séquence'],
                'geofence_mismatch' => ['Fuori geofence', 'Geofence mismatch', 'Ausserhalb Geofence', 'Hors géorepérage'],
                'missed' => ['Mancato', 'Missed', 'Verpasst', 'Manqué'],
            ],
            'patrol_recurrence' => [
                'daily' => ['Giornaliera', 'Daily', 'Täglich', 'Quotidienne'],
                'weekdays' => ['Giorni feriali', 'Weekdays', 'Werktags', 'Jours ouvrés'],
                'weekends' => ['Fine settimana', 'Weekends', 'Wochenende', 'Week-end'],
                'weekly' => ['Settimanale', 'Weekly', 'Wöchentlich', 'Hebdomadaire'],
                'on_demand' => ['Su richiesta', 'On demand', 'Auf Abruf', 'Sur demande'],
            ],
            'alarm_type' => [
                'intrusion' => ['Intrusione', 'Intrusion', 'Einbruch', 'Intrusion'],
                'panic_hold_up' => ['Panico / rapina', 'Panic / hold-up', 'Panik / Überfall', 'Panique / hold-up'],
                'fire_smoke' => ['Incendio / fumo', 'Fire / smoke', 'Feuer / Rauch', 'Incendie / fumée'],
                'technical_fault' => ['Guasto tecnico', 'Technical fault', 'Technische Störung', 'Défaut technique'],
                'man_down' => ['Uomo a terra', 'Man down', 'Man-Down', 'Homme à terre'],
                'tamper' => ['Manomissione', 'Tamper', 'Sabotage', 'Sabotage'],
            ],
            'alarm_outcome' => [
                'false_alarm_user' => ['Falso allarme (utente)', 'False alarm (user)', 'Fehlalarm (Benutzer)', 'Fausse alarme (utilisateur)'],
                'false_alarm_technical' => ['Falso allarme (tecnico)', 'False alarm (technical)', 'Fehlalarm (technisch)', 'Fausse alarme (technique)'],
                'verified_break_in' => ['Effrazione verificata', 'Verified break-in', 'Bestätigter Einbruch', 'Effraction vérifiée'],
                'attempted_intrusion' => ['Tentata intrusione', 'Attempted intrusion', 'Einbruchsversuch', 'Tentative d\'intrusion'],
                'door_window_left_open' => ['Porta / finestra lasciata aperta', 'Door / window left open', 'Tür / Fenster offen gelassen', 'Porte / fenêtre laissée ouverte'],
                'police_handed_over' => ['Consegnato alle forze dell\'ordine', 'Handed over to the police', 'An die Polizei übergeben', 'Remis à la police'],
                'other' => ['Altro', 'Other', 'Anderes', 'Autre'],
            ],
            'service_category' => [
                'tele_alarm_monitoring' => ['Teleallarme / televigilanza', 'Tele-alarm monitoring', 'Alarmaufschaltung / Fernüberwachung', 'Télésurveillance'],
                'night_patrol_rounds' => ['Ronde notturne', 'Night patrol rounds', 'Nachtrunden', 'Rondes de nuit'],
                'fixed_guarding' => ['Piantonamento fisso', 'Fixed guarding', 'Stationäre Bewachung', 'Gardiennage fixe'],
                'keyholding_rapid_response' => ['Custodia chiavi e pronto intervento', 'Keyholding and rapid response', 'Schlüsselverwahrung und Soforteinsatz', 'Garde des clés et intervention rapide'],
                'hybrid_package' => ['Pacchetto ibrido', 'Hybrid package', 'Hybridpaket', 'Forfait hybride'],
            ],
            'billing_cycle' => [
                'monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
                'quarterly' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestriel'],
                'annual' => ['Annuale', 'Annual', 'Jährlich', 'Annuel'],
            ],
            'contract_status' => [
                'draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'suspended' => ['Sospeso', 'Suspended', 'Suspendiert', 'Suspendu'],
                'expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
                'terminated' => ['Risolto', 'Terminated', 'Beendet', 'Résilié'],
            ],
            'alert_type' => [
                'man_down_emergency' => ['Emergenza uomo a terra', 'Man-down emergency', 'Man-Down-Notfall', 'Urgence homme à terre'],
                'missed_patrol_checkpoint' => ['Checkpoint di ronda mancato', 'Missed patrol checkpoint', 'Verpasster Kontrollpunkt', 'Point de contrôle manqué'],
                'out_of_sequence_scan' => ['Scansione fuori sequenza', 'Out of sequence scan', 'Scan in falscher Reihenfolge', 'Scan hors séquence'],
                'alarm_sla_breach' => ['SLA allarme superato', 'Alarm SLA breach', 'Alarm-SLA verletzt', 'SLA d\'alarme dépassé'],
                'expired_guard_credential_attempt' => ['Assegnazione con credenziale scaduta', 'Assignment with expired credential', 'Einteilung mit abgelaufenem Nachweis', 'Affectation avec titre expiré'],
                'credential_expiring' => ['Credenziale in scadenza', 'Credential expiring', 'Nachweis läuft ab', 'Titre bientôt expiré'],
            ],
            'alert_severity' => [
                'critical' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
                'high' => ['Alto', 'High', 'Hoch', 'Élevé'],
                'medium' => ['Medio', 'Medium', 'Mittel', 'Moyen'],
            ],
            'compliance_level' => [
                'compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
                'expiring_soon' => ['In scadenza', 'Expiring soon', 'Läuft bald ab', 'Bientôt expiré'],
                'blocked' => ['BLOCCATA — credenziale scaduta', 'BLOCKED — expired credential', 'GESPERRT — abgelaufener Nachweis', 'BLOQUÉ — titre expiré'],
            ],
        ];

        $entries = [];

        foreach ($groups as $group => $values) {
            foreach ($values as $value => $texts) {
                $entries["PRIVATE_SECURITY.V.{$group}.{$value}"] = $texts;
            }
        }

        return $entries;
    }

    /**
     * Reasons of a compliance block, as listed by the API in `violations`.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function violations(): array
    {
        return [
            'PRIVATE_SECURITY.VIOLATION.guard_inactive' => ['La guardia non è attiva', 'The guard is not active', 'Der Wachmann ist nicht aktiv', 'Le garde n\'est pas actif'],
            'PRIVATE_SECURITY.VIOLATION.not_armed_qualified' => ['La guardia non ha la qualifica di GPG armata', 'The guard has no armed GPG qualification', 'Der Wachmann hat keine Qualifikation als bewaffneter GPG', 'Le garde n\'a pas la qualification de GPG armé'],
            'PRIVATE_SECURITY.VIOLATION.document_missing' => ['Documento mancante', 'Missing document', 'Fehlendes Dokument', 'Document manquant'],
            'PRIVATE_SECURITY.VIOLATION.document_expired' => ['Documento scaduto', 'Expired document', 'Abgelaufenes Dokument', 'Document expiré'],
            'PRIVATE_SECURITY.VIOLATION.document_suspended' => ['Documento sospeso', 'Suspended document', 'Suspendiertes Dokument', 'Document suspendu'],
            'PRIVATE_SECURITY.VIOLATION.document_revoked' => ['Documento revocato', 'Revoked document', 'Widerrufenes Dokument', 'Document révoqué'],
        ];
    }

    /**
     * Titles of the alerts raised by the API (the `title_key` of an alert).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function alerts(): array
    {
        return [
            'PRIVATE_SECURITY.ALERT.MAN_DOWN_EMERGENCY' => ['Emergenza uomo a terra', 'Man-down emergency', 'Man-Down-Notfall', 'Urgence homme à terre'],
            'PRIVATE_SECURITY.ALERT.MISSED_PATROL_CHECKPOINT' => ['Checkpoint di ronda mancato', 'Missed patrol checkpoint', 'Verpasster Kontrollpunkt der Runde', 'Point de contrôle de ronde manqué'],
            'PRIVATE_SECURITY.ALERT.OUT_OF_SEQUENCE_SCAN' => ['Scansione fuori sequenza', 'Out of sequence scan', 'Scan in falscher Reihenfolge', 'Scan hors séquence'],
            'PRIVATE_SECURITY.ALERT.ALARM_SLA_BREACH' => ['SLA di intervento superato', 'Intervention SLA breached', 'Einsatz-SLA verletzt', 'SLA d\'intervention dépassé'],
            'PRIVATE_SECURITY.ALERT.EXPIRED_GUARD_CREDENTIAL_ATTEMPT' => ['Tentata assegnazione con credenziale scaduta', 'Assignment attempt with an expired credential', 'Einteilungsversuch mit abgelaufenem Nachweis', 'Tentative d\'affectation avec un titre expiré'],
            'PRIVATE_SECURITY.ALERT.CREDENTIAL_EXPIRING' => ['Credenziale della guardia in scadenza', 'Guard credential expiring', 'Nachweis des Wachmanns läuft ab', 'Titre du garde bientôt expiré'],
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
