<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the ADR assessment of the logistics loads (Mod 236, issue 482): the cross-dock ADR page, the points and incompatible pairs panel and the
 * ADR badge of the dock appointments and of the transport orders. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German
 * text de-CH and the French text fr-CH. ADR and the UN numbers stay untranslated. Placeholders are written {name}.
 */
final class AdrLoadFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.WMS_CROSS_DOCK_ADR' => ['Cross-docking ADR', 'Cross-dock ADR', 'Cross-Docking ADR', 'Cross-docking ADR'],
            'PAGE_TITLE.WMS_CROSS_DOCK_ADR' => ['Cross-docking: punti ADR e carico misto', 'Cross-docking: ADR points and mixed loading', 'Cross-Docking: ADR-Punkte und Zusammenladung', 'Cross-docking : points ADR et chargement en commun'],
            'ADR_LOAD.BADGE' => ['ADR', 'ADR', 'ADR', 'ADR'],
            'ADR_LOAD.TITLE' => ['Verifica ADR del carico', 'ADR check of the load', 'ADR-Prüfung der Ladung', 'Contrôle ADR du chargement'],
            'ADR_LOAD.NO_GOODS' => ['Nessuna merce pericolosa in questo carico.', 'No dangerous goods in this load.', 'Keine Gefahrgüter in dieser Ladung.', 'Aucune marchandise dangereuse dans ce chargement.'],
            'ADR_LOAD.POINTS' => ['Punti ADR', 'ADR points', 'ADR-Punkte', 'Points ADR'],
            'ADR_LOAD.POINTS_OF' => ['su {threshold} (regola dei 1.000 punti, ADR 1.1.3.6)', 'of {threshold} (1,000 point rule, ADR 1.1.3.6)', 'von {threshold} (1000-Punkte-Regel, ADR 1.1.3.6)', 'sur {threshold} (règle des 1 000 points, ADR 1.1.3.6)'],
            'ADR_LOAD.FULL_ADR' => ['ADR completo applicabile', 'Full ADR applies', 'Volles ADR anwendbar', 'ADR complet applicable'],
            'ADR_LOAD.EXEMPT' => ['Esente dall\'ADR completo', 'Exempt from the full ADR', 'Vom vollen ADR befreit', 'Exempté de l\'ADR complet'],
            'ADR_LOAD.VIOLATIONS' => ['Coppie incompatibili', 'Incompatible pairs', 'Unverträgliche Paare', 'Paires incompatibles'],
            'ADR_LOAD.RULE_prohibited' => ['Vietato', 'Prohibited', 'Verboten', 'Interdit'],
            'ADR_LOAD.RULE_conditional_segregation' => ['Segregazione richiesta', 'Segregation required', 'Trennung erforderlich', 'Séparation requise'],
            'ADR_LOAD.PAIR' => ['UN {a} (classe {class_a}) con UN {b} (classe {class_b})', 'UN {a} (class {class_a}) with UN {b} (class {class_b})', 'UN {a} (Klasse {class_a}) mit UN {b} (Klasse {class_b})', 'UN {a} (classe {class_a}) avec UN {b} (classe {class_b})'],
            'ADR_LOAD.COMPATIBLE' => ['Nessuna coppia incompatibile.', 'No incompatible pairs.', 'Keine unverträglichen Paare.', 'Aucune paire incompatible.'],
            'ADR_LOAD.BLOCKED' => ['Merci non caricabili insieme (ADR 7.5.2): il carico non può essere consolidato.', 'Goods that must not be loaded together (ADR 7.5.2): the load cannot be consolidated.', 'Güter, die nicht zusammen verladen werden dürfen (ADR 7.5.2): die Ladung kann nicht konsolidiert werden.', 'Marchandises à ne pas charger ensemble (ADR 7.5.2) : le chargement ne peut pas être consolidé.'],
            'ADR_LOAD.RECHECK' => ['Ricalcola ADR', 'Re-check ADR', 'ADR neu prüfen', 'Recalculer l\'ADR'],
            'ADR_LOAD.SELECT_ORDER' => ['Seleziona un ordine per vedere la verifica ADR.', 'Select an order to see its ADR check.', 'Wählen Sie einen Auftrag, um die ADR-Prüfung zu sehen.', 'Sélectionnez un ordre pour voir son contrôle ADR.'],
            'ADR_LOAD.ORDERS' => ['Ordini di cross-docking', 'Cross-dock orders', 'Cross-Docking-Aufträge', 'Ordres de cross-docking'],
            'ADR_LOAD.LOAD_ERROR' => ['Impossibile caricare la verifica ADR.', 'The ADR check could not be loaded.', 'Die ADR-Prüfung konnte nicht geladen werden.', 'Le contrôle ADR n\'a pas pu être chargé.'],
            'ADR_LOAD.NUMBER' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'ADR_LOAD.INBOUND' => ['Riferimento in entrata', 'Inbound reference', 'Eingangsreferenz', 'Référence d\'entrée'],
            'ADR_LOAD.OUTBOUND' => ['Riferimento in uscita', 'Outbound reference', 'Ausgangsreferenz', 'Référence de sortie'],
            'ADR_LOAD.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'ADR_LOAD.STATUS_planned' => ['Pianificato', 'Planned', 'Geplant', 'Planifié'],
            'ADR_LOAD.STATUS_received' => ['Ricevuto', 'Received', 'Empfangen', 'Reçu'],
            'ADR_LOAD.STATUS_shipped' => ['Spedito', 'Shipped', 'Versendet', 'Expédié'],
            'ADR_LOAD.STATUS_cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'ADR_LOAD.EMPTY' => ['Nessun ordine di cross-docking.', 'No cross-dock orders.', 'Keine Cross-Docking-Aufträge.', 'Aucun ordre de cross-docking.'],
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
