<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the print engine and visual document designer (issue 388): the template list, the millimetre canvas with its
 * rulers, zoom and snap grid, the field tree and palette, the inspector, the protected regulatory zones (Swiss QR bill, Italian
 * courtesy footer), the version history with the rollback, the live preview and the letterhead profiles.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (QR, PDF, ZPL, ESC/POS, SIX, IBAN, QR-IBAN, FatturaPA) stay untranslated. The labels of the enumerations,
 * the binding fields and the compliance violations (PRINTD.DOCTYPE.*, PRINTD.FIELD.*, PRINTD.VIOLATION.* ...) live in
 * PrintDesignerCatalogFrontendTranslations.
 */
final class PrintDesignerUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::list(),
            self::designer(),
            self::canvas(),
            self::sidebar(),
            self::inspector(),
            self::zones(),
            self::versions(),
            self::preview(),
            self::letterheads(),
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
            'NAV.PRINT_DESIGNER' => ['Stampe e modelli', 'Print engine', 'Druck und Vorlagen', 'Impression et modèles'],
            'NAV.PRINT_DESIGNER_TEMPLATES' => ['Modelli di stampa', 'Print templates', 'Druckvorlagen', 'Modèles d’impression'],
            'NAV.PRINT_DESIGNER_NEW' => ['Nuovo modello', 'New template', 'Neue Vorlage', 'Nouveau modèle'],
            'NAV.PRINT_DESIGNER_DESIGNER' => ['Designer documenti', 'Document designer', 'Dokument-Designer', 'Concepteur de documents'],
            'NAV.PRINT_DESIGNER_LETTERHEADS' => ['Carte intestate e marchi', 'Letterheads and brands', 'Briefpapier und Marken', 'Papier à en-tête et marques'],
            'PAGE_TITLE.PRINT_DESIGNER' => ['Stampe e modelli documento', 'Print engine and document templates', 'Druck und Dokumentvorlagen', 'Impression et modèles de documents'],
            'PAGE_TITLE.PRINT_DESIGNER_TEMPLATES' => ['Modelli di stampa', 'Print templates', 'Druckvorlagen', 'Modèles d’impression'],
            'PAGE_TITLE.PRINT_DESIGNER_DESIGNER' => ['Designer visuale dei documenti', 'Visual document designer', 'Visueller Dokument-Designer', 'Concepteur visuel de documents'],
            'PAGE_TITLE.PRINT_DESIGNER_LETTERHEADS' => ['Carte intestate e marchi', 'Letterheads and brands', 'Briefpapier und Marken', 'Papier à en-tête et marques'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'PRINTD.UI.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PRINTD.UI.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'PRINTD.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function list(): array
    {
        return [
            'PRINTD.UI.list.title' => ['Modelli di stampa', 'Print templates', 'Druckvorlagen', 'Modèles d’impression'],
            'PRINTD.UI.list.subtitle' => ['Fatture, DDT, buste paga ed etichette ZPL con QR-bill svizzero protetto.', 'Invoices, delivery notes, payslips and ZPL labels with a protected Swiss QR bill.', 'Rechnungen, Lieferscheine, Lohnabrechnungen und ZPL-Etiketten mit geschützter Schweizer QR-Rechnung.', 'Factures, bons de livraison, fiches de paie et étiquettes ZPL avec QR-facture suisse protégée.'],
            'PRINTD.UI.list.search' => ['Cerca modelli', 'Search templates', 'Vorlagen suchen', 'Rechercher des modèles'],
            'PRINTD.UI.list.allTypes' => ['Tutti i tipi di documento', 'All document types', 'Alle Dokumenttypen', 'Tous les types de document'],
            'PRINTD.UI.list.allSizes' => ['Tutti i formati', 'All page sizes', 'Alle Seitenformate', 'Tous les formats'],
            'PRINTD.UI.list.new' => ['Nuovo modello', 'New template', 'Neue Vorlage', 'Nouveau modèle'],
            'PRINTD.UI.list.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'PRINTD.UI.list.type' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'PRINTD.UI.list.size' => ['Formato', 'Page size', 'Seitenformat', 'Format'],
            'PRINTD.UI.list.version' => ['Versione', 'Version', 'Version', 'Version'],
            'PRINTD.UI.list.updated' => ['Aggiornato il', 'Updated', 'Aktualisiert', 'Mis à jour'],
            'PRINTD.UI.list.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'PRINTD.UI.list.default' => ['Predefinito', 'Default', 'Standard', 'Par défaut'],
            'PRINTD.UI.list.system' => ['Di sistema', 'System', 'System', 'Système'],
            'PRINTD.UI.list.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'PRINTD.UI.list.makeDefault' => ['Imposta come predefinito', 'Make default', 'Als Standard festlegen', 'Définir par défaut'],
            'PRINTD.UI.list.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'PRINTD.UI.list.confirmDelete' => ['Eliminare definitivamente?', 'Delete for good?', 'Endgültig löschen?', 'Supprimer définitivement ?'],
            'PRINTD.UI.list.deleted' => ['Elemento eliminato.', 'Item deleted.', 'Element gelöscht.', 'Élément supprimé.'],
            'PRINTD.UI.list.defaultSet' => ['Modello predefinito aggiornato.', 'Default template updated.', 'Standardvorlage aktualisiert.', 'Modèle par défaut mis à jour.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function designer(): array
    {
        return [
            'PRINTD.UI.designer.title' => ['Designer documenti', 'Document designer', 'Dokument-Designer', 'Concepteur de documents'],
            'PRINTD.UI.designer.untitled' => ['Modello senza nome', 'Untitled template', 'Unbenannte Vorlage', 'Modèle sans nom'],
            'PRINTD.UI.designer.back' => ['Torna ai modelli', 'Back to templates', 'Zurück zu den Vorlagen', 'Retour aux modèles'],
            'PRINTD.UI.designer.letterhead' => ['Carta intestata', 'Letterhead', 'Briefpapier', 'Papier à en-tête'],
            'PRINTD.UI.designer.noLetterhead' => ['Nessuna carta intestata', 'No letterhead', 'Kein Briefpapier', 'Aucun papier à en-tête'],
            'PRINTD.UI.designer.manageLetterheads' => ['Gestisci marchi', 'Manage brands', 'Marken verwalten', 'Gérer les marques'],
            'PRINTD.UI.designer.previewLanguage' => ['Lingua di anteprima', 'Preview language', 'Vorschausprache', 'Langue de l’aperçu'],
            'PRINTD.UI.designer.validate' => ['Verifica conformità', 'Check compliance', 'Konformität prüfen', 'Vérifier la conformité'],
            'PRINTD.UI.designer.history' => ['Cronologia versioni', 'Version history', 'Versionsverlauf', 'Historique des versions'],
            'PRINTD.UI.designer.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'PRINTD.UI.designer.save' => ['Salva modello', 'Save template', 'Vorlage speichern', 'Enregistrer le modèle'],
            'PRINTD.UI.designer.saved' => ['Modello salvato: nuova versione registrata.', 'Template saved: a new version was recorded.', 'Vorlage gespeichert: neue Version erfasst.', 'Modèle enregistré : nouvelle version créée.'],
            'PRINTD.UI.designer.saveFailed' => ['Salvataggio non riuscito: controlla le violazioni di conformità.', 'Saving failed: check the compliance violations.', 'Speichern fehlgeschlagen: Konformitätsverstöße prüfen.', 'Échec de l’enregistrement : vérifiez les violations de conformité.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function canvas(): array
    {
        return [
            'PRINTD.UI.canvas.zoom' => ['Zoom', 'Zoom', 'Zoom', 'Zoom'],
            'PRINTD.UI.canvas.fitWidth' => ['Adatta alla larghezza', 'Fit to width', 'An Breite anpassen', 'Ajuster à la largeur'],
            'PRINTD.UI.canvas.snap' => ['Aggancio alla griglia', 'Snap to grid', 'Am Raster einrasten', 'Aimantation à la grille'],
            'PRINTD.UI.canvas.resize' => ['Ridimensiona elemento', 'Resize element', 'Element skalieren', 'Redimensionner l’élément'],
            'PRINTD.UI.canvas.refusal_outside_page' => ['L’elemento deve restare dentro la pagina.', 'The element must stay inside the page.', 'Das Element muss innerhalb der Seite bleiben.', 'L’élément doit rester dans la page.'],
            'PRINTD.UI.canvas.refusal_locked_zone' => ['Zona regolamentare protetta: gli elementi non possono entrarvi.', 'Protected regulatory zone: elements cannot enter it.', 'Geschützte regulatorische Zone: Elemente dürfen sie nicht betreten.', 'Zone réglementaire protégée : les éléments ne peuvent pas y entrer.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sidebar(): array
    {
        return [
            'PRINTD.UI.sidebar.palette' => ['Blocchi', 'Blocks', 'Bausteine', 'Blocs'],
            'PRINTD.UI.sidebar.fields' => ['Campi dati', 'Data fields', 'Datenfelder', 'Champs de données'],
            'PRINTD.UI.sidebar.searchFields' => ['Cerca un campo', 'Search a field', 'Feld suchen', 'Rechercher un champ'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspector(): array
    {
        return [
            'PRINTD.UI.inspector.x' => ['X', 'X', 'X', 'X'],
            'PRINTD.UI.inspector.y' => ['Y', 'Y', 'Y', 'Y'],
            'PRINTD.UI.inspector.width' => ['Larghezza', 'Width', 'Breite', 'Largeur'],
            'PRINTD.UI.inspector.height' => ['Altezza', 'Height', 'Höhe', 'Hauteur'],
            'PRINTD.UI.inspector.typography' => ['Tipografia', 'Typography', 'Typografie', 'Typographie'],
            'PRINTD.UI.inspector.fontFamily' => ['Carattere', 'Font family', 'Schriftart', 'Police'],
            'PRINTD.UI.inspector.fontSize' => ['Dimensione', 'Size', 'Grösse', 'Taille'],
            'PRINTD.UI.inspector.lineHeight' => ['Interlinea', 'Line height', 'Zeilenhöhe', 'Interligne'],
            'PRINTD.UI.inspector.fontWeight' => ['Peso', 'Weight', 'Schriftschnitt', 'Graisse'],
            'PRINTD.UI.inspector.weightNormal' => ['Normale', 'Regular', 'Normal', 'Normal'],
            'PRINTD.UI.inspector.weightBold' => ['Grassetto', 'Bold', 'Fett', 'Gras'],
            'PRINTD.UI.inspector.alignment' => ['Allineamento', 'Alignment', 'Ausrichtung', 'Alignement'],
            'PRINTD.UI.inspector.align_left' => ['A sinistra', 'Left', 'Links', 'À gauche'],
            'PRINTD.UI.inspector.align_center' => ['Centrato', 'Center', 'Zentriert', 'Centré'],
            'PRINTD.UI.inspector.align_right' => ['A destra', 'Right', 'Rechts', 'À droite'],
            'PRINTD.UI.inspector.align_justify' => ['Giustificato', 'Justified', 'Blocksatz', 'Justifié'],
            'PRINTD.UI.inspector.color' => ['Colore', 'Color', 'Farbe', 'Couleur'],
            'PRINTD.UI.inspector.content' => ['Contenuto con campi dati', 'Content with data fields', 'Inhalt mit Datenfeldern', 'Contenu avec champs de données'],
            'PRINTD.UI.inspector.binding' => ['Campo collegato', 'Bound field', 'Verknüpftes Feld', 'Champ lié'],
            'PRINTD.UI.inspector.format' => ['Formato localizzato', 'Localized format', 'Lokalisiertes Format', 'Format localisé'],
            'PRINTD.UI.inspector.formatType' => ['Tipo di formato', 'Format type', 'Formattyp', 'Type de format'],
            'PRINTD.UI.inspector.format_text' => ['Testo', 'Text', 'Text', 'Texte'],
            'PRINTD.UI.inspector.format_currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'PRINTD.UI.inspector.format_date' => ['Data', 'Date', 'Datum', 'Date'],
            'PRINTD.UI.inspector.format_number' => ['Numero', 'Number', 'Zahl', 'Nombre'],
            'PRINTD.UI.inspector.decimals' => ['Decimali', 'Decimals', 'Dezimalstellen', 'Décimales'],
            'PRINTD.UI.inspector.visibility' => ['Visibilità condizionale', 'Conditional visibility', 'Bedingte Sichtbarkeit', 'Visibilité conditionnelle'],
            'PRINTD.UI.inspector.ruleValue' => ['Valore della regola', 'Rule value', 'Regelwert', 'Valeur de la règle'],
            'PRINTD.UI.inspector.addRule' => ['Aggiungi regola', 'Add rule', 'Regel hinzufügen', 'Ajouter une règle'],
            'PRINTD.UI.inspector.removeRule' => ['Rimuovi regola', 'Remove rule', 'Regel entfernen', 'Supprimer la règle'],
            'PRINTD.UI.inspector.complexExpression' => ['Espressione complessa: modificala nel campo qui sotto.', 'Complex expression: edit it in the field below.', 'Komplexer Ausdruck: im Feld darunter bearbeiten.', 'Expression complexe : modifiez-la dans le champ ci-dessous.'],
            'PRINTD.UI.inspector.rawExpression' => ['Espressione (es. Document.Currency == \'EUR\')', 'Expression (e.g. Document.Currency == \'EUR\')', 'Ausdruck (z. B. Document.Currency == \'EUR\')', 'Expression (p. ex. Document.Currency == \'EUR\')'],
            'PRINTD.UI.inspector.expressionInvalid' => ['Espressione non valida: controlla parentesi e apici.', 'Invalid expression: check parentheses and quotes.', 'Ungültiger Ausdruck: Klammern und Anführungszeichen prüfen.', 'Expression invalide : vérifiez les parenthèses et les guillemets.'],
            'PRINTD.UI.inspector.lockedElement' => ['Elemento della zona protetta: posizione e dimensioni sono bloccate.', 'Protected zone element: position and size are locked.', 'Element der geschützten Zone: Position und Grösse sind gesperrt.', 'Élément de la zone protégée : position et taille verrouillées.'],
            'PRINTD.UI.inspector.remove' => ['Rimuovi elemento', 'Remove element', 'Element entfernen', 'Supprimer l’élément'],
            'PRINTD.UI.inspector.page' => ['Proprietà del modello', 'Template properties', 'Vorlageneigenschaften', 'Propriétés du modèle'],
            'PRINTD.UI.inspector.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'PRINTD.UI.inspector.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'PRINTD.UI.inspector.documentType' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'PRINTD.UI.inspector.pageSize' => ['Formato pagina', 'Page size', 'Seitenformat', 'Format de page'],
            'PRINTD.UI.inspector.orientation' => ['Orientamento', 'Orientation', 'Ausrichtung', 'Orientation'],
            'PRINTD.UI.inspector.zones' => ['Zone regolamentari protette', 'Protected regulatory zones', 'Geschützte regulatorische Zonen', 'Zones réglementaires protégées'],
            'PRINTD.UI.inspector.scissors' => ['Linea di taglio con forbici', 'Perforation line with scissors', 'Perforationslinie mit Schere', 'Ligne de perforation avec ciseaux'],
            'PRINTD.UI.inspector.isDefault' => ['Predefinito per questo tipo di documento', 'Default for this document type', 'Standard für diesen Dokumenttyp', 'Par défaut pour ce type de document'],
            'PRINTD.UI.inspector.css' => ['Stili CSS di stampa', 'Print CSS styles', 'Druck-CSS-Stile', 'Styles CSS d’impression'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function zones(): array
    {
        return [
            'PRINTD.UI.zone.sixCertified' => ['SIX certificato', 'SIX certified', 'SIX-zertifiziert', 'Certifié SIX'],
            'PRINTD.UI.zone.sixPending' => ['QR-bill SIX da verificare', 'SIX QR bill to verify', 'SIX-QR-Rechnung zu prüfen', 'QR-facture SIX à vérifier'],
            'PRINTD.UI.zone.fatturaCompliant' => ['Conforme FatturaPA', 'FatturaPA compliant', 'FatturaPA-konform', 'Conforme FatturaPA'],
            'PRINTD.UI.zone.fatturaPending' => ['FatturaPA da verificare', 'FatturaPA to verify', 'FatturaPA zu prüfen', 'FatturaPA à vérifier'],
            'PRINTD.UI.qrbill.receipt' => ['Ricevuta', 'Receipt', 'Empfangsschein', 'Récépissé'],
            'PRINTD.UI.qrbill.paymentPart' => ['Sezione pagamento', 'Payment part', 'Zahlteil', 'Section paiement'],
            'PRINTD.UI.qrbill.account' => ['Conto / Pagabile a', 'Account / Payable to', 'Konto / Zahlbar an', 'Compte / Payable à'],
            'PRINTD.UI.qrbill.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'PRINTD.UI.qrbill.additionalInformation' => ['Informazioni aggiuntive', 'Additional information', 'Zusätzliche Informationen', 'Informations supplémentaires'],
            'PRINTD.UI.qrbill.payableBy' => ['Pagabile da', 'Payable by', 'Zahlbar durch', 'Payable par'],
            'PRINTD.UI.qrbill.currency' => ['Valuta', 'Currency', 'Währung', 'Monnaie'],
            'PRINTD.UI.qrbill.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function versions(): array
    {
        return [
            'PRINTD.UI.versions.title' => ['Cronologia versioni', 'Version history', 'Versionsverlauf', 'Historique des versions'],
            'PRINTD.UI.versions.empty' => ['Nessuna versione registrata.', 'No version recorded.', 'Keine Version erfasst.', 'Aucune version enregistrée.'],
            'PRINTD.UI.versions.version' => ['Versione', 'Version', 'Version', 'Version'],
            'PRINTD.UI.versions.current' => ['(attuale)', '(current)', '(aktuell)', '(actuelle)'],
            'PRINTD.UI.versions.added' => ['aggiunti', 'added', 'hinzugefügt', 'ajoutés'],
            'PRINTD.UI.versions.removed' => ['rimossi', 'removed', 'entfernt', 'supprimés'],
            'PRINTD.UI.versions.changed' => ['modificati', 'changed', 'geändert', 'modifiés'],
            'PRINTD.UI.versions.rollback' => ['Ripristina questa versione', 'Roll back to this version', 'Auf diese Version zurücksetzen', 'Revenir à cette version'],
            'PRINTD.UI.versions.confirmTitle' => ['Ripristinare la versione?', 'Roll back this version?', 'Version zurücksetzen?', 'Restaurer la version ?'],
            'PRINTD.UI.versions.confirmBody' => ['Il contenuto della versione scelta diventa una nuova versione; la cronologia resta intatta.', 'The content of the chosen version becomes a new version; the history stays intact.', 'Der Inhalt der gewählten Version wird zu einer neuen Version; der Verlauf bleibt erhalten.', 'Le contenu de la version choisie devient une nouvelle version ; l’historique reste intact.'],
            'PRINTD.UI.versions.rolledBack' => ['Versione ripristinata come nuova versione.', 'Version restored as a new version.', 'Version als neue Version wiederhergestellt.', 'Version restaurée en tant que nouvelle version.'],
            'PRINTD.UI.versions.rollbackFailed' => ['Ripristino non riuscito: la versione non supera i controlli di conformità.', 'Rollback failed: the version does not pass the compliance checks.', 'Zurücksetzen fehlgeschlagen: Die Version besteht die Konformitätsprüfungen nicht.', 'Échec de la restauration : la version ne passe pas les contrôles de conformité.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function preview(): array
    {
        return [
            'PRINTD.UI.preview.title' => ['Anteprima di stampa', 'Print preview', 'Druckvorschau', 'Aperçu d’impression'],
            'PRINTD.UI.preview.source' => ['Documento reale', 'Real document', 'Echtes Dokument', 'Document réel'],
            'PRINTD.UI.preview.sampleData' => ['Dati di esempio', 'Sample data', 'Beispieldaten', 'Données d’exemple'],
            'PRINTD.UI.preview.format' => ['Formato di uscita', 'Output format', 'Ausgabeformat', 'Format de sortie'],
            'PRINTD.UI.preview.render' => ['Genera anteprima', 'Render preview', 'Vorschau erzeugen', 'Générer l’aperçu'],
            'PRINTD.UI.preview.pages' => ['pagine', 'pages', 'Seiten', 'pages'],
            'PRINTD.UI.preview.pdfTitle' => ['Anteprima PDF del documento', 'PDF preview of the document', 'PDF-Vorschau des Dokuments', 'Aperçu PDF du document'],
            'PRINTD.UI.preview.copy' => ['Copia', 'Copy', 'Kopieren', 'Copier'],
            'PRINTD.UI.preview.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'PRINTD.UI.preview.saveFirst' => ['Salva il modello prima di generare l’anteprima.', 'Save the template before rendering the preview.', 'Speichern Sie die Vorlage, bevor Sie die Vorschau erzeugen.', 'Enregistrez le modèle avant de générer l’aperçu.'],
            'PRINTD.UI.preview.failed' => ['Anteprima non riuscita.', 'The preview failed.', 'Die Vorschau ist fehlgeschlagen.', 'L’aperçu a échoué.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function letterheads(): array
    {
        return [
            'PRINTD.UI.letterhead.title' => ['Carte intestate e marchi', 'Letterheads and brands', 'Briefpapier und Marken', 'Papier à en-tête et marques'],
            'PRINTD.UI.letterhead.subtitle' => ['Loghi, colori e IBAN stampati sui documenti di ciascun marchio commerciale.', 'Logos, colours and IBANs printed on the documents of each commercial brand.', 'Logos, Farben und IBAN, die auf den Dokumenten jeder Handelsmarke gedruckt werden.', 'Logos, couleurs et IBAN imprimés sur les documents de chaque marque commerciale.'],
            'PRINTD.UI.letterhead.new' => ['Nuovo marchio', 'New brand', 'Neue Marke', 'Nouvelle marque'],
            'PRINTD.UI.letterhead.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'PRINTD.UI.letterhead.form' => ['Profilo di carta intestata', 'Letterhead profile', 'Briefpapier-Profil', 'Profil de papier à en-tête'],
            'PRINTD.UI.letterhead.brand' => ['Nome del marchio', 'Brand name', 'Markenname', 'Nom de la marque'],
            'PRINTD.UI.letterhead.logo' => ['Logo principale', 'Main logo', 'Hauptlogo', 'Logo principal'],
            'PRINTD.UI.letterhead.secondaryLogo' => ['Logo secondario', 'Secondary logo', 'Zweites Logo', 'Logo secondaire'],
            'PRINTD.UI.letterhead.ibanChf' => ['IBAN CHF', 'IBAN CHF', 'IBAN CHF', 'IBAN CHF'],
            'PRINTD.UI.letterhead.ibanEur' => ['IBAN EUR', 'IBAN EUR', 'IBAN EUR', 'IBAN EUR'],
            'PRINTD.UI.letterhead.qrIban' => ['QR-IBAN', 'QR-IBAN', 'QR-IBAN', 'QR-IBAN'],
            'PRINTD.UI.letterhead.primaryColor' => ['Colore primario', 'Primary colour', 'Primärfarbe', 'Couleur principale'],
            'PRINTD.UI.letterhead.accentColor' => ['Colore di accento', 'Accent colour', 'Akzentfarbe', 'Couleur d’accent'],
            'PRINTD.UI.letterhead.saved' => ['Profilo salvato.', 'Profile saved.', 'Profil gespeichert.', 'Profil enregistré.'],
            'PRINTD.UI.letterhead.deleted' => ['Profilo eliminato.', 'Profile deleted.', 'Profil gelöscht.', 'Profil supprimé.'],
        ];
    }
}
