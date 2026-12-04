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

            'F24.VALIDATE' => ['Valida', 'Validate', 'Validieren', 'Valider'],
            'F24.GENERATE' => ['Genera il file', 'Generate file', 'Datei erzeugen', 'Générer le fichier'],
            'F24.MARK_PAID' => ['Segna come pagata', 'Mark as paid', 'Als bezahlt markieren', 'Marquer comme payée'],
            'F24.DOWNLOAD_FILE' => ['File telematico', 'Telematic file', 'Telematikdatei', 'Fichier télématique'],
            'F24.DOWNLOAD_SUMMARY' => ['Prospetto PDF', 'PDF summary', 'PDF-Übersicht', 'Récapitulatif PDF'],
            'F24.DOWNLOADED' => ['File scaricato', 'File downloaded', 'Datei heruntergeladen', 'Fichier téléchargé'],
            'F24.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'F24.CONFIRM_DELETE' => ['Eliminare questa delega?', 'Delete this delegation?', 'Diese Vollmacht löschen?', 'Supprimer cette délégation ?'],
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
