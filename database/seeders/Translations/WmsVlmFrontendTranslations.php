<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the vertical lift module (VLM) screens of the WMS (Epic 153): the menu entry, the page title, the tabs, the
 * actions, the field and column labels and the enumeration values the API reports (maker, device status, request type and status).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * The names of the makers (Modula, Kardex, Haenel) stay untranslated.
 */
final class WmsVlmFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::navigation(), self::actions(), self::labels(), self::enumerations());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.WMS_VLM' => ['Magazzini verticali', 'Vertical lift modules', 'Vertikallifte', 'Magasins verticaux'],
            'PAGE_TITLE.WMS_VLM' => ['Magazzini verticali (Modula, Kardex, Hänel)', 'Vertical lift modules (Modula, Kardex, Hänel)', 'Vertikallifte (Modula, Kardex, Hänel)', 'Magasins verticaux (Modula, Kardex, Hänel)'],
            'VLM.PAGE' => ['Magazzini verticali e richieste di vassoio', 'Vertical lift modules and tray requests', 'Vertikallifte und Tablarabrufe', 'Magasins verticaux et demandes de plateau'],
            'VLM.TAB_DEVICES' => ['Magazzini verticali', 'Lifts', 'Vertikallifte', 'Magasins verticaux'],
            'VLM.TAB_REQUESTS' => ['Richieste', 'Requests', 'Aufträge', 'Demandes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'VLM.ACTION_NEW_DEVICE' => ['Nuovo magazzino verticale', 'New lift', 'Neuer Vertikallift', 'Nouveau magasin vertical'],
            'VLM.ACTION_SEND_REQUEST' => ['Invia richiesta di vassoio', 'Send tray request', 'Tablarabruf senden', 'Envoyer une demande de plateau'],
            'VLM.ACTION_PING' => ['Verifica gateway', 'Check gateway', 'Gateway prüfen', 'Vérifier la passerelle'],
            'VLM.ACTION_SET_TOKEN' => ['Imposta token del gateway', 'Set gateway token', 'Gateway-Token setzen', 'Définir le jeton de la passerelle'],
            'VLM.ACTION_ROTATE_SECRET' => ['Rigenera segreto di callback', 'Rotate callback secret', 'Callback-Geheimnis erneuern', 'Renouveler le secret de rappel'],
            'VLM.ACTION_POLL' => ['Aggiorna stato', 'Refresh status', 'Status abfragen', 'Actualiser le statut'],
            'VLM.ACTION_RETRY' => ['Reinvia', 'Send again', 'Erneut senden', 'Renvoyer'],
            'VLM.ACTION_CANCEL' => ['Annulla richiesta', 'Cancel request', 'Auftrag abbrechen', 'Annuler la demande'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'VLM.F.WAREHOUSE' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'VLM.F.ZONE' => ['Zona servita', 'Zone served', 'Bediente Zone', 'Zone desservie'],
            'VLM.F.CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'VLM.F.NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'VLM.F.VENDOR' => ['Costruttore', 'Maker', 'Hersteller', 'Fabricant'],
            'VLM.F.ENDPOINT_URL' => ['Endpoint del gateway', 'Gateway endpoint', 'Gateway-Endpunkt', 'Point d\'accès de la passerelle'],
            'VLM.F.AUTH_TOKEN' => ['Token del gateway', 'Gateway token', 'Gateway-Token', 'Jeton de la passerelle'],
            'VLM.F.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'VLM.F.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'VLM.F.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'VLM.F.LAST_SEEN' => ['Ultimo contatto', 'Last contact', 'Letzter Kontakt', 'Dernier contact'],
            'VLM.F.LAST_ERROR' => ['Ultimo errore', 'Last error', 'Letzter Fehler', 'Dernière erreur'],
            'VLM.F.REQUEST_TYPE' => ['Operazione', 'Operation', 'Vorgang', 'Opération'],
            'VLM.F.TRAY' => ['Vassoio', 'Tray', 'Tablar', 'Plateau'],
            'VLM.F.BAY' => ['Baia', 'Bay', 'Öffnung', 'Ouverture'],
            'VLM.F.POSITION' => ['Posizione nel vassoio', 'Position in the tray', 'Position im Tablar', 'Position dans le plateau'],
            'VLM.F.ITEM' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'VLM.F.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'VLM.F.QUANTITY_CONFIRMED' => ['Quantità confermata', 'Confirmed quantity', 'Bestätigte Menge', 'Quantité confirmée'],
            'VLM.F.DEVICE' => ['Magazzino verticale', 'Lift', 'Vertikallift', 'Magasin vertical'],
            'VLM.F.ATTEMPTS' => ['Invii', 'Attempts', 'Versuche', 'Tentatives'],
            'VLM.F.DISPATCHED_AT' => ['Inviata il', 'Sent at', 'Gesendet am', 'Envoyée le'],
            'VLM.F.ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'VLM.F.TASK' => ['Task di prelievo', 'Pick task', 'Kommissionierauftrag', 'Tâche de prélèvement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'RES.V.modula' => ['Modula', 'Modula', 'Modula', 'Modula'],
            'RES.V.kardex' => ['Kardex', 'Kardex', 'Kardex', 'Kardex'],
            'RES.V.haenel' => ['Hänel', 'Hänel', 'Hänel', 'Hänel'],
            'RES.V.offline' => ['Non raggiungibile', 'Offline', 'Offline', 'Hors ligne'],
            'RES.V.idle' => ['Libero', 'Idle', 'Frei', 'Libre'],
            'RES.V.busy' => ['Occupato', 'Busy', 'Belegt', 'Occupé'],
            'RES.V.error' => ['In errore', 'Error', 'Fehler', 'En erreur'],
            'RES.V.put_away' => ['Stoccaggio', 'Put-away', 'Einlagerung', 'Rangement'],
            'RES.V.inventory' => ['Inventario', 'Inventory count', 'Inventur', 'Inventaire'],
            'RES.V.queued' => ['In coda', 'Queued', 'In Warteschlange', 'En file d\'attente'],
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
