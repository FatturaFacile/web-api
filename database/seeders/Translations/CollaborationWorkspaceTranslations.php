<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text the collaboration module (Mod 120, issue 366) sends or returns, in it / en / de / fr: the approval cards of Teams and Slack (COLLAB_WS.CARD),
 * the link previews (UNFURL), the Copilot wrapper (COPILOT), the calendar titles with the masked "Out of Office" block (CALENDAR) and the API messages and errors
 * (MSG, ERR), plus, merged from CollaborationWorkspaceUiFrontendTranslations, the labels of the Angular screens.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal and technical acronyms
 * (PDF, IVA, MWST, F24, Teams, Slack, Outlook, Google, Copilot, CRM, GDPR, nLPD) stay untranslated. Placeholders are written {name}.
 */
final class CollaborationWorkspaceTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::card(),
            self::unfurl(),
            self::copilot(),
            self::calendar(),
            self::messages(),
            self::errors(),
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
    private static function card(): array
    {
        return [
            'COLLAB_WS.CARD.TITLE' => ['Richiesta di approvazione', 'Approval request', 'Genehmigungsanfrage', 'Demande d\'approbation'],
            'COLLAB_WS.CARD.DOC_TYPE.PURCHASE_ORDER' => ['Ordine di acquisto', 'Purchase order', 'Bestellung', 'Commande d\'achat'],
            'COLLAB_WS.CARD.DOC_TYPE.PURCHASE_REQUEST' => ['Richiesta di acquisto', 'Purchase request', 'Bestellanforderung', 'Demande d\'achat'],
            'COLLAB_WS.CARD.DOC_TYPE.SUPPLIER_INVOICE' => ['Fattura fornitore', 'Supplier invoice', 'Lieferantenrechnung', 'Facture fournisseur'],
            'COLLAB_WS.CARD.DOC_TYPE.EXPENSE_REPORT' => ['Nota spese', 'Expense report', 'Spesenabrechnung', 'Note de frais'],
            'COLLAB_WS.CARD.DOC_TYPE.LEAVE_REQUEST' => ['Richiesta di assenza', 'Leave request', 'Abwesenheitsantrag', 'Demande d\'absence'],
            'COLLAB_WS.CARD.DOC_TYPE.SALES_QUOTE' => ['Offerta sotto margine', 'Below-margin quote', 'Offerte unter Marge', 'Offre sous la marge'],
            'COLLAB_WS.CARD.DOC_TYPE.PAYMENT_BATCH' => ['Distinta di pagamento', 'Payment batch', 'Zahlungslauf', 'Lot de paiements'],
            'COLLAB_WS.CARD.DOC_TYPE.DMS_DOCUMENT' => ['Documento', 'Document', 'Dokument', 'Document'],
            'COLLAB_WS.CARD.DOC_TYPE.GENERIC' => ['Documento da approvare', 'Document to approve', 'Zu genehmigendes Dokument', 'Document à approuver'],
            'COLLAB_WS.CARD.FIELD.PARTY_SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'COLLAB_WS.CARD.FIELD.PARTY_EMPLOYEE' => ['Collaboratore', 'Employee', 'Mitarbeiter', 'Collaborateur'],
            'COLLAB_WS.CARD.FIELD.PARTY_CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'COLLAB_WS.CARD.FIELD.PARTY_GENERIC' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'COLLAB_WS.CARD.FIELD.AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'COLLAB_WS.CARD.FIELD.COST_CENTER' => ['Centro di costo', 'Cost center', 'Kostenstelle', 'Centre de coûts'],
            'COLLAB_WS.CARD.FIELD.REQUESTED_BY' => ['Richiesto da', 'Requested by', 'Angefragt von', 'Demandé par'],
            'COLLAB_WS.CARD.COMMENT' => ['Commento (facoltativo)', 'Comment (optional)', 'Kommentar (optional)', 'Commentaire (facultatif)'],
            'COLLAB_WS.CARD.COMMENT_PLACEHOLDER' => ['Aggiungi una nota alla tua decisione', 'Add a note to your decision', 'Notiz zu Ihrer Entscheidung hinzufügen', 'Ajoutez une note à votre décision'],
            'COLLAB_WS.CARD.BTN.APPROVE' => ['Approva ✔', 'Approve ✔', 'Genehmigen ✔', 'Approuver ✔'],
            'COLLAB_WS.CARD.BTN.REJECT' => ['Rifiuta ✖', 'Reject ✖', 'Ablehnen ✖', 'Refuser ✖'],
            'COLLAB_WS.CARD.BTN.OPEN_DOCUMENT' => ['Apri il documento', 'Open document', 'Dokument öffnen', 'Ouvrir le document'],
            'COLLAB_WS.CARD.BTN.OPEN_PDF' => ['Apri il PDF', 'Open PDF', 'PDF öffnen', 'Ouvrir le PDF'],
            'COLLAB_WS.CARD.STATUS.APPROVED' => ['Approvato da {name} il {date}', 'Approved by {name} on {date}', 'Genehmigt von {name} am {date}', 'Approuvé par {name} le {date}'],
            'COLLAB_WS.CARD.STATUS.REJECTED' => ['Rifiutato da {name} il {date}', 'Rejected by {name} on {date}', 'Abgelehnt von {name} am {date}', 'Refusé par {name} le {date}'],
            'COLLAB_WS.CARD.STATUS.EXPIRED' => ['Richiesta scaduta il {date}: decidi in FatturaFacile', 'Request expired on {date}: decide in FatturaFacile', 'Anfrage am {date} abgelaufen: in FatturaFacile entscheiden', 'Demande expirée le {date} : décidez dans FatturaFacile'],
            'COLLAB_WS.CARD.STATUS.HANDLED_IN_ERP' => ['Gestita in FatturaFacile ({outcome}) il {date}', 'Handled in FatturaFacile ({outcome}) on {date}', 'In FatturaFacile bearbeitet ({outcome}) am {date}', 'Traitée dans FatturaFacile ({outcome}) le {date}'],
            'COLLAB_WS.CARD.OUTCOME.APPROVED' => ['approvata', 'approved', 'genehmigt', 'approuvée'],
            'COLLAB_WS.CARD.OUTCOME.REJECTED' => ['rifiutata', 'rejected', 'abgelehnt', 'refusée'],
            'COLLAB_WS.CARD.OUTCOME.CANCELLED' => ['annullata', 'cancelled', 'storniert', 'annulée'],
            'COLLAB_WS.CARD.OUTCOME.EXPIRED' => ['scaduta', 'expired', 'abgelaufen', 'expirée'],
            'COLLAB_WS.CARD.OUTCOME.CLOSED' => ['chiusa', 'closed', 'abgeschlossen', 'clôturée'],
            'COLLAB_WS.CARD.OUTCOME.CHANGES_REQUESTED' => ['modifiche richieste', 'changes requested', 'Änderungen angefordert', 'modifications demandées'],
            'COLLAB_WS.CARD.MODAL.TITLE' => ['Motivo del rifiuto', 'Reason for rejection', 'Ablehnungsgrund', 'Motif du refus'],
            'COLLAB_WS.CARD.MODAL.SUBMIT' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'COLLAB_WS.CARD.MODAL.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'COLLAB_WS.CARD.MODAL.REASON_LABEL' => ['Motivo (facoltativo)', 'Reason (optional)', 'Grund (optional)', 'Motif (facultatif)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function unfurl(): array
    {
        return [
            'COLLAB_WS.UNFURL.TYPE.INVOICE' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'COLLAB_WS.UNFURL.TYPE.CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'COLLAB_WS.UNFURL.TYPE.TICKET' => ['Ticket', 'Ticket', 'Ticket', 'Ticket'],
            'COLLAB_WS.UNFURL.TYPE.PROJECT' => ['Commessa', 'Project', 'Projekt', 'Projet'],
            'COLLAB_WS.UNFURL.TYPE.PURCHASE_ORDER' => ['Ordine di acquisto', 'Purchase order', 'Bestellung', 'Commande d\'achat'],
            'COLLAB_WS.UNFURL.FIELD.PARTY' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'COLLAB_WS.UNFURL.FIELD.AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'COLLAB_WS.UNFURL.FIELD.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'COLLAB_WS.UNFURL.BTN.OPEN' => ['Apri in FatturaFacile', 'Open in FatturaFacile', 'In FatturaFacile öffnen', 'Ouvrir dans FatturaFacile'],
            'COLLAB_WS.UNFURL.BTN.LINK_ACCOUNT' => ['Collega il tuo account', 'Link your account', 'Konto verknüpfen', 'Associer votre compte'],
            'COLLAB_WS.UNFURL.DENIED_TITLE' => ['Accesso negato', 'Access denied', 'Zugriff verweigert', 'Accès refusé'],
            'COLLAB_WS.UNFURL.DENIED_BODY' => ['Non hai l\'autorizzazione per vedere questo elemento di FatturaFacile.', 'You do not have permission to view this FatturaFacile record.', 'Sie haben keine Berechtigung, diesen FatturaFacile-Eintrag anzusehen.', 'Vous n\'avez pas l\'autorisation de consulter cet élément de FatturaFacile.'],
            'COLLAB_WS.UNFURL.LOGIN_TITLE' => ['Accesso richiesto', 'Sign-in required', 'Anmeldung erforderlich', 'Connexion requise'],
            'COLLAB_WS.UNFURL.LOGIN_BODY' => ['Collega il tuo account FatturaFacile per vedere l\'anteprima dei documenti in chat.', 'Link your FatturaFacile account to preview records in chat.', 'Verknüpfen Sie Ihr FatturaFacile-Konto, um Einträge im Chat als Vorschau zu sehen.', 'Associez votre compte FatturaFacile pour afficher un aperçu des éléments dans le chat.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function copilot(): array
    {
        return [
            'COLLAB_WS.COPILOT.TITLE' => ['FatturaFacile Copilot', 'FatturaFacile Copilot', 'FatturaFacile Copilot', 'FatturaFacile Copilot'],
            'COLLAB_WS.COPILOT.LOGIN_REQUIRED' => ['Collega il tuo account FatturaFacile per fare domande al Copilot: risponde solo con i dati che puoi vedere.', 'Link your FatturaFacile account to ask the Copilot: it only answers with the data you are allowed to see.', 'Verknüpfen Sie Ihr FatturaFacile-Konto, um dem Copilot Fragen zu stellen: Er antwortet nur mit Daten, die Sie sehen dürfen.', 'Associez votre compte FatturaFacile pour interroger le Copilot : il ne répond qu\'avec les données que vous pouvez consulter.'],
            'COLLAB_WS.COPILOT.EMPTY_PROMPT' => ['Fammi una domanda sui tuoi dati, ad esempio: «Quali fatture clienti sono scadute?»', 'Ask me a question about your data, for example: "Which customer invoices are overdue?"', 'Stellen Sie mir eine Frage zu Ihren Daten, zum Beispiel: «Welche Kundenrechnungen sind überfällig?»', 'Posez-moi une question sur vos données, par exemple : « Quelles factures clients sont échues ? »'],
            'COLLAB_WS.COPILOT.UNAVAILABLE' => ['Il Copilot non è disponibile in questo momento. Riprova più tardi o aprilo in FatturaFacile.', 'The Copilot is not available right now. Try again later or open it in FatturaFacile.', 'Der Copilot ist im Moment nicht verfügbar. Versuchen Sie es später erneut oder öffnen Sie ihn in FatturaFacile.', 'Le Copilot n\'est pas disponible pour le moment. Réessayez plus tard ou ouvrez-le dans FatturaFacile.'],
            'COLLAB_WS.COPILOT.FOOTER' => ['Risposta del Copilot di FatturaFacile in base ai tuoi permessi', 'Answered by the FatturaFacile Copilot, based on your permissions', 'Antwort des FatturaFacile Copilot, basierend auf Ihren Berechtigungen', 'Réponse du Copilot FatturaFacile selon vos autorisations'],
            'COLLAB_WS.COPILOT.BTN.LINK_ACCOUNT' => ['Collega il tuo account', 'Link your account', 'Konto verknüpfen', 'Associer votre compte'],
            'COLLAB_WS.COPILOT.BTN.OPEN_ERP' => ['Apri in FatturaFacile', 'Open in FatturaFacile', 'In FatturaFacile öffnen', 'Ouvrir dans FatturaFacile'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function calendar(): array
    {
        return [
            'COLLAB_WS.CALENDAR.OUT_OF_OFFICE' => ['Assente / Out of Office', 'Out of Office', 'Abwesend / Out of Office', 'Absent(e) / Out of Office'],
            'COLLAB_WS.CALENDAR.PREFIX.CRM_MEETING' => ['Appuntamento', 'Meeting', 'Termin', 'Rendez-vous'],
            'COLLAB_WS.CALENDAR.PREFIX.FIELD_VISIT' => ['Intervento', 'Site visit', 'Einsatz', 'Intervention'],
            'COLLAB_WS.CALENDAR.PREFIX.TAX_DEADLINE' => ['Scadenza fiscale', 'Tax deadline', 'Steuerfrist', 'Échéance fiscale'],
            'COLLAB_WS.CALENDAR.DEADLINE.F24' => ['Pagamento F24', 'F24 payment', 'F24-Zahlung', 'Paiement F24'],
            'COLLAB_WS.CALENDAR.DEADLINE.SWISS_INSTALLMENT' => ['Acconto imposte (Svizzera)', 'Provisional tax installment (Switzerland)', 'Provisorische Steuerrate (Schweiz)', 'Acompte d\'impôt (Suisse)'],
            'COLLAB_WS.CALENDAR.DESC.OPEN_IN_ERP' => ['Apri in FatturaFacile: {url}', 'Open in FatturaFacile: {url}', 'In FatturaFacile öffnen: {url}', 'Ouvrir dans FatturaFacile : {url}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'COLLAB_WS.MSG.WORKSPACE_CONNECTED' => ['Workspace collegato.', 'Workspace connected.', 'Workspace verbunden.', 'Espace de travail connecté.'],
            'COLLAB_WS.MSG.WORKSPACE_DISCONNECTED' => ['Workspace scollegato: le schede in attesa sono state chiuse.', 'Workspace disconnected: the pending cards were closed.', 'Workspace getrennt: die offenen Karten wurden geschlossen.', 'Espace de travail déconnecté : les cartes en attente ont été fermées.'],
            'COLLAB_WS.MSG.INTEGRATION_UPDATED' => ['Integrazione aggiornata.', 'Integration updated.', 'Integration aktualisiert.', 'Intégration mise à jour.'],
            'COLLAB_WS.MSG.IDENTITY_LINKED' => ['Account collegato.', 'Account linked.', 'Konto verknüpft.', 'Compte associé.'],
            'COLLAB_WS.MSG.IDENTITY_UNLINKED' => ['Account scollegato.', 'Account unlinked.', 'Konto getrennt.', 'Compte dissocié.'],
            'COLLAB_WS.MSG.BINDING_CREATED' => ['Calendario collegato.', 'Calendar bound.', 'Kalender verbunden.', 'Calendrier associé.'],
            'COLLAB_WS.MSG.BINDING_UPDATED' => ['Impostazioni del calendario aggiornate.', 'Calendar settings updated.', 'Kalendereinstellungen aktualisiert.', 'Paramètres du calendrier mis à jour.'],
            'COLLAB_WS.MSG.BINDING_DELETED' => ['Calendario scollegato.', 'Calendar unbound.', 'Kalender getrennt.', 'Calendrier dissocié.'],
            'COLLAB_WS.MSG.SYNC_COMPLETED' => ['Sincronizzazione eseguita.', 'Synchronisation finished.', 'Synchronisierung abgeschlossen.', 'Synchronisation terminée.'],
            'COLLAB_WS.MSG.CARD_APPROVED' => ['Approvazione registrata.', 'Approval recorded.', 'Genehmigung erfasst.', 'Approbation enregistrée.'],
            'COLLAB_WS.MSG.CARD_REJECTED' => ['Rifiuto registrato.', 'Rejection recorded.', 'Ablehnung erfasst.', 'Refus enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'COLLAB_WS.ERR.PLATFORM_NOT_CONFIGURED' => ['Questa piattaforma non è ancora disponibile su questa installazione.', 'This platform is not available on this installation yet.', 'Diese Plattform ist auf dieser Installation noch nicht verfügbar.', 'Cette plateforme n\'est pas encore disponible sur cette installation.'],
            'COLLAB_WS.ERR.INVALID_STATE' => ['Il collegamento è scaduto o non è valido. Riprova dall\'inizio.', 'The connection expired or is not valid. Start again.', 'Die Verbindung ist abgelaufen oder ungültig. Beginnen Sie von vorn.', 'La connexion a expiré ou n\'est pas valide. Recommencez.'],
            'COLLAB_WS.ERR.OAUTH_FAILED' => ['Il provider ha rifiutato l\'autorizzazione.', 'The provider refused the authorisation.', 'Der Anbieter hat die Autorisierung abgelehnt.', 'Le fournisseur a refusé l\'autorisation.'],
            'COLLAB_WS.ERR.WORKSPACE_NOT_CONNECTED' => ['L\'azienda non ha ancora collegato questo workspace.', 'The company has not connected this workspace yet.', 'Das Unternehmen hat diesen Workspace noch nicht verbunden.', 'L\'entreprise n\'a pas encore connecté cet espace de travail.'],
            'COLLAB_WS.ERR.WORKSPACE_MISMATCH' => ['L\'account non appartiene al workspace collegato dall\'azienda.', 'The account does not belong to the workspace the company connected.', 'Das Konto gehört nicht zum vom Unternehmen verbundenen Workspace.', 'Le compte n\'appartient pas à l\'espace de travail connecté par l\'entreprise.'],
            'COLLAB_WS.ERR.IDENTITY_IN_USE' => ['Questo account è già collegato a un altro utente.', 'This account is already linked to another user.', 'Dieses Konto ist bereits mit einem anderen Benutzer verknüpft.', 'Ce compte est déjà associé à un autre utilisateur.'],
            'COLLAB_WS.ERR.IDENTITY_NOT_LINKED' => ['Il tuo account non è collegato a FatturaFacile. Collegalo nelle impostazioni di integrazione.', 'Your account is not linked to FatturaFacile. Link it in the integration settings.', 'Ihr Konto ist nicht mit FatturaFacile verknüpft. Verknüpfen Sie es in den Integrationseinstellungen.', 'Votre compte n\'est pas associé à FatturaFacile. Associez-le dans les paramètres d\'intégration.'],
            'COLLAB_WS.ERR.NOT_ALLOWED' => ['Non sei autorizzato a decidere questa richiesta.', 'You are not allowed to decide this request.', 'Sie sind nicht berechtigt, diese Anfrage zu entscheiden.', 'Vous n\'êtes pas autorisé à décider cette demande.'],
            'COLLAB_WS.ERR.ALREADY_ACTIONED' => ['Questa richiesta è già stata gestita.', 'This request was already handled.', 'Diese Anfrage wurde bereits bearbeitet.', 'Cette demande a déjà été traitée.'],
            'COLLAB_WS.ERR.CARD_NOT_FOUND' => ['Richiesta non trovata.', 'Request not found.', 'Anfrage nicht gefunden.', 'Demande introuvable.'],
            'COLLAB_WS.ERR.CALENDAR_UNREACHABLE' => ['Il calendario non è raggiungibile. Riprova più tardi.', 'The calendar cannot be reached. Try again later.', 'Der Kalender ist nicht erreichbar. Versuchen Sie es später erneut.', 'Le calendrier est inaccessible. Réessayez plus tard.'],
            'COLLAB_WS.ERR.CALENDAR_NOT_FOUND' => ['Calendario non trovato nel tuo account.', 'Calendar not found in your account.', 'Kalender in Ihrem Konto nicht gefunden.', 'Calendrier introuvable dans votre compte.'],
            'COLLAB_WS.ERR.CALENDAR_NOT_LINKED' => ['Collega prima il tuo account Outlook o Google.', 'Link your Outlook or Google account first.', 'Verknüpfen Sie zuerst Ihr Outlook- oder Google-Konto.', 'Associez d\'abord votre compte Outlook ou Google.'],
            'COLLAB_WS.ERR.PLATFORM_UNREACHABLE' => ['La piattaforma non è raggiungibile. Riprova più tardi.', 'The platform cannot be reached. Try again later.', 'Die Plattform ist nicht erreichbar. Versuchen Sie es später erneut.', 'La plateforme est inaccessible. Réessayez plus tard.'],
        ];
    }
}
