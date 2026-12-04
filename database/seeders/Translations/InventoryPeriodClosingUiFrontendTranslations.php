<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the monthly inventory closing page (Epic #153): closing a month per warehouse, the ledger reconciliation
 * of the closing, the valuation lines frozen at the period end and the audited reopening.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (KMU, OIC) stay untranslated. Placeholders are written {name}.
 */
final class InventoryPeriodClosingUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        $p = 'INVENTORY.PERIOD_CLOSING.';

        return [
            'NAV.INVENTORY_PERIOD_CLOSING' => ['Chiusura mensile', 'Monthly closing', 'Monatsabschluss', 'Clôture mensuelle'],
            $p.'TITLE' => ['Chiusura mensile del magazzino', 'Monthly inventory closing', 'Monatlicher Lagerabschluss', 'Clôture mensuelle des stocks'],
            $p.'SUBTITLE' => [
                'Congela la valorizzazione per articolo, la riconcilia con la contabilità generale e blocca i movimenti retrodatati.',
                'Freezes the valuation per item, reconciles it with the general ledger and blocks backdated movements.',
                'Friert die Bewertung pro Artikel ein, stimmt sie mit der Hauptbuchhaltung ab und sperrt rückdatierte Bewegungen.',
                'Fige la valorisation par article, la rapproche de la comptabilité générale et bloque les mouvements antidatés.',
            ],
            $p.'CLOSE_TITLE' => ['Chiudi un mese', 'Close a month', 'Monat abschließen', 'Clôturer un mois'],
            $p.'MONTH' => ['Mese', 'Month', 'Monat', 'Mois'],
            $p.'ALL_WAREHOUSES' => ['Tutti i magazzini attivi', 'All active warehouses', 'Alle aktiven Lager', 'Tous les entrepôts actifs'],
            $p.'CLOSE_ACTION' => ['Chiudi il periodo', 'Close the period', 'Periode abschließen', 'Clôturer la période'],
            $p.'CLOSE_HINT' => [
                'Il mese deve essere concluso. A chiusura di tutti i magazzini attivi la differenza con la contabilità viene registrata alla data di fine mese.',
                'The month must have ended. Once every active warehouse is closed, the difference with the ledger is posted at the month end.',
                'Der Monat muss abgelaufen sein. Sobald alle aktiven Lager abgeschlossen sind, wird die Differenz zur Buchhaltung per Monatsende gebucht.',
                'Le mois doit être terminé. Une fois tous les entrepôts actifs clôturés, l\'écart avec la comptabilité est comptabilisé à la fin du mois.',
            ],
            $p.'CLOSED_OK' => ['Chiusure effettuate: {count}', 'Closings made: {count}', 'Durchgeführte Abschlüsse: {count}', 'Clôtures effectuées : {count}'],
            $p.'REOPENED_OK' => ['Periodo riaperto', 'Period reopened', 'Periode wieder geöffnet', 'Période rouverte'],
            $p.'STATUS_CLOSED' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clôturé'],
            $p.'STATUS_REOPENED' => ['Riaperto', 'Reopened', 'Wieder geöffnet', 'Rouvert'],
            $p.'STANDARD_KMU' => ['KMU (Svizzera)', 'KMU (Switzerland)', 'KMU (Schweiz)', 'KMU (Suisse)'],
            $p.'STANDARD_OIC' => ['OIC (Italia)', 'OIC (Italy)', 'OIC (Italien)', 'OIC (Italie)'],
            $p.'STANDARD_GENERIC' => ['Standard generico', 'Generic standard', 'Allgemeiner Standard', 'Standard générique'],
            $p.'COL_PERIOD' => ['Periodo', 'Period', 'Periode', 'Période'],
            $p.'COL_WAREHOUSE' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            $p.'COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            $p.'COL_STANDARD' => ['Piano dei conti', 'Chart standard', 'Kontenstandard', 'Référentiel comptable'],
            $p.'COL_ITEMS' => ['Articoli', 'Items', 'Artikel', 'Articles'],
            $p.'COL_VALUATION' => ['Valorizzazione', 'Valuation', 'Bewertung', 'Valorisation'],
            $p.'COL_LEDGER_ADJUSTMENT' => ['Rettifica contabile', 'Ledger adjustment', 'Buchungskorrektur', 'Ajustement comptable'],
            $p.'COL_CLOSED_AT' => ['Chiuso il', 'Closed on', 'Abgeschlossen am', 'Clôturé le'],
            $p.'COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            $p.'COL_ITEM' => ['Articolo', 'Item', 'Artikel', 'Article'],
            $p.'COL_METHOD' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            $p.'COL_QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            $p.'COL_UNIT_COST' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            $p.'VIEW_LINES' => ['Valorizzazione', 'Valuation', 'Bewertung', 'Valorisation'],
            $p.'REOPEN_ACTION' => ['Riapri', 'Reopen', 'Wieder öffnen', 'Rouvrir'],
            $p.'EMPTY' => ['Nessuna chiusura registrata.', 'No closings recorded.', 'Keine Abschlüsse erfasst.', 'Aucune clôture enregistrée.'],
            $p.'REOPEN_TITLE' => ['Riapri il periodo {period}', 'Reopen period {period}', 'Periode {period} wieder öffnen', 'Rouvrir la période {period}'],
            $p.'REOPEN_HINT' => [
                'La riapertura consente di registrare di nuovo movimenti e variazioni di valore retrodatati ed è tracciata nel registro di audit.',
                'Reopening allows backdated movements and valuation changes again and is recorded in the audit ledger.',
                'Das Wiederöffnen erlaubt rückdatierte Bewegungen und Bewertungsänderungen erneut und wird im Audit-Protokoll festgehalten.',
                'La réouverture autorise de nouveau les mouvements et variations de valeur antidatés et est consignée dans le journal d\'audit.',
            ],
            $p.'REOPEN_REASON' => ['Motivo della riapertura (almeno 5 caratteri)', 'Reason for reopening (at least 5 characters)', 'Grund der Wiedereröffnung (mindestens 5 Zeichen)', 'Motif de la réouverture (au moins 5 caractères)'],
            $p.'REOPEN_CONFIRM' => ['Conferma la riapertura', 'Confirm reopening', 'Wiedereröffnung bestätigen', 'Confirmer la réouverture'],
            $p.'CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            $p.'LINES_TITLE' => ['Valorizzazione al {period}', 'Valuation at {period}', 'Bewertung per {period}', 'Valorisation au {period}'],
            $p.'CLOSE_DETAIL' => ['Chiudi dettaglio', 'Close detail', 'Detail schließen', 'Fermer le détail'],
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
