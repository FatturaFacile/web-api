<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Catalogue texts of the workshop and tire shop vertical (Mod 124): the labels of every enumeration (workshopTireShop.enum.<NAME>.<value>), the inspection
 * rules (workshopTireShop.rule.*), the type approval issues, and the API codes (messages, errors, warnings) taken from lang/<locale>/workshop_tire_shop.php
 * so that the API and the client say the same thing. Placeholders are written {name} in the client texts.
 */
final class WorkshopTireShopCatalogTranslations extends WorkshopTireShopTranslationSet
{
    private const array LOCALES = ['it', 'en', 'de', 'fr'];

    public static function definitions(): array
    {
        return array_merge(self::enums(), self::rules(), self::fromLangFiles());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return array_merge(
            self::section('workshopTireShop.enum.SEASON_TYPE', [
                ['winter', 'Invernale', 'Winter', 'Winter', 'Hiver'], ['summer', 'Estivo', 'Summer', 'Sommer', 'Été'], ['all_season', 'Quattro stagioni', 'All season', 'Ganzjahr', 'Toutes saisons'],
            ]),
            self::section('workshopTireShop.enum.RIM_TYPE', [
                ['alloy', 'Lega', 'Alloy', 'Alu', 'Alu'], ['steel', 'Acciaio', 'Steel', 'Stahl', 'Acier'], ['none', 'Nessuno', 'None', 'Keine', 'Aucune'],
            ]),
            self::section('workshopTireShop.enum.DEPOSIT_STATUS', [
                ['checked_in', 'In deposito', 'Stored', 'Eingelagert', 'Stocké'], ['picking_requested', 'Prelievo richiesto', 'Picking requested', 'Bereitstellung angefordert', 'Préparation demandée'],
                ['prepared_for_bay', 'Pronto per il ponte', 'Prepared for the bay', 'Für die Hebebühne bereit', 'Prêt pour le pont'], ['checked_out', 'Ritirato', 'Checked out', 'Ausgelagert', 'Sorti'],
                ['disposed', 'Smaltito', 'Disposed', 'Entsorgt', 'Éliminé'],
            ]),
            self::section('workshopTireShop.enum.VEHICLE_CLASS', [
                ['passenger', 'Autovettura', 'Passenger car', 'Personenwagen', 'Voiture de tourisme'], ['commercial', 'Veicolo commerciale', 'Commercial vehicle', 'Nutzfahrzeug', 'Véhicule utilitaire'],
                ['special', 'Veicolo speciale', 'Special vehicle', 'Spezialfahrzeug', 'Véhicule spécial'],
            ]),
            self::section('workshopTireShop.enum.COUNTRY_CODE', [
                ['CH', 'Svizzera', 'Switzerland', 'Schweiz', 'Suisse'], ['IT', 'Italia', 'Italy', 'Italien', 'Italie'],
            ]),
            self::section('workshopTireShop.enum.BAY_TYPE', [
                ['mechanic', 'Meccanica', 'Mechanics', 'Mechanik', 'Mécanique'], ['alignment', 'Convergenza', 'Alignment', 'Spurvermessung', 'Géométrie'],
                ['tire_change', 'Cambio gomme', 'Tire change', 'Reifenwechsel', 'Changement de pneus'],
            ]),
            self::section('workshopTireShop.enum.WORK_ORDER_STATUS', [
                ['draft', 'Bozza', 'Draft', 'Entwurf', 'Brouillon'], ['booked', 'Prenotato', 'Booked', 'Gebucht', 'Réservé'], ['checked_in', 'Accettato', 'Checked in', 'Angenommen', 'Réceptionné'],
                ['in_progress', 'In lavorazione', 'In progress', 'In Arbeit', 'En cours'], ['completed', 'Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
                ['invoiced', 'Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'], ['cancelled', 'Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            ]),
            self::section('workshopTireShop.enum.CAMPAIGN_KIND', [
                ['season', 'Cambio stagione', 'Season change', 'Saisonwechsel', 'Changement de saison'], ['inspection', 'Revisione', 'Inspection', 'Prüfung', 'Contrôle'],
            ]),
            self::section('workshopTireShop.enum.CAMPAIGN_CHANNEL', [
                ['email', 'E-mail', 'E-mail', 'E-Mail', 'E-mail'], ['sms', 'SMS', 'SMS', 'SMS', 'SMS'], ['whatsapp', 'WhatsApp', 'WhatsApp', 'WhatsApp', 'WhatsApp'],
            ]),
            self::section('workshopTireShop.enum.DISPATCH_STATUS', [
                ['pending', 'In attesa', 'Pending', 'Ausstehend', 'En attente'], ['sent', 'Inviato', 'Sent', 'Gesendet', 'Envoyé'], ['failed', 'Fallito', 'Failed', 'Fehlgeschlagen', 'Échec'],
                ['skipped', 'Saltato', 'Skipped', 'Übersprungen', 'Ignoré'],
            ]),
            self::section('workshopTireShop.enum.SERVICE_ENTRY_TYPE', [
                ['service', 'Tagliando', 'Service', 'Service', 'Entretien'], ['tire_change', 'Cambio gomme', 'Tire change', 'Reifenwechsel', 'Changement de pneus'],
                ['inspection', 'Revisione', 'Inspection', 'Prüfung', 'Contrôle'], ['repair', 'Riparazione', 'Repair', 'Reparatur', 'Réparation'], ['recall', 'Richiamo', 'Recall', 'Rückruf', 'Rappel'],
                ['other', 'Altro', 'Other', 'Andere', 'Autre'],
            ]),
            self::section('workshopTireShop.enum.TIRE_CATEGORY', [
                ['passenger', 'Autovettura', 'Passenger', 'Personenwagen', 'Voiture de tourisme'], ['light_truck', 'Autocarro leggero', 'Light truck', 'Leichter Lieferwagen', 'Camionnette'],
                ['truck', 'Autocarro', 'Truck', 'Lastwagen', 'Camion'], ['motorcycle', 'Moto', 'Motorcycle', 'Motorrad', 'Moto'],
            ]),
            self::section('workshopTireShop.enum.ALERT_SEVERITY', [
                ['danger', 'Pericolo', 'Danger', 'Gefahr', 'Danger'], ['warning', 'Avviso', 'Warning', 'Warnung', 'Avertissement'], ['info', 'Informazione', 'Information', 'Information', 'Information'],
            ]),
            self::section('workshopTireShop.enum.VAT_REGIME', [
                ['standard', 'Aliquota ordinaria', 'Standard rate', 'Normalsatz', 'Taux normal'], ['reduced', 'Aliquota ridotta', 'Reduced rate', 'Reduzierter Satz', 'Taux réduit'],
                ['exempt', 'Esente', 'Exempt', 'Befreit', 'Exonéré'],
            ]),
            self::section('workshopTireShop.position', [
                ['fl', 'Anteriore sinistra (AS)', 'Front left (AS)', 'Vorne links (AS)', 'Avant gauche (AS)'], ['fr', 'Anteriore destra (AD)', 'Front right (AD)', 'Vorne rechts (AD)', 'Avant droite (AD)'],
                ['rl', 'Posteriore sinistra (PS)', 'Rear left (PS)', 'Hinten links (PS)', 'Arrière gauche (PS)'], ['rr', 'Posteriore destra (PD)', 'Rear right (PD)', 'Hinten rechts (PD)', 'Arrière droite (PD)'],
            ]),
            self::section('workshopTireShop.inspection.status', [
                ['ok', 'In regola', 'On schedule', 'In Ordnung', 'En règle'], ['warning', 'In scadenza', 'Due soon', 'Bald fällig', 'Bientôt dû'], ['critical', 'Scadenza imminente', 'Due very soon', 'Sehr bald fällig', 'Échéance imminente'],
                ['overdue', 'Scaduta', 'Overdue', 'Überfällig', 'Dépassé'], ['unknown', 'Sconosciuta', 'Unknown', 'Unbekannt', 'Inconnue'],
            ]),
            self::section('workshopTireShop.typeApproval', [
                ['empty', 'Codice mancante', 'Code missing', 'Code fehlt', 'Code manquant'], ['invalid_characters', 'Caratteri non ammessi', 'Characters not allowed', 'Unzulässige Zeichen', 'Caractères non autorisés'],
                ['too_short', 'Codice troppo corto', 'Code too short', 'Code zu kurz', 'Code trop court'], ['too_long', 'Codice troppo lungo', 'Code too long', 'Code zu lang', 'Code trop long'],
                ['no_digit', 'Il codice deve contenere una cifra', 'The code must contain a digit', 'Der Code muss eine Ziffer enthalten', 'Le code doit contenir un chiffre'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rules(): array
    {
        return self::section('workshopTireShop.rule', [
            ['ch_mfk_5_3_2', 'MFK 5-3-2: dopo 5 anni, poi dopo 3, poi ogni 2', 'MFK 5-3-2: after 5 years, then after 3, then every 2', 'MFK 5-3-2: nach 5 Jahren, dann nach 3, dann alle 2', 'MFK 5-3-2 : après 5 ans, puis 3, puis tous les 2'],
            ['ch_mfk_annual', 'MFK annuale', 'Yearly MFK', 'Jährliche MFK', 'MFK annuel'],
            ['it_revisione_4_2', 'Revisione 4-2: dopo 4 anni, poi ogni 2', 'Revisione 4-2: after 4 years, then every 2', 'Revisione 4-2: nach 4 Jahren, dann alle 2', 'Revisione 4-2 : après 4 ans, puis tous les 2'],
            ['it_revisione_annual', 'Revisione annuale', 'Yearly revisione', 'Jährliche Revisione', 'Revisione annuelle'],
        ]);
    }

    /**
     * Messages, errors and warnings of the API as client texts (workshopTireShop.message.*, .error.*, .warning.*), placeholders as {name}.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fromLangFiles(): array
    {
        $files = [];

        foreach (self::LOCALES as $locale) {
            /** @var array<string, mixed> $lines */
            $lines = require dirname(__DIR__, 3).'/lang/'.$locale.'/workshop_tire_shop.php';
            $files[$locale] = $lines;
        }

        $entries = [];

        foreach (array_keys($files['en']['messages']) as $code) {
            $entries['workshopTireShop.message.'.$code] = self::tuple($files, static fn (array $lines): string => $lines['messages'][$code]);
        }

        foreach (array_keys($files['en']['errors']) as $code) {
            $entries['workshopTireShop.error.'.$code] = self::tuple($files, static fn (array $lines): string => $lines['errors'][$code]);
        }

        foreach (['tread.below_legal_minimum' => ['tread', 'below_legal_minimum'], 'tread.below_winter_recommended' => ['tread', 'below_winter_recommended'], 'storage.no_bin_available' => ['storage', 'no_bin_available'], 'tire_readiness.not_prepared' => ['tire_readiness', 'not_prepared']] as $code => [$group, $name]) {
            $entries['workshopTireShop.warning.'.$code] = self::tuple($files, static fn (array $lines): string => $lines['warnings'][$group][$name]);
        }

        return $entries;
    }

    /**
     * @param  array<string, array<string, mixed>>  $files
     * @param  callable(array<string, mixed>): string  $pick
     * @return array{0: string, 1: string, 2: string, 3: string}
     */
    private static function tuple(array $files, callable $pick): array
    {
        $convert = static fn (string $text): string => (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);

        return [$convert($pick($files['it'])), $convert($pick($files['en'])), $convert($pick($files['de'])), $convert($pick($files['fr']))];
    }
}
