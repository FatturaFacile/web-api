<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the project timesheets, timer, approval inbox and expense reports (Mod 080). Each entry is [it, en, de, fr];
 * the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Placeholders are written {name}.
 */
final class ProjectTimesheetsFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            // Menu and page titles.
            'PROJECT_TIMESHEETS.NAV_GROUP' => ['Ore e note spese', 'Time and expenses', 'Zeit und Spesen', 'Temps et notes de frais'],
            'PROJECT_TIMESHEETS.NAV_TIMESHEETS' => ['Fogli ore', 'Timesheets', 'Stundenzettel', 'Feuilles de temps'],
            'PROJECT_TIMESHEETS.NAV_EXPENSES' => ['Note spese di progetto', 'Project expenses', 'Projektspesen', 'Notes de frais de projet'],
            'PROJECT_TIMESHEETS.NAV_APPROVALS' => ['Approvazioni ore', 'Time approvals', 'Zeitfreigaben', 'Approbations des temps'],
            'PROJECT_TIMESHEETS.TITLE' => ['Foglio ore settimanale', 'Weekly timesheet', 'Wöchentlicher Stundenzettel', 'Feuille de temps hebdomadaire'],
            'PROJECT_TIMESHEETS.SUBTITLE' => ['Registra le ore per commessa, WBS e attività, fatturabili o no', 'Log hours by project, WBS node and activity, billable or not', 'Stunden nach Projekt, PSP-Element und Tätigkeit erfassen, verrechenbar oder nicht', 'Saisissez les heures par projet, nœud WBS et activité, facturables ou non'],
            'PROJECT_TIMESHEETS.APPROVALS_LINK' => ['Approvazioni', 'Approvals', 'Freigaben', 'Approbations'],
            'PROJECT_TIMESHEETS.EXPENSES_LINK' => ['Note spese', 'Expense reports', 'Spesenabrechnungen', 'Notes de frais'],

            // Toolbar and statuses.
            'PROJECT_TIMESHEETS.TOOLBAR' => ['Strumenti del foglio ore', 'Timesheet tools', 'Stundenzettel-Werkzeuge', 'Outils de la feuille de temps'],
            'PROJECT_TIMESHEETS.PREVIOUS_WEEK' => ['‹ Settimana precedente', '‹ Previous week', '‹ Vorherige Woche', '‹ Semaine précédente'],
            'PROJECT_TIMESHEETS.CURRENT_WEEK' => ['Settimana corrente', 'Current week', 'Aktuelle Woche', 'Semaine en cours'],
            'PROJECT_TIMESHEETS.NEXT_WEEK' => ['Settimana successiva ›', 'Next week ›', 'Nächste Woche ›', 'Semaine suivante ›'],
            'PROJECT_TIMESHEETS.PICK_WEEK' => ['Scegli la settimana', 'Pick a week', 'Woche wählen', 'Choisir la semaine'],
            'PROJECT_TIMESHEETS.STATUS_DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'PROJECT_TIMESHEETS.STATUS_SUBMITTED' => ['Inviato', 'Submitted', 'Eingereicht', 'Soumis'],
            'PROJECT_TIMESHEETS.STATUS_APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'PROJECT_TIMESHEETS.STATUS_REJECTED' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'PROJECT_TIMESHEETS.STATUS_LOCKED' => ['Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'],
            'PROJECT_TIMESHEETS.COPY_INCLUDE_HOURS' => ['Copia anche le ore', 'Copy the hours too', 'Stunden mitkopieren', 'Copier aussi les heures'],
            'PROJECT_TIMESHEETS.COPY_PREVIOUS_WEEK' => ['Copia settimana precedente', 'Copy previous week', 'Vorwoche kopieren', 'Copier la semaine précédente'],
            'PROJECT_TIMESHEETS.COPIED' => ['Settimana precedente copiata', 'Previous week copied', 'Vorwoche kopiert', 'Semaine précédente copiée'],
            'PROJECT_TIMESHEETS.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'PROJECT_TIMESHEETS.SAVED' => ['Salvato', 'Saved', 'Gespeichert', 'Enregistré'],
            'PROJECT_TIMESHEETS.SUBMIT_WEEK' => ['Invia la settimana per approvazione', 'Submit week for approval', 'Woche zur Freigabe einreichen', 'Soumettre la semaine pour approbation'],
            'PROJECT_TIMESHEETS.SUBMITTED' => ['Settimana inviata per approvazione', 'Week submitted for approval', 'Woche zur Freigabe eingereicht', 'Semaine soumise pour approbation'],
            'PROJECT_TIMESHEETS.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PROJECT_TIMESHEETS.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'PROJECT_TIMESHEETS.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'PROJECT_TIMESHEETS.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'PROJECT_TIMESHEETS.OPEN' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'PROJECT_TIMESHEETS.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'PROJECT_TIMESHEETS.ERROR_GENERIC' => ['Operazione non riuscita, riprova', 'The operation failed, please try again', 'Der Vorgang ist fehlgeschlagen, bitte erneut versuchen', 'L’opération a échoué, veuillez réessayer'],
            'PROJECT_TIMESHEETS.REJECTED_BANNER' => ['Foglio ore respinto', 'Timesheet rejected', 'Stundenzettel abgelehnt', 'Feuille de temps rejetée'],

            // Grid.
            'PROJECT_TIMESHEETS.GRID_LABEL' => ['Griglia ore della settimana {week}', 'Hours grid of week {week}', 'Stundenraster der Woche {week}', 'Grille des heures de la semaine {week}'],
            'PROJECT_TIMESHEETS.COL_ACTIVITY' => ['Commessa / WBS / attività', 'Project / WBS / activity', 'Projekt / PSP / Tätigkeit', 'Projet / WBS / activité'],
            'PROJECT_TIMESHEETS.COL_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'PROJECT_TIMESHEETS.CELL_HINT' => ['Ore: 1.5, 1:30 o 90m', 'Hours: 1.5, 1:30 or 90m', 'Stunden: 1.5, 1:30 oder 90m', 'Heures : 1.5, 1:30 ou 90m'],
            'PROJECT_TIMESHEETS.CELL_LABEL' => ['Ore su {project} del {date}', 'Hours on {project} on {date}', 'Stunden auf {project} am {date}', 'Heures sur {project} le {date}'],
            'PROJECT_TIMESHEETS.INVALID_CELLS' => ['Alcune celle non contengono una durata valida (es. 1.5, 1:30, 90m)', 'Some cells do not hold a valid duration (e.g. 1.5, 1:30, 90m)', 'Einige Zellen enthalten keine gültige Dauer (z. B. 1.5, 1:30, 90m)', 'Certaines cellules ne contiennent pas une durée valide (p. ex. 1.5, 1:30, 90m)'],
            'PROJECT_TIMESHEETS.NOTHING_TO_SUBMIT' => ['Registra almeno un’ora prima di inviare la settimana', 'Log at least one hour before submitting the week', 'Erfassen Sie mindestens eine Stunde, bevor Sie die Woche einreichen', 'Saisissez au moins une heure avant de soumettre la semaine'],
            'PROJECT_TIMESHEETS.EMPTY' => ['Nessuna riga: aggiungi una commessa per iniziare', 'No rows yet: add a project to start', 'Noch keine Zeilen: Projekt hinzufügen, um zu beginnen', 'Aucune ligne : ajoutez un projet pour commencer'],
            'PROJECT_TIMESHEETS.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'PROJECT_TIMESHEETS.REMOVE_ROW' => ['Rimuovi riga', 'Remove row', 'Zeile entfernen', 'Supprimer la ligne'],
            'PROJECT_TIMESHEETS.ROW_EXISTS' => ['La riga è già presente nella griglia', 'The row is already in the grid', 'Die Zeile ist bereits im Raster', 'La ligne est déjà dans la grille'],
            'PROJECT_TIMESHEETS.BILLABLE' => ['Fatturabile', 'Billable', 'Verrechenbar', 'Facturable'],
            'PROJECT_TIMESHEETS.NON_BILLABLE' => ['Non fatturabile', 'Non-billable', 'Nicht verrechenbar', 'Non facturable'],
            'PROJECT_TIMESHEETS.BILLABLE_TOGGLE' => ['Ore fatturabili al cliente', 'Hours billable to the client', 'Dem Kunden verrechenbare Stunden', 'Heures facturables au client'],

            // Footer, utilization and attendance reconciliation (Mod 072).
            'PROJECT_TIMESHEETS.FOOT_LOGGED' => ['Ore registrate', 'Logged hours', 'Erfasste Stunden', 'Heures saisies'],
            'PROJECT_TIMESHEETS.FOOT_BILLABLE' => ['Ore fatturabili', 'Billable hours', 'Verrechenbare Stunden', 'Heures facturables'],
            'PROJECT_TIMESHEETS.FOOT_NON_BILLABLE' => ['Ore non fatturabili', 'Non-billable hours', 'Nicht verrechenbare Stunden', 'Heures non facturables'],
            'PROJECT_TIMESHEETS.FOOT_UTILIZATION' => ['Utilizzo', 'Utilization', 'Auslastung', 'Taux d’utilisation'],
            'PROJECT_TIMESHEETS.FOOT_ATTENDANCE' => ['Presenza timbrata', 'Clocked attendance', 'Gestempelte Anwesenheit', 'Présence pointée'],
            'PROJECT_TIMESHEETS.RECON_MATCHED' => ['Quadra', 'Matched', 'Stimmt', 'Concordant'],
            'PROJECT_TIMESHEETS.RECON_UNDERLOGGED' => ['Ore di commessa inferiori alla presenza', 'Project hours below the clocked attendance', 'Projektstunden unter der Anwesenheit', 'Heures de projet inférieures à la présence'],
            'PROJECT_TIMESHEETS.RECON_OVERLOGGED' => ['Ore di commessa superiori alla presenza', 'Project hours above the clocked attendance', 'Projektstunden über der Anwesenheit', 'Heures de projet supérieures à la présence'],
            'PROJECT_TIMESHEETS.RECON_MISSINGATTENDANCE' => ['Nessuna timbratura per le ore registrate', 'No clock-in for the logged hours', 'Keine Stempelung für die erfassten Stunden', 'Aucun pointage pour les heures saisies'],
            'PROJECT_TIMESHEETS.RECON_UNKNOWN' => ['Non verificato', 'Not checked', 'Nicht geprüft', 'Non vérifié'],
            'PROJECT_TIMESHEETS.DISCREPANCY_BANNER' => ['Le ore di commessa non quadrano con le timbrature di presenza (scarto settimanale {delta} h)', 'The project hours do not match the clocked attendance (weekly delta {delta} h)', 'Die Projektstunden stimmen nicht mit der Anwesenheit überein (Wochendifferenz {delta} Std.)', 'Les heures de projet ne correspondent pas à la présence pointée (écart hebdomadaire {delta} h)'],
            'PROJECT_TIMESHEETS.DISCREPANCY_TITLE' => ['Scarto rispetto alla presenza', 'Difference from attendance', 'Abweichung von der Anwesenheit', 'Écart par rapport à la présence'],
            'PROJECT_TIMESHEETS.DISCREPANCY_TEXT' => ['Le ore registrate non coincidono con le timbrature (scarto {delta} h). Vuoi inviare comunque la settimana? HR sarà avvisata.', 'The logged hours differ from the clock-ins (delta {delta} h). Submit the week anyway? HR will be notified.', 'Die erfassten Stunden weichen von den Stempelungen ab (Differenz {delta} Std.). Woche trotzdem einreichen? HR wird informiert.', 'Les heures saisies diffèrent des pointages (écart {delta} h). Soumettre quand même la semaine ? Les RH seront averties.'],
            'PROJECT_TIMESHEETS.DISCREPANCY_NOTE' => ['Motivo dello scarto (facoltativo)', 'Reason for the difference (optional)', 'Grund der Abweichung (optional)', 'Motif de l’écart (facultatif)'],
            'PROJECT_TIMESHEETS.DISCREPANCY_CONFIRM' => ['Invia comunque', 'Submit anyway', 'Trotzdem einreichen', 'Soumettre quand même'],

            // Add row form and common labels.
            'PROJECT_TIMESHEETS.ADD_ROW' => ['Aggiungi riga', 'Add a row', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'PROJECT_TIMESHEETS.ADD_ROW_ACTION' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'PROJECT_TIMESHEETS.PROJECT' => ['Commessa', 'Project', 'Projekt', 'Projet'],
            'PROJECT_TIMESHEETS.WBS' => ['Nodo WBS', 'WBS node', 'PSP-Element', 'Nœud WBS'],
            'PROJECT_TIMESHEETS.TICKET' => ['Ticket', 'Ticket', 'Ticket', 'Ticket'],
            'PROJECT_TIMESHEETS.ACTIVITY' => ['Tipo di attività', 'Activity type', 'Tätigkeitsart', 'Type d’activité'],
            'PROJECT_TIMESHEETS.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'PROJECT_TIMESHEETS.DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'PROJECT_TIMESHEETS.HOURS' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'PROJECT_TIMESHEETS.EMPLOYEE' => ['Collaboratore', 'Employee', 'Mitarbeiter', 'Collaborateur'],
            'PROJECT_TIMESHEETS.WEEK' => ['Settimana', 'Week', 'Woche', 'Semaine'],
            'PROJECT_TIMESHEETS.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],

            // Timer widget.
            'PROJECT_TIMESHEETS.TIMER_REGION' => ['Timer di commessa', 'Project timer', 'Projekt-Timer', 'Minuteur de projet'],
            'PROJECT_TIMESHEETS.TIMER_ELAPSED' => ['Tempo trascorso {time}', 'Elapsed time {time}', 'Verstrichene Zeit {time}', 'Temps écoulé {time}'],
            'PROJECT_TIMESHEETS.TIMER_START' => ['Avvia timer', 'Start timer', 'Timer starten', 'Démarrer le minuteur'],
            'PROJECT_TIMESHEETS.TIMER_STARTED' => ['Timer avviato', 'Timer started', 'Timer gestartet', 'Minuteur démarré'],
            'PROJECT_TIMESHEETS.TIMER_PAUSE' => ['Pausa', 'Pause', 'Pause', 'Pause'],
            'PROJECT_TIMESHEETS.TIMER_RESUME' => ['Riprendi', 'Resume', 'Fortsetzen', 'Reprendre'],
            'PROJECT_TIMESHEETS.TIMER_STOP' => ['Ferma e registra le ore', 'Stop and log the hours', 'Stoppen und Stunden erfassen', 'Arrêter et enregistrer les heures'],
            'PROJECT_TIMESHEETS.TIMER_STOPPED' => ['Timer fermato, ore registrate', 'Timer stopped, hours logged', 'Timer gestoppt, Stunden erfasst', 'Minuteur arrêté, heures enregistrées'],
            'PROJECT_TIMESHEETS.TIMER_SWITCH' => ['Cambia commessa', 'Switch project', 'Projekt wechseln', 'Changer de projet'],
            'PROJECT_TIMESHEETS.TIMER_SWITCH_HINT' => ['Il timer in corso viene fermato e registrato.', 'The running timer is stopped and logged.', 'Der laufende Timer wird gestoppt und erfasst.', 'Le minuteur en cours est arrêté et enregistré.'],

            // Approvals inbox.
            'PROJECT_TIMESHEETS.APPROVALS_TITLE' => ['Approvazione ore e note spese', 'Time and expense approvals', 'Freigabe von Zeiten und Spesen', 'Approbation des temps et des notes de frais'],
            'PROJECT_TIMESHEETS.APPROVALS_SUBTITLE' => ['Il project manager approva le ore di commessa, il responsabile di linea i fogli settimanali', 'Project managers approve project hours, line managers approve the weekly timesheets', 'Projektleiter genehmigen die Projektstunden, Linienvorgesetzte die Wochenzettel', 'Les chefs de projet approuvent les heures de projet, les responsables hiérarchiques les feuilles hebdomadaires'],
            'PROJECT_TIMESHEETS.APPROVALS_EMPTY' => ['Nessuna approvazione in attesa', 'Nothing waiting for approval', 'Keine Freigaben ausstehend', 'Aucune approbation en attente'],
            'PROJECT_TIMESHEETS.APPROVALS_SELECTED' => ['Selezionate: {count}', 'Selected: {count}', 'Ausgewählt: {count}', 'Sélectionnées : {count}'],
            'PROJECT_TIMESHEETS.TAB_PM' => ['Project manager', 'Project manager', 'Projektleiter', 'Chef de projet'],
            'PROJECT_TIMESHEETS.TAB_LINE_MANAGER' => ['Responsabile di linea', 'Line manager', 'Linienvorgesetzter', 'Responsable hiérarchique'],
            'PROJECT_TIMESHEETS.WEEKLY_TIMESHEETS' => ['Fogli ore settimanali', 'Weekly timesheets', 'Wochenzettel', 'Feuilles de temps hebdomadaires'],
            'PROJECT_TIMESHEETS.ATTENDANCE_CHECK' => ['Verifica presenza (Mod 072)', 'Attendance check (Mod 072)', 'Anwesenheitsprüfung (Mod 072)', 'Contrôle de présence (Mod 072)'],
            'PROJECT_TIMESHEETS.REVENUE' => ['Ricavo', 'Revenue', 'Ertrag', 'Produit'],
            'PROJECT_TIMESHEETS.COST' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'PROJECT_TIMESHEETS.MARGIN' => ['Margine', 'Margin', 'Marge', 'Marge'],
            'PROJECT_TIMESHEETS.APPROVE' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'PROJECT_TIMESHEETS.APPROVE_SELECTED' => ['Approva selezionati', 'Approve selected', 'Auswahl genehmigen', 'Approuver la sélection'],
            'PROJECT_TIMESHEETS.APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'PROJECT_TIMESHEETS.APPROVED_COUNT' => ['Approvati: {count}', 'Approved: {count}', 'Genehmigt: {count}', 'Approuvés : {count}'],
            'PROJECT_TIMESHEETS.REJECT' => ['Respingi', 'Reject', 'Ablehnen', 'Rejeter'],
            'PROJECT_TIMESHEETS.REJECTED' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'PROJECT_TIMESHEETS.REJECT_TITLE' => ['Motivo del rifiuto', 'Reason for rejection', 'Ablehnungsgrund', 'Motif du rejet'],
            'PROJECT_TIMESHEETS.REJECT_REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'PROJECT_TIMESHEETS.REJECT_REASON_REQUIRED' => ['Il motivo è obbligatorio', 'A reason is required', 'Ein Grund ist erforderlich', 'Un motif est obligatoire'],
            'PROJECT_TIMESHEETS.SELECT_ALL' => ['Seleziona tutte le righe', 'Select all rows', 'Alle Zeilen auswählen', 'Sélectionner toutes les lignes'],
            'PROJECT_TIMESHEETS.SELECT_ROW' => ['Seleziona la riga', 'Select the row', 'Zeile auswählen', 'Sélectionner la ligne'],

            // Expense reports.
            'PROJECT_TIMESHEETS.EXPENSES_TITLE' => ['Note spese di progetto', 'Project expense reports', 'Projektspesenabrechnungen', 'Notes de frais de projet'],
            'PROJECT_TIMESHEETS.EXPENSES_SUBTITLE' => ['Spese per commessa con ricevute, IVA e rifatturazione al cliente', 'Project expenses with receipts, VAT and client rebilling', 'Projektspesen mit Belegen, MWST und Weiterverrechnung an den Kunden', 'Frais de projet avec justificatifs, TVA et refacturation au client'],
            'PROJECT_TIMESHEETS.EXP_SCOPE' => ['Visualizza', 'Show', 'Anzeigen', 'Afficher'],
            'PROJECT_TIMESHEETS.EXP_SCOPE_MINE' => ['Le mie note spese', 'My reports', 'Meine Abrechnungen', 'Mes notes de frais'],
            'PROJECT_TIMESHEETS.EXP_SCOPE_ALL' => ['Da gestire (tutte)', 'To manage (all)', 'Zu bearbeiten (alle)', 'À gérer (toutes)'],
            'PROJECT_TIMESHEETS.EXP_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'PROJECT_TIMESHEETS.EXP_STATUS_DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'PROJECT_TIMESHEETS.EXP_STATUS_SUBMITTED' => ['Inviata', 'Submitted', 'Eingereicht', 'Soumise'],
            'PROJECT_TIMESHEETS.EXP_STATUS_APPROVED' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'PROJECT_TIMESHEETS.EXP_STATUS_REJECTED' => ['Respinta', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'PROJECT_TIMESHEETS.EXP_STATUS_PAID' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
            'PROJECT_TIMESHEETS.EXP_NEW' => ['Nuova nota spese', 'New expense report', 'Neue Spesenabrechnung', 'Nouvelle note de frais'],
            'PROJECT_TIMESHEETS.EXP_EDIT' => ['Nota spese', 'Expense report', 'Spesenabrechnung', 'Note de frais'],
            'PROJECT_TIMESHEETS.EXP_EMPTY' => ['Nessuna nota spese', 'No expense reports', 'Keine Spesenabrechnungen', 'Aucune note de frais'],
            'PROJECT_TIMESHEETS.EXP_READ_ONLY' => ['Questa nota spese non è modificabile', 'This expense report cannot be edited', 'Diese Spesenabrechnung kann nicht bearbeitet werden', 'Cette note de frais n’est pas modifiable'],
            'PROJECT_TIMESHEETS.EXP_TITLE' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'PROJECT_TIMESHEETS.EXP_PERIOD' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'PROJECT_TIMESHEETS.EXP_PERIOD_START' => ['Dal', 'From', 'Von', 'Du'],
            'PROJECT_TIMESHEETS.EXP_PERIOD_END' => ['Al', 'To', 'Bis', 'Au'],
            'PROJECT_TIMESHEETS.EXP_TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'PROJECT_TIMESHEETS.EXP_BILLABLE_AMOUNT' => ['Fatturabile', 'Billable', 'Verrechenbar', 'Facturable'],
            'PROJECT_TIMESHEETS.EXP_REIMBURSABLE_AMOUNT' => ['Da rimborsare', 'Reimbursable', 'Rückerstattbar', 'Remboursable'],
            'PROJECT_TIMESHEETS.EXP_ITEM' => ['Spesa {number}', 'Expense {number}', 'Spese {number}', 'Frais {number}'],
            'PROJECT_TIMESHEETS.EXP_ADD_ITEM' => ['Aggiungi spesa', 'Add an expense', 'Spese hinzufügen', 'Ajouter un frais'],
            'PROJECT_TIMESHEETS.EXP_REMOVE_ITEM' => ['Rimuovi spesa', 'Remove expense', 'Spese entfernen', 'Supprimer le frais'],
            'PROJECT_TIMESHEETS.EXP_CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'PROJECT_TIMESHEETS.EXP_AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'PROJECT_TIMESHEETS.EXP_MILEAGE_KM' => ['Chilometri', 'Kilometres', 'Kilometer', 'Kilomètres'],
            'PROJECT_TIMESHEETS.EXP_MILEAGE_RATE' => ['Tariffa al km', 'Rate per km', 'Satz pro km', 'Tarif au km'],
            'PROJECT_TIMESHEETS.EXP_EXCHANGE_RATE' => ['Tasso di cambio', 'Exchange rate', 'Wechselkurs', 'Taux de change'],
            'PROJECT_TIMESHEETS.EXP_VAT_RATE' => ['Aliquota IVA %', 'VAT rate %', 'MWST-Satz %', 'Taux de TVA %'],
            'PROJECT_TIMESHEETS.EXP_VAT_AMOUNT' => ['IVA inclusa', 'VAT included', 'Enthaltene MWST', 'TVA incluse'],
            'PROJECT_TIMESHEETS.EXP_REIMBURSABLE' => ['Rimborsabile al collaboratore', 'Reimbursable to the employee', 'Dem Mitarbeiter rückerstattbar', 'Remboursable au collaborateur'],
            'PROJECT_TIMESHEETS.EXP_RECEIPT' => ['Ricevuta', 'Receipt', 'Beleg', 'Justificatif'],
            'PROJECT_TIMESHEETS.EXP_RECEIPT_PREVIEW' => ['Anteprima ricevuta', 'Preview receipt', 'Beleg anzeigen', 'Aperçu du justificatif'],
            'PROJECT_TIMESHEETS.EXP_RECEIPT_SAVE_FIRST' => ['Salva la nota spese per allegare la ricevuta', 'Save the report to attach the receipt', 'Abrechnung speichern, um den Beleg anzuhängen', 'Enregistrez la note pour joindre le justificatif'],
            'PROJECT_TIMESHEETS.EXP_RECEIPT_UPLOADED' => ['Ricevuta caricata', 'Receipt uploaded', 'Beleg hochgeladen', 'Justificatif téléversé'],
            'PROJECT_TIMESHEETS.EXP_ERR_RECEIPT' => ['La ricevuta deve essere JPG, PNG o PDF fino a 10 MB', 'The receipt must be a JPG, PNG or PDF up to 10 MB', 'Der Beleg muss ein JPG, PNG oder PDF bis 10 MB sein', 'Le justificatif doit être un JPG, PNG ou PDF de 10 Mo maximum'],
            'PROJECT_TIMESHEETS.EXP_ERR_TITLE' => ['Indica il titolo della nota spese', 'Enter a title for the report', 'Geben Sie einen Titel an', 'Indiquez un titre pour la note'],
            'PROJECT_TIMESHEETS.EXP_ERR_PERIOD' => ['La data finale precede quella iniziale', 'The end date is before the start date', 'Das Enddatum liegt vor dem Startdatum', 'La date de fin précède la date de début'],
            'PROJECT_TIMESHEETS.EXP_ERR_NO_ITEMS' => ['Aggiungi almeno una spesa', 'Add at least one expense', 'Fügen Sie mindestens eine Spese hinzu', 'Ajoutez au moins un frais'],
            'PROJECT_TIMESHEETS.EXP_ERR_ITEM' => ['Ogni spesa richiede commessa, descrizione e importo maggiore di zero', 'Every expense needs a project, a description and an amount above zero', 'Jede Spese braucht ein Projekt, eine Beschreibung und einen Betrag über null', 'Chaque frais exige un projet, une description et un montant supérieur à zéro'],
            'PROJECT_TIMESHEETS.EXP_SUBMIT' => ['Salva e invia', 'Save and submit', 'Speichern und einreichen', 'Enregistrer et soumettre'],
            'PROJECT_TIMESHEETS.EXP_SUBMITTED' => ['Nota spese inviata', 'Expense report submitted', 'Spesenabrechnung eingereicht', 'Note de frais soumise'],
            'PROJECT_TIMESHEETS.EXP_APPROVED' => ['Nota spese approvata', 'Expense report approved', 'Spesenabrechnung genehmigt', 'Note de frais approuvée'],
            'PROJECT_TIMESHEETS.EXP_REJECTED' => ['Nota spese respinta', 'Expense report rejected', 'Spesenabrechnung abgelehnt', 'Note de frais rejetée'],
            'PROJECT_TIMESHEETS.EXP_MARK_PAID' => ['Segna come pagata', 'Mark as paid', 'Als bezahlt markieren', 'Marquer comme payée'],
            // Activity types and expense categories served as label keys by /timesheets/options.
            'PROJECT_TIMESHEETS.ACTIVITY_DEVELOPMENT' => ['Sviluppo', 'Development', 'Entwicklung', 'Développement'],
            'PROJECT_TIMESHEETS.ACTIVITY_DESIGN' => ['Progettazione', 'Design', 'Konzeption', 'Conception'],
            'PROJECT_TIMESHEETS.ACTIVITY_ANALYSIS' => ['Analisi', 'Analysis', 'Analyse', 'Analyse'],
            'PROJECT_TIMESHEETS.ACTIVITY_TESTING' => ['Collaudo e test', 'Testing', 'Test', 'Tests'],
            'PROJECT_TIMESHEETS.ACTIVITY_MEETING' => ['Riunioni', 'Meetings', 'Besprechungen', 'Réunions'],
            'PROJECT_TIMESHEETS.ACTIVITY_SUPPORT' => ['Assistenza', 'Support', 'Support', 'Assistance'],
            'PROJECT_TIMESHEETS.ACTIVITY_MANAGEMENT' => ['Gestione di progetto', 'Project management', 'Projektleitung', 'Gestion de projet'],
            'PROJECT_TIMESHEETS.ACTIVITY_TRAVEL' => ['Trasferta', 'Travel', 'Reisezeit', 'Déplacement'],
            'PROJECT_TIMESHEETS.ACTIVITY_TRAINING' => ['Formazione', 'Training', 'Schulung', 'Formation'],
            'PROJECT_TIMESHEETS.ACTIVITY_ADMINISTRATION' => ['Amministrazione', 'Administration', 'Administration', 'Administration'],
            'PROJECT_TIMESHEETS.ACTIVITY_GENERAL' => ['Generale', 'General', 'Allgemein', 'Général'],
            'PROJECT_TIMESHEETS.CATEGORY_TRAVEL' => ['Viaggio', 'Travel', 'Reise', 'Voyage'],
            'PROJECT_TIMESHEETS.CATEGORY_MEALS' => ['Pasti', 'Meals', 'Verpflegung', 'Repas'],
            'PROJECT_TIMESHEETS.CATEGORY_LODGING' => ['Alloggio', 'Lodging', 'Unterkunft', 'Hébergement'],
            'PROJECT_TIMESHEETS.CATEGORY_MILEAGE' => ['Rimborso chilometrico', 'Mileage', 'Kilometerentschädigung', 'Frais kilométriques'],
            'PROJECT_TIMESHEETS.CATEGORY_MATERIALS' => ['Materiali', 'Materials', 'Material', 'Matériel'],
            'PROJECT_TIMESHEETS.CATEGORY_OTHER' => ['Altro', 'Other', 'Übriges', 'Autre'],

            // Stored notification of the attendance discrepancy (Notification & Alert Engine).
            'PROJECT_TIMESHEETS.DISCREPANCY_ALERT' => ['Le ore di commessa della settimana {week_iso} differiscono dalle timbrature di {delta_hours} h', 'The project hours of week {week_iso} differ from the clocked attendance by {delta_hours} h', 'Die Projektstunden der Woche {week_iso} weichen um {delta_hours} h von der gestempelten Anwesenheit ab', 'Les heures de projet de la semaine {week_iso} diffèrent de la présence pointée de {delta_hours} h'],
            'PROJECT_TIMESHEETS.EXP_PAID' => ['Nota spese pagata', 'Expense report paid', 'Spesenabrechnung bezahlt', 'Note de frais payée'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'de' => 2,
            'fr' => 3,
            default => 1,
        };

        return array_map(static fn (array $values): string => $values[$index], self::definitions());
    }
}
