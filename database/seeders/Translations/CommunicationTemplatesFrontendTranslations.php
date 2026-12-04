<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the message and letter template editor: list, editor with clickable dynamic placeholders, live preview
 * and letter PDF. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the
 * French text fr-CH.
 */
final class CommunicationTemplatesFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.COMMUNICATION_TEMPLATES' => ['Modelli di messaggio', 'Message templates', 'Nachrichtenvorlagen', 'Modèles de message'],

            'COMM_TEMPLATES.TITLE' => ['Modelli di messaggio e lettere', 'Message and letter templates', 'Nachrichten- und Briefvorlagen', 'Modèles de messages et de lettres'],
            'COMM_TEMPLATES.SUBTITLE' => ['Testi con segnaposto dinamici per email, messaggi e lettere in PDF, per lingua.', 'Texts with dynamic placeholders for emails, messages and PDF letters, per language.', 'Texte mit dynamischen Platzhaltern für E-Mails, Nachrichten und PDF-Briefe, pro Sprache.', 'Textes avec variables dynamiques pour e-mails, messages et lettres PDF, par langue.'],
            'COMM_TEMPLATES.NEW' => ['Nuovo modello', 'New template', 'Neue Vorlage', 'Nouveau modèle'],
            'COMM_TEMPLATES.EDIT_TITLE' => ['Modifica modello', 'Edit template', 'Vorlage bearbeiten', 'Modifier le modèle'],
            'COMM_TEMPLATES.EMPTY' => ['Nessun modello. Creane uno per usare i segnaposto come {{ client_name }} e {{ invoice_number }}.', 'No templates yet. Create one to use placeholders such as {{ client_name }} and {{ invoice_number }}.', 'Noch keine Vorlagen. Legen Sie eine an, um Platzhalter wie {{ client_name }} und {{ invoice_number }} zu verwenden.', 'Aucun modèle. Créez-en un pour utiliser des variables comme {{ client_name }} et {{ invoice_number }}.'],
            'COMM_TEMPLATES.LOAD_ERROR' => ['Impossibile caricare i modelli.', 'Could not load the templates.', 'Die Vorlagen konnten nicht geladen werden.', 'Impossible de charger les modèles.'],
            'COMM_TEMPLATES.PREVIEW_ERROR' => ['Impossibile generare l’anteprima.', 'Could not render the preview.', 'Die Vorschau konnte nicht erstellt werden.', 'Impossible de générer l’aperçu.'],
            'COMM_TEMPLATES.PDF_ERROR' => ['Impossibile generare la lettera in PDF.', 'Could not render the letter PDF.', 'Der Brief als PDF konnte nicht erstellt werden.', 'Impossible de générer la lettre en PDF.'],

            'COMM_TEMPLATES.COL_CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'COMM_TEMPLATES.COL_CHANNEL' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'COMM_TEMPLATES.COL_LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'COMM_TEMPLATES.COL_SUBJECT' => ['Oggetto', 'Subject', 'Betreff', 'Objet'],
            'COMM_TEMPLATES.COL_STATE' => ['Stato', 'State', 'Zustand', 'État'],
            'COMM_TEMPLATES.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'COMM_TEMPLATES.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'COMM_TEMPLATES.INACTIVE' => ['Disattivato', 'Inactive', 'Inaktiv', 'Inactif'],

            'COMM_TEMPLATES.FIELD_CODE' => ['Codice (minuscolo, ad esempio document.invoice)', 'Code (lower case, for example document.invoice)', 'Code (Kleinbuchstaben, zum Beispiel document.invoice)', 'Code (minuscules, par exemple document.invoice)'],
            'COMM_TEMPLATES.FIELD_CHANNEL' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'COMM_TEMPLATES.FIELD_LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'COMM_TEMPLATES.FIELD_SUBJECT' => ['Oggetto (una sola riga)', 'Subject (a single line)', 'Betreff (eine Zeile)', 'Objet (une seule ligne)'],
            'COMM_TEMPLATES.FIELD_BODY' => ['Testo', 'Text', 'Text', 'Texte'],
            'COMM_TEMPLATES.FIELD_ACTIVE' => ['Modello attivo', 'Template active', 'Vorlage aktiv', 'Modèle actif'],
            'COMM_TEMPLATES.PLACEHOLDERS' => ['Segnaposto dinamici', 'Dynamic placeholders', 'Dynamische Platzhalter', 'Variables dynamiques'],
            'COMM_TEMPLATES.PLACEHOLDERS_HINT' => ['Clicca per inserire il segnaposto dove si trova il cursore. Passa il mouse per leggere cosa contiene.', 'Click to insert the placeholder at the cursor. Hover to read what it holds.', 'Klicken Sie, um den Platzhalter an der Cursorposition einzufügen. Mit der Maus darüber sehen Sie den Inhalt.', 'Cliquez pour insérer la variable à l’emplacement du curseur. Survolez-la pour lire son contenu.'],

            'COMM_TEMPLATES.PREVIEW' => ['Anteprima in tempo reale', 'Live preview', 'Live-Vorschau', 'Aperçu en direct'],
            'COMM_TEMPLATES.PREVIEW_WITH' => ['Anteprima con i dati di una fattura', 'Preview with the data of an invoice', 'Vorschau mit den Daten einer Rechnung', 'Aperçu avec les données d’une facture'],
            'COMM_TEMPLATES.SAMPLE_DATA' => ['Dati di esempio', 'Sample data', 'Beispieldaten', 'Données d’exemple'],
            'COMM_TEMPLATES.SAMPLE_NOTE' => ['Valori di esempio: scegli una fattura per vedere il testo reale.', 'Sample values: choose an invoice to see the real text.', 'Beispielwerte: Wählen Sie eine Rechnung, um den echten Text zu sehen.', 'Valeurs d’exemple : choisissez une facture pour voir le texte réel.'],
            'COMM_TEMPLATES.PREVIEW_EMPTY' => ['Scrivi il testo per vedere l’anteprima.', 'Write the text to see the preview.', 'Schreiben Sie den Text, um die Vorschau zu sehen.', 'Écrivez le texte pour voir l’aperçu.'],
            'COMM_TEMPLATES.UNRESOLVED' => ['Segnaposto sconosciuti', 'Unknown placeholders', 'Unbekannte Platzhalter', 'Variables inconnues'],
            'COMM_TEMPLATES.DOWNLOAD_LETTER' => ['Scarica la lettera in PDF', 'Download the letter as PDF', 'Brief als PDF herunterladen', 'Télécharger la lettre en PDF'],

            'COMM_TEMPLATES.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'COMM_TEMPLATES.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'COMM_TEMPLATES.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'COMM_TEMPLATES.VIEW' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'COMM_TEMPLATES.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'COMM_TEMPLATES.CONFIRM_DELETE' => ['Eliminare questo modello?', 'Delete this template?', 'Diese Vorlage löschen?', 'Supprimer ce modèle ?'],
            'COMM_TEMPLATES.SAVED' => ['Modello salvato', 'Template saved', 'Vorlage gespeichert', 'Modèle enregistré'],
            'COMM_TEMPLATES.DELETED' => ['Modello eliminato', 'Template deleted', 'Vorlage gelöscht', 'Modèle supprimé'],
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
