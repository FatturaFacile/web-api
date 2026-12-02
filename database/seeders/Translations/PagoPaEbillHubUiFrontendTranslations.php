<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the PagoPA national node and Swiss eBill hub (Mod 351): navigation and page titles, the 3-column reconciliation cockpit, the batch
 * IUV issuance, the FDR / RT import, the creditor institution configuration, the multi-company biller manager, the recipient lookup and the
 * transmission monitor, plus the hooks on the invoice detail and the customer registry.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and regulatory acronyms (SDI, PEC, AVS, IUV, IUR, FDR, RT, GPD, ACA, CBILL, App IO, SIX Paynet, QR-Bill, QR-IBAN, UID, CF, IBAN, P/IVA) stay
 * untranslated. The enumeration labels (PAGOPA.V.*, EBILL_HUB.V.*) and the API codes (PAGOPA.MSG.*, PAGOPA.ERR.*, EBILL_HUB.MSG.*, EBILL_HUB.ERR.*) are
 * in the catalog translations of the module and are not repeated here.
 */
final class PagoPaEbillHubUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::buttons(),
            self::cockpit(),
            self::issueAndImport(),
            self::configuration(),
            self::fields(),
            self::feedback(),
            self::ebillHub(),
            self::hooks(),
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
            'NAV.FISCAL_PAGOPA_EBILL' => ['PagoPA & eBill', 'PagoPA & eBill', 'PagoPA & eBill', 'PagoPA & eBill'],
            'NAV.PAGOPA_COCKPIT' => ['Cruscotto PagoPA', 'PagoPA cockpit', 'PagoPA-Cockpit', 'Tableau de bord PagoPA'],
            'NAV.PAGOPA_CONFIG' => ['Ente creditore PagoPA', 'PagoPA creditor institution', 'PagoPA-Gläubigerinstitution', 'Organisme créancier PagoPA'],
            'NAV.EBILL_HUB' => ['Hub eBill multi-società', 'Multi-company eBill hub', 'eBill-Hub für mehrere Gesellschaften', 'Hub eBill multi-sociétés'],
            'PAGE_TITLE.PAGOPA_COCKPIT' => ['Cruscotto posizioni debitorie e riconciliazione a 3 vie', 'Debt positions and 3-way reconciliation cockpit', 'Cockpit Schuldpositionen und Dreiweg-Abstimmung', 'Tableau de bord des positions débitrices et rapprochement à 3 voies'],
            'PAGE_TITLE.PAGOPA_CONFIG' => ['Configurazione ente creditore PagoPA', 'PagoPA creditor institution configuration', 'Konfiguration der PagoPA-Gläubigerinstitution', 'Configuration de l\'organisme créancier PagoPA'],
            'PAGE_TITLE.EBILL_HUB' => ['Hub eBill multi-società SIX Paynet', 'SIX Paynet multi-company eBill hub', 'SIX Paynet eBill-Hub für mehrere Gesellschaften', 'Hub eBill multi-sociétés SIX Paynet'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function buttons(): array
    {
        return [
            'PAGOPA.BUTTON.addSplit' => ['Aggiungi ripartizione', 'Add split', 'Aufteilung hinzufügen', 'Ajouter une répartition'],
            'PAGOPA.BUTTON.backToCockpit' => ['Torna al cruscotto', 'Back to the cockpit', 'Zurück zum Cockpit', 'Retour au tableau de bord'],
            'PAGOPA.BUTTON.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PAGOPA.BUTTON.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'PAGOPA.BUTTON.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'PAGOPA.BUTTON.download' => ['Scarica PDF', 'Download PDF', 'PDF herunterladen', 'Télécharger le PDF'],
            'PAGOPA.BUTTON.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'PAGOPA.BUTTON.export' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'PAGOPA.BUTTON.importFdr' => ['Importa flusso FDR', 'Import FDR flow', 'FDR-Fluss importieren', 'Importer un flux FDR'],
            'PAGOPA.BUTTON.ingestRt' => ['Carica ricevuta RT', 'Ingest RT receipt', 'RT-Quittung laden', 'Charger un reçu RT'],
            'PAGOPA.BUTTON.issue' => ['Emetti avvisi IUV', 'Issue IUV notices', 'IUV-Zahlungsaufforderungen ausstellen', 'Émettre des avis IUV'],
            'PAGOPA.BUTTON.linkSelectedFlow' => ['Collega il flusso selezionato', 'Link the selected flow', 'Ausgewählten Fluss verknüpfen', 'Lier le flux sélectionné'],
            'PAGOPA.BUTTON.notifyAppIo' => ['Notifica su App IO', 'Notify on App IO', 'Über App IO benachrichtigen', 'Notifier sur App IO'],
            'PAGOPA.BUTTON.preview' => ['Anteprima avviso', 'Preview notice', 'Vorschau Zahlungsaufforderung', 'Aperçu de l\'avis'],
            'PAGOPA.BUTTON.reconcile' => ['Riconcilia', 'Reconcile', 'Abstimmen', 'Rapprocher'],
            'PAGOPA.BUTTON.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'PAGOPA.BUTTON.removeSplit' => ['Rimuovi ripartizione', 'Remove split', 'Aufteilung entfernen', 'Supprimer la répartition'],
            'PAGOPA.BUTTON.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'PAGOPA.BUTTON.testConnection' => ['Verifica connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'EBILL_HUB.BUTTON.backToCockpit' => ['Torna al cruscotto PagoPA', 'Back to the PagoPA cockpit', 'Zurück zum PagoPA-Cockpit', 'Retour au tableau de bord PagoPA'],
            'EBILL_HUB.BUTTON.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'EBILL_HUB.BUTTON.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'EBILL_HUB.BUTTON.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'EBILL_HUB.BUTTON.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'EBILL_HUB.BUTTON.fallback' => ['Invia via QR-Bill', 'Send via QR-Bill', 'Per QR-Rechnung senden', 'Envoyer par QR-facture'],
            'EBILL_HUB.BUTTON.lookup' => ['Verifica destinatario', 'Check recipient', 'Empfänger prüfen', 'Vérifier le destinataire'],
            'EBILL_HUB.BUTTON.redispatch' => ['Reinvia eBill', 'Re-dispatch eBill', 'eBill erneut senden', 'Renvoyer l\'eBill'],
            'EBILL_HUB.BUTTON.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'EBILL_HUB.BUTTON.sync' => ['Aggiorna stati', 'Sync statuses', 'Status abgleichen', 'Synchroniser les statuts'],
            'EBILL_HUB.BUTTON.testConnection' => ['Verifica connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'EBILL_HUB.COMMON.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'EBILL_HUB.COMMON.no' => ['No', 'No', 'Nein', 'Non'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cockpit(): array
    {
        return [
            'PAGOPA.COCKPIT.title' => ['Posizioni debitorie e riconciliazione a 3 vie', 'Debt positions and 3-way reconciliation', 'Schuldpositionen und Dreiweg-Abstimmung', 'Positions débitrices et rapprochement à 3 voies'],
            'PAGOPA.COCKPIT.subtitle' => ['Avvisi IUV emessi, ricevute RT e flussi FDR, accrediti bancari IUR / camt.053', 'Issued IUV notices, RT receipts and FDR flows, IUR / camt.053 bank credits', 'Ausgestellte IUV-Avisi, RT-Quittungen und FDR-Flüsse, IUR- / camt.053-Bankgutschriften', 'Avis IUV émis, reçus RT et flux FDR, crédits bancaires IUR / camt.053'],
            'PAGOPA.COCKPIT.toolbar' => ['Filtri e azioni del cruscotto', 'Cockpit filters and actions', 'Filter und Aktionen des Cockpits', 'Filtres et actions du tableau de bord'],
            'PAGOPA.COCKPIT.colNotices' => ['Avvisi IUV emessi', 'Issued IUV notices', 'Ausgestellte IUV-Avisi', 'Avis IUV émis'],
            'PAGOPA.COCKPIT.colReceipts' => ['Ricevute RT e flussi FDR', 'RT receipts and FDR flows', 'RT-Quittungen und FDR-Flüsse', 'Reçus RT et flux FDR'],
            'PAGOPA.COCKPIT.colCredits' => ['Accrediti bancari IUR / camt.053', 'IUR / camt.053 bank credits', 'Bankgutschriften IUR / camt.053', 'Crédits bancaires IUR / camt.053'],
            'PAGOPA.COCKPIT.receipts' => ['Ricevute telematiche RT', 'Telematic receipts (RT)', 'Telematische Quittungen (RT)', 'Reçus télématiques (RT)'],
            'PAGOPA.COCKPIT.flows' => ['Flussi di rendicontazione FDR', 'PSP reporting flows (FDR)', 'PSP-Berichtsflüsse (FDR)', 'Flux de rendu PSP (FDR)'],
            'PAGOPA.COCKPIT.reconciledShare' => ['Quota riconciliata', 'Reconciled share', 'Abgestimmter Anteil', 'Part rapprochée'],
            'PAGOPA.COCKPIT.autoReconciled' => ['Riconciliato automaticamente', 'Reconciled automatically', 'Automatisch abgestimmt', 'Rapproché automatiquement'],
            'PAGOPA.COCKPIT.discrepancy' => ['Scostamento', 'Discrepancy', 'Differenz', 'Écart'],
            'PAGOPA.COCKPIT.appIoSent' => ['App IO: inviato', 'App IO: sent', 'App IO: gesendet', 'App IO : envoyé'],
            'PAGOPA.COCKPIT.appIoNone' => ['App IO: non inviato', 'App IO: not sent', 'App IO: nicht gesendet', 'App IO : non envoyé'],
            'PAGOPA.COCKPIT.highlightChain' => ['Evidenzia la catena di riconciliazione', 'Highlight the reconciliation chain', 'Abstimmungskette hervorheben', 'Mettre en évidence la chaîne de rapprochement'],
            'PAGOPA.COCKPIT.selectFlow' => ['Seleziona il flusso per la riconciliazione manuale', 'Select the flow for manual reconciliation', 'Fluss für die manuelle Abstimmung auswählen', 'Sélectionner le flux pour le rapprochement manuel'],
            'PAGOPA.COCKPIT.confirmCancel' => ['Annullare questo avviso? La posizione debitoria sarà cancellata sul nodo.', 'Cancel this notice? The debt position will be cancelled on the node.', 'Diese Aufforderung stornieren? Die Schuldposition wird auf dem Knoten storniert.', 'Annuler cet avis ? La position débitrice sera annulée sur le nœud.'],
            'PAGOPA.COCKPIT.empty' => ['Nessun dato per i filtri selezionati.', 'No data for the selected filters.', 'Keine Daten für die gewählten Filter.', 'Aucune donnée pour les filtres sélectionnés.'],
            'PAGOPA.COCKPIT.emptyNotices' => ['Nessun avviso emesso.', 'No notices issued.', 'Keine Avisi ausgestellt.', 'Aucun avis émis.'],
            'PAGOPA.COCKPIT.emptyReceipts' => ['Nessuna ricevuta RT.', 'No RT receipts.', 'Keine RT-Quittungen.', 'Aucun reçu RT.'],
            'PAGOPA.COCKPIT.emptyFlows' => ['Nessun flusso FDR.', 'No FDR flows.', 'Keine FDR-Flüsse.', 'Aucun flux FDR.'],
            'PAGOPA.COCKPIT.emptyCredits' => ['Nessun accredito bancario.', 'No bank credits.', 'Keine Bankgutschriften.', 'Aucun crédit bancaire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function issueAndImport(): array
    {
        return [
            'PAGOPA.ISSUE.title' => ['Emissione avvisi IUV', 'Issue IUV notices', 'IUV-Avisi ausstellen', 'Émission d\'avis IUV'],
            'PAGOPA.ISSUE.newDraft' => ['Nuova posizione debitoria', 'New debt position', 'Neue Schuldposition', 'Nouvelle position débitrice'],
            'PAGOPA.ISSUE.createDraft' => ['Crea bozza', 'Create draft', 'Entwurf erstellen', 'Créer un brouillon'],
            'PAGOPA.ISSUE.publishable' => ['Posizioni da pubblicare', 'Positions to publish', 'Zu veröffentlichende Positionen', 'Positions à publier'],
            'PAGOPA.ISSUE.noDrafts' => ['Nessuna posizione in bozza da pubblicare.', 'No draft positions to publish.', 'Keine Entwurfspositionen zur Veröffentlichung.', 'Aucune position en brouillon à publier.'],
            'PAGOPA.ISSUE.selectAll' => ['Seleziona tutte', 'Select all', 'Alle auswählen', 'Tout sélectionner'],
            'PAGOPA.ISSUE.notifyAppIo' => ['Notifica anche su App IO', 'Also notify on App IO', 'Zusätzlich über App IO benachrichtigen', 'Notifier aussi sur App IO'],
            'PAGOPA.ISSUE.publish' => ['Genera IUV e pubblica', 'Generate IUV and publish', 'IUV erzeugen und veröffentlichen', 'Générer l\'IUV et publier'],
            'PAGOPA.IMPORT.titleFdr' => ['Importa flusso di rendicontazione FDR', 'Import FDR reporting flow', 'FDR-Berichtsfluss importieren', 'Importer un flux de rendu FDR'],
            'PAGOPA.IMPORT.titleRt' => ['Carica ricevuta telematica RT', 'Ingest telematic receipt (RT)', 'Telematische Quittung (RT) laden', 'Charger un reçu télématique (RT)'],
            'PAGOPA.IMPORT.file' => ['File XML o JSON', 'XML or JSON file', 'XML- oder JSON-Datei', 'Fichier XML ou JSON'],
            'PAGOPA.IMPORT.format' => ['Formato', 'Format', 'Format', 'Format'],
            'PAGOPA.IMPORT.payload' => ['Contenuto', 'Content', 'Inhalt', 'Contenu'],
            'PAGOPA.IMPORT.submit' => ['Importa', 'Import', 'Importieren', 'Importer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function configuration(): array
    {
        return [
            'PAGOPA.CONFIG.title' => ['Ente creditore e intermediario PagoPA', 'PagoPA creditor institution and intermediary', 'PagoPA-Gläubigerinstitution und Intermediär', 'Organisme créancier et intermédiaire PagoPA'],
            'PAGOPA.CONFIG.subtitle' => ['Codici IUV, CBILL, endpoint del partner tecnologico, App IO e regole di ripartizione', 'IUV codes, CBILL, technology partner endpoints, App IO and split rules', 'IUV-Codes, CBILL, Endpunkte des Technologiepartners, App IO und Aufteilungsregeln', 'Codes IUV, CBILL, points d\'accès du partenaire technologique, App IO et règles de répartition'],
            'PAGOPA.CONFIG.new' => ['Nuovo ente creditore', 'New creditor institution', 'Neue Gläubigerinstitution', 'Nouvel organisme créancier'],
            'PAGOPA.CONFIG.edit' => ['Modifica ente creditore', 'Edit creditor institution', 'Gläubigerinstitution bearbeiten', 'Modifier l\'organisme créancier'],
            'PAGOPA.CONFIG.empty' => ['Nessun ente creditore configurato.', 'No creditor institution configured.', 'Keine Gläubigerinstitution konfiguriert.', 'Aucun organisme créancier configuré.'],
            'PAGOPA.CONFIG.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'PAGOPA.CONFIG.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'PAGOPA.CONFIG.confirmDelete' => ['Eliminare questo ente creditore?', 'Delete this creditor institution?', 'Diese Gläubigerinstitution löschen?', 'Supprimer cet organisme créancier ?'],
            'PAGOPA.CONFIG.hintFiscalCode' => ['11 cifre (codice fiscale dell\'ente)', '11 digits (fiscal code of the institution)', '11 Ziffern (Steuernummer der Institution)', '11 chiffres (code fiscal de l\'organisme)'],
            'PAGOPA.CONFIG.hintTwoDigits' => ['2 cifre', '2 digits', '2 Ziffern', '2 chiffres'],
            'PAGOPA.CONFIG.endpoints' => ['Endpoint del partner tecnologico', 'Technology partner endpoints', 'Endpunkte des Technologiepartners', 'Points d\'accès du partenaire technologique'],
            'PAGOPA.CONFIG.credentials' => ['Credenziali e certificati', 'Credentials and certificates', 'Zugangsdaten und Zertifikate', 'Identifiants et certificats'],
            'PAGOPA.CONFIG.secretHint' => ['I segreti sono in sola scrittura: lascia il campo vuoto per mantenere il valore salvato.', 'Secrets are write-only: leave a field empty to keep the stored value.', 'Geheimnisse sind nur schreibbar: Feld leer lassen, um den gespeicherten Wert zu behalten.', 'Les secrets sont en écriture seule : laissez le champ vide pour conserver la valeur enregistrée.'],
            'PAGOPA.CONFIG.stored' => ['Salvato', 'Stored', 'Gespeichert', 'Enregistré'],
            'PAGOPA.CONFIG.appIo' => ['App IO', 'App IO', 'App IO', 'App IO'],
            'PAGOPA.CONFIG.splits' => ['IBAN e ripartizione multi-beneficiario (TEFA)', 'IBAN and multi-beneficiary split (TEFA)', 'IBAN und Multi-Begünstigten-Aufteilung (TEFA)', 'IBAN et répartition multi-bénéficiaires (TEFA)'],
            'PAGOPA.CONFIG.splitTooMany' => ['Al massimo 5 trasferimenti per pagamento.', 'At most 5 transfers per payment.', 'Höchstens 5 Überweisungen pro Zahlung.', 'Au maximum 5 virements par paiement.'],
            'PAGOPA.CONFIG.splitIbanInvalid' => ['Uno degli IBAN non è valido.', 'One of the IBANs is not valid.', 'Eine der IBANs ist ungültig.', 'Un des IBAN n\'est pas valide.'],
            'PAGOPA.CONFIG.splitPercentOver' => ['Le percentuali non possono superare 100.', 'The percentages cannot exceed 100.', 'Die Prozentsätze dürfen 100 nicht übersteigen.', 'Les pourcentages ne peuvent pas dépasser 100.'],
            'PAGOPA.CONFIG.testOk' => ['Connessione riuscita', 'Connection successful', 'Verbindung erfolgreich', 'Connexion réussie'],
            'PAGOPA.CONFIG.testFailed' => ['Connessione non riuscita', 'Connection failed', 'Verbindung fehlgeschlagen', 'Échec de la connexion'],
            'PAGOPA.CONFIG.provider.sandbox' => ['Simulatore (sandbox)', 'Simulator (sandbox)', 'Simulator (Sandbox)', 'Simulateur (sandbox)'],
            'PAGOPA.CONFIG.provider.http' => ['Nodo reale (HTTP)', 'Live node (HTTP)', 'Echter Knoten (HTTP)', 'Nœud réel (HTTP)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'PAGOPA.FIELD.acaUrl' => ['URL ACA', 'ACA URL', 'ACA-URL', 'URL ACA'],
            'PAGOPA.FIELD.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'PAGOPA.FIELD.apiKey' => ['Chiave API', 'API key', 'API-Schlüssel', 'Clé API'],
            'PAGOPA.FIELD.appIoKey' => ['Chiave API App IO', 'App IO API key', 'App IO API-Schlüssel', 'Clé API App IO'],
            'PAGOPA.FIELD.appIoServiceId' => ['ID servizio App IO', 'App IO service ID', 'App IO Service-ID', 'ID de service App IO'],
            'PAGOPA.FIELD.applicationCode' => ['Application code', 'Application code', 'Application Code', 'Application code'],
            'PAGOPA.FIELD.auxDigit' => ['AuxDigit', 'AuxDigit', 'AuxDigit', 'AuxDigit'],
            'PAGOPA.FIELD.cbill' => ['Codice CBILL', 'CBILL code', 'CBILL-Code', 'Code CBILL'],
            'PAGOPA.FIELD.company' => ['Società', 'Company', 'Gesellschaft', 'Société'],
            'PAGOPA.FIELD.creditor' => ['Ente creditore', 'Creditor institution', 'Gläubigerinstitution', 'Organisme créancier'],
            'PAGOPA.FIELD.creditorFiscalCode' => ['Codice fiscale ente', 'Institution fiscal code', 'Steuernummer der Institution', 'Code fiscal de l\'organisme'],
            'PAGOPA.FIELD.creditorName' => ['Denominazione ente', 'Institution name', 'Name der Institution', 'Dénomination de l\'organisme'],
            'PAGOPA.FIELD.debtorFiscalCode' => ['Codice fiscale / P.IVA debitore', 'Debtor CF / P/IVA', 'CF / P/IVA des Schuldners', 'CF / P/IVA du débiteur'],
            'PAGOPA.FIELD.debtorName' => ['Nome o ragione sociale debitore', 'Debtor name', 'Name des Schuldners', 'Nom du débiteur'],
            'PAGOPA.FIELD.defaultIban' => ['IBAN principale', 'Primary IBAN', 'Haupt-IBAN', 'IBAN principal'],
            'PAGOPA.FIELD.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'PAGOPA.FIELD.fdrUrl' => ['URL FDR', 'FDR URL', 'FDR-URL', 'URL FDR'],
            'PAGOPA.FIELD.fee' => ['Commissione', 'Fee', 'Gebühr', 'Commission'],
            'PAGOPA.FIELD.from' => ['Dal', 'From', 'Von', 'Du'],
            'PAGOPA.FIELD.gpdUrl' => ['URL GPD', 'GPD URL', 'GPD-URL', 'URL GPD'],
            'PAGOPA.FIELD.iban' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'PAGOPA.FIELD.installments' => ['Numero di rate', 'Number of installments', 'Anzahl Raten', 'Nombre d\'échéances'],
            'PAGOPA.FIELD.intermediaryId' => ['ID intermediario PA', 'PA intermediary ID', 'ID des PA-Intermediärs', 'ID de l\'intermédiaire PA'],
            'PAGOPA.FIELD.invoiceId' => ['ID fattura (facoltativo)', 'Invoice ID (optional)', 'Rechnungs-ID (optional)', 'ID de facture (facultatif)'],
            'PAGOPA.FIELD.label' => ['Etichetta', 'Label', 'Bezeichnung', 'Libellé'],
            'PAGOPA.FIELD.mtlsCertificate' => ['Certificato mTLS (PEM)', 'mTLS certificate (PEM)', 'mTLS-Zertifikat (PEM)', 'Certificat mTLS (PEM)'],
            'PAGOPA.FIELD.mtlsKey' => ['Chiave privata mTLS (PEM)', 'mTLS private key (PEM)', 'Privater mTLS-Schlüssel (PEM)', 'Clé privée mTLS (PEM)'],
            'PAGOPA.FIELD.payments' => ['Pagamenti', 'Payments', 'Zahlungen', 'Paiements'],
            'PAGOPA.FIELD.percentage' => ['Percentuale', 'Percentage', 'Prozentsatz', 'Pourcentage'],
            'PAGOPA.FIELD.provider' => ['Modalità', 'Mode', 'Modus', 'Mode'],
            'PAGOPA.FIELD.secondaryIban' => ['IBAN secondario', 'Secondary IBAN', 'Sekundäre IBAN', 'IBAN secondaire'],
            'PAGOPA.FIELD.segregationCode' => ['Segregation code', 'Segregation code', 'Segregation Code', 'Segregation code'],
            'PAGOPA.FIELD.splitKind' => ['Tipo', 'Kind', 'Art', 'Type'],
            'PAGOPA.FIELD.stationId' => ['ID stazione', 'Station ID', 'Stations-ID', 'ID de station'],
            'PAGOPA.FIELD.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'PAGOPA.FIELD.to' => ['Al', 'To', 'Bis', 'Au'],
            'PAGOPA.FIELD.transport' => ['Trasporto', 'Transport', 'Transport', 'Transport'],
            'PAGOPA.FIELD.webhookSecret' => ['Segreto webhook', 'Webhook secret', 'Webhook-Geheimnis', 'Secret du webhook'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function feedback(): array
    {
        return [
            'PAGOPA.FEEDBACK.unknown' => ['Operazione non riuscita. Riprova più tardi.', 'The operation failed. Try again later.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es später erneut.', 'L\'opération a échoué. Réessayez plus tard.'],
            'PAGOPA.FEEDBACK.draftCreated' => ['Posizione debitoria creata in bozza.', 'Debt position created as a draft.', 'Schuldposition als Entwurf erstellt.', 'Position débitrice créée en brouillon.'],
            'PAGOPA.FEEDBACK.batchPublished' => ['Avvisi IUV pubblicati sul nodo.', 'IUV notices published on the node.', 'IUV-Avisi auf dem Knoten veröffentlicht.', 'Avis IUV publiés sur le nœud.'],
            'PAGOPA.FEEDBACK.appIoNotified' => ['Notifica App IO inviata.', 'App IO notification sent.', 'App-IO-Benachrichtigung gesendet.', 'Notification App IO envoyée.'],
            'PAGOPA.FEEDBACK.noticeCancelled' => ['Avviso annullato.', 'Notice cancelled.', 'Aufforderung storniert.', 'Avis annulé.'],
            'PAGOPA.FEEDBACK.flowImported' => ['Flusso FDR importato.', 'FDR flow imported.', 'FDR-Fluss importiert.', 'Flux FDR importé.'],
            'PAGOPA.FEEDBACK.receiptIngested' => ['Ricevuta RT acquisita.', 'RT receipt ingested.', 'RT-Quittung erfasst.', 'Reçu RT enregistré.'],
            'PAGOPA.FEEDBACK.flowReconciled' => ['Flusso riconciliato.', 'Flow reconciled.', 'Fluss abgestimmt.', 'Flux rapproché.'],
            'PAGOPA.FEEDBACK.manualLinked' => ['Flusso collegato all\'accredito.', 'Flow linked to the credit.', 'Fluss mit der Gutschrift verknüpft.', 'Flux lié au crédit.'],
            'PAGOPA.FEEDBACK.configSaved' => ['Configurazione salvata.', 'Configuration saved.', 'Konfiguration gespeichert.', 'Configuration enregistrée.'],
            'PAGOPA.FEEDBACK.configDeleted' => ['Configurazione eliminata.', 'Configuration deleted.', 'Konfiguration gelöscht.', 'Configuration supprimée.'],
            'EBILL_HUB.FEEDBACK.unknown' => ['Operazione non riuscita. Riprova più tardi.', 'The operation failed. Try again later.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es später erneut.', 'L\'opération a échoué. Réessayez plus tard.'],
            'EBILL_HUB.FEEDBACK.billerSaved' => ['Profilo emittente salvato.', 'Biller profile saved.', 'Rechnungssteller-Profil gespeichert.', 'Profil d\'émetteur enregistré.'],
            'EBILL_HUB.FEEDBACK.billerDeleted' => ['Profilo emittente eliminato.', 'Biller profile deleted.', 'Rechnungssteller-Profil gelöscht.', 'Profil d\'émetteur supprimé.'],
            'EBILL_HUB.FEEDBACK.lookupDone' => ['Verifica del destinatario completata.', 'Recipient check completed.', 'Empfängerprüfung abgeschlossen.', 'Vérification du destinataire terminée.'],
            'EBILL_HUB.FEEDBACK.redispatched' => ['eBill reinviata.', 'eBill dispatched again.', 'eBill erneut gesendet.', 'eBill renvoyée.'],
            'EBILL_HUB.FEEDBACK.fallbackTriggered' => ['Fallback QR-Bill avviato.', 'QR-Bill fallback started.', 'QR-Rechnungs-Fallback gestartet.', 'Repli QR-facture lancé.'],
            'EBILL_HUB.FEEDBACK.synced' => ['Stati eBill aggiornati.', 'eBill statuses updated.', 'eBill-Status aktualisiert.', 'Statuts eBill mis à jour.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function ebillHub(): array
    {
        return [
            'EBILL_HUB.title' => ['Hub eBill multi-società (SIX Paynet)', 'Multi-company eBill hub (SIX Paynet)', 'eBill-Hub für mehrere Gesellschaften (SIX Paynet)', 'Hub eBill multi-sociétés (SIX Paynet)'],
            'EBILL_HUB.subtitle' => ['Profili emittente, ricerca destinatari e monitor delle trasmissioni con fallback QR-Bill', 'Biller profiles, recipient discovery and the transmission monitor with QR-Bill fallback', 'Rechnungssteller-Profile, Empfängersuche und Übermittlungsmonitor mit QR-Rechnungs-Fallback', 'Profils d\'émetteur, recherche de destinataires et suivi des transmissions avec repli QR-facture'],
            'EBILL_HUB.TAB.transmissions' => ['Trasmissioni', 'Transmissions', 'Übermittlungen', 'Transmissions'],
            'EBILL_HUB.TAB.billers' => ['Emittenti (Biller ID)', 'Billers (Biller ID)', 'Rechnungssteller (Biller-ID)', 'Émetteurs (Biller ID)'],
            'EBILL_HUB.TAB.lookup' => ['Ricerca destinatari', 'Recipient discovery', 'Empfängersuche', 'Recherche de destinataires'],
            'EBILL_HUB.BILLERS.new' => ['Nuovo emittente', 'New biller', 'Neuer Rechnungssteller', 'Nouvel émetteur'],
            'EBILL_HUB.BILLERS.edit' => ['Modifica emittente', 'Edit biller', 'Rechnungssteller bearbeiten', 'Modifier l\'émetteur'],
            'EBILL_HUB.BILLERS.empty' => ['Nessun emittente configurato.', 'No biller configured.', 'Kein Rechnungssteller konfiguriert.', 'Aucun émetteur configuré.'],
            'EBILL_HUB.BILLERS.confirmDelete' => ['Eliminare questo emittente?', 'Delete this biller?', 'Diesen Rechnungssteller löschen?', 'Supprimer cet émetteur ?'],
            'EBILL_HUB.BILLERS.mtlsReady' => ['mTLS pronto', 'mTLS ready', 'mTLS bereit', 'mTLS prêt'],
            'EBILL_HUB.BILLERS.mtlsMissing' => ['mTLS incompleto', 'mTLS incomplete', 'mTLS unvollständig', 'mTLS incomplet'],
            'EBILL_HUB.BILLERS.certExpires' => ['Il certificato scade il', 'Certificate expires on', 'Zertifikat läuft ab am', 'Le certificat expire le'],
            'EBILL_HUB.BILLERS.certExpired' => ['Certificato scaduto il', 'Certificate expired on', 'Zertifikat abgelaufen am', 'Certificat expiré le'],
            'EBILL_HUB.BILLERS.secretHint' => ['Credenziali, certificato e chiave privata sono in sola scrittura: lascia vuoto per mantenere il valore salvato.', 'Credentials, certificate and private key are write-only: leave empty to keep the stored value.', 'Zugangsdaten, Zertifikat und privater Schlüssel sind nur schreibbar: leer lassen, um den gespeicherten Wert zu behalten.', 'Identifiants, certificat et clé privée sont en écriture seule : laissez vide pour conserver la valeur enregistrée.'],
            'EBILL_HUB.BILLERS.testOk' => ['Connessione riuscita', 'Connection successful', 'Verbindung erfolgreich', 'Connexion réussie'],
            'EBILL_HUB.BILLERS.testFailed' => ['Connessione non riuscita', 'Connection failed', 'Verbindung fehlgeschlagen', 'Échec de la connexion'],
            'EBILL_HUB.LOOKUP.title' => ['Ricerca nella directory dei destinatari', 'Recipient directory lookup', 'Suche im Empfängerverzeichnis', 'Recherche dans l\'annuaire des destinataires'],
            'EBILL_HUB.LOOKUP.mode' => ['Criterio di ricerca', 'Search criterion', 'Suchkriterium', 'Critère de recherche'],
            'EBILL_HUB.LOOKUP.byCustomer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'EBILL_HUB.LOOKUP.byEmail' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'EBILL_HUB.LOOKUP.byUid' => ['UID', 'UID', 'UID', 'UID'],
            'EBILL_HUB.LOOKUP.byAccount' => ['ID conto eBill', 'eBill account ID', 'eBill-Konto-ID', 'ID de compte eBill'],
            'EBILL_HUB.LOOKUP.mode_customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'EBILL_HUB.LOOKUP.mode_email' => ['Indirizzo e-mail', 'Email address', 'E-Mail-Adresse', 'Adresse e-mail'],
            'EBILL_HUB.LOOKUP.mode_uid' => ['UID (CHE-123.456.789)', 'UID (CHE-123.456.789)', 'UID (CHE-123.456.789)', 'UID (CHE-123.456.789)'],
            'EBILL_HUB.LOOKUP.mode_ebill_account_id' => ['ID conto eBill', 'eBill account ID', 'eBill-Konto-ID', 'ID de compte eBill'],
            'EBILL_HUB.LOOKUP.uidFormat' => ['Formato UID: CHE-123.456.789', 'UID format: CHE-123.456.789', 'UID-Format: CHE-123.456.789', 'Format UID : CHE-123.456.789'],
            'EBILL_HUB.TX.empty' => ['Nessuna trasmissione.', 'No transmissions.', 'Keine Übermittlungen.', 'Aucune transmission.'],
            'EBILL_HUB.TX.details' => ['Dettaglio trasmissione', 'Transmission details', 'Details der Übermittlung', 'Détail de la transmission'],
            'EBILL_HUB.TX.rejectionReason' => ['Motivo del rifiuto', 'Rejection reason', 'Ablehnungsgrund', 'Motif du refus'],
            'EBILL_HUB.TX.fallbackExecuted' => ['Fallback eseguito il', 'Fallback executed on', 'Fallback ausgeführt am', 'Repli exécuté le'],
            'EBILL_HUB.TX.timeline' => ['Cronologia', 'Timeline', 'Verlauf', 'Chronologie'],
            'EBILL_HUB.TX.confirmFallback' => ['Inviare ora la fattura con QR-Bill secondo la regola di fallback?', 'Send the invoice now with a QR-Bill according to the fallback rule?', 'Die Rechnung jetzt gemäss Fallback-Regel mit QR-Rechnung senden?', 'Envoyer maintenant la facture avec une QR-facture selon la règle de repli ?'],
            'EBILL_HUB.FIELD.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'EBILL_HUB.FIELD.apiBaseUrl' => ['URL base API', 'API base URL', 'API-Basis-URL', 'URL de base de l\'API'],
            'EBILL_HUB.FIELD.biller' => ['Emittente', 'Biller', 'Rechnungssteller', 'Émetteur'],
            'EBILL_HUB.FIELD.billerId' => ['Biller ID', 'Biller ID', 'Biller-ID', 'Biller ID'],
            'EBILL_HUB.FIELD.billerName' => ['Nome emittente', 'Biller name', 'Name des Rechnungsstellers', 'Nom de l\'émetteur'],
            'EBILL_HUB.FIELD.certificate' => ['Certificato di firma (PEM)', 'Signing certificate (PEM)', 'Signaturzertifikat (PEM)', 'Certificat de signature (PEM)'],
            'EBILL_HUB.FIELD.clientId' => ['Client ID', 'Client ID', 'Client-ID', 'Client ID'],
            'EBILL_HUB.FIELD.clientSecret' => ['Client secret', 'Client secret', 'Client-Secret', 'Client secret'],
            'EBILL_HUB.FIELD.company' => ['Società', 'Company', 'Gesellschaft', 'Société'],
            'EBILL_HUB.FIELD.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'EBILL_HUB.FIELD.defaultIban' => ['IBAN predefinito', 'Default IBAN', 'Standard-IBAN', 'IBAN par défaut'],
            'EBILL_HUB.FIELD.defaultQrIban' => ['QR-IBAN predefinito', 'Default QR-IBAN', 'Standard-QR-IBAN', 'QR-IBAN par défaut'],
            'EBILL_HUB.FIELD.ebillAccount' => ['ID conto eBill', 'eBill account ID', 'eBill-Konto-ID', 'ID de compte eBill'],
            'EBILL_HUB.FIELD.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'EBILL_HUB.FIELD.fallbackChannel' => ['Canale di fallback', 'Fallback channel', 'Fallback-Kanal', 'Canal de repli'],
            'EBILL_HUB.FIELD.fallbackDelay' => ['Ritardo del fallback (ore)', 'Fallback delay (hours)', 'Fallback-Verzögerung (Stunden)', 'Délai de repli (heures)'],
            'EBILL_HUB.FIELD.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'EBILL_HUB.FIELD.lastVerified' => ['Ultima verifica', 'Last verified', 'Zuletzt geprüft', 'Dernière vérification'],
            'EBILL_HUB.FIELD.mtls' => ['mTLS', 'mTLS', 'mTLS', 'mTLS'],
            'EBILL_HUB.FIELD.network' => ['Rete', 'Network', 'Netzwerk', 'Réseau'],
            'EBILL_HUB.FIELD.privateKey' => ['Chiave privata (PEM)', 'Private key (PEM)', 'Privater Schlüssel (PEM)', 'Clé privée (PEM)'],
            'EBILL_HUB.FIELD.provider' => ['Modalità', 'Mode', 'Modus', 'Mode'],
            'EBILL_HUB.FIELD.standingApproval' => ['Approvazione permanente', 'Standing approval', 'Dauerfreigabe', 'Approbation permanente'],
            'EBILL_HUB.FIELD.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'EBILL_HUB.FIELD.subscription' => ['Iscrizione eBill', 'eBill subscription', 'eBill-Anmeldung', 'Inscription eBill'],
            'EBILL_HUB.FIELD.transactionId' => ['ID transazione', 'Transaction ID', 'Transaktions-ID', 'ID de transaction'],
            'EBILL_HUB.FIELD.uid' => ['UID', 'UID', 'UID', 'UID'],
            'EBILL_HUB.FIELD.updated' => ['Ultimo aggiornamento', 'Last update', 'Letzte Aktualisierung', 'Dernière mise à jour'],
            'EBILL_HUB.FIELD.vatNumber' => ['Numero IVA svizzero', 'Swiss VAT number', 'Schweizer MWST-Nummer', 'Numéro de TVA suisse'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hooks(): array
    {
        return [
            'PAGOPA.HOOK.title' => ['Avviso di pagamento PagoPA', 'PagoPA payment notice', 'PagoPA-Zahlungsaufforderung', 'Avis de paiement PagoPA'],
            'PAGOPA.HOOK.failed' => ['Impossibile leggere l\'avviso PagoPA.', 'The PagoPA notice could not be read.', 'Die PagoPA-Aufforderung konnte nicht gelesen werden.', 'L\'avis PagoPA n\'a pas pu être lu.'],
            'EBILL_HUB.HOOK.title' => ['Stato eBill (hub multi-società)', 'eBill status (multi-company hub)', 'eBill-Status (Hub für mehrere Gesellschaften)', 'Statut eBill (hub multi-sociétés)'],
            'EBILL_HUB.HOOK.failed' => ['Impossibile leggere lo stato eBill.', 'The eBill status could not be read.', 'Der eBill-Status konnte nicht gelesen werden.', 'Le statut eBill n\'a pas pu être lu.'],
            'EBILL_HUB.HOOK.openMonitor' => ['Apri il monitor', 'Open the monitor', 'Monitor öffnen', 'Ouvrir le suivi'],
            'EBILL_HUB.HOOK.recipient' => ['Destinatario eBill (hub)', 'eBill recipient (hub)', 'eBill-Empfänger (Hub)', 'Destinataire eBill (hub)'],
            'EBILL_HUB.HOOK.notVerified' => ['Non ancora verificato', 'Not verified yet', 'Noch nicht geprüft', 'Pas encore vérifié'],
        ];
    }
}
