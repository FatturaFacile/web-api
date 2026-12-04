<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings added by the self-service supplier portal (Mod 050) on top of the supplier area: the magic link landing,
 * dashboard, requests for quotation and quotes, compliance matrix, invoices and payment status, company data and activity
 * pages of the supplier (SUPPLIER_SELF.*) and the buyer-side management page (SUPPLIER_PORTAL_MGMT.*, NAV.SUPPLIER_PORTAL_MANAGEMENT).
 * Each entry is [it, en, de, fr]. Placeholders use {{name}}.
 */
final class SupplierPortalSelfServiceFrontendTranslations
{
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
    public static function definitions(): array
    {
        return [
            'NAV.SUPPLIER_PORTAL_MANAGEMENT' => ['Gestione portale fornitori', 'Supplier portal management', 'Lieferantenportal-Verwaltung', 'Gestion du portail fournisseurs'],

            'SUPPLIER_SELF.NAV.HOME' => ['Panoramica', 'Overview', 'Übersicht', 'Aperçu'],
            'SUPPLIER_SELF.NAV.RFQS' => ['Richieste di offerta', 'Requests for quotation', 'Angebotsanfragen', 'Demandes d’offre'],
            'SUPPLIER_SELF.NAV.COMPLIANCE' => ['Documenti di conformità', 'Compliance documents', 'Compliance-Dokumente', 'Documents de conformité'],
            'SUPPLIER_SELF.NAV.INVOICES' => ['Fatture e pagamenti', 'Invoices and payments', 'Rechnungen und Zahlungen', 'Factures et paiements'],
            'SUPPLIER_SELF.NAV.PROFILE' => ['Dati aziendali', 'Company data', 'Firmendaten', 'Données de l’entreprise'],
            'SUPPLIER_SELF.NAV.ACTIVITY' => ['Le mie attività', 'My activity', 'Meine Aktivitäten', 'Mes activités'],

            'SUPPLIER_SELF.MAGIC.SIGNING_IN' => ['Accesso in corso…', 'Signing you in…', 'Anmeldung läuft…', 'Connexion en cours…'],
            'SUPPLIER_SELF.MAGIC.FAILED' => ['Il link non è valido, è scaduto oppure è già stato utilizzato. Richiedi un nuovo link al tuo referente.', 'The link is not valid, has expired or was already used. Ask your contact for a new link.', 'Der Link ist ungültig, abgelaufen oder wurde bereits verwendet. Fordern Sie bei Ihrem Ansprechpartner einen neuen Link an.', 'Le lien n’est pas valide, a expiré ou a déjà été utilisé. Demandez un nouveau lien à votre interlocuteur.'],

            'SUPPLIER_SELF.HOME.TITLE' => ['Panoramica', 'Overview', 'Übersicht', 'Aperçu'],
            'SUPPLIER_SELF.HOME.OPEN_RFQS' => ['Richieste di offerta aperte', 'Open requests for quotation', 'Offene Angebotsanfragen', 'Demandes d’offre ouvertes'],
            'SUPPLIER_SELF.HOME.ORDERS_TO_CONFIRM' => ['Ordini da confermare', 'Orders to confirm', 'Zu bestätigende Bestellungen', 'Commandes à confirmer'],
            'SUPPLIER_SELF.HOME.PROPOSALS_PENDING' => ['Controproposte in attesa', 'Pending counter-proposals', 'Ausstehende Gegenvorschläge', 'Contre-propositions en attente'],
            'SUPPLIER_SELF.HOME.ASNS_IN_TRANSIT' => ['Spedizioni in transito', 'Shipments in transit', 'Sendungen unterwegs', 'Expéditions en transit'],
            'SUPPLIER_SELF.HOME.DOCS_EXPIRING' => ['Documenti in scadenza o scaduti', 'Documents expiring or expired', 'Ablaufende oder abgelaufene Dokumente', 'Documents bientôt expirés ou expirés'],
            'SUPPLIER_SELF.HOME.DOCS_MISSING' => ['Documenti mancanti', 'Missing documents', 'Fehlende Dokumente', 'Documents manquants'],
            'SUPPLIER_SELF.HOME.INVOICES' => ['Fatture inviate', 'Invoices sent', 'Gesendete Rechnungen', 'Factures envoyées'],
            'SUPPLIER_SELF.HOME.INVOICES_TOTAL' => ['Fatture inviate: {{count}}', 'Invoices sent: {{count}}', 'Gesendete Rechnungen: {{count}}', 'Factures envoyées : {{count}}'],

            'SUPPLIER_SELF.RFQ.TITLE' => ['Richieste di offerta', 'Requests for quotation', 'Angebotsanfragen', 'Demandes d’offre'],
            'SUPPLIER_SELF.RFQ.NUMBER' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'SUPPLIER_SELF.RFQ.SUBJECT' => ['Oggetto', 'Subject', 'Betreff', 'Objet'],
            'SUPPLIER_SELF.RFQ.DEADLINE' => ['Scadenza risposta', 'Response deadline', 'Antwortfrist', 'Date limite de réponse'],
            'SUPPLIER_SELF.RFQ.INVITATION' => ['Invito', 'Invitation', 'Einladung', 'Invitation'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.invited' => ['Invitato', 'Invited', 'Eingeladen', 'Invité'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.pending' => ['In attesa di risposta', 'Waiting for your answer', 'Wartet auf Ihre Antwort', 'En attente de votre réponse'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.sent' => ['Inviato', 'Sent', 'Gesendet', 'Envoyé'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.viewed' => ['Visualizzato', 'Viewed', 'Angesehen', 'Consulté'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.responded' => ['Risposto', 'Responded', 'Beantwortet', 'Répondu'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.declined' => ['Rifiutato', 'Declined', 'Abgelehnt', 'Refusé'],
            'SUPPLIER_SELF.RFQ.INVITATION_STATUS.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'SUPPLIER_SELF.RFQ.CLOSED' => ['La richiesta è chiusa: non è più possibile inviare o modificare l’offerta.', 'The request is closed: the quote can no longer be sent or changed.', 'Die Anfrage ist geschlossen: das Angebot kann nicht mehr gesendet oder geändert werden.', 'La demande est clôturée : l’offre ne peut plus être envoyée ni modifiée.'],
            'SUPPLIER_SELF.RFQ.DOCUMENTS' => ['Documenti della richiesta', 'Request documents', 'Anfrageunterlagen', 'Documents de la demande'],
            'SUPPLIER_SELF.RFQ.ATTACHMENT' => ['Allegato all’offerta (PDF, max 10 MB)', 'Quote attachment (PDF, max 10 MB)', 'Anhang zum Angebot (PDF, max. 10 MB)', 'Pièce jointe à l’offre (PDF, max. 10 Mo)'],
            'SUPPLIER_SELF.RFQ.QUOTE' => ['La tua offerta', 'Your quote', 'Ihr Angebot', 'Votre offre'],
            'SUPPLIER_SELF.RFQ.REFERENCE' => ['Riferimento offerta', 'Quote reference', 'Angebotsreferenz', 'Référence de l’offre'],
            'SUPPLIER_SELF.RFQ.VALID_UNTIL' => ['Valida fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'SUPPLIER_SELF.RFQ.PAYMENT_TERMS' => ['Pagamento (giorni)', 'Payment terms (days)', 'Zahlungsziel (Tage)', 'Paiement (jours)'],
            'SUPPLIER_SELF.RFQ.INCOTERMS' => ['Incoterms', 'Incoterms', 'Incoterms', 'Incoterms'],
            'SUPPLIER_SELF.RFQ.GENERAL_NOTES' => ['Note generali', 'General notes', 'Allgemeine Hinweise', 'Remarques générales'],
            'SUPPLIER_SELF.RFQ.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'SUPPLIER_SELF.RFQ.UNIT_PRICE' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'SUPPLIER_SELF.RFQ.LEAD_TIME' => ['Consegna (giorni)', 'Lead time (days)', 'Lieferzeit (Tage)', 'Délai (jours)'],
            'SUPPLIER_SELF.RFQ.MOQ' => ['Quantità minima d’ordine', 'Minimum order quantity', 'Mindestbestellmenge', 'Quantité minimale de commande'],
            'SUPPLIER_SELF.RFQ.NO_BID' => ['Non quoto', 'No bid', 'Kein Angebot', 'Pas d’offre'],
            'SUPPLIER_SELF.RFQ.NOTES' => ['Note', 'Notes', 'Hinweise', 'Remarques'],
            'SUPPLIER_SELF.RFQ.SAVE_DRAFT' => ['Salva bozza', 'Save draft', 'Entwurf speichern', 'Enregistrer le brouillon'],
            'SUPPLIER_SELF.RFQ.SUBMIT' => ['Invia offerta', 'Submit quote', 'Angebot senden', 'Envoyer l’offre'],
            'SUPPLIER_SELF.RFQ.DECLINE' => ['Rifiuta l’invito', 'Decline the invitation', 'Einladung ablehnen', 'Refuser l’invitation'],
            'SUPPLIER_SELF.RFQ.DRAFT_SAVED' => ['Bozza salvata', 'Draft saved', 'Entwurf gespeichert', 'Brouillon enregistré'],
            'SUPPLIER_SELF.RFQ.SUBMITTED' => ['Offerta inviata', 'Quote submitted', 'Angebot gesendet', 'Offre envoyée'],
            'SUPPLIER_SELF.RFQ.DECLINED' => ['Invito rifiutato', 'Invitation declined', 'Einladung abgelehnt', 'Invitation refusée'],

            'SUPPLIER_SELF.COMPLIANCE.TITLE' => ['Documenti di conformità', 'Compliance documents', 'Compliance-Dokumente', 'Documents de conformité'],
            'SUPPLIER_SELF.COMPLIANCE.DOCUMENT' => ['Documento', 'Document', 'Dokument', 'Document'],
            'SUPPLIER_SELF.COMPLIANCE.MANDATORY' => ['Obbligatorio', 'Mandatory', 'Pflicht', 'Obligatoire'],
            'SUPPLIER_SELF.COMPLIANCE.STATE' => ['Stato', 'State', 'Status', 'État'],
            'SUPPLIER_SELF.COMPLIANCE.STATES.missing' => ['Mancante', 'Missing', 'Fehlt', 'Manquant'],
            'SUPPLIER_SELF.COMPLIANCE.STATES.pending_verification' => ['In verifica', 'Being verified', 'In Prüfung', 'En vérification'],
            'SUPPLIER_SELF.COMPLIANCE.STATES.valid' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'SUPPLIER_SELF.COMPLIANCE.STATES.expiring' => ['In scadenza', 'Expiring', 'Läuft ab', 'Bientôt expiré'],
            'SUPPLIER_SELF.COMPLIANCE.STATES.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'SUPPLIER_SELF.COMPLIANCE.STATES.rejected' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'SUPPLIER_SELF.COMPLIANCE.EXPIRES' => ['Scadenza', 'Expires', 'Gültig bis', 'Expiration'],
            'SUPPLIER_SELF.COMPLIANCE.DAYS_LEFT' => ['{{days}} giorni alla scadenza', '{{days}} days left', 'Noch {{days}} Tage', '{{days}} jours restants'],
            'SUPPLIER_SELF.COMPLIANCE.UPLOAD' => ['Carica documento', 'Upload document', 'Dokument hochladen', 'Téléverser le document'],
            'SUPPLIER_SELF.COMPLIANCE.FILE' => ['File (PDF o immagine, max 10 MB)', 'File (PDF or image, max 10 MB)', 'Datei (PDF oder Bild, max. 10 MB)', 'Fichier (PDF ou image, max. 10 Mo)'],
            'SUPPLIER_SELF.COMPLIANCE.FILE_INVALID' => ['Il file non è ammesso: usa un PDF o un’immagine fino a 10 MB.', 'The file is not allowed: use a PDF or an image up to 10 MB.', 'Die Datei ist nicht zulässig: verwenden Sie ein PDF oder ein Bild bis 10 MB.', 'Le fichier n’est pas autorisé : utilisez un PDF ou une image jusqu’à 10 Mo.'],
            'SUPPLIER_SELF.COMPLIANCE.NUMBER' => ['Numero del documento', 'Document number', 'Dokumentnummer', 'Numéro du document'],
            'SUPPLIER_SELF.COMPLIANCE.ISSUED' => ['Data di emissione', 'Issue date', 'Ausstellungsdatum', 'Date d’émission'],
            'SUPPLIER_SELF.COMPLIANCE.SEND' => ['Invia', 'Send', 'Senden', 'Envoyer'],
            'SUPPLIER_SELF.COMPLIANCE.SENT' => ['Documento inviato: sarà verificato dal buyer', 'Document sent: the buyer will verify it', 'Dokument gesendet: der Einkäufer prüft es', 'Document envoyé : l’acheteur le vérifiera'],

            'SUPPLIER_SELF.INVOICE.TITLE' => ['Fatture e pagamenti', 'Invoices and payments', 'Rechnungen und Zahlungen', 'Factures et paiements'],
            'SUPPLIER_SELF.INVOICE.NEW' => ['Invia una fattura', 'Send an invoice', 'Rechnung senden', 'Envoyer une facture'],
            'SUPPLIER_SELF.INVOICE.NUMBER' => ['Numero fattura', 'Invoice number', 'Rechnungsnummer', 'Numéro de facture'],
            'SUPPLIER_SELF.INVOICE.DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'SUPPLIER_SELF.INVOICE.DUE_DATE' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'SUPPLIER_SELF.INVOICE.NET' => ['Imponibile', 'Net amount', 'Nettobetrag', 'Montant net'],
            'SUPPLIER_SELF.INVOICE.TAX' => ['Imposta', 'Tax', 'Steuer', 'Taxe'],
            'SUPPLIER_SELF.INVOICE.TOTAL' => ['Totale', 'Total', 'Total', 'Total'],
            'SUPPLIER_SELF.INVOICE.ORDER' => ['Ordine di acquisto', 'Purchase order', 'Bestellung', 'Commande d’achat'],
            'SUPPLIER_SELF.INVOICE.FILE' => ['Fattura (PDF o XML, max 10 MB)', 'Invoice (PDF or XML, max 10 MB)', 'Rechnung (PDF oder XML, max. 10 MB)', 'Facture (PDF ou XML, max. 10 Mo)'],
            'SUPPLIER_SELF.INVOICE.SEND' => ['Invia fattura', 'Send invoice', 'Rechnung senden', 'Envoyer la facture'],
            'SUPPLIER_SELF.INVOICE.SENT' => ['Fattura inviata', 'Invoice sent', 'Rechnung gesendet', 'Facture envoyée'],
            'SUPPLIER_SELF.INVOICE.PROCESSING_STATUS' => ['Elaborazione', 'Processing', 'Bearbeitung', 'Traitement'],
            'SUPPLIER_SELF.INVOICE.PROCESSING.received' => ['Ricevuta', 'Received', 'Eingegangen', 'Reçue'],
            'SUPPLIER_SELF.INVOICE.PROCESSING.in_approval' => ['In approvazione', 'In approval', 'In Freigabe', 'En approbation'],
            'SUPPLIER_SELF.INVOICE.PROCESSING.approved' => ['Approvata', 'Approved', 'Freigegeben', 'Approuvée'],
            'SUPPLIER_SELF.INVOICE.PROCESSING.on_hold' => ['Sospesa', 'On hold', 'Angehalten', 'Suspendue'],
            'SUPPLIER_SELF.INVOICE.PROCESSING.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'SUPPLIER_SELF.INVOICE.PAYMENT_STATUS' => ['Pagamento', 'Payment', 'Zahlung', 'Paiement'],
            'SUPPLIER_SELF.INVOICE.PAYMENT.unpaid' => ['Da pagare', 'Unpaid', 'Unbezahlt', 'Impayée'],
            'SUPPLIER_SELF.INVOICE.PAYMENT.partially_paid' => ['Pagata in parte', 'Partially paid', 'Teilweise bezahlt', 'Partiellement payée'],
            'SUPPLIER_SELF.INVOICE.PAYMENT.paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
            'SUPPLIER_SELF.INVOICE.TIMELINE' => ['Avanzamento', 'Progress', 'Verlauf', 'Avancement'],
            'SUPPLIER_SELF.INVOICE.STEP.received' => ['Ricevuta', 'Received', 'Eingegangen', 'Reçue'],
            'SUPPLIER_SELF.INVOICE.STEP.under_approval' => ['In approvazione', 'Under approval', 'In Freigabe', 'En approbation'],
            'SUPPLIER_SELF.INVOICE.STEP.approved_for_payment' => ['Approvata per il pagamento', 'Approved for payment', 'Zur Zahlung freigegeben', 'Approuvée pour paiement'],
            'SUPPLIER_SELF.INVOICE.STEP.on_hold' => ['Sospesa', 'On hold', 'Angehalten', 'Suspendue'],
            'SUPPLIER_SELF.INVOICE.STEP.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'SUPPLIER_SELF.INVOICE.STEP.paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
            'SUPPLIER_SELF.INVOICE.MATCHING.TITLE' => ['Riscontro con ordine e merce ricevuta', 'Match with order and goods received', 'Abgleich mit Bestellung und Wareneingang', 'Rapprochement avec la commande et la marchandise reçue'],
            'SUPPLIER_SELF.INVOICE.MATCHING.STATUS' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'SUPPLIER_SELF.INVOICE.MATCHING.STATE.matched' => ['Conforme', 'Matched', 'Übereinstimmend', 'Conforme'],
            'SUPPLIER_SELF.INVOICE.MATCHING.STATE.price_variance' => ['Differenza di prezzo', 'Price variance', 'Preisabweichung', 'Écart de prix'],
            'SUPPLIER_SELF.INVOICE.MATCHING.STATE.quantity_variance' => ['Differenza di quantità', 'Quantity variance', 'Mengenabweichung', 'Écart de quantité'],
            'SUPPLIER_SELF.INVOICE.MATCHING.STATE.escalated_to_workflow' => ['In verifica interna', 'Under internal review', 'In interner Prüfung', 'En vérification interne'],
            'SUPPLIER_SELF.INVOICE.MATCHING.STATE.override_approved' => ['Approvata con deroga', 'Approved with exception', 'Mit Ausnahme freigegeben', 'Approuvée avec dérogation'],
            'SUPPLIER_SELF.INVOICE.MATCHING.ORDERED_VALUE' => ['Valore ordinato', 'Ordered value', 'Bestellwert', 'Valeur commandée'],
            'SUPPLIER_SELF.INVOICE.MATCHING.RECEIVED_VALUE' => ['Valore ricevuto', 'Received value', 'Wareneingangswert', 'Valeur reçue'],
            'SUPPLIER_SELF.INVOICE.MATCHING.INVOICE_NET' => ['Imponibile fattura', 'Invoice net', 'Rechnung netto', 'Net de la facture'],
            'SUPPLIER_SELF.INVOICE.MATCHING.VARIANCE' => ['Differenza', 'Variance', 'Abweichung', 'Écart'],
            'SUPPLIER_SELF.INVOICE.MATCHING.LINE' => ['Riga', 'Line', 'Position', 'Ligne'],
            'SUPPLIER_SELF.INVOICE.MATCHING.UNIT_PRICE' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'SUPPLIER_SELF.INVOICE.MATCHING.ORDERED' => ['Ordinata', 'Ordered', 'Bestellt', 'Commandée'],
            'SUPPLIER_SELF.INVOICE.MATCHING.RECEIVED' => ['Ricevuta', 'Received', 'Erhalten', 'Reçue'],
            'SUPPLIER_SELF.INVOICE.MATCHING.INVOICED' => ['Fatturata', 'Invoiced', 'Fakturiert', 'Facturée'],
            'SUPPLIER_SELF.INVOICE.MATCHING.TO_INVOICE' => ['Ancora fatturabile', 'Still to invoice', 'Noch zu fakturieren', 'Reste à facturer'],
            'SUPPLIER_SELF.INVOICE.MATCHING.FLAGS' => ['Segnalazioni', 'Flags', 'Hinweise', 'Signalements'],
            'SUPPLIER_SELF.INVOICE.MATCHING.FLAG.not_received' => ['Non ancora ricevuta', 'Not received yet', 'Noch nicht erhalten', 'Pas encore reçue'],
            'SUPPLIER_SELF.INVOICE.MATCHING.FLAG.invoiced_beyond_received' => ['Fatturata oltre il ricevuto', 'Invoiced beyond received', 'Über Wareneingang hinaus fakturiert', 'Facturée au-delà du reçu'],
            'SUPPLIER_SELF.INVOICE.MATCHING.FLAG.invoiced_beyond_ordered' => ['Fatturata oltre l’ordinato', 'Invoiced beyond ordered', 'Über Bestellung hinaus fakturiert', 'Facturée au-delà de la commande'],
            'SUPPLIER_SELF.INVOICE.PAID_ON' => ['Pagamento del {{date}}: {{amount}}', 'Payment on {{date}}: {{amount}}', 'Zahlung am {{date}}: {{amount}}', 'Paiement du {{date}} : {{amount}}'],

            'SUPPLIER_SELF.PROFILE.TITLE' => ['Dati aziendali', 'Company data', 'Firmendaten', 'Données de l’entreprise'],
            'SUPPLIER_SELF.PROFILE.VAT' => ['Partita IVA / UID', 'VAT / UID number', 'MWST- / UID-Nummer', 'N° TVA / IDE'],
            'SUPPLIER_SELF.PROFILE.IBAN' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'SUPPLIER_SELF.PROFILE.REQUEST_CHANGE' => ['Richiedi una modifica', 'Request a change', 'Änderung beantragen', 'Demander une modification'],
            'SUPPLIER_SELF.PROFILE.FIELD.company_name' => ['Ragione sociale', 'Company name', 'Firmenname', 'Raison sociale'],
            'SUPPLIER_SELF.PROFILE.FIELD.email' => ['Email', 'Email', 'E-Mail', 'E-mail'],
            'SUPPLIER_SELF.PROFILE.FIELD.phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'SUPPLIER_SELF.PROFILE.FIELD.pec' => ['PEC', 'PEC', 'PEC', 'PEC'],
            'SUPPLIER_SELF.PROFILE.FIELD.sdi_code' => ['Codice SDI', 'SDI code', 'SDI-Code', 'Code SDI'],
            'SUPPLIER_SELF.PROFILE.REASON' => ['Motivo della modifica', 'Reason for the change', 'Grund der Änderung', 'Motif de la modification'],
            'SUPPLIER_SELF.PROFILE.SEND' => ['Invia richiesta', 'Send request', 'Antrag senden', 'Envoyer la demande'],
            'SUPPLIER_SELF.PROFILE.SENT' => ['Richiesta inviata: il buyer la verificherà', 'Request sent: the buyer will review it', 'Antrag gesendet: der Einkäufer prüft ihn', 'Demande envoyée : l’acheteur l’examinera'],
            'SUPPLIER_SELF.PROFILE.REQUESTS' => ['Richieste di modifica', 'Change requests', 'Änderungsanträge', 'Demandes de modification'],
            'SUPPLIER_SELF.PROFILE.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'SUPPLIER_SELF.PROFILE.STATUS.pending' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'SUPPLIER_SELF.PROFILE.STATUS.approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'SUPPLIER_SELF.PROFILE.STATUS.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Rejetée'],

            'SUPPLIER_SELF.ACTIVITY.TITLE' => ['Le mie attività', 'My activity', 'Meine Aktivitäten', 'Mes activités'],
            'SUPPLIER_SELF.ACTIVITY.WHEN' => ['Quando', 'When', 'Wann', 'Quand'],
            'SUPPLIER_SELF.ACTIVITY.ACTION' => ['Azione', 'Action', 'Aktion', 'Action'],
            'SUPPLIER_SELF.ACTIVITY.ADDRESS' => ['Indirizzo IP', 'IP address', 'IP-Adresse', 'Adresse IP'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.magic_link_sent' => ['Link di accesso inviato', 'Access link sent', 'Zugangslink gesendet', 'Lien d’accès envoyé'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.magic_link_redeemed' => ['Accesso con link', 'Signed in with a link', 'Anmeldung mit Link', 'Connexion par lien'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.magic_link_revoked' => ['Link di accesso revocato', 'Access link revoked', 'Zugangslink widerrufen', 'Lien d’accès révoqué'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.logout' => ['Uscita dal portale', 'Signed out', 'Abmeldung', 'Déconnexion'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.invoice_submitted' => ['Fattura inviata', 'Invoice sent', 'Rechnung gesendet', 'Facture envoyée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.supplier_document_sent' => ['Documento di conformità inviato', 'Compliance document sent', 'Compliance-Dokument gesendet', 'Document de conformité envoyé'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.profile_change_requested' => ['Modifica dei dati richiesta', 'Data change requested', 'Datenänderung beantragt', 'Modification des données demandée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.profile_change_approved' => ['Modifica dei dati approvata', 'Data change approved', 'Datenänderung genehmigt', 'Modification des données approuvée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.profile_change_rejected' => ['Modifica dei dati rifiutata', 'Data change rejected', 'Datenänderung abgelehnt', 'Modification des données rejetée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.bank_change_requested' => ['Modifica IBAN richiesta', 'Bank details change requested', 'Änderung der Bankverbindung beantragt', 'Modification des coordonnées bancaires demandée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.quote_draft_saved' => ['Bozza di offerta salvata', 'Quote draft saved', 'Angebotsentwurf gespeichert', 'Brouillon d’offre enregistré'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.quote_submitted' => ['Offerta inviata', 'Quote submitted', 'Angebot gesendet', 'Offre envoyée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.rfq_declined' => ['Invito rifiutato', 'Invitation declined', 'Einladung abgelehnt', 'Invitation refusée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.rfq_attachment_downloaded' => ['Allegato della richiesta scaricato', 'Request attachment downloaded', 'Anfrageanhang heruntergeladen', 'Pièce jointe de la demande téléchargée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.supplier_registration_submitted' => ['Registrazione inviata', 'Registration submitted', 'Registrierung gesendet', 'Inscription envoyée'],
            'SUPPLIER_SELF.ACTIVITY.ACTIONS.supplier_submitted_for_review' => ['Inviato in verifica', 'Submitted for review', 'Zur Prüfung eingereicht', 'Soumis pour vérification'],

            'SUPPLIER_PORTAL_MGMT.TITLE' => ['Portale fornitori', 'Supplier portal', 'Lieferantenportal', 'Portail fournisseurs'],
            'SUPPLIER_PORTAL_MGMT.SUBTITLE' => ['Link di accesso, modifiche ai dati dei fornitori e registro delle loro attività', 'Access links, supplier data changes and the log of their activity', 'Zugangslinks, Datenänderungen der Lieferanten und das Protokoll ihrer Aktivitäten', 'Liens d’accès, modifications des données fournisseurs et journal de leurs activités'],
            'SUPPLIER_PORTAL_MGMT.TAB_LINKS' => ['Link di accesso', 'Access links', 'Zugangslinks', 'Liens d’accès'],
            'SUPPLIER_PORTAL_MGMT.TAB_PROFILE_CHANGES' => ['Modifiche ai dati', 'Data changes', 'Datenänderungen', 'Modifications des données'],
            'SUPPLIER_PORTAL_MGMT.TAB_ACTIVITY' => ['Registro attività', 'Activity log', 'Aktivitätsprotokoll', 'Journal d’activité'],
            'SUPPLIER_PORTAL_MGMT.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPPLIER_PORTAL_MGMT.PURPOSE' => ['Scopo', 'Purpose', 'Zweck', 'Objet'],
            'SUPPLIER_PORTAL_MGMT.PURPOSE_LOGIN' => ['Accesso al portale', 'Portal access', 'Portalzugang', 'Accès au portail'],
            'SUPPLIER_PORTAL_MGMT.PURPOSE_RFQ' => ['Richiesta di offerta', 'Request for quotation', 'Angebotsanfrage', 'Demande d’offre'],
            'SUPPLIER_PORTAL_MGMT.PURPOSE_ORDER' => ['Ordine di acquisto', 'Purchase order', 'Bestellung', 'Commande d’achat'],
            'SUPPLIER_PORTAL_MGMT.SUBJECT_ID' => ['ID della richiesta o dell’ordine', 'Request or order ID', 'ID der Anfrage oder Bestellung', 'ID de la demande ou de la commande'],
            'SUPPLIER_PORTAL_MGMT.EMAIL' => ['Email del destinatario', 'Recipient email', 'E-Mail des Empfängers', 'E-mail du destinataire'],
            'SUPPLIER_PORTAL_MGMT.SEND_LINK' => ['Invia link', 'Send link', 'Link senden', 'Envoyer le lien'],
            'SUPPLIER_PORTAL_MGMT.LINK_SENT' => ['Link inviato', 'Link sent', 'Link gesendet', 'Lien envoyé'],
            'SUPPLIER_PORTAL_MGMT.SENT_TO' => ['Inviato a', 'Sent to', 'Gesendet an', 'Envoyé à'],
            'SUPPLIER_PORTAL_MGMT.EXPIRES_AT' => ['Scadenza', 'Expires', 'Gültig bis', 'Expiration'],
            'SUPPLIER_PORTAL_MGMT.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'SUPPLIER_PORTAL_MGMT.LINK_ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'SUPPLIER_PORTAL_MGMT.LINK_USED' => ['Utilizzato', 'Used', 'Verwendet', 'Utilisé'],
            'SUPPLIER_PORTAL_MGMT.LINK_EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'SUPPLIER_PORTAL_MGMT.LINK_REVOKED' => ['Revocato', 'Revoked', 'Widerrufen', 'Révoqué'],
            'SUPPLIER_PORTAL_MGMT.LINK_REVOKED_DONE' => ['Link revocato', 'Link revoked', 'Link widerrufen', 'Lien révoqué'],
            'SUPPLIER_PORTAL_MGMT.REVOKE' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'SUPPLIER_PORTAL_MGMT.CHANGES' => ['Modifiche richieste', 'Requested changes', 'Beantragte Änderungen', 'Modifications demandées'],
            'SUPPLIER_PORTAL_MGMT.REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'SUPPLIER_PORTAL_MGMT.APPROVE' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'SUPPLIER_PORTAL_MGMT.REJECT' => ['Rifiuta', 'Reject', 'Ablehnen', 'Rejeter'],
            'SUPPLIER_PORTAL_MGMT.REJECT_REASON' => ['Motivo del rifiuto', 'Reason for the rejection', 'Grund der Ablehnung', 'Motif du rejet'],
            'SUPPLIER_PORTAL_MGMT.CHANGE_APPROVED' => ['Modifica approvata e applicata', 'Change approved and applied', 'Änderung genehmigt und übernommen', 'Modification approuvée et appliquée'],
            'SUPPLIER_PORTAL_MGMT.CHANGE_REJECTED' => ['Modifica rifiutata', 'Change rejected', 'Änderung abgelehnt', 'Modification rejetée'],
            'SUPPLIER_PORTAL_MGMT.WHEN' => ['Quando', 'When', 'Wann', 'Quand'],
            'SUPPLIER_PORTAL_MGMT.ACTOR' => ['Autore', 'Actor', 'Urheber', 'Auteur'],
            'SUPPLIER_PORTAL_MGMT.ACTOR_SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SUPPLIER_PORTAL_MGMT.ACTOR_BUYER' => ['Buyer', 'Buyer', 'Einkäufer', 'Acheteur'],
            'SUPPLIER_PORTAL_MGMT.ACTION' => ['Azione', 'Action', 'Aktion', 'Action'],
            'SUPPLIER_PORTAL_MGMT.IP_ADDRESS' => ['Indirizzo IP', 'IP address', 'IP-Adresse', 'Adresse IP'],
            'SUPPLIER_PORTAL_MGMT.ACTION_ERROR' => ['Operazione non riuscita', 'The operation failed', 'Der Vorgang ist fehlgeschlagen', 'L’opération a échoué'],
        ];
    }
}
