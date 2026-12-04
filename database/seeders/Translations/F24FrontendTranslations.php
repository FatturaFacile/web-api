<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the F24 page: calendar of the recurring deadlines and the delegations with their steps. Each entry is
 * [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 */
final class F24FrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.TREASURY_F24' => ['Modello F24', 'F24 payments', 'F24-Zahlungen', 'Paiements F24'],

            'F24.TITLE' => ['Modello F24', 'F24 payments', 'F24-Zahlungen', 'Paiements F24'],
            'F24.SUBTITLE' => ['Scadenzario dei versamenti ricorrenti e deleghe F24 con file telematico e prospetto.', 'Calendar of the recurring payments and F24 delegations with telematic file and summary.', 'Fristenkalender der wiederkehrenden Zahlungen und F24-Vollmachten mit Telematikdatei und Übersicht.', 'Calendrier des paiements récurrents et délégations F24 avec fichier télématique et récapitulatif.'],
            'F24.TAB_CALENDAR' => ['Scadenze', 'Deadlines', 'Fristen', 'Échéances'],
            'F24.TAB_DELEGATIONS' => ['Deleghe', 'Delegations', 'Vollmachten', 'Délégations'],
            'F24.CALENDAR_NOTE' => ['Date ordinarie, spostate al primo giorno lavorativo utile. Un decreto può prorogarle: verifica sempre la norma in vigore.', 'Ordinary dates, moved to the next working day. A decree can postpone them: always check the current provisions.', 'Ordentliche Termine, auf den nächsten Werktag verschoben. Ein Dekret kann sie verschieben: Prüfen Sie stets die geltenden Bestimmungen.', 'Dates ordinaires, reportées au jour ouvrable suivant. Un décret peut les reporter : vérifiez toujours les dispositions en vigueur.'],
            'F24.YEAR' => ['Anno', 'Year', 'Jahr', 'Année'],
            'F24.EMPTY' => ['Nessuna delega F24.', 'No F24 delegations.', 'Keine F24-Vollmachten.', 'Aucune délégation F24.'],
            'F24.LOAD_ERROR' => ['Impossibile caricare i dati F24.', 'Could not load the F24 data.', 'Die F24-Daten konnten nicht geladen werden.', 'Impossible de charger les données F24.'],
            'F24.ACTION_ERROR' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'F24.ISSUES' => ['La delega non è valida', 'The delegation is not valid', 'Die Vollmacht ist nicht gültig', 'La délégation n’est pas valide'],

            'F24.COL_DUE' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'F24.COL_DEADLINE' => ['Versamento', 'Payment', 'Zahlung', 'Paiement'],
            'F24.COL_CODES' => ['Codici tributo', 'Tax codes', 'Steuercodes', 'Codes tribut'],
            'F24.COL_DELEGATIONS' => ['Deleghe', 'Delegations', 'Vollmachten', 'Délégations'],
            'F24.COL_STATE' => ['Stato', 'State', 'Zustand', 'État'],
            'F24.COL_PAYMENT_DATE' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'F24.COL_TAXPAYER' => ['Contribuente', 'Taxpayer', 'Steuerpflichtiger', 'Contribuable'],
            'F24.COL_PAYABLE' => ['Da versare', 'Payable', 'Zu zahlen', 'À verser'],
            'F24.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'F24.OVERDUE' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            'F24.DUE_SOON' => ['In scadenza', 'Due soon', 'Bald fällig', 'Bientôt due'],

            'F24.STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'F24.STATUS.validated' => ['Validata', 'Validated', 'Validiert', 'Validée'],
            'F24.STATUS.generated' => ['File generato', 'File generated', 'Datei erzeugt', 'Fichier généré'],
            'F24.STATUS.paid' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
            'F24.STATUS.submitted' => ['Trasmessa', 'Submitted', 'Übermittelt', 'Transmise'],
            'F24.STATUS.settled' => ['Regolata', 'Settled', 'Beglichen', 'Réglée'],
            'F24.STATUS.rejected' => ['Scartata', 'Rejected', 'Abgelehnt', 'Rejetée'],

            'F24.VALIDATE' => ['Valida', 'Validate', 'Validieren', 'Valider'],
            'F24.GENERATE' => ['Genera il file', 'Generate file', 'Datei erzeugen', 'Générer le fichier'],
            'F24.MARK_PAID' => ['Segna come pagata', 'Mark as paid', 'Als bezahlt markieren', 'Marquer comme payée'],
            'F24.DOWNLOAD_FILE' => ['File telematico', 'Telematic file', 'Telematikdatei', 'Fichier télématique'],
            'F24.DOWNLOAD_SUMMARY' => ['Prospetto PDF', 'PDF summary', 'PDF-Übersicht', 'Récapitulatif PDF'],
            'F24.DOWNLOADED' => ['File scaricato', 'File downloaded', 'Datei heruntergeladen', 'Fichier téléchargé'],
            'F24.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'F24.CONFIRM_DELETE' => ['Eliminare questa delega?', 'Delete this delegation?', 'Diese Vollmacht löschen?', 'Supprimer cette délégation ?'],
            'F24.NEW' => ['Nuova delega', 'New delegation', 'Neue Vollmacht', 'Nouvelle délégation'],
            'F24.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'F24.EDIT_TITLE' => ['Modifica la delega F24', 'Edit the F24 delegation', 'F24-Vollmacht bearbeiten', 'Modifier la délégation F24'],
            'F24.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'F24.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'F24.SAVED' => ['Delega salvata', 'Delegation saved', 'Vollmacht gespeichert', 'Délégation enregistrée'],
            'F24.TAXPAYER' => ['Contribuente', 'Taxpayer', 'Steuerpflichtiger', 'Contribuable'],
            'F24.FISCAL_CODE' => ['Codice fiscale', 'Fiscal code', 'Steuernummer', 'Code fiscal'],
            'F24.NAME' => ['Cognome o ragione sociale', 'Surname or company name', 'Nachname oder Firmenname', 'Nom ou raison sociale'],
            'F24.FIRST_NAME' => ['Nome', 'First name', 'Vorname', 'Prénom'],
            'F24.PAYMENT_DATE' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'F24.BIRTH_DATE' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'F24.BIRTH_PLACE' => ['Comune di nascita', 'Place of birth', 'Geburtsort', 'Lieu de naissance'],
            'F24.BIRTH_PROVINCE' => ['Provincia (2 lettere)', 'Province (2 letters)', 'Provinz (2 Buchstaben)', 'Province (2 lettres)'],
            'F24.GENDER' => ['Sesso', 'Gender', 'Geschlecht', 'Sexe'],
            'F24.LINES' => ['Righe di versamento', 'Payment lines', 'Zahlungszeilen', 'Lignes de paiement'],
            'F24.SECTION' => ['Sezione', 'Section', 'Abschnitt', 'Section'],
            'F24.TAX_CODE' => ['Codice tributo', 'Tax code', 'Steuercode', 'Code tribut'],
            'F24.INSTITUTION' => ['Codice sede o ente', 'Office or institution code', 'Stellen- oder Amtscode', 'Code du bureau ou de l’organisme'],
            'F24.REFERENCE' => ['Numero di riferimento', 'Reference number', 'Referenznummer', 'Numéro de référence'],
            'F24.PERIOD' => ['Periodo (mese, trimestre)', 'Period (month, quarter)', 'Zeitraum (Monat, Quartal)', 'Période (mois, trimestre)'],
            'F24.DEBIT' => ['Importo a debito', 'Debit amount', 'Sollbetrag', 'Montant au débit'],
            'F24.CREDIT' => ['Importo a credito', 'Credit amount', 'Habenbetrag', 'Montant au crédit'],
            'F24.ADD_LINE' => ['Aggiungi riga', 'Add line', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'F24.REMOVE_LINE' => ['Rimuovi riga', 'Remove line', 'Zeile entfernen', 'Supprimer la ligne'],
            'F24.TOTAL_DEBIT' => ['Totale debito', 'Total debit', 'Summe Soll', 'Total débit'],
            'F24.TOTAL_CREDIT' => ['Totale credito', 'Total credit', 'Summe Haben', 'Total crédit'],
            'F24.TOTAL_PAYABLE' => ['Totale da versare', 'Total payable', 'Zu zahlender Betrag', 'Total à verser'],
            'F24.SECTIONS.erario' => ['Erario', 'Tax office', 'Steueramt', 'Trésor'],
            'F24.SECTIONS.inps' => ['INPS', 'INPS', 'INPS', 'INPS'],
            'F24.SECTIONS.regioni' => ['Regioni ed enti locali', 'Regions and local authorities', 'Regionen und lokale Körperschaften', 'Régions et collectivités locales'],
            'F24.SECTIONS.imu' => ['IMU e tributi locali', 'IMU and local taxes', 'IMU und lokale Steuern', 'IMU et impôts locaux'],
            'F24.SECTIONS.inail' => ['INAIL', 'INAIL', 'INAIL', 'INAIL'],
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
