<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the digital dossier of the document management module (Issue #210): the embeddable dossier panel of every
 * business record, the multi-file upload, the version history and rollback drawer, the previewer with the OCR text, the
 * central explorer with full-text search, the signature badges and the storage quota widget.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (OCR, PDF, SHA-256, eIDAS, ZertES, FES, FEA, FEQ, AES, QES) stay untranslated. Placeholders are `{name}`.
 */
final class DmsDossierFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.DMS_EXPLORER' => ['Esplora documenti', 'Document explorer', 'Dokumentenexplorer', 'Explorateur de documents'],
            'PAGE_TITLE.DMS_EXPLORER' => ['Esplora documenti', 'Document explorer', 'Dokumentenexplorer', 'Explorateur de documents'],

            'dmsDossier.title' => ['Fascicolo digitale', 'Digital dossier', 'Digitale Akte', 'Dossier numérique'],
            'dmsDossier.tab' => ['Fascicolo', 'Dossier', 'Akte', 'Dossier'],
            'dmsDossier.saveFirst' => ['Salva il record per aprire il suo fascicolo.', 'Save the record to open its dossier.', 'Speichern Sie den Datensatz, um seine Akte zu öffnen.', 'Enregistrez l’élément pour ouvrir son dossier.'],
            'dmsDossier.empty' => ['Nessun documento nel fascicolo.', 'No documents in the dossier.', 'Keine Dokumente in der Akte.', 'Aucun document dans le dossier.'],
            'dmsDossier.confidential' => ['Riservato', 'Confidential', 'Vertraulich', 'Confidentiel'],

            'dmsDossier.summary.documents' => ['{count} documenti', '{count} documents', '{count} Dokumente', '{count} documents'],
            'dmsDossier.summary.signed' => ['{count} firmati', '{count} signed', '{count} signiert', '{count} signés'],
            'dmsDossier.summary.pending' => ['{count} in attesa di firma', '{count} awaiting signature', '{count} warten auf Signatur', '{count} en attente de signature'],
            'dmsDossier.summary.confidential' => ['{count} riservati', '{count} confidential', '{count} vertraulich', '{count} confidentiels'],

            'dmsDossier.search.placeholder' => ['Cerca nel contenuto, nei metadati e nei testi OCR…', 'Search content, metadata and OCR text…', 'In Inhalt, Metadaten und OCR-Text suchen…', 'Rechercher dans le contenu, les métadonnées et le texte OCR…'],
            'dmsDossier.filter.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'dmsDossier.filter.signature' => ['Stato firma', 'Signature state', 'Signaturstatus', 'État de signature'],
            'dmsDossier.filter.entityType' => ['Tipo di record', 'Record type', 'Datensatztyp', 'Type d’élément'],
            'dmsDossier.filter.tags' => ['Etichette', 'Tags', 'Tags', 'Étiquettes'],
            'dmsDossier.filter.source' => ['Origine', 'Origin', 'Herkunft', 'Origine'],

            'dmsDossier.column.title' => ['Documento', 'Document', 'Dokument', 'Document'],
            'dmsDossier.column.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'dmsDossier.column.signature' => ['Firma', 'Signature', 'Signatur', 'Signature'],
            'dmsDossier.column.version' => ['Versione', 'Version', 'Version', 'Version'],
            'dmsDossier.column.size' => ['Dimensione', 'Size', 'Größe', 'Taille'],
            'dmsDossier.column.updated' => ['Aggiornato', 'Updated', 'Aktualisiert', 'Mis à jour'],
            'dmsDossier.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],

            'dmsDossier.action.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'dmsDossier.action.versions' => ['Versioni', 'Versions', 'Versionen', 'Versions'],
            'dmsDossier.action.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'dmsDossier.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],

            'dmsDossier.category.contract' => ['Contratto', 'Contract', 'Vertrag', 'Contrat'],
            'dmsDossier.category.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'dmsDossier.category.receipt' => ['Ricevuta o scontrino', 'Receipt', 'Beleg', 'Reçu'],
            'dmsDossier.category.identity' => ['Documento di identità', 'Identity document', 'Ausweisdokument', 'Pièce d’identité'],
            'dmsDossier.category.certificate' => ['Certificato', 'Certificate', 'Zertifikat', 'Certificat'],
            'dmsDossier.category.correspondence' => ['Corrispondenza', 'Correspondence', 'Korrespondenz', 'Correspondance'],
            'dmsDossier.category.technical' => ['Documentazione tecnica', 'Technical documentation', 'Technische Dokumentation', 'Documentation technique'],
            'dmsDossier.category.hr' => ['Personale', 'Human resources', 'Personal', 'Ressources humaines'],
            'dmsDossier.category.other' => ['Altro', 'Other', 'Sonstiges', 'Autre'],

            'dmsDossier.entity.contact' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'dmsDossier.entity.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'dmsDossier.entity.sales_order' => ['Ordine cliente', 'Sales order', 'Kundenauftrag', 'Commande client'],
            'dmsDossier.entity.purchase_order' => ['Ordine fornitore', 'Purchase order', 'Bestellung', 'Commande fournisseur'],
            'dmsDossier.entity.project' => ['Commessa', 'Project', 'Projekt', 'Projet'],
            'dmsDossier.entity.employee' => ['Dipendente', 'Employee', 'Mitarbeiter', 'Employé'],
            'dmsDossier.entity.quote' => ['Preventivo', 'Quote', 'Offerte', 'Devis'],
            'dmsDossier.entity.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'dmsDossier.entity.supplier_invoice' => ['Fattura fornitore', 'Supplier invoice', 'Lieferantenrechnung', 'Facture fournisseur'],
            'dmsDossier.entity.delivery_note' => ['DDT', 'Delivery note', 'Lieferschein', 'Bon de livraison'],
            'dmsDossier.entity.service_contract' => ['Contratto di servizio', 'Service contract', 'Servicevertrag', 'Contrat de service'],
            'dmsDossier.entity.supplier_contract' => ['Contratto fornitore', 'Supplier contract', 'Lieferantenvertrag', 'Contrat fournisseur'],
            'dmsDossier.entity.asset' => ['Cespite', 'Asset', 'Anlagegut', 'Immobilisation'],
            'dmsDossier.entity.work_order' => ['Ordine di lavoro', 'Work order', 'Arbeitsauftrag', 'Ordre de travail'],
            'dmsDossier.entity.expense' => ['Nota spese', 'Expense', 'Spesenabrechnung', 'Note de frais'],
            'dmsDossier.entity.ticket' => ['Ticket', 'Ticket', 'Ticket', 'Ticket'],
            'dmsDossier.entity.journal_entry' => ['Scrittura contabile', 'Journal entry', 'Buchung', 'Écriture comptable'],
            'dmsDossier.entity.purchase_requisition' => ['Richiesta di acquisto', 'Purchase requisition', 'Bestellanforderung', 'Demande d’achat'],
            'dmsDossier.entity.service_report' => ['Rapporto di intervento', 'Service report', 'Serviceprotokoll', 'Rapport d’intervention'],
            'dmsDossier.entity.appointment' => ['Appuntamento', 'Appointment', 'Termin', 'Rendez-vous'],

            'dmsDossier.signature.none' => ['Non firmato', 'Not signed', 'Nicht signiert', 'Non signé'],
            'dmsDossier.signature.pending' => ['In attesa di firma', 'Awaiting signature', 'Wartet auf Signatur', 'En attente de signature'],
            'dmsDossier.signature.signed' => ['Firmato', 'Signed', 'Signiert', 'Signé'],
            'dmsDossier.signature.declined' => ['Firma rifiutata', 'Signature declined', 'Signatur abgelehnt', 'Signature refusée'],
            'dmsDossier.signature.expired' => ['Richiesta di firma scaduta', 'Signature request expired', 'Signaturanfrage abgelaufen', 'Demande de signature expirée'],
            'dmsDossier.signature.cancelled' => ['Richiesta di firma annullata', 'Signature request cancelled', 'Signaturanfrage widerrufen', 'Demande de signature annulée'],
            'dmsDossier.signature.locked' => ['Firmato e bloccato', 'Signed and locked', 'Signiert und gesperrt', 'Signé et verrouillé'],

            'dmsDossier.ocr.queued' => ['In coda', 'Queued', 'In Warteschlange', 'En file d’attente'],
            'dmsDossier.ocr.processing' => ['In elaborazione', 'Processing', 'In Bearbeitung', 'En cours'],
            'dmsDossier.ocr.completed' => ['Testo estratto', 'Text extracted', 'Text extrahiert', 'Texte extrait'],
            'dmsDossier.ocr.failed' => ['Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échec'],
            'dmsDossier.ocr.engine' => ['Motore', 'Engine', 'Engine', 'Moteur'],
            'dmsDossier.ocr.confidence' => ['Affidabilità', 'Confidence', 'Zuverlässigkeit', 'Fiabilité'],
            'dmsDossier.ocr.pending' => ['Il testo non è ancora disponibile.', 'The text is not available yet.', 'Der Text ist noch nicht verfügbar.', 'Le texte n’est pas encore disponible.'],
            'dmsDossier.ocr.none' => ['Nessuna lettura OCR per questa versione.', 'No OCR run for this version.', 'Kein OCR-Lauf für diese Version.', 'Aucune lecture OCR pour cette version.'],

            'dmsDossier.source.web' => ['Caricato dal web', 'Uploaded on the web', 'Im Web hochgeladen', 'Téléversé sur le web'],
            'dmsDossier.source.mobile_camera' => ['Scansione da mobile', 'Mobile scan', 'Mobiler Scan', 'Scan mobile'],
            'dmsDossier.source.signature' => ['File firmato', 'Signed file', 'Signierte Datei', 'Fichier signé'],
            'dmsDossier.source.restore' => ['Ripristino', 'Restore', 'Wiederherstellung', 'Restauration'],
            'dmsDossier.source.api' => ['API', 'API', 'API', 'API'],

            'dmsDossier.snippet.ocr' => ['Testo OCR', 'OCR text', 'OCR-Text', 'Texte OCR'],
            'dmsDossier.snippet.title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'dmsDossier.snippet.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'dmsDossier.snippet.metadata' => ['Metadati', 'Metadata', 'Metadaten', 'Métadonnées'],

            'dmsDossier.upload.dropHint' => ['Trascina qui i file o clicca per sceglierli', 'Drag files here or click to choose them', 'Dateien hierher ziehen oder zum Auswählen klicken', 'Glissez les fichiers ici ou cliquez pour les choisir'],
            'dmsDossier.upload.dropSubHint' => ['Più file alla volta; PDF, immagini, Office, XML, e-mail. Massimo 25 MB per file.', 'Several files at once; PDF, images, Office, XML, e-mail. 25 MB maximum per file.', 'Mehrere Dateien gleichzeitig; PDF, Bilder, Office, XML, E-Mail. Höchstens 25 MB pro Datei.', 'Plusieurs fichiers à la fois ; PDF, images, Office, XML, e-mail. 25 Mo maximum par fichier.'],
            'dmsDossier.upload.category' => ['Categoria dei file', 'Category of the files', 'Kategorie der Dateien', 'Catégorie des fichiers'],
            'dmsDossier.upload.tags' => ['Etichette', 'Tags', 'Tags', 'Étiquettes'],
            'dmsDossier.upload.confidential' => ['Riservato', 'Confidential', 'Vertraulich', 'Confidentiel'],
            'dmsDossier.upload.uploadAnyway' => ['Carica comunque', 'Upload anyway', 'Trotzdem hochladen', 'Téléverser quand même'],
            'dmsDossier.upload.clear' => ['Svuota l’elenco', 'Clear the list', 'Liste leeren', 'Vider la liste'],
            'dmsDossier.upload.rejectedType' => ['Formato di file non ammesso.', 'File type not allowed.', 'Dateityp nicht erlaubt.', 'Type de fichier non autorisé.'],
            'dmsDossier.upload.rejectedSize' => ['Il file supera 25 MB.', 'The file is larger than 25 MB.', 'Die Datei ist größer als 25 MB.', 'Le fichier dépasse 25 Mo.'],
            'dmsDossier.upload.status.queued' => ['In coda', 'Queued', 'In Warteschlange', 'En attente'],
            'dmsDossier.upload.status.uploading' => ['Caricamento', 'Uploading', 'Wird hochgeladen', 'Téléversement'],
            'dmsDossier.upload.status.created' => ['Caricato', 'Uploaded', 'Hochgeladen', 'Téléversé'],
            'dmsDossier.upload.status.duplicate' => ['Duplicato: già archiviato', 'Duplicate: already stored', 'Duplikat: bereits gespeichert', 'Doublon : déjà archivé'],
            'dmsDossier.upload.status.quota_exceeded' => ['Spazio esaurito', 'Storage full', 'Speicher voll', 'Espace épuisé'],
            'dmsDossier.upload.status.failed' => ['Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échec'],

            'dmsDossier.versions.title' => ['Cronologia versioni', 'Version history', 'Versionsverlauf', 'Historique des versions'],
            'dmsDossier.versions.uploadRevision' => ['Carica una nuova revisione', 'Upload a new revision', 'Neue Revision hochladen', 'Téléverser une nouvelle révision'],
            'dmsDossier.versions.notePlaceholder' => ['Note di modifica (facoltative)', 'Change notes (optional)', 'Änderungsnotizen (optional)', 'Notes de modification (facultatives)'],
            'dmsDossier.versions.chooseFile' => ['Scegli il file', 'Choose the file', 'Datei wählen', 'Choisir le fichier'],
            'dmsDossier.versions.upload' => ['Carica la revisione', 'Upload the revision', 'Revision hochladen', 'Téléverser la révision'],
            'dmsDossier.versions.uploaded' => ['Nuova versione caricata.', 'New version uploaded.', 'Neue Version hochgeladen.', 'Nouvelle version téléversée.'],
            'dmsDossier.versions.uploadFailed' => ['Impossibile caricare la versione.', 'The version could not be uploaded.', 'Die Version konnte nicht hochgeladen werden.', 'La version n’a pas pu être téléversée.'],
            'dmsDossier.versions.current' => ['Versione attuale', 'Current version', 'Aktuelle Version', 'Version actuelle'],
            'dmsDossier.versions.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'dmsDossier.versions.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'dmsDossier.versions.compare' => ['Confronta con l’attuale', 'Compare with current', 'Mit aktueller vergleichen', 'Comparer avec l’actuelle'],
            'dmsDossier.versions.compareFailed' => ['Impossibile confrontare le versioni.', 'The versions could not be compared.', 'Die Versionen konnten nicht verglichen werden.', 'Les versions n’ont pas pu être comparées.'],
            'dmsDossier.versions.comparison' => ['Confronto v{from} → v{to}', 'Comparison v{from} → v{to}', 'Vergleich v{from} → v{to}', 'Comparaison v{from} → v{to}'],
            'dmsDossier.versions.identical' => ['Il contenuto dei due file è identico.', 'The content of the two files is identical.', 'Der Inhalt beider Dateien ist identisch.', 'Le contenu des deux fichiers est identique.'],
            'dmsDossier.versions.sizeDelta' => ['Differenza di dimensione', 'Size difference', 'Größenunterschied', 'Différence de taille'],
            'dmsDossier.versions.restore' => ['Ripristina', 'Restore', 'Wiederherstellen', 'Restaurer'],
            'dmsDossier.versions.restoreTitle' => ['Ripristinare la versione v{version}?', 'Restore version v{version}?', 'Version v{version} wiederherstellen?', 'Restaurer la version v{version} ?'],
            'dmsDossier.versions.restoreContent' => ['Il file di questa versione diventa la nuova versione corrente. La cronologia resta intatta e il ripristino è registrato nel registro di audit.', 'The file of this version becomes the new current version. The history stays intact and the restore is recorded in the audit trail.', 'Die Datei dieser Version wird zur neuen aktuellen Version. Der Verlauf bleibt erhalten und die Wiederherstellung wird im Prüfprotokoll festgehalten.', 'Le fichier de cette version devient la nouvelle version actuelle. L’historique reste intact et la restauration est enregistrée dans le journal d’audit.'],
            'dmsDossier.versions.restored' => ['Versione v{version} ripristinata.', 'Version v{version} restored.', 'Version v{version} wiederhergestellt.', 'Version v{version} restaurée.'],
            'dmsDossier.versions.restoreFailed' => ['Impossibile ripristinare la versione.', 'The version could not be restored.', 'Die Version konnte nicht wiederhergestellt werden.', 'La version n’a pas pu être restaurée.'],
            'dmsDossier.versions.restoredFrom' => ['Ripristinata dalla versione v{version}', 'Restored from version v{version}', 'Wiederhergestellt aus Version v{version}', 'Restaurée depuis la version v{version}'],

            'dmsDossier.preview.tabPreview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'dmsDossier.preview.tabText' => ['Testo OCR', 'OCR text', 'OCR-Text', 'Texte OCR'],
            'dmsDossier.preview.tabDetails' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'dmsDossier.preview.tabAudit' => ['Registro di audit', 'Audit trail', 'Prüfprotokoll', 'Journal d’audit'],
            'dmsDossier.preview.notAvailable' => ['Anteprima non disponibile per questo formato: scarica il file.', 'No preview for this format: download the file.', 'Keine Vorschau für dieses Format: Datei herunterladen.', 'Aucun aperçu pour ce format : téléchargez le fichier.'],

            'dmsDossier.field.file' => ['File', 'File', 'Datei', 'Fichier'],
            'dmsDossier.field.original_name' => ['Nome del file', 'File name', 'Dateiname', 'Nom du fichier'],
            'dmsDossier.field.version' => ['Versione', 'Version', 'Version', 'Version'],
            'dmsDossier.field.size' => ['Dimensione', 'Size', 'Größe', 'Taille'],
            'dmsDossier.field.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'dmsDossier.field.mime_type' => ['Tipo di file', 'File type', 'Dateityp', 'Type de fichier'],
            'dmsDossier.field.sha256' => ['Impronta SHA-256', 'SHA-256 fingerprint', 'SHA-256-Fingerabdruck', 'Empreinte SHA-256'],
            'dmsDossier.field.source' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'dmsDossier.field.vault' => ['Archiviazione', 'Storage', 'Speicherung', 'Stockage'],
            'dmsDossier.field.vaultYes' => ['Caveau cifrato e deduplicato', 'Encrypted, deduplicated vault', 'Verschlüsselter, deduplizierter Tresor', 'Coffre chiffré et dédupliqué'],
            'dmsDossier.field.vaultNo' => ['Allegato esistente (per riferimento)', 'Existing attachment (by reference)', 'Bestehender Anhang (per Referenz)', 'Pièce jointe existante (par référence)'],
            'dmsDossier.field.uploaded' => ['Caricato il', 'Uploaded on', 'Hochgeladen am', 'Téléversé le'],
            'dmsDossier.field.uploaded_by' => ['Caricato da', 'Uploaded by', 'Hochgeladen von', 'Téléversé par'],
            'dmsDossier.field.signature' => ['Firma', 'Signature', 'Signatur', 'Signature'],

            'dmsDossier.storage.title' => ['Spazio nel caveau documenti', 'Document vault space', 'Speicherplatz im Dokumententresor', 'Espace du coffre documentaire'],
            'dmsDossier.storage.used' => ['{used} usati su {quota}', '{used} used of {quota}', '{used} von {quota} belegt', '{used} utilisés sur {quota}'],
            'dmsDossier.storage.usedUnlimited' => ['{used} usati (senza limite)', '{used} used (no limit)', '{used} belegt (ohne Limit)', '{used} utilisés (sans limite)'],
            'dmsDossier.storage.saved' => ['La deduplicazione ha risparmiato {saved}', 'Deduplication saved {saved}', 'Deduplizierung hat {saved} gespart', 'La déduplication a économisé {saved}'],
            'dmsDossier.storage.nearLimit' => ['Quasi esaurito', 'Almost full', 'Fast voll', 'Presque plein'],
            'dmsDossier.storage.full' => ['Esaurito', 'Full', 'Voll', 'Plein'],

            'dmsDossier.explorer.title' => ['Esplora documenti', 'Document explorer', 'Dokumentenexplorer', 'Explorateur de documents'],
            'dmsDossier.explorer.subtitle' => ['Cerca dentro i documenti di tutta l’azienda, anche nel testo letto con l’OCR.', 'Search inside the documents of the whole company, including the text read by OCR.', 'Durchsuchen Sie die Dokumente des ganzen Unternehmens, auch den per OCR gelesenen Text.', 'Recherchez dans les documents de toute l’entreprise, y compris le texte lu par OCR.'],
            'dmsDossier.explorer.empty' => ['Nessun documento corrisponde alla ricerca.', 'No document matches the search.', 'Kein Dokument entspricht der Suche.', 'Aucun document ne correspond à la recherche.'],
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
