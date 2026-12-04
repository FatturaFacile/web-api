<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the OpenAPI.com Invoice screens (invoice.openapi.com): connection and diagnostics, company configurations
 * (IT / FR / DE / BE), invoices (SDI, EU, worldwide), receipts and e-receipts with stores and cashiers, French e-reporting and the
 * audit logs. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text
 * fr-CH. Technical acronyms (SDI, XML, PDF, PEM, PEPPOL, IVA, API, URL) stay untranslated. The texts of the API (errors, messages)
 * come from lang/<locale>/openapi_invoice.php; `openapiInvoice.error.<code>` mirrors the codes of its `errors` group.
 */
final class OpenApiInvoiceFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::actions(),
            self::columns(),
            self::fields(),
            self::filters(),
            self::values(),
            self::sections(),
            self::hints(),
            self::notices(),
            self::toasts(),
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
    private static function navigation(): array
    {
        return [
            'NAV.OPENAPI_INVOICE' => ['OpenAPI.com Fatture', 'OpenAPI.com Invoice', 'OpenAPI.com Rechnungen', 'OpenAPI.com Factures'],
            'NAV.OPENAPI_INVOICE_DASHBOARD' => ['Panoramica', 'Overview', 'Übersicht', 'Aperçu'],
            'NAV.OPENAPI_INVOICE_SETTINGS' => ['Connessione', 'Connection', 'Verbindung', 'Connexion'],
            'NAV.OPENAPI_INVOICE_CONFIGURATIONS' => ['Aziende registrate', 'Registered companies', 'Registrierte Unternehmen', 'Entreprises enregistrées'],
            'NAV.OPENAPI_INVOICE_INVOICES' => ['Fatture elettroniche', 'Electronic invoices', 'Elektronische Rechnungen', 'Factures électroniques'],
            'NAV.OPENAPI_INVOICE_RECEIPTS' => ['Scontrini elettronici', 'Electronic receipts', 'Elektronische Belege', 'Tickets électroniques'],
            'NAV.OPENAPI_INVOICE_STORES' => ['Punti vendita e cassieri', 'Stores and cashiers', 'Verkaufsstellen und Kassierer', 'Points de vente et caissiers'],
            'NAV.OPENAPI_INVOICE_REPORTING' => ['E-reporting Francia', 'French e-reporting', 'E-Reporting Frankreich', 'E-reporting France'],
            'NAV.OPENAPI_INVOICE_LOGS' => ['Log e callback', 'Logs and callbacks', 'Protokolle und Callbacks', 'Journaux et callbacks'],
            'PAGE_TITLE.OPENAPI_INVOICE_DASHBOARD' => ['OpenAPI.com Fatture: panoramica', 'OpenAPI.com Invoice: overview', 'OpenAPI.com Rechnungen: Übersicht', 'OpenAPI.com Factures : aperçu'],
            'PAGE_TITLE.OPENAPI_INVOICE_SETTINGS' => ['OpenAPI.com Fatture: connessione e webhook', 'OpenAPI.com Invoice: connection and webhook', 'OpenAPI.com Rechnungen: Verbindung und Webhook', 'OpenAPI.com Factures : connexion et webhook'],
            'PAGE_TITLE.OPENAPI_INVOICE_CONFIGURATIONS' => ['OpenAPI.com Fatture: aziende registrate', 'OpenAPI.com Invoice: registered companies', 'OpenAPI.com Rechnungen: registrierte Unternehmen', 'OpenAPI.com Factures : entreprises enregistrées'],
            'PAGE_TITLE.OPENAPI_INVOICE_INVOICES' => ['OpenAPI.com Fatture: fatture elettroniche SDI, UE e mondo', 'OpenAPI.com Invoice: SDI, EU and worldwide e-invoices', 'OpenAPI.com Rechnungen: E-Rechnungen SDI, EU und weltweit', 'OpenAPI.com Factures : factures électroniques SDI, UE et monde'],
            'PAGE_TITLE.OPENAPI_INVOICE_RECEIPTS' => ['OpenAPI.com Fatture: scontrini e scontrini elettronici', 'OpenAPI.com Invoice: receipts and e-receipts', 'OpenAPI.com Rechnungen: Belege und elektronische Belege', 'OpenAPI.com Factures : tickets et tickets électroniques'],
            'PAGE_TITLE.OPENAPI_INVOICE_STORES' => ['OpenAPI.com Fatture: punti vendita e cassieri', 'OpenAPI.com Invoice: stores and cashiers', 'OpenAPI.com Rechnungen: Verkaufsstellen und Kassierer', 'OpenAPI.com Factures : points de vente et caissiers'],
            'PAGE_TITLE.OPENAPI_INVOICE_REPORTING' => ['OpenAPI.com Fatture: e-reporting Francia', 'OpenAPI.com Invoice: French e-reporting', 'OpenAPI.com Rechnungen: E-Reporting Frankreich', 'OpenAPI.com Factures : e-reporting France'],
            'PAGE_TITLE.OPENAPI_INVOICE_LOGS' => ['OpenAPI.com Fatture: chiamate API e callback', 'OpenAPI.com Invoice: API calls and callbacks', 'OpenAPI.com Rechnungen: API-Aufrufe und Callbacks', 'OpenAPI.com Factures : appels API et callbacks'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'openapiInvoice.action.activateStore' => ['Attiva punto vendita', 'Activate store', 'Verkaufsstelle aktivieren', 'Activer le point de vente'],
            'openapiInvoice.action.addCashRegister' => ['Aggiungi registratore', 'Add cash register', 'Kasse hinzufügen', 'Ajouter une caisse'],
            'openapiInvoice.action.addCashier' => ['Aggiungi cassiere', 'Add cashier', 'Kassierer hinzufügen', 'Ajouter un caissier'],
            'openapiInvoice.action.addLine' => ['Aggiungi riga', 'Add line', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'openapiInvoice.action.annuaire' => ['Annuaire', 'Annuaire', 'Annuaire', 'Annuaire'],
            'openapiInvoice.action.bindCallbacks' => ['Associa callback', 'Bind callbacks', 'Callbacks binden', 'Associer les callbacks'],
            'openapiInvoice.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'openapiInvoice.action.configure' => ['Configura', 'Configure', 'Konfigurieren', 'Configurer'],
            'openapiInvoice.action.confirmReturn' => ['Conferma reso', 'Confirm return', 'Rückgabe bestätigen', 'Confirmer le retour'],
            'openapiInvoice.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'openapiInvoice.action.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'openapiInvoice.action.discardStore' => ['Dismetti punto vendita', 'Discard store', 'Verkaufsstelle ausser Betrieb nehmen', 'Mettre le point de vente hors service'],
            'openapiInvoice.action.downloadAttachment' => ['Scarica allegato', 'Download attachment', 'Anhang herunterladen', 'Télécharger la pièce jointe'],
            'openapiInvoice.action.downloadPdf' => ['Scarica PDF (copia di cortesia)', 'Download PDF (courtesy copy)', 'PDF herunterladen (Kopie)', 'Télécharger le PDF (copie de courtoisie)'],
            'openapiInvoice.action.downloadXml' => ['Scarica XML', 'Download XML', 'XML herunterladen', 'Télécharger le XML'],
            'openapiInvoice.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'openapiInvoice.action.import' => ['Importa fattura esterna', 'Import external invoice', 'Externe Rechnung importieren', 'Importer une facture externe'],
            'openapiInvoice.action.inspect' => ['Ispeziona', 'Inspect', 'Untersuchen', 'Inspecter'],
            'openapiInvoice.action.issue' => ['Emetti', 'Issue', 'Ausstellen', 'Émettre'],
            'openapiInvoice.action.issueReceipt' => ['Emetti scontrino', 'Issue receipt', 'Beleg ausstellen', 'Émettre un ticket'],
            'openapiInvoice.action.notifyPayment' => ['Notifica pagamento', 'Notify payment', 'Zahlung melden', 'Notifier le paiement'],
            'openapiInvoice.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'openapiInvoice.action.register' => ['Registra', 'Register', 'Registrieren', 'Enregistrer'],
            'openapiInvoice.action.registerCompany' => ['Registra azienda', 'Register company', 'Unternehmen registrieren', 'Enregistrer une entreprise'],
            'openapiInvoice.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'openapiInvoice.action.rename' => ['Rinomina', 'Rename', 'Umbenennen', 'Renommer'],
            'openapiInvoice.action.reprocess' => ['Rielabora', 'Reprocess', 'Erneut verarbeiten', 'Retraiter'],
            'openapiInvoice.action.retry' => ['Riprova invio', 'Retry transmission', 'Übermittlung wiederholen', 'Relancer la transmission'],
            'openapiInvoice.action.returnItems' => ['Reso', 'Return', 'Rückgabe', 'Retour'],
            'openapiInvoice.action.rotateSecret' => ['Rigenera segreto webhook', 'Rotate webhook secret', 'Webhook-Secret erneuern', 'Régénérer le secret du webhook'],
            'openapiInvoice.action.runStoreAction' => ['Invia azione', 'Send action', 'Aktion senden', 'Envoyer l\'action'],
            'openapiInvoice.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'openapiInvoice.action.send' => ['Invia', 'Send', 'Senden', 'Envoyer'],
            'openapiInvoice.action.sendForeign' => ['Invia fattura UE / mondo', 'Send EU / worldwide invoice', 'EU- / Welt-Rechnung senden', 'Envoyer une facture UE / monde'],
            'openapiInvoice.action.sendItalian' => ['Invia fattura al SDI', 'Send invoice to SDI', 'Rechnung an SDI senden', 'Envoyer la facture au SDI'],
            'openapiInvoice.action.sendResponse' => ['Invia risposta', 'Send response', 'Antwort senden', 'Envoyer la réponse'],
            'openapiInvoice.action.simulateSupplier' => ['Simula fattura fornitore', 'Simulate supplier invoice', 'Lieferantenrechnung simulieren', 'Simuler une facture fournisseur'],
            'openapiInvoice.action.stores' => ['Punti vendita', 'Stores', 'Verkaufsstellen', 'Points de vente'],
            'openapiInvoice.action.submitAnnuaire' => ['Invia registrazione', 'Submit registration', 'Registrierung senden', 'Envoyer l\'inscription'],
            'openapiInvoice.action.submitReport' => ['Invia report', 'Submit report', 'Report senden', 'Envoyer le rapport'],
            'openapiInvoice.action.sync' => ['Sincronizza', 'Synchronise', 'Synchronisieren', 'Synchroniser'],
            'openapiInvoice.action.testConnection' => ['Verifica connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'openapiInvoice.action.validateXml' => ['Valida XML', 'Validate XML', 'XML validieren', 'Valider le XML'],
            'openapiInvoice.action.voidReceipt' => ['Annulla scontrino', 'Void receipt', 'Beleg stornieren', 'Annuler le ticket'],
            'openapiInvoice.action.withdrawAnnuaire' => ['Ritira registrazione', 'Withdraw registration', 'Registrierung zurückziehen', 'Retirer l\'inscription'],
            'openapiInvoice.action.xml.validate' => ['Valida', 'Validate', 'Validieren', 'Valider'],
            'openapiInvoice.action.xml.send' => ['Invia al SDI', 'Send to SDI', 'An SDI senden', 'Envoyer au SDI'],
            'openapiInvoice.action.xml.import' => ['Importa', 'Import', 'Importieren', 'Importer'],
            'openapiInvoice.action.xml.simulate' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'openapiInvoice.callbacks.notBound' => ['Non associate', 'Not bound', 'Nicht gebunden', 'Non associés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'openapiInvoice.column.attempts' => ['Tentativi', 'Attempts', 'Versuche', 'Tentatives'],
            'openapiInvoice.column.callbacks' => ['Callback', 'Callbacks', 'Callbacks', 'Callbacks'],
            'openapiInvoice.column.company' => ['Azienda', 'Company', 'Unternehmen', 'Entreprise'],
            'openapiInvoice.column.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'openapiInvoice.column.date' => ['Data', 'Date', 'Datum', 'Date'],
            'openapiInvoice.column.direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'openapiInvoice.column.document' => ['Documento', 'Document', 'Dokument', 'Document'],
            'openapiInvoice.column.documentDate' => ['Data documento', 'Document date', 'Belegdatum', 'Date du document'],
            'openapiInvoice.column.duration' => ['Durata', 'Duration', 'Dauer', 'Durée'],
            'openapiInvoice.column.error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'openapiInvoice.column.event' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'openapiInvoice.column.externalStatus' => ['Stato SDI / piattaforma', 'SDI / platform status', 'SDI- / Plattformstatus', 'Statut SDI / plateforme'],
            'openapiInvoice.column.fiscalId' => ['Identificativo fiscale', 'Fiscal ID', 'Steuernummer', 'Identifiant fiscal'],
            'openapiInvoice.column.httpStatus' => ['Stato HTTP', 'HTTP status', 'HTTP-Status', 'Statut HTTP'],
            'openapiInvoice.column.issueDate' => ['Data emissione', 'Issue date', 'Ausstellungsdatum', 'Date d\'émission'],
            'openapiInvoice.column.kind' => ['Tipo', 'Kind', 'Art', 'Nature'],
            'openapiInvoice.column.method' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'openapiInvoice.column.path' => ['Percorso', 'Path', 'Pfad', 'Chemin'],
            'openapiInvoice.column.received' => ['Ricevuta il', 'Received', 'Empfangen', 'Reçu le'],
            'openapiInvoice.column.services' => ['Servizi', 'Services', 'Dienste', 'Services'],
            'openapiInvoice.column.state' => ['Stato', 'State', 'Zustand', 'État'],
            'openapiInvoice.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'openapiInvoice.column.synced' => ['Ultimo allineamento', 'Last synchronised', 'Zuletzt synchronisiert', 'Dernière synchronisation'],
            'openapiInvoice.column.total' => ['Totale', 'Total', 'Total', 'Total'],
            'openapiInvoice.column.type' => ['Tipo', 'Type', 'Typ', 'Type'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'openapiInvoice.field.action' => ['Azione', 'Action', 'Aktion', 'Action'],
            'openapiInvoice.field.additionalText' => ['Testo aggiuntivo', 'Additional text', 'Zusatztext', 'Texte additionnel'],
            'openapiInvoice.field.advancedJson' => ['Altri campi (JSON)', 'Further members (JSON)', 'Weitere Felder (JSON)', 'Autres champs (JSON)'],
            'openapiInvoice.field.apiToken' => ['Token bearer di OpenAPI.com', 'OpenAPI.com bearer token', 'Bearer-Token von OpenAPI.com', 'Jeton bearer d\'OpenAPI.com'],
            'openapiInvoice.field.attempts' => ['Tentativi di invio', 'Transmission attempts', 'Übermittlungsversuche', 'Tentatives de transmission'],
            'openapiInvoice.field.autoSync' => ['Sincronizza le fatture in automatico', 'Synchronise invoices automatically', 'Rechnungen automatisch synchronisieren', 'Synchroniser les factures automatiquement'],
            'openapiInvoice.field.bindCallbacks' => ['Associa le callback al webhook', 'Bind the callbacks to the webhook', 'Callbacks an den Webhook binden', 'Associer les callbacks au webhook'],
            'openapiInvoice.field.cashPayment' => ['Pagamento in contanti', 'Cash payment', 'Barzahlung', 'Paiement en espèces'],
            'openapiInvoice.field.cashRegisterId' => ['ID registratore di cassa', 'Cash register ID', 'Kassen-ID', 'ID de la caisse'],
            'openapiInvoice.field.cashierId' => ['ID cassiere', 'Cashier ID', 'Kassierer-ID', 'ID du caissier'],
            'openapiInvoice.field.city' => ['Città', 'City', 'Ort', 'Ville'],
            'openapiInvoice.field.companyName' => ['Ragione sociale', 'Company name', 'Firmenname', 'Raison sociale'],
            'openapiInvoice.field.countries' => ['Paesi abilitati', 'Enabled countries', 'Aktivierte Länder', 'Pays activés'],
            'openapiInvoice.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'openapiInvoice.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'openapiInvoice.field.customerTaxCode' => ['Codice fiscale del cliente', 'Customer tax code', 'Steuernummer des Kunden', 'Code fiscal du client'],
            'openapiInvoice.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'openapiInvoice.field.discount' => ['Sconto', 'Discount', 'Rabatt', 'Remise'],
            'openapiInvoice.field.documentId' => ['ID documento', 'Document ID', 'Dokument-ID', 'ID du document'],
            'openapiInvoice.field.documentNumber' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro du document'],
            'openapiInvoice.field.documentType' => ['Tipo documento', 'Document type', 'Belegart', 'Type de document'],
            'openapiInvoice.field.documentsCount' => ['Numero di documenti', 'Number of documents', 'Anzahl Belege', 'Nombre de documents'],
            'openapiInvoice.field.electronicPayment' => ['Pagamento elettronico', 'Electronic payment', 'Elektronische Zahlung', 'Paiement électronique'],
            'openapiInvoice.field.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'openapiInvoice.field.enabled' => ['Integrazione attiva', 'Integration enabled', 'Integration aktiv', 'Intégration activée'],
            'openapiInvoice.field.environment' => ['Ambiente', 'Environment', 'Umgebung', 'Environnement'],
            'openapiInvoice.field.fiscalId' => ['Identificativo fiscale (P.IVA / CF)', 'Fiscal ID (VAT / tax code)', 'Steuernummer (USt-ID)', 'Identifiant fiscal (TVA / SIREN)'],
            'openapiInvoice.field.fisconlinePassword' => ['Password Fisconline / Entratel', 'Fisconline / Entratel password', 'Fisconline- / Entratel-Passwort', 'Mot de passe Fisconline / Entratel'],
            'openapiInvoice.field.fisconlinePin' => ['PIN Fisconline / Entratel', 'Fisconline / Entratel PIN', 'Fisconline- / Entratel-PIN', 'PIN Fisconline / Entratel'],
            'openapiInvoice.field.inactivityDate' => ['Data e ora', 'Date and time', 'Datum und Uhrzeit', 'Date et heure'],
            'openapiInvoice.field.invoiceDate' => ['Data fattura', 'Invoice date', 'Rechnungsdatum', 'Date de la facture'],
            'openapiInvoice.field.invoiceId' => ['ID fattura OpenAPI.com', 'OpenAPI.com invoice ID', 'Rechnungs-ID bei OpenAPI.com', 'ID de facture OpenAPI.com'],
            'openapiInvoice.field.invoiceIssuing' => ['Richiesta fattura', 'Invoice requested', 'Rechnung gewünscht', 'Facture demandée'],
            'openapiInvoice.field.issueDate' => ['Data emissione', 'Issue date', 'Ausstellungsdatum', 'Date d\'émission'],
            'openapiInvoice.field.legalForm' => ['Forma giuridica', 'Legal form', 'Rechtsform', 'Forme juridique'],
            'openapiInvoice.field.lotteryCode' => ['Codice lotteria', 'Lottery code', 'Lotteriecode', 'Code de loterie'],
            'openapiInvoice.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'openapiInvoice.field.newCashRegister' => ['Etichetta del nuovo registratore', 'Label of the new cash register', 'Bezeichnung der neuen Kasse', 'Libellé de la nouvelle caisse'],
            'openapiInvoice.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'openapiInvoice.field.offlineEnd' => ['Fine del periodo offline', 'End of the offline period', 'Ende der Offline-Phase', 'Fin de la période hors ligne'],
            'openapiInvoice.field.offlineStart' => ['Inizio del periodo offline', 'Start of the offline period', 'Beginn der Offline-Phase', 'Début de la période hors ligne'],
            'openapiInvoice.field.outageStartedAt' => ['Inizio del guasto', 'Outage started at', 'Beginn der Störung', 'Début de la panne'],
            'openapiInvoice.field.partialAmount' => ['Importo parziale', 'Partial amount', 'Teilbetrag', 'Montant partiel'],
            'openapiInvoice.field.paymentReport' => ['Report dei pagamenti (JSON)', 'Payment report (JSON)', 'Zahlungsreport (JSON)', 'Rapport de paiements (JSON)'],
            'openapiInvoice.field.pemSerial' => ['Seriale PEM', 'PEM serial', 'PEM-Seriennummer', 'Numéro de série PEM'],
            'openapiInvoice.field.place' => ['Luogo', 'Place', 'Ort', 'Lieu'],
            'openapiInvoice.field.previousPlatform' => ['Piattaforma precedente', 'Previous platform', 'Vorherige Plattform', 'Plateforme précédente'],
            'openapiInvoice.field.previousSiren' => ['SIREN della piattaforma precedente', 'SIREN of the previous platform', 'SIREN der vorherigen Plattform', 'SIREN de la plateforme précédente'],
            'openapiInvoice.field.proofOfAuthority' => ['Procura / mandato firmato (file)', 'Signed mandate (file)', 'Unterzeichnetes Mandat (Datei)', 'Mandat signé (fichier)'],
            'openapiInvoice.field.province' => ['Provincia', 'Province', 'Provinz', 'Province'],
            'openapiInvoice.field.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'openapiInvoice.field.quantityToReturn' => ['Quantità da rendere', 'Quantity to return', 'Rückgabemenge', 'Quantité à retourner'],
            'openapiInvoice.field.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'openapiInvoice.field.reasonCode' => ['Codice motivo', 'Reason code', 'Grundcode', 'Code motif'],
            'openapiInvoice.field.recipientCountry' => ['Paese del destinatario', 'Recipient country', 'Land des Empfängers', 'Pays du destinataire'],
            'openapiInvoice.field.recipientEmail' => ['E-mail del destinatario', 'Recipient email', 'E-Mail des Empfängers', 'E-mail du destinataire'],
            'openapiInvoice.field.recipientName' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'openapiInvoice.field.recipientVat' => ['Partita IVA del destinatario', 'Recipient VAT number', 'USt-ID des Empfängers', 'N° de TVA du destinataire'],
            'openapiInvoice.field.registeredAddress' => ['Sede legale', 'Registered address', 'Sitz', 'Siège social'],
            'openapiInvoice.field.remoteId' => ['ID OpenAPI.com', 'OpenAPI.com ID', 'OpenAPI.com-ID', 'ID OpenAPI.com'],
            'openapiInvoice.field.responseStatus' => ['Stato della risposta', 'Response status', 'Antwortstatus', 'Statut de la réponse'],
            'openapiInvoice.field.sdiFilename' => ['Nome file SDI', 'SDI file name', 'SDI-Dateiname', 'Nom de fichier SDI'],
            'openapiInvoice.field.sdiId' => ['ID SDI', 'SDI ID', 'SDI-ID', 'ID SDI'],
            'openapiInvoice.field.sdiMessage' => ['Messaggio SDI', 'SDI message', 'SDI-Meldung', 'Message SDI'],
            'openapiInvoice.field.sdiStatus' => ['Stato SDI', 'SDI status', 'SDI-Status', 'Statut SDI'],
            'openapiInvoice.field.sendNow' => ['Invia subito (senza coda)', 'Send now (skip the queue)', 'Sofort senden (ohne Warteschlange)', 'Envoyer maintenant (sans file)'],
            'openapiInvoice.field.senderCountry' => ['Paese del mittente', 'Sender country', 'Land des Absenders', 'Pays de l\'expéditeur'],
            'openapiInvoice.field.senderEmail' => ['E-mail del mittente', 'Sender email', 'E-Mail des Absenders', 'E-mail de l\'expéditeur'],
            'openapiInvoice.field.senderFiscalId' => ['Identificativo fiscale del mittente', 'Sender fiscal ID', 'Steuernummer des Absenders', 'Identifiant fiscal de l\'expéditeur'],
            'openapiInvoice.field.senderName' => ['Mittente', 'Sender', 'Absender', 'Expéditeur'],
            'openapiInvoice.field.signatoryEmail' => ['E-mail del firmatario', 'Signatory email', 'E-Mail des Unterzeichners', 'E-mail du signataire'],
            'openapiInvoice.field.signatoryName' => ['Nome del firmatario', 'Signatory first name', 'Vorname des Unterzeichners', 'Prénom du signataire'],
            'openapiInvoice.field.signatorySurname' => ['Cognome del firmatario', 'Signatory surname', 'Nachname des Unterzeichners', 'Nom du signataire'],
            'openapiInvoice.field.signatoryTitle' => ['Qualifica del firmatario', 'Signatory title', 'Funktion des Unterzeichners', 'Fonction du signataire'],
            'openapiInvoice.field.signaturePassword' => ['Password del servizio di firma', 'Signature service password', 'Passwort des Signaturdienstes', 'Mot de passe du service de signature'],
            'openapiInvoice.field.signatureUser' => ['Utente del servizio di firma', 'Signature service user', 'Benutzer des Signaturdienstes', 'Utilisateur du service de signature'],
            'openapiInvoice.field.startDate' => ['Data di inizio', 'Start date', 'Startdatum', 'Date de début'],
            'openapiInvoice.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'openapiInvoice.field.storeId' => ['ID punto vendita', 'Store ID', 'Verkaufsstellen-ID', 'ID du point de vente'],
            'openapiInvoice.field.storeLabels' => ['Punti vendita iniziali', 'Initial stores', 'Anfängliche Verkaufsstellen', 'Points de vente initiaux'],
            'openapiInvoice.field.streetAddress' => ['Indirizzo', 'Street address', 'Strasse', 'Adresse'],
            'openapiInvoice.field.streetNumber' => ['Numero civico', 'Street number', 'Hausnummer', 'Numéro'],
            'openapiInvoice.field.taxCode' => ['Codice fiscale', 'Tax code', 'Steuernummer', 'Code fiscal'],
            'openapiInvoice.field.taxRate' => ['Aliquota IVA %', 'VAT rate %', 'MwSt-Satz %', 'Taux de TVA %'],
            'openapiInvoice.field.ticketPayment' => ['Pagamento con buoni pasto', 'Meal voucher payment', 'Zahlung mit Essensgutscheinen', 'Paiement par titres-restaurant'],
            'openapiInvoice.field.ticketQuantity' => ['Numero buoni pasto', 'Number of meal vouchers', 'Anzahl Essensgutscheine', 'Nombre de titres-restaurant'],
            'openapiInvoice.field.timeout' => ['Timeout (secondi)', 'Timeout (seconds)', 'Timeout (Sekunden)', 'Délai d\'attente (secondes)'],
            'openapiInvoice.field.totalGross' => ['Totale con IVA', 'Total including tax', 'Total inkl. Steuer', 'Total TTC'],
            'openapiInvoice.field.totalNet' => ['Totale senza IVA', 'Total excluding tax', 'Total exkl. Steuer', 'Total HT'],
            'openapiInvoice.field.totalTax' => ['Totale IVA', 'Total tax', 'Steuer gesamt', 'Total TVA'],
            'openapiInvoice.field.transactionReport' => ['Report delle transazioni (JSON)', 'Transaction report (JSON)', 'Transaktionsreport (JSON)', 'Rapport de transactions (JSON)'],
            'openapiInvoice.field.typeCode' => ['Tipo di report', 'Report type', 'Reporttyp', 'Type de rapport'],
            'openapiInvoice.field.unitPrice' => ['Prezzo unitario', 'Unit price', 'Einzelpreis', 'Prix unitaire'],
            'openapiInvoice.field.vatAmount' => ['Importo IVA', 'VAT amount', 'MwSt-Betrag', 'Montant de TVA'],
            'openapiInvoice.field.vatId' => ['Partita IVA', 'VAT ID', 'USt-ID', 'N° de TVA'],
            'openapiInvoice.field.vatRate' => ['Aliquota / natura IVA', 'VAT rate / nature', 'MwSt-Satz / Art', 'Taux / nature de TVA'],
            'openapiInvoice.field.webhookUrl' => ['URL del webhook (da registrare presso OpenAPI.com)', 'Webhook URL (registered at OpenAPI.com)', 'Webhook-URL (bei OpenAPI.com registriert)', 'URL du webhook (enregistrée chez OpenAPI.com)'],
            'openapiInvoice.field.xml' => ['XML FatturaPA', 'FatturaPA XML', 'FatturaPA-XML', 'XML FatturaPA'],
            'openapiInvoice.field.xmlFile' => ['Oppure carica un file XML', 'Or upload an XML file', 'Oder XML-Datei hochladen', 'Ou téléverser un fichier XML'],
            'openapiInvoice.field.zipCode' => ['CAP', 'Postal code', 'Postleitzahl', 'Code postal'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function filters(): array
    {
        return [
            'openapiInvoice.filter.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'openapiInvoice.filter.direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'openapiInvoice.filter.documentNumber' => ['Numero documento', 'Document number', 'Belegnummer', 'Numéro du document'],
            'openapiInvoice.filter.kind' => ['Tipo di documento', 'Document kind', 'Dokumentart', 'Nature du document'],
            'openapiInvoice.filter.onlyFailed' => ['Solo chiamate fallite', 'Failed calls only', 'Nur fehlgeschlagene Aufrufe', 'Appels échoués uniquement'],
            'openapiInvoice.filter.state' => ['Stato', 'State', 'Zustand', 'État'],
            'openapiInvoice.filter.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'openapiInvoice.filter.type' => ['Tipo', 'Type', 'Typ', 'Type'],
        ];
    }

    /**
     * Labels of the enumerations the screens print (states, countries, document types, store actions...).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'openapiInvoice.state.QUEUED' => ['In coda', 'Queued', 'In Warteschlange', 'En file'],
            'openapiInvoice.state.NEW' => ['Nuova', 'New', 'Neu', 'Nouvelle'],
            'openapiInvoice.state.SENT' => ['Inviata', 'Sent', 'Gesendet', 'Envoyée'],
            'openapiInvoice.state.RECEIVED' => ['Ricevuta', 'Received', 'Empfangen', 'Reçue'],
            'openapiInvoice.state.DONE' => ['Completata', 'Done', 'Abgeschlossen', 'Terminée'],
            'openapiInvoice.state.ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'openapiInvoice.state.FAILED' => ['Invio fallito', 'Transmission failed', 'Übermittlung fehlgeschlagen', 'Transmission échouée'],
            'openapiInvoice.environment.sandbox' => ['Sandbox (test)', 'Sandbox (test)', 'Sandbox (Test)', 'Sandbox (test)'],
            'openapiInvoice.environment.production' => ['Produzione', 'Production', 'Produktion', 'Production'],
            'openapiInvoice.connection.unknown' => ['Non verificata', 'Not tested', 'Nicht getestet', 'Non testée'],
            'openapiInvoice.connection.connected' => ['Connessa', 'Connected', 'Verbunden', 'Connectée'],
            'openapiInvoice.connection.failed' => ['Connessione fallita', 'Connection failed', 'Verbindung fehlgeschlagen', 'Connexion échouée'],
            'openapiInvoice.country.IT' => ['Italia (SDI)', 'Italy (SDI)', 'Italien (SDI)', 'Italie (SDI)'],
            'openapiInvoice.country.FR' => ['Francia', 'France', 'Frankreich', 'France'],
            'openapiInvoice.country.DE' => ['Germania', 'Germany', 'Deutschland', 'Allemagne'],
            'openapiInvoice.country.BE' => ['Belgio', 'Belgium', 'Belgien', 'Belgique'],
            'openapiInvoice.country.WW' => ['Resto del mondo', 'Worldwide', 'Weltweit', 'Reste du monde'],
            'openapiInvoice.direction.incoming' => ['In entrata (passiva)', 'Incoming (purchase)', 'Eingehend (Einkauf)', 'Entrante (achat)'],
            'openapiInvoice.direction.outgoing' => ['In uscita (attiva)', 'Outgoing (sales)', 'Ausgehend (Verkauf)', 'Sortante (vente)'],
            'openapiInvoice.source.api' => ['API', 'API', 'API', 'API'],
            'openapiInvoice.source.webhook' => ['Callback', 'Callback', 'Callback', 'Callback'],
            'openapiInvoice.source.sync' => ['Sincronizzazione', 'Synchronisation', 'Synchronisation', 'Synchronisation'],
            'openapiInvoice.source.local' => ['Sistema', 'System', 'System', 'Système'],
            'openapiInvoice.receiptStatus.new' => ['Nuovo', 'New', 'Neu', 'Nouveau'],
            'openapiInvoice.receiptStatus.retry' => ['Nuovo tentativo', 'Retrying', 'Wiederholung', 'Nouvelle tentative'],
            'openapiInvoice.receiptStatus.submitted' => ['Trasmesso', 'Submitted', 'Übermittelt', 'Transmis'],
            'openapiInvoice.receiptStatus.ready' => ['Pronto', 'Ready', 'Bereit', 'Prêt'],
            'openapiInvoice.receiptStatus.failed' => ['Fallito', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'openapiInvoice.receiptStatus.voided' => ['Annullato', 'Voided', 'Storniert', 'Annulé'],
            'openapiInvoice.receiptStatus.waiting' => ['In attesa', 'Waiting', 'Wartend', 'En attente'],
            'openapiInvoice.receiptStatus.sent' => ['Inviato', 'Sent', 'Gesendet', 'Envoyé'],
            'openapiInvoice.receiptStatus.error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'openapiInvoice.receiptType.sale' => ['Vendita', 'Sale', 'Verkauf', 'Vente'],
            'openapiInvoice.receiptType.return' => ['Reso', 'Return', 'Rückgabe', 'Retour'],
            'openapiInvoice.receiptType.void' => ['Annullo', 'Void', 'Storno', 'Annulation'],
            'openapiInvoice.receiptKind.receipt' => ['Scontrino', 'Receipt', 'Beleg', 'Ticket'],
            'openapiInvoice.receiptKind.e-receipt' => ['Scontrino elettronico (RT / PEM)', 'E-receipt (RT / PEM)', 'Elektronischer Beleg (RT / PEM)', 'Ticket électronique (RT / PEM)'],
            'openapiInvoice.flag.customer_invoice' => ['Fatture attive', 'Sales invoices', 'Ausgangsrechnungen', 'Factures de vente'],
            'openapiInvoice.flag.supplier_invoice' => ['Fatture passive', 'Purchase invoices', 'Eingangsrechnungen', 'Factures d\'achat'],
            'openapiInvoice.flag.receipts' => ['Scontrini', 'Receipts', 'Belege', 'Tickets'],
            'openapiInvoice.flag.e_receipts' => ['Scontrini elettronici', 'E-receipts', 'Elektronische Belege', 'Tickets électroniques'],
            'openapiInvoice.flag.legal_storage' => ['Conservazione sostitutiva', 'Legal storage', 'Rechtskonforme Archivierung', 'Conservation légale'],
            'openapiInvoice.flag.inactive' => ['Non attiva', 'Inactive', 'Inaktiv', 'Inactive'],
            'openapiInvoice.flag.simulated' => ['Simulata', 'Simulated', 'Simuliert', 'Simulée'],
            'openapiInvoice.flag.queuedWindow' => ['In coda (23:55-00:00)', 'Queued (23:55-00:00)', 'In Warteschlange (23:55-00:00)', 'En file (23:55-00:00)'],
            'openapiInvoice.frStatus.accepted' => ['Accettata', 'Accepted', 'Akzeptiert', 'Acceptée'],
            'openapiInvoice.frStatus.in_process' => ['In elaborazione', 'In process', 'In Bearbeitung', 'En cours de traitement'],
            'openapiInvoice.frStatus.partially_accepted' => ['Accettata parzialmente', 'Partially accepted', 'Teilweise akzeptiert', 'Partiellement acceptée'],
            'openapiInvoice.frStatus.disputed' => ['Contestata', 'Disputed', 'Beanstandet', 'Contestée'],
            'openapiInvoice.frStatus.rejected' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'openapiInvoice.frStatus.payment_sent' => ['Pagamento inviato', 'Payment sent', 'Zahlung gesendet', 'Paiement envoyé'],
            'openapiInvoice.frReason.not_recognized' => ['Non riconosciuta', 'Not recognised', 'Nicht erkannt', 'Non reconnue'],
            'openapiInvoice.frReason.reference' => ['Riferimento errato', 'Wrong reference', 'Falsche Referenz', 'Référence erronée'],
            'openapiInvoice.frReason.legal' => ['Motivo legale', 'Legal reason', 'Rechtlicher Grund', 'Motif légal'],
            'openapiInvoice.frReason.receiver_unknown' => ['Destinatario sconosciuto', 'Receiver unknown', 'Empfänger unbekannt', 'Destinataire inconnu'],
            'openapiInvoice.frReason.quality' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],
            'openapiInvoice.frReason.delivery' => ['Consegna', 'Delivery', 'Lieferung', 'Livraison'],
            'openapiInvoice.frReason.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'openapiInvoice.frReason.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'openapiInvoice.frReason.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'openapiInvoice.frReason.payment_terms' => ['Condizioni di pagamento', 'Payment terms', 'Zahlungsbedingungen', 'Conditions de paiement'],
            'openapiInvoice.frReason.not_registered' => ['Non registrata', 'Not registered', 'Nicht registriert', 'Non enregistrée'],
            'openapiInvoice.frReason.financial' => ['Motivo finanziario', 'Financial reason', 'Finanzieller Grund', 'Motif financier'],
            'openapiInvoice.frReason.other' => ['Altro', 'Other', 'Sonstiges', 'Autre'],
            'openapiInvoice.documentType.380' => ['Fattura commerciale', 'Commercial invoice', 'Handelsrechnung', 'Facture commerciale'],
            'openapiInvoice.documentType.384' => ['Fattura rettificativa', 'Corrected invoice', 'Korrigierte Rechnung', 'Facture rectificative'],
            'openapiInvoice.documentType.386' => ['Fattura di acconto', 'Prepayment invoice', 'Anzahlungsrechnung', 'Facture d\'acompte'],
            'openapiInvoice.documentType.389' => ['Autofattura', 'Self-billed invoice', 'Gutschriftsverfahren', 'Autofacturation'],
            'openapiInvoice.documentType.393' => ['Fattura di factoring', 'Factored invoice', 'Factoring-Rechnung', 'Facture d\'affacturage'],
            'openapiInvoice.documentType.472' => ['Fattura di fornitore di servizi', 'Service provider invoice', 'Rechnung eines Dienstleisters', 'Facture de prestataire'],
            'openapiInvoice.documentType.381' => ['Nota di credito', 'Credit note', 'Gutschrift', 'Avoir'],
            'openapiInvoice.documentType.261' => ['Nota di credito autofatturata', 'Self-billed credit note', 'Gutschrift (Selbstfakturierung)', 'Avoir autofacturé'],
            'openapiInvoice.documentType.262' => ['Nota di credito consolidata', 'Consolidated credit note', 'Sammelgutschrift', 'Avoir consolidé'],
            'openapiInvoice.documentType.396' => ['Nota di credito di factoring', 'Factored credit note', 'Factoring-Gutschrift', 'Avoir d\'affacturage'],
            'openapiInvoice.documentType.503' => ['Documento di conferma', 'Confirmation document', 'Bestätigungsdokument', 'Document de confirmation'],
            'openapiInvoice.storeAction.close' => ['Chiusura giornaliera', 'Close', 'Tagesabschluss', 'Clôture'],
            'openapiInvoice.storeAction.emergency-report' => ['Segnalazione di emergenza', 'Emergency report', 'Notfallmeldung', 'Signalement d\'urgence'],
            'openapiInvoice.storeAction.offline-communication' => ['Comunicazione di periodo offline', 'Offline communication', 'Offline-Mitteilung', 'Communication hors ligne'],
            'openapiInvoice.storeAction.inactivity-communication' => ['Comunicazione di inattività', 'Inactivity communication', 'Inaktivitätsmitteilung', 'Communication d\'inactivité'],
            'openapiInvoice.discardReason.pem-hardware-problems' => ['Problemi hardware del PEM', 'PEM hardware problems', 'Hardwareprobleme des PEM', 'Problèmes matériels du PEM'],
            'openapiInvoice.discardReason.pem-software-problems' => ['Problemi software del PEM', 'PEM software problems', 'Softwareprobleme des PEM', 'Problèmes logiciels du PEM'],
            'openapiInvoice.discardReason.pem-communication-problems' => ['Problemi di comunicazione del PEM', 'PEM communication problems', 'Kommunikationsprobleme des PEM', 'Problèmes de communication du PEM'],
            'openapiInvoice.discardReason.pem-lifecycle-end' => ['Fine vita del PEM', 'End of PEM lifecycle', 'Ende der PEM-Lebensdauer', 'Fin de vie du PEM'],
            'openapiInvoice.discardReason.contract-terminated' => ['Contratto terminato', 'Contract terminated', 'Vertrag beendet', 'Contrat résilié'],
            'openapiInvoice.discardReason.integrity-failure' => ['Violazione di integrità', 'Integrity failure', 'Integritätsverletzung', 'Défaut d\'intégrité'],
            'openapiInvoice.discardReason.other' => ['Altro', 'Other', 'Sonstiges', 'Autre'],
            'openapiInvoice.webhookStatus.received' => ['Ricevuta', 'Received', 'Empfangen', 'Reçu'],
            'openapiInvoice.webhookStatus.processed' => ['Elaborata', 'Processed', 'Verarbeitet', 'Traité'],
            'openapiInvoice.webhookStatus.ignored' => ['Ignorata', 'Ignored', 'Ignoriert', 'Ignoré'],
            'openapiInvoice.webhookStatus.failed' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'openapiInvoice.typeCode.IN' => ['Iniziale (IN)', 'Initial (IN)', 'Erstmeldung (IN)', 'Initial (IN)'],
            'openapiInvoice.typeCode.RE' => ['Rettifica (RE)', 'Rectification (RE)', 'Berichtigung (RE)', 'Rectificatif (RE)'],
            'openapiInvoice.ereportKind.report' => ['Report', 'Report', 'Report', 'Rapport'],
            'openapiInvoice.ereportKind.payment_received' => ['Pagamento ricevuto', 'Payment received', 'Zahlungseingang', 'Paiement reçu'],
            'openapiInvoice.ereportKind.payment_notification' => ['Notifica di pagamento', 'Payment notification', 'Zahlungsmitteilung', 'Notification de paiement'],
            'openapiInvoice.log.noResponse' => ['Nessuna risposta', 'No response', 'Keine Antwort', 'Aucune réponse'],
            'openapiInvoice.diagnostics.ok' => ['raggiungibile', 'reachable', 'erreichbar', 'joignable'],
            'openapiInvoice.diagnostics.configurations' => ['aziende registrate', 'registered companies', 'registrierte Unternehmen', 'entreprises enregistrées'],
            'openapiInvoice.validation.valid' => ['XML valido', 'XML is valid', 'XML ist gültig', 'XML valide'],
            'openapiInvoice.validation.invalid' => ['XML rifiutato dalla validazione', 'XML refused by the validation', 'XML von der Validierung abgelehnt', 'XML refusé par la validation'],
            'openapiInvoice.tab.apiCalls' => ['Chiamate API', 'API calls', 'API-Aufrufe', 'Appels API'],
            'openapiInvoice.tab.webhooks' => ['Callback ricevute', 'Callbacks received', 'Empfangene Callbacks', 'Callbacks reçus'],
            'openapiInvoice.kpi.apiCalls' => ['Chiamate API (24 h)', 'API calls (24 h)', 'API-Aufrufe (24 h)', 'Appels API (24 h)'],
            'openapiInvoice.kpi.apiCallsFailed' => ['Fallite', 'Failed', 'Fehlgeschlagen', 'Échoués'],
            'openapiInvoice.kpi.cashiers' => ['Cassieri', 'Cashiers', 'Kassierer', 'Caissiers'],
            'openapiInvoice.kpi.configurations' => ['Aziende registrate', 'Registered companies', 'Registrierte Unternehmen', 'Entreprises enregistrées'],
            'openapiInvoice.kpi.failed' => ['Fatture in errore', 'Failed invoices', 'Fehlerhafte Rechnungen', 'Factures en erreur'],
            'openapiInvoice.kpi.inFlight' => ['Fatture in corso', 'Invoices in flight', 'Rechnungen in Bearbeitung', 'Factures en cours'],
            'openapiInvoice.kpi.webhooks' => ['Callback ricevute', 'Callbacks received', 'Empfangene Callbacks', 'Callbacks reçus'],
            'openapiInvoice.kpi.webhooksFailed' => ['Fallite', 'Failed', 'Fehlgeschlagen', 'Échoués'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sections(): array
    {
        return [
            'openapiInvoice.section.cashiers' => ['Cassieri', 'Cashiers', 'Kassierer', 'Caissiers'],
            'openapiInvoice.section.connection' => ['Connessione a OpenAPI.com', 'Connection to OpenAPI.com', 'Verbindung zu OpenAPI.com', 'Connexion à OpenAPI.com'],
            'openapiInvoice.section.diagnostics' => ['Diagnostica della connessione', 'Connection diagnostics', 'Verbindungsdiagnose', 'Diagnostic de connexion'],
            'openapiInvoice.section.frResponse' => ['Risposta dell\'acquirente (Francia)', 'Buyer response (France)', 'Antwort des Käufers (Frankreich)', 'Réponse de l\'acheteur (France)'],
            'openapiInvoice.section.invoicesByState' => ['Fatture per stato', 'Invoices by state', 'Rechnungen nach Zustand', 'Factures par état'],
            'openapiInvoice.section.lines' => ['Righe', 'Lines', 'Positionen', 'Lignes'],
            'openapiInvoice.section.newEreport' => ['Nuovo report di e-reporting', 'New e-reporting report', 'Neuer E-Reporting-Report', 'Nouveau rapport d\'e-reporting'],
            'openapiInvoice.section.parties' => ['Mittente e destinatario', 'Sender and recipient', 'Absender und Empfänger', 'Expéditeur et destinataire'],
            'openapiInvoice.section.paymentNotification' => ['Notifica di pagamento', 'Payment notification', 'Zahlungsmitteilung', 'Notification de paiement'],
            'openapiInvoice.section.payments' => ['Pagamenti', 'Payments', 'Zahlungen', 'Paiements'],
            'openapiInvoice.section.rawDetails' => ['Dettagli grezzi', 'Raw details', 'Rohdaten', 'Détails bruts'],
            'openapiInvoice.section.receiptsAuthentication' => ['Credenziali Agenzia delle Entrate', 'Agenzia delle Entrate credentials', 'Zugangsdaten der Agenzia delle Entrate', 'Identifiants Agenzia delle Entrate'],
            'openapiInvoice.section.receiptsByStatus' => ['Scontrini per stato', 'Receipts by status', 'Belege nach Status', 'Tickets par statut'],
            'openapiInvoice.section.request' => ['Richiesta', 'Request', 'Anfrage', 'Requête'],
            'openapiInvoice.section.response' => ['Risposta', 'Response', 'Antwort', 'Réponse'],
            'openapiInvoice.section.storeActions' => ['Azioni sui punti vendita', 'Store actions', 'Aktionen der Verkaufsstellen', 'Actions des points de vente'],
            'openapiInvoice.section.storeEvents' => ['Registro delle azioni', 'Store event journal', 'Ereignisjournal der Verkaufsstellen', 'Journal des événements des points de vente'],
            'openapiInvoice.section.timeline' => ['Cronologia degli stati', 'Status timeline', 'Statusverlauf', 'Historique des statuts'],
            'openapiInvoice.section.webhook' => ['Webhook e callback', 'Webhook and callbacks', 'Webhook und Callbacks', 'Webhook et callbacks'],
            'openapiInvoice.title.annuaire' => ['Registrazione all\'Annuaire', 'Annuaire registration', 'Annuaire-Registrierung', 'Inscription à l\'Annuaire'],
            'openapiInvoice.title.discardStore' => ['Dismissione del punto vendita', 'Discard the store', 'Verkaufsstelle ausser Betrieb nehmen', 'Mise hors service du point de vente'],
            'openapiInvoice.title.editConfiguration' => ['Servizi abilitati', 'Enabled services', 'Aktivierte Dienste', 'Services activés'],
            'openapiInvoice.title.foreign' => ['Fattura UE / mondo', 'EU / worldwide invoice', 'EU- / Welt-Rechnung', 'Facture UE / monde'],
            'openapiInvoice.title.issueReceipt' => ['Emissione scontrino', 'Issue receipt', 'Beleg ausstellen', 'Émission d\'un ticket'],
            'openapiInvoice.title.rawCall' => ['Chiamata API', 'API call', 'API-Aufruf', 'Appel API'],
            'openapiInvoice.title.rawEvent' => ['Dettaglio grezzo', 'Raw detail', 'Rohdetail', 'Détail brut'],
            'openapiInvoice.title.registerCompany' => ['Registrazione azienda su OpenAPI.com', 'Register company at OpenAPI.com', 'Unternehmen bei OpenAPI.com registrieren', 'Enregistrement de l\'entreprise chez OpenAPI.com'],
            'openapiInvoice.title.returnItems' => ['Reso di articoli', 'Return items', 'Artikel zurückgeben', 'Retour d\'articles'],
            'openapiInvoice.title.stores' => ['Punti vendita e registratori', 'Stores and cash registers', 'Verkaufsstellen und Kassen', 'Points de vente et caisses'],
            'openapiInvoice.title.xml.validate' => ['Validazione XML', 'XML validation', 'XML-Validierung', 'Validation XML'],
            'openapiInvoice.title.xml.send' => ['Invio fattura al SDI', 'Send invoice to SDI', 'Rechnung an SDI senden', 'Envoi de la facture au SDI'],
            'openapiInvoice.title.xml.import' => ['Importazione fattura esterna', 'Import external invoice', 'Externe Rechnung importieren', 'Import d\'une facture externe'],
            'openapiInvoice.title.xml.simulate' => ['Simulazione fattura fornitore (sandbox)', 'Supplier invoice simulation (sandbox)', 'Simulation einer Lieferantenrechnung (Sandbox)', 'Simulation d\'une facture fournisseur (sandbox)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hints(): array
    {
        return [
            'openapiInvoice.hint.advancedJson' => ['Membri aggiuntivi dell\'API (condizioni di pagamento, riepilogo IVA, riferimenti), come oggetto JSON.', 'Further members of the API (payment means, tax subtotals, references) as a JSON object.', 'Weitere Felder der API (Zahlungsmittel, Steuerzwischensummen, Referenzen) als JSON-Objekt.', 'Autres membres de l\'API (moyens de paiement, sous-totaux de TVA, références) sous forme d\'objet JSON.'],
            'openapiInvoice.hint.configurations' => ['Le aziende registrate presso OpenAPI.com per paese: servizi abilitati, callback, punti vendita e Annuaire.', 'Companies registered at OpenAPI.com per country: enabled services, callbacks, stores and Annuaire.', 'Bei OpenAPI.com registrierte Unternehmen pro Land: aktivierte Dienste, Callbacks, Verkaufsstellen und Annuaire.', 'Entreprises enregistrées chez OpenAPI.com par pays : services activés, callbacks, points de vente et Annuaire.'],
            'openapiInvoice.hint.dashboard' => ['Stato dell\'integrazione con OpenAPI.com: fatture in corso e in errore, scontrini, callback e chiamate API.', 'State of the OpenAPI.com integration: invoices in flight and failed, receipts, callbacks and API calls.', 'Stand der OpenAPI.com-Integration: laufende und fehlerhafte Rechnungen, Belege, Callbacks und API-Aufrufe.', 'État de l\'intégration OpenAPI.com : factures en cours et en erreur, tickets, callbacks et appels API.'],
            'openapiInvoice.hint.discardStore' => ['Il punto vendita e il suo PEM vengono dismessi presso l\'Agenzia delle Entrate. L\'operazione non è reversibile.', 'The store and its PEM are decommissioned at the Agenzia delle Entrate. This cannot be undone.', 'Die Verkaufsstelle und ihr PEM werden bei der Agenzia delle Entrate ausser Betrieb genommen. Das lässt sich nicht rückgängig machen.', 'Le point de vente et son PEM sont mis hors service auprès de l\'Agenzia delle Entrate. Cette opération est irréversible.'],
            'openapiInvoice.hint.invoices' => ['Fatture elettroniche trasmesse e ricevute tramite SDI, PEPPOL e le piattaforme europee, con cronologia degli stati.', 'Electronic invoices sent and received through SDI, PEPPOL and the European platforms, with the status timeline.', 'Über SDI, PEPPOL und die europäischen Plattformen gesendete und empfangene E-Rechnungen mit Statusverlauf.', 'Factures électroniques envoyées et reçues via SDI, PEPPOL et les plateformes européennes, avec l\'historique des statuts.'],
            'openapiInvoice.hint.logs' => ['Verifica le chiamate all\'API e le callback ricevute, ispeziona le risposte di errore e rielabora quelle fallite.', 'Audit the API calls and the callbacks received, inspect the error answers and reprocess the failed ones.', 'Prüfen Sie API-Aufrufe und empfangene Callbacks, untersuchen Sie Fehlerantworten und verarbeiten Sie fehlgeschlagene erneut.', 'Auditez les appels API et les callbacks reçus, inspectez les réponses d\'erreur et retraitez ceux qui ont échoué.'],
            'openapiInvoice.hint.paymentNotification' => ['Comunica alla piattaforma francese che una fattura è stata pagata, con l\'ID OpenAPI.com o il numero del documento.', 'Tell the French platform an invoice was paid, by its OpenAPI.com ID or its document number.', 'Melden Sie der französischen Plattform, dass eine Rechnung bezahlt wurde, mit der OpenAPI.com-ID oder der Belegnummer.', 'Indiquez à la plateforme française qu\'une facture a été payée, avec l\'ID OpenAPI.com ou le numéro du document.'],
            'openapiInvoice.hint.production' => ['Ambiente di produzione: le fatture e gli scontrini inviati hanno valore fiscale.', 'Production environment: the invoices and receipts you send have fiscal effect.', 'Produktionsumgebung: gesendete Rechnungen und Belege haben steuerliche Wirkung.', 'Environnement de production : les factures et tickets envoyés ont une valeur fiscale.'],
            'openapiInvoice.hint.receipts' => ['Scontrini (IT-receipts) e scontrini elettronici (IT-e-receipts): emissione, storico, resi e annulli.', 'Receipts (IT-receipts) and e-receipts (IT-e-receipts): issue, history, returns and voids.', 'Belege (IT-receipts) und elektronische Belege (IT-e-receipts): Ausstellung, Verlauf, Rückgaben und Stornos.', 'Tickets (IT-receipts) et tickets électroniques (IT-e-receipts) : émission, historique, retours et annulations.'],
            'openapiInvoice.hint.receiptsAuthentication' => ['Le credenziali Fisconline / Entratel servono a OpenAPI.com per trasmettere i corrispettivi; non vengono mai memorizzate qui.', 'The Fisconline / Entratel credentials let OpenAPI.com transmit the receipts; they are never stored here.', 'Mit den Fisconline- / Entratel-Zugangsdaten übermittelt OpenAPI.com die Belege; sie werden hier nie gespeichert.', 'Les identifiants Fisconline / Entratel permettent à OpenAPI.com de transmettre les tickets ; ils ne sont jamais stockés ici.'],
            'openapiInvoice.hint.reportJson' => ['Almeno uno dei due report è obbligatorio. Struttura come da specifica FR-ereporting.', 'At least one of the two reports is required. Structure as in the FR-ereporting specification.', 'Mindestens einer der beiden Reports ist erforderlich. Struktur gemäss FR-ereporting-Spezifikation.', 'Au moins l\'un des deux rapports est obligatoire. Structure conforme à la spécification FR-ereporting.'],
            'openapiInvoice.hint.reporting' => ['E-reporting francese: report delle transazioni e dei pagamenti, e notifiche di pagamento delle fatture.', 'French e-reporting: transaction and payment reports, and payment notifications of invoices.', 'Französisches E-Reporting: Transaktions- und Zahlungsreports sowie Zahlungsmitteilungen zu Rechnungen.', 'E-reporting français : rapports de transactions et de paiements, et notifications de paiement des factures.'],
            'openapiInvoice.hint.returnItems' => ['Indica la quantità da rendere per ogni articolo: reso parziale o totale.', 'Enter the quantity to return for each item: partial or total return.', 'Geben Sie je Artikel die Rückgabemenge an: teilweise oder vollständige Rückgabe.', 'Indiquez la quantité à retourner pour chaque article : retour partiel ou total.'],
            'openapiInvoice.hint.sandbox' => ['Ambiente sandbox: i documenti sono di prova e non vengono trasmessi alle autorità.', 'Sandbox environment: documents are for testing and are not sent to the authorities.', 'Sandbox-Umgebung: Die Dokumente dienen Testzwecken und werden nicht an Behörden übermittelt.', 'Environnement sandbox : les documents sont des essais et ne sont pas transmis aux autorités.'],
            'openapiInvoice.hint.secretOnce' => ['Copia ora il nuovo segreto: non viene mostrato di nuovo. Poi associa di nuovo le callback delle aziende.', 'Copy the new secret now: it is not shown again. Then bind the callbacks of the companies again.', 'Kopieren Sie das neue Secret jetzt: Es wird nicht noch einmal angezeigt. Binden Sie danach die Callbacks der Unternehmen erneut.', 'Copiez maintenant le nouveau secret : il n\'est plus affiché ensuite. Associez ensuite à nouveau les callbacks des entreprises.'],
            'openapiInvoice.hint.settings' => ['Token bearer, ambiente e paesi abilitati per OpenAPI.com Invoice. Il token è cifrato e non viene mai mostrato.', 'Bearer token, environment and enabled countries for OpenAPI.com Invoice. The token is encrypted and never shown.', 'Bearer-Token, Umgebung und aktivierte Länder für OpenAPI.com Invoice. Das Token wird verschlüsselt und nie angezeigt.', 'Jeton bearer, environnement et pays activés pour OpenAPI.com Invoice. Le jeton est chiffré et jamais affiché.'],
            'openapiInvoice.hint.signature' => ['Le credenziali del servizio di firma valgono solo per l\'invio immediato: non vengono messe in coda né memorizzate.', 'The signature service credentials only apply to an immediate send: they are never queued or stored.', 'Die Zugangsdaten des Signaturdienstes gelten nur für den sofortigen Versand: Sie werden nie eingereiht oder gespeichert.', 'Les identifiants du service de signature ne valent que pour l\'envoi immédiat : ils ne sont jamais mis en file ni stockés.'],
            'openapiInvoice.hint.simulate' => ['Solo sandbox: simula l\'arrivo di una fattura passiva per l\'identificativo fiscale indicato.', 'Sandbox only: simulates an incoming supplier invoice for the fiscal ID.', 'Nur Sandbox: simuliert den Eingang einer Lieferantenrechnung für die angegebene Steuernummer.', 'Sandbox uniquement : simule l\'arrivée d\'une facture fournisseur pour l\'identifiant fiscal indiqué.'],
            'openapiInvoice.hint.storeActions' => ['Chiusura, segnalazione di emergenza e comunicazioni di un punto vendita, registrate nel giornale degli eventi.', 'Close, emergency report and communications of a store, kept in the event journal.', 'Abschluss, Notfallmeldung und Mitteilungen einer Verkaufsstelle, im Ereignisjournal festgehalten.', 'Clôture, signalement d\'urgence et communications d\'un point de vente, consignés dans le journal des événements.'],
            'openapiInvoice.hint.storeLabels' => ['Etichette separate da virgola.', 'Labels separated by commas.', 'Durch Komma getrennte Bezeichnungen.', 'Libellés séparés par des virgules.'],
            'openapiInvoice.hint.stores' => ['Cassieri e punti vendita del flusso degli scontrini elettronici (RT / PEM).', 'Cashiers and stores of the e-receipt flow (RT / PEM).', 'Kassierer und Verkaufsstellen des Flusses der elektronischen Belege (RT / PEM).', 'Caissiers et points de vente du flux des tickets électroniques (RT / PEM).'],
            'openapiInvoice.hint.webhook' => ['OpenAPI.com richiama questo indirizzo a ogni cambio di stato. Le callback sono autenticate con un segreto inviato nell\'intestazione X-Webhook-Secret.', 'OpenAPI.com calls this address on every status change. The callbacks are authenticated with a secret sent in the X-Webhook-Secret header.', 'OpenAPI.com ruft diese Adresse bei jeder Statusänderung auf. Die Callbacks werden mit einem Secret im Header X-Webhook-Secret authentifiziert.', 'OpenAPI.com appelle cette adresse à chaque changement de statut. Les callbacks sont authentifiés par un secret envoyé dans l\'en-tête X-Webhook-Secret.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notices(): array
    {
        return [
            'openapiInvoice.empty.apiLogs' => ['Nessuna chiamata registrata.', 'No call recorded.', 'Kein Aufruf protokolliert.', 'Aucun appel enregistré.'],
            'openapiInvoice.empty.cashiers' => ['Nessun cassiere.', 'No cashier.', 'Kein Kassierer.', 'Aucun caissier.'],
            'openapiInvoice.empty.configurations' => ['Nessuna azienda registrata.', 'No registered company.', 'Kein registriertes Unternehmen.', 'Aucune entreprise enregistrée.'],
            'openapiInvoice.empty.ereports' => ['Nessun report.', 'No report.', 'Kein Report.', 'Aucun rapport.'],
            'openapiInvoice.empty.invoices' => ['Nessuna fattura.', 'No invoice.', 'Keine Rechnung.', 'Aucune facture.'],
            'openapiInvoice.empty.notConfigured' => ['L\'integrazione con OpenAPI.com non è ancora configurata: inserisci il token e attiva l\'integrazione.', 'The OpenAPI.com integration is not configured yet: enter the token and enable the integration.', 'Die OpenAPI.com-Integration ist noch nicht konfiguriert: Token eingeben und Integration aktivieren.', 'L\'intégration OpenAPI.com n\'est pas encore configurée : saisissez le jeton et activez l\'intégration.'],
            'openapiInvoice.empty.receipts' => ['Nessuno scontrino.', 'No receipt.', 'Kein Beleg.', 'Aucun ticket.'],
            'openapiInvoice.empty.returnable' => ['Nessun articolo rendibile.', 'Nothing can be returned.', 'Keine rückgabefähigen Artikel.', 'Aucun article retournable.'],
            'openapiInvoice.empty.storeEvents' => ['Nessun evento.', 'No event.', 'Kein Ereignis.', 'Aucun événement.'],
            'openapiInvoice.empty.stores' => ['Nessun punto vendita.', 'No store.', 'Keine Verkaufsstelle.', 'Aucun point de vente.'],
            'openapiInvoice.empty.webhooks' => ['Nessuna callback ricevuta.', 'No callback received.', 'Kein Callback empfangen.', 'Aucun callback reçu.'],
            'openapiInvoice.notice.queueWindow' => ['Tra le 23:55 e le 00:00 (ora di Roma) l\'Agenzia delle Entrate non accetta scontrini: quelli emessi in questa finestra restano in coda e vengono trasmessi dopo la mezzanotte.', 'Between 23:55 and 00:00 (Rome time) the Agenzia delle Entrate does not accept receipts: those issued in this window are queued and transmitted after midnight.', 'Zwischen 23:55 und 00:00 Uhr (Zeit von Rom) nimmt die Agenzia delle Entrate keine Belege an: In diesem Fenster ausgestellte Belege werden eingereiht und nach Mitternacht übermittelt.', 'Entre 23h55 et 00h00 (heure de Rome), l\'Agenzia delle Entrate n\'accepte pas les tickets : ceux émis dans cette fenêtre sont mis en file et transmis après minuit.'],
            'openapiInvoice.notice.queueWindowActive' => ['Finestra di accodamento attiva: lo scontrino sarà trasmesso dopo la mezzanotte.', 'Queue window active: the receipt will be transmitted after midnight.', 'Warteschlangenfenster aktiv: Der Beleg wird nach Mitternacht übermittelt.', 'Fenêtre de mise en file active : le ticket sera transmis après minuit.'],
            'openapiInvoice.placeholder.apiToken' => ['Incolla il token bearer', 'Paste the bearer token', 'Bearer-Token einfügen', 'Collez le jeton bearer'],
            'openapiInvoice.placeholder.secretStored' => ['Token memorizzato: lascia vuoto per mantenerlo', 'Token stored: leave empty to keep it', 'Token gespeichert: leer lassen, um es zu behalten', 'Jeton enregistré : laissez vide pour le conserver'],
            'openapiInvoice.confirm.deleteCashier' => ['Eliminare il cassiere?', 'Delete the cashier?', 'Kassierer löschen?', 'Supprimer le caissier ?'],
            'openapiInvoice.confirm.deleteConfiguration' => ['Eliminare la configurazione dell\'azienda presso OpenAPI.com?', 'Delete the company configuration at OpenAPI.com?', 'Unternehmenskonfiguration bei OpenAPI.com löschen?', 'Supprimer la configuration de l\'entreprise chez OpenAPI.com ?'],
            'openapiInvoice.confirm.rotateSecret' => ['Rigenerare il segreto? Le callback andranno associate di nuovo.', 'Rotate the secret? The callbacks must be bound again.', 'Secret erneuern? Die Callbacks müssen erneut gebunden werden.', 'Régénérer le secret ? Les callbacks devront être associés à nouveau.'],
            'openapiInvoice.confirm.voidReceipt' => ['Annullare lo scontrino?', 'Void the receipt?', 'Beleg stornieren?', 'Annuler le ticket ?'],
            'openapiInvoice.confirm.withdrawAnnuaire' => ['Ritirare la registrazione all\'Annuaire?', 'Withdraw the Annuaire registration?', 'Annuaire-Registrierung zurückziehen?', 'Retirer l\'inscription à l\'Annuaire ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function toasts(): array
    {
        return [
            'openapiInvoice.toast.annuaireSaved' => ['Registrazione all\'Annuaire inviata.', 'Annuaire registration submitted.', 'Annuaire-Registrierung gesendet.', 'Inscription à l\'Annuaire envoyée.'],
            'openapiInvoice.toast.annuaireWithdrawn' => ['Registrazione all\'Annuaire ritirata.', 'Annuaire registration withdrawn.', 'Annuaire-Registrierung zurückgezogen.', 'Inscription à l\'Annuaire retirée.'],
            'openapiInvoice.toast.callbacksBound' => ['Callback associate al webhook.', 'Callbacks bound to the webhook.', 'Callbacks an den Webhook gebunden.', 'Callbacks associés au webhook.'],
            'openapiInvoice.toast.cashierCreated' => ['Cassiere creato.', 'Cashier created.', 'Kassierer angelegt.', 'Caissier créé.'],
            'openapiInvoice.toast.cashierDeleted' => ['Cassiere eliminato.', 'Cashier deleted.', 'Kassierer gelöscht.', 'Caissier supprimé.'],
            'openapiInvoice.toast.configurationCreated' => ['Azienda registrata su OpenAPI.com.', 'Company registered at OpenAPI.com.', 'Unternehmen bei OpenAPI.com registriert.', 'Entreprise enregistrée chez OpenAPI.com.'],
            'openapiInvoice.toast.configurationDeleted' => ['Configurazione eliminata.', 'Configuration deleted.', 'Konfiguration gelöscht.', 'Configuration supprimée.'],
            'openapiInvoice.toast.connectionTested' => ['Verifica della connessione completata.', 'Connection test completed.', 'Verbindungstest abgeschlossen.', 'Test de connexion terminé.'],
            'openapiInvoice.toast.ereportSubmitted' => ['Report inviato.', 'Report submitted.', 'Report gesendet.', 'Rapport envoyé.'],
            'openapiInvoice.toast.invoiceImported' => ['Fattura importata.', 'Invoice imported.', 'Rechnung importiert.', 'Facture importée.'],
            'openapiInvoice.toast.invoiceQueued' => ['Fattura messa in coda per la trasmissione.', 'Invoice queued for transmission.', 'Rechnung zur Übermittlung eingereiht.', 'Facture mise en file pour transmission.'],
            'openapiInvoice.toast.invoiceSent' => ['Fattura trasmessa.', 'Invoice transmitted.', 'Rechnung übermittelt.', 'Facture transmise.'],
            'openapiInvoice.toast.invoiceSimulated' => ['Fattura fornitore simulata.', 'Supplier invoice simulated.', 'Lieferantenrechnung simuliert.', 'Facture fournisseur simulée.'],
            'openapiInvoice.toast.paymentNotified' => ['Pagamento notificato.', 'Payment notified.', 'Zahlung gemeldet.', 'Paiement notifié.'],
            'openapiInvoice.toast.receiptIssued' => ['Scontrino emesso.', 'Receipt issued.', 'Beleg ausgestellt.', 'Ticket émis.'],
            'openapiInvoice.toast.receiptReturned' => ['Reso registrato.', 'Return registered.', 'Rückgabe erfasst.', 'Retour enregistré.'],
            'openapiInvoice.toast.receiptVoided' => ['Scontrino annullato.', 'Receipt voided.', 'Beleg storniert.', 'Ticket annulé.'],
            'openapiInvoice.toast.refreshed' => ['Dati aggiornati da OpenAPI.com.', 'Data refreshed from OpenAPI.com.', 'Daten von OpenAPI.com aktualisiert.', 'Données actualisées depuis OpenAPI.com.'],
            'openapiInvoice.toast.responseSent' => ['Risposta inviata.', 'Response sent.', 'Antwort gesendet.', 'Réponse envoyée.'],
            'openapiInvoice.toast.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'openapiInvoice.toast.secretRotated' => ['Nuovo segreto del webhook emesso.', 'New webhook secret issued.', 'Neues Webhook-Secret ausgestellt.', 'Nouveau secret de webhook émis.'],
            'openapiInvoice.toast.storeActionDone' => ['Azione inviata.', 'Action sent.', 'Aktion gesendet.', 'Action envoyée.'],
            'openapiInvoice.toast.storeActivated' => ['Punto vendita attivato.', 'Store activated.', 'Verkaufsstelle aktiviert.', 'Point de vente activé.'],
            'openapiInvoice.toast.storeDiscarded' => ['Punto vendita dismesso.', 'Store discarded.', 'Verkaufsstelle ausser Betrieb genommen.', 'Point de vente mis hors service.'],
            'openapiInvoice.toast.synced' => ['Sincronizzazione completata.', 'Synchronisation completed.', 'Synchronisation abgeschlossen.', 'Synchronisation terminée.'],
            'openapiInvoice.toast.webhookReprocessed' => ['Callback rielaborata.', 'Callback reprocessed.', 'Callback erneut verarbeitet.', 'Callback retraité.'],
        ];
    }

    /**
     * Error codes: the client keys of the codes of the API problems (lang openapi_invoice.errors) and of the client side checks.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'openapiInvoice.error.unknown' => ['Si è verificato un errore imprevisto.', 'An unexpected error occurred.', 'Ein unerwarteter Fehler ist aufgetreten.', 'Une erreur inattendue s\'est produite.'],
            'openapiInvoice.error.requiredFields' => ['Compila tutti i campi obbligatori.', 'Fill in all the required fields.', 'Füllen Sie alle Pflichtfelder aus.', 'Renseignez tous les champs obligatoires.'],
            'openapiInvoice.error.invalidJson' => ['Il JSON indicato non è valido.', 'The JSON entered is not valid.', 'Das eingegebene JSON ist ungültig.', 'Le JSON saisi n\'est pas valide.'],
            'openapiInvoice.error.reportRequired' => ['Indica almeno un report (transazioni o pagamenti).', 'Enter at least one report (transactions or payments).', 'Geben Sie mindestens einen Report an (Transaktionen oder Zahlungen).', 'Saisissez au moins un rapport (transactions ou paiements).'],
            'openapiInvoice.error.returnQuantity' => ['Indica una quantità da rendere maggiore di zero e non superiore a quella disponibile.', 'Enter a quantity to return above zero and not above the available one.', 'Geben Sie eine Rückgabemenge über null und höchstens die verfügbare an.', 'Saisissez une quantité à retourner supérieure à zéro et au plus égale à la quantité disponible.'],
            'openapiInvoice.error.not_configured' => ['La connessione a OpenAPI.com Invoice non è configurata.', 'The OpenAPI.com Invoice connection is not configured.', 'Die Verbindung zu OpenAPI.com Invoice ist nicht konfiguriert.', 'La connexion à OpenAPI.com Invoice n\'est pas configurée.'],
            'openapiInvoice.error.token_missing' => ['Nessun token di OpenAPI.com memorizzato per questa azienda.', 'No OpenAPI.com token is stored for this company.', 'Für dieses Unternehmen ist kein OpenAPI.com-Token gespeichert.', 'Aucun jeton OpenAPI.com n\'est enregistré pour cette entreprise.'],
            'openapiInvoice.error.integration_disabled' => ['L\'integrazione è disattivata per questa azienda.', 'The integration is disabled for this company.', 'Die Integration ist für dieses Unternehmen deaktiviert.', 'L\'intégration est désactivée pour cette entreprise.'],
            'openapiInvoice.error.gateway_unreachable' => ['OpenAPI.com non è raggiungibile in questo momento.', 'OpenAPI.com cannot be reached right now.', 'OpenAPI.com ist im Moment nicht erreichbar.', 'OpenAPI.com est injoignable pour le moment.'],
            'openapiInvoice.error.gateway_unauthorized' => ['OpenAPI.com ha rifiutato il token (401).', 'OpenAPI.com refused the token (401).', 'OpenAPI.com hat das Token abgelehnt (401).', 'OpenAPI.com a refusé le jeton (401).'],
            'openapiInvoice.error.gateway_payment_required' => ['OpenAPI.com richiede un pagamento o un abbonamento attivo (402).', 'OpenAPI.com requires a payment or an active subscription (402).', 'OpenAPI.com verlangt eine Zahlung oder ein aktives Abonnement (402).', 'OpenAPI.com exige un paiement ou un abonnement actif (402).'],
            'openapiInvoice.error.gateway_forbidden' => ['Il token non è autorizzato a eseguire questa operazione (403).', 'The token is not allowed to perform this operation (403).', 'Das Token darf diesen Vorgang nicht ausführen (403).', 'Le jeton n\'est pas autorisé à effectuer cette opération (403).'],
            'openapiInvoice.error.gateway_not_found' => ['OpenAPI.com non conosce questo record (404).', 'OpenAPI.com does not know this record (404).', 'OpenAPI.com kennt diesen Datensatz nicht (404).', 'OpenAPI.com ne connaît pas cet enregistrement (404).'],
            'openapiInvoice.error.gateway_conflict' => ['Il record esiste già su OpenAPI.com (409).', 'The record already exists at OpenAPI.com (409).', 'Der Datensatz existiert bei OpenAPI.com bereits (409).', 'L\'enregistrement existe déjà chez OpenAPI.com (409).'],
            'openapiInvoice.error.gateway_rejected' => ['OpenAPI.com ha rifiutato la richiesta (422).', 'OpenAPI.com rejected the request (422).', 'OpenAPI.com hat die Anfrage abgelehnt (422).', 'OpenAPI.com a rejeté la requête (422).'],
            'openapiInvoice.error.gateway_dependency_failed' => ['Una dipendenza di OpenAPI.com è fallita (424).', 'A dependency of OpenAPI.com failed (424).', 'Eine Abhängigkeit von OpenAPI.com ist fehlgeschlagen (424).', 'Une dépendance d\'OpenAPI.com a échoué (424).'],
            'openapiInvoice.error.gateway_rate_limited' => ['OpenAPI.com ha limitato la frequenza delle richieste (429). Riprova tra poco.', 'OpenAPI.com limited the request rate (429). Try again shortly.', 'OpenAPI.com hat die Anfragerate begrenzt (429). Versuchen Sie es gleich erneut.', 'OpenAPI.com a limité le débit des requêtes (429). Réessayez dans un instant.'],
            'openapiInvoice.error.gateway_unavailable' => ['OpenAPI.com è temporaneamente non disponibile.', 'OpenAPI.com is temporarily unavailable.', 'OpenAPI.com ist vorübergehend nicht verfügbar.', 'OpenAPI.com est temporairement indisponible.'],
            'openapiInvoice.error.gateway_error' => ['OpenAPI.com ha risposto con un errore.', 'OpenAPI.com answered with an error.', 'OpenAPI.com hat mit einem Fehler geantwortet.', 'OpenAPI.com a répondu par une erreur.'],
            'openapiInvoice.error.record_not_found' => ['Record non trovato.', 'Record not found.', 'Datensatz nicht gefunden.', 'Enregistrement introuvable.'],
            'openapiInvoice.error.configuration_not_found' => ['Configurazione non trovata.', 'Configuration not found.', 'Konfiguration nicht gefunden.', 'Configuration introuvable.'],
            'openapiInvoice.error.invoice_not_found' => ['Fattura non trovata.', 'Invoice not found.', 'Rechnung nicht gefunden.', 'Facture introuvable.'],
            'openapiInvoice.error.receipt_not_found' => ['Scontrino non trovato.', 'Receipt not found.', 'Beleg nicht gefunden.', 'Ticket introuvable.'],
            'openapiInvoice.error.cashier_not_found' => ['Cassiere non trovato.', 'Cashier not found.', 'Kassierer nicht gefunden.', 'Caissier introuvable.'],
            'openapiInvoice.error.store_event_not_found' => ['Evento non trovato.', 'Event not found.', 'Ereignis nicht gefunden.', 'Événement introuvable.'],
            'openapiInvoice.error.ereport_not_found' => ['Report non trovato.', 'Report not found.', 'Report nicht gefunden.', 'Rapport introuvable.'],
            'openapiInvoice.error.webhook_event_not_found' => ['Callback non trovata.', 'Callback not found.', 'Callback nicht gefunden.', 'Callback introuvable.'],
            'openapiInvoice.error.unknown_webhook' => ['Endpoint webhook sconosciuto.', 'Unknown webhook endpoint.', 'Unbekannter Webhook-Endpunkt.', 'Point de terminaison webhook inconnu.'],
            'openapiInvoice.error.invalid_signature' => ['Il segreto del webhook non è valido.', 'The webhook secret is not valid.', 'Das Webhook-Secret ist ungültig.', 'Le secret du webhook n\'est pas valide.'],
            'openapiInvoice.error.no_callback_events' => ['Questo dominio non ha eventi di callback.', 'This domain has no callback events.', 'Diese Domäne hat keine Callback-Ereignisse.', 'Ce domaine n\'a pas d\'événements de callback.'],
            'openapiInvoice.error.italian_only' => ['Disponibile solo per le aziende italiane.', 'Available for Italian companies only.', 'Nur für italienische Unternehmen verfügbar.', 'Disponible uniquement pour les entreprises italiennes.'],
            'openapiInvoice.error.french_only' => ['Disponibile solo per le aziende francesi.', 'Available for French companies only.', 'Nur für französische Unternehmen verfügbar.', 'Disponible uniquement pour les entreprises françaises.'],
            'openapiInvoice.error.italian_invoice_requires_xml' => ['Le fatture italiane si inviano come XML FatturaPA.', 'Italian invoices are sent as FatturaPA XML.', 'Italienische Rechnungen werden als FatturaPA-XML gesendet.', 'Les factures italiennes sont envoyées en XML FatturaPA.'],
            'openapiInvoice.error.invoice_not_retryable' => ['Si può ritentare solo un invio fallito prima di raggiungere OpenAPI.com.', 'Only a transmission that failed before reaching OpenAPI.com can be retried.', 'Nur eine vor OpenAPI.com gescheiterte Übermittlung kann wiederholt werden.', 'Seule une transmission échouée avant d\'atteindre OpenAPI.com peut être relancée.'],
            'openapiInvoice.error.invoice_not_transmitted' => ['La fattura non ha ancora raggiunto OpenAPI.com.', 'The invoice has not reached OpenAPI.com yet.', 'Die Rechnung hat OpenAPI.com noch nicht erreicht.', 'La facture n\'a pas encore atteint OpenAPI.com.'],
            'openapiInvoice.error.response_not_supported' => ['Solo una fattura francese arrivata alla piattaforma accetta una risposta.', 'Only a French invoice that reached the platform takes a response.', 'Nur eine französische Rechnung, die die Plattform erreicht hat, nimmt eine Antwort an.', 'Seule une facture française arrivée sur la plateforme accepte une réponse.'],
            'openapiInvoice.error.document_unavailable' => ['Documento non disponibile per questa fattura.', 'Document not available for this invoice.', 'Dokument für diese Rechnung nicht verfügbar.', 'Document indisponible pour cette facture.'],
            'openapiInvoice.error.attachment_not_found' => ['Allegato non trovato.', 'Attachment not found.', 'Anhang nicht gefunden.', 'Pièce jointe introuvable.'],
            'openapiInvoice.error.attachment_unavailable' => ['Il link dell\'allegato è scaduto: aggiorna la fattura.', 'The attachment link expired: refresh the invoice.', 'Der Anhang-Link ist abgelaufen: Aktualisieren Sie die Rechnung.', 'Le lien de la pièce jointe a expiré : actualisez la facture.'],
            'openapiInvoice.error.attachment_url_refused' => ['Il link dell\'allegato non è consentito.', 'The attachment link is not allowed.', 'Der Anhang-Link ist nicht erlaubt.', 'Le lien de la pièce jointe n\'est pas autorisé.'],
            'openapiInvoice.error.receipt_not_transmitted' => ['Lo scontrino non ha ancora un identificativo su OpenAPI.com.', 'The receipt has no identifier at OpenAPI.com yet.', 'Der Beleg hat bei OpenAPI.com noch keine Kennung.', 'Le ticket n\'a pas encore d\'identifiant chez OpenAPI.com.'],
            'openapiInvoice.error.returnable_items_e_receipt_only' => ['Gli articoli rendibili esistono solo per gli scontrini elettronici.', 'Returnable items exist for e-receipts only.', 'Rückgabefähige Artikel gibt es nur für elektronische Belege.', 'Les articles retournables n\'existent que pour les tickets électroniques.'],
            'openapiInvoice.error.xml_forbidden_doctype' => ['L\'XML non deve dichiarare un DOCTYPE.', 'The XML must not declare a DOCTYPE.', 'Das XML darf keinen DOCTYPE deklarieren.', 'Le XML ne doit pas déclarer de DOCTYPE.'],
            'openapiInvoice.error.xml_not_well_formed' => ['L\'XML non è ben formato.', 'The XML is not well formed.', 'Das XML ist nicht wohlgeformt.', 'Le XML n\'est pas bien formé.'],
            'openapiInvoice.error.xml_not_fattura' => ['L\'XML non è un documento FatturaPA.', 'The XML is not a FatturaPA document.', 'Das XML ist kein FatturaPA-Dokument.', 'Le XML n\'est pas un document FatturaPA.'],
            'openapiInvoice.error.retries_exhausted' => ['L\'invio è fallito dopo tutti i tentativi.', 'The transmission failed after all the retries.', 'Die Übermittlung ist nach allen Wiederholungen fehlgeschlagen.', 'La transmission a échoué après toutes les tentatives.'],
            'openapiInvoice.error.validation_error' => ['Alcuni campi non sono validi.', 'Some fields are not valid.', 'Einige Felder sind ungültig.', 'Certains champs ne sont pas valides.'],
        ];
    }
}
