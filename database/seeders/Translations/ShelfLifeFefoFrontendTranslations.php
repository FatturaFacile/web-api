<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the shelf-life and FEFO module (Mod 054, Issue #341): the expiry traffic-light dashboard, the customer
 * and channel minimum residual shelf-life rules, FEFO / FIFO allocation with the manager override flow and the override
 * audit log. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the
 * French text fr-CH. Placeholders are {name}. Legal acronyms (SDI, PEC, AVS, LPP, QR-IBAN, P/IVA, CF, UID/IDI) and the
 * names of the sales channels (GDO, B2B, HORECA, PHARMA) stay untranslated.
 */
final class ShelfLifeFefoFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::trafficLight(),
            self::dashboard(),
            self::lotStatus(),
            self::rules(),
            self::picking(),
            self::overrideLog(),
            self::itemSettings(),
            self::messages(),
            self::extra(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.SHELF_LIFE' => ['Scadenze e FEFO', 'Shelf life and FEFO', 'Verfall und FEFO', 'Péremptions et FEFO'],
            'NAV.SHELF_LIFE_DASHBOARD' => ['Cruscotto scadenze', 'Expiry dashboard', 'Verfalldatum-Dashboard', 'Tableau de bord des péremptions'],
            'NAV.SHELF_LIFE_RULES' => ['Regole di vita utile cliente', 'Customer shelf-life rules', 'Restlaufzeit-Regeln für Kunden', 'Règles de durée de vie client'],
            'NAV.SHELF_LIFE_ALLOCATION' => ['Allocazione FEFO/FIFO', 'FEFO/FIFO allocation', 'FEFO/FIFO-Zuteilung', 'Allocation FEFO/FIFO'],
            'NAV.SHELF_LIFE_OVERRIDE_LOGS' => ['Registro deroghe FEFO', 'FEFO override log', 'FEFO-Ausnahmeprotokoll', 'Journal des dérogations FEFO'],
            'PAGE_TITLE.SHELF_LIFE_DASHBOARD' => ['Cruscotto scadenze e vita utile residua', 'Expiry and remaining shelf-life dashboard', 'Dashboard für Verfalldaten und Restlaufzeit', 'Tableau de bord des péremptions et de la durée de vie restante'],
            'PAGE_TITLE.SHELF_LIFE_RULES' => ['Vita utile minima residua per cliente e canale', 'Minimum residual shelf life by customer and channel', 'Minimale Restlaufzeit je Kunde und Kanal', 'Durée de vie résiduelle minimale par client et canal'],
            'PAGE_TITLE.SHELF_LIFE_ALLOCATION' => ['Allocazione lotti FEFO/FIFO e prelievo', 'FEFO/FIFO lot allocation and picking', 'FEFO/FIFO-Chargenzuteilung und Kommissionierung', 'Allocation de lots FEFO/FIFO et prélèvement'],
            'PAGE_TITLE.SHELF_LIFE_OVERRIDE_LOGS' => ['Registro delle deroghe a FEFO e vita utile', 'FEFO and shelf-life override log', 'Protokoll der FEFO- und Restlaufzeit-Ausnahmen', 'Journal des dérogations FEFO et durée de vie'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function trafficLight(): array
    {
        return [
            'shelfLife.trafficLight.green' => ['Verde', 'Green', 'Grün', 'Vert'],
            'shelfLife.trafficLight.yellow' => ['Giallo', 'Yellow', 'Gelb', 'Jaune'],
            'shelfLife.trafficLight.red' => ['Rosso', 'Red', 'Rot', 'Rouge'],
            'shelfLife.trafficLight.black' => ['Scaduto', 'Expired', 'Abgelaufen', 'Périmé'],
            'shelfLife.trafficLightRange.green' => ['Oltre 90 giorni', 'Over 90 days', 'Über 90 Tage', 'Plus de 90 jours'],
            'shelfLife.trafficLightRange.yellow' => ['30–90 giorni', '30–90 days', '30–90 Tage', '30–90 jours'],
            'shelfLife.trafficLightRange.red' => ['Meno di 30 giorni', 'Under 30 days', 'Unter 30 Tage', 'Moins de 30 jours'],
            'shelfLife.trafficLightRange.black' => ['Scaduto: in quarantena e bloccato dal prelievo', 'Expired: quarantined and blocked from picking', 'Abgelaufen: in Quarantäne und für die Kommissionierung gesperrt', 'Périmé : en quarantaine et bloqué au prélèvement'],
            'shelfLife.trafficLightHint.green' => ['Vita utile in buona salute', 'Healthy shelf life', 'Gesunde Restlaufzeit', 'Durée de vie saine'],
            'shelfLife.trafficLightHint.yellow' => ['Da monitorare / spinta promozionale', 'Monitor / promotional push', 'Beobachten / Verkaufsförderung', 'À surveiller / action promotionnelle'],
            'shelfLife.trafficLightHint.red' => ['Smaltimento urgente / rimozione imminente', 'Urgent clearance / removal imminent', 'Dringender Abverkauf / Entnahme steht bevor', 'Écoulement urgent / retrait imminent'],
            'shelfLife.trafficLightHint.black' => ['In quarantena, escluso dal prelievo', 'Quarantined, excluded from picking', 'In Quarantäne, von der Kommissionierung ausgeschlossen', 'En quarantaine, exclu du prélèvement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'shelfLife.kpi.lots' => ['Lotti', 'Lots', 'Chargen', 'Lots'],
            'shelfLife.kpi.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'shelfLife.kpi.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'shelfLife.kpi.expiringSoonValue' => ['Valore in scadenza a breve', 'Value expiring soon', 'Bald ablaufender Wert', 'Valeur bientôt périmée'],
            'shelfLife.kpi.quarantineValue' => ['Valore in quarantena e scarto', 'Value in quarantine and scrap', 'Wert in Quarantäne und Ausschuss', 'Valeur en quarantaine et rebut'],
            'shelfLife.kpi.totalValue' => ['Valore totale a scadenza', 'Total dated stock value', 'Gesamtwert datierter Bestände', 'Valeur totale du stock daté'],
            'shelfLife.kpi.asOf' => ['Situazione al {date}', 'As of {date}', 'Stand {date}', 'Situation au {date}'],
            'shelfLife.column.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'shelfLife.column.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'shelfLife.column.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'shelfLife.column.bin' => ['Ubicazione', 'Bin location', 'Lagerplatz', 'Emplacement'],
            'shelfLife.column.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'shelfLife.column.reserved' => ['Riservata', 'Reserved', 'Reserviert', 'Réservée'],
            'shelfLife.column.production' => ['Produzione', 'Production', 'Produktion', 'Production'],
            'shelfLife.column.bestBefore' => ['TMC / MHD', 'Best before (TMC / MHD)', 'MHD', 'DDM / TMC'],
            'shelfLife.column.expiry' => ['Scadenza', 'Expiry date', 'Verfallsdatum', 'Date de péremption'],
            'shelfLife.column.alertDate' => ['Data di allerta', 'Alert date', 'Warndatum', 'Date d’alerte'],
            'shelfLife.column.remainingDays' => ['Giorni residui', 'Remaining days', 'Resttage', 'Jours restants'],
            'shelfLife.column.residual' => ['Vita utile residua', 'Residual shelf life', 'Restlaufzeit', 'Durée de vie restante'],
            'shelfLife.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'shelfLife.column.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'shelfLife.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'shelfLife.filter.search' => ['Cerca lotto, codice o prodotto', 'Search lot, SKU or product', 'Charge, Artikelnummer oder Produkt suchen', 'Rechercher lot, code ou produit'],
            'shelfLife.filter.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'shelfLife.filter.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'shelfLife.filter.status' => ['Stato del lotto', 'Lot status', 'Chargenstatus', 'Statut du lot'],
            'shelfLife.filter.trafficLight' => ['Semaforo', 'Traffic light', 'Ampel', 'Feu tricolore'],
            'shelfLife.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'shelfLife.filter.clear' => ['Azzera i filtri', 'Clear filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'shelfLife.action.moveToQuarantine' => ['Sposta in quarantena', 'Move to quarantine', 'In Quarantäne verschieben', 'Mettre en quarantaine'],
            'shelfLife.action.runSweep' => ['Esegui verifica quarantena', 'Run quarantine sweep', 'Quarantäneprüfung ausführen', 'Lancer le contrôle de quarantaine'],
            'shelfLife.action.details' => ['Dettaglio lotto', 'Lot details', 'Chargendetails', 'Détail du lot'],
            'shelfLife.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'shelfLife.drawer.title' => ['Lotto {lot}', 'Lot {lot}', 'Charge {lot}', 'Lot {lot}'],
            'shelfLife.drawer.quarantineReason' => ['Motivo della quarantena', 'Quarantine reason', 'Quarantänegrund', 'Motif de la quarantaine'],
            'shelfLife.drawer.quarantineHint' => ['Le prenotazioni non ancora prelevate vengono rilasciate e la merce passa all’ubicazione di quarantena del magazzino.', 'Unpicked reservations are released and the stock moves to the warehouse quarantine location.', 'Noch nicht entnommene Reservierungen werden freigegeben und der Bestand wandert auf den Quarantäneplatz des Lagers.', 'Les réservations non encore prélevées sont libérées et le stock passe à l’emplacement de quarantaine de l’entrepôt.'],
            'shelfLife.drawer.governingDate' => ['Data determinante', 'Governing date', 'Maßgebliches Datum', 'Date déterminante'],
            'shelfLife.drawer.totalShelfLife' => ['Vita utile totale (giorni)', 'Total shelf life (days)', 'Gesamte Haltbarkeit (Tage)', 'Durée de vie totale (jours)'],
            'shelfLife.drawer.quarantinedAt' => ['In quarantena dal', 'Quarantined on', 'In Quarantäne seit', 'En quarantaine depuis le'],
            'shelfLife.sweep.title' => ['Verifica quarantena lotti scaduti', 'Expired lot quarantine sweep', 'Quarantäneprüfung abgelaufener Chargen', 'Contrôle de quarantaine des lots périmés'],
            'shelfLife.sweep.lots' => ['Lotti messi in quarantena', 'Lots quarantined', 'In Quarantäne gesetzte Chargen', 'Lots mis en quarantaine'],
            'shelfLife.sweep.quantity' => ['Quantità spostata', 'Quantity moved', 'Verschobene Menge', 'Quantité déplacée'],
            'shelfLife.sweep.reservations' => ['Prenotazioni rilasciate', 'Reservations released', 'Freigegebene Reservierungen', 'Réservations libérées'],
            'shelfLife.sweep.pickLines' => ['Righe di prelievo annullate', 'Pick lines cancelled', 'Stornierte Kommissionierpositionen', 'Lignes de prélèvement annulées'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function lotStatus(): array
    {
        return [
            'shelfLife.status.released' => ['Rilasciato', 'Released', 'Freigegeben', 'Libéré'],
            'shelfLife.status.quarantine' => ['In quarantena', 'Quarantined', 'In Quarantäne', 'En quarantaine'],
            'shelfLife.status.blocked' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            'shelfLife.status.expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Périmé'],
            'shelfLife.status.recalled' => ['Richiamato', 'Recalled', 'Zurückgerufen', 'Rappelé'],
            'shelfLife.zone.quarantine' => ['Quarantena', 'Quarantine', 'Quarantäne', 'Quarantaine'],
            'shelfLife.zone.scrap_expired' => ['Scarto scaduti', 'Expired scrap', 'Ausschuss abgelaufen', 'Rebut périmés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function rules(): array
    {
        return [
            'shelfLife.rules.title' => ['Accordi di vita utile minima', 'Minimum shelf-life agreements', 'Vereinbarungen zur minimalen Restlaufzeit', 'Accords de durée de vie minimale'],
            'shelfLife.rules.intro' => ['Percentuale o giorni minimi di vita residua richiesti da un cliente o da un canale. Prevale la regola più specifica: cliente + articolo, cliente + categoria, cliente, canale + articolo, canale + categoria, canale.', 'Minimum percentage or days of remaining life a customer or channel demands. The most specific rule wins: customer + item, customer + category, customer, channel + item, channel + category, channel.', 'Mindestprozentsatz oder Mindesttage der Restlaufzeit, die ein Kunde oder Kanal verlangt. Es gilt die spezifischste Regel: Kunde + Artikel, Kunde + Kategorie, Kunde, Kanal + Artikel, Kanal + Kategorie, Kanal.', 'Pourcentage ou nombre de jours minimaux de durée de vie restante exigés par un client ou un canal. La règle la plus précise l’emporte : client + article, client + catégorie, client, canal + article, canal + catégorie, canal.'],
            'shelfLife.rules.new' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'shelfLife.rules.edit' => ['Modifica regola', 'Edit rule', 'Regel bearbeiten', 'Modifier la règle'],
            'shelfLife.rules.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'shelfLife.rules.salesChannel' => ['Canale di vendita', 'Sales channel', 'Vertriebskanal', 'Canal de vente'],
            'shelfLife.rules.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'shelfLife.rules.category' => ['Categoria articolo', 'Item category', 'Artikelkategorie', 'Catégorie d’article'],
            'shelfLife.rules.scope' => ['Ambito', 'Scope', 'Geltungsbereich', 'Périmètre'],
            'shelfLife.rules.allCustomers' => ['Tutti i clienti del canale', 'All customers of the channel', 'Alle Kunden des Kanals', 'Tous les clients du canal'],
            'shelfLife.rules.allItems' => ['Tutti gli articoli', 'All items', 'Alle Artikel', 'Tous les articles'],
            'shelfLife.rules.minDays' => ['Giorni minimi residui', 'Minimum remaining days', 'Minimale Resttage', 'Jours restants minimaux'],
            'shelfLife.rules.minPercent' => ['Vita utile residua minima (%)', 'Minimum residual shelf life (%)', 'Minimale Restlaufzeit (%)', 'Durée de vie résiduelle minimale (%)'],
            'shelfLife.rules.minPercentHint' => ['Giorni rimasti alla data di riferimento ÷ vita utile totale. Senza data di produzione si usa la vita utile dell’articolo.', 'Days left on the reference date ÷ total shelf life. Without a production date the item’s shelf life is used.', 'Resttage am Stichtag ÷ gesamte Haltbarkeit. Ohne Produktionsdatum gilt die Haltbarkeit des Artikels.', 'Jours restants à la date de référence ÷ durée de vie totale. Sans date de production, la durée de vie de l’article est utilisée.'],
            'shelfLife.rules.enforcementMode' => ['Modalità di applicazione', 'Enforcement mode', 'Durchsetzungsmodus', 'Mode d’application'],
            'shelfLife.rules.referenceDate' => ['Data di riferimento', 'Reference date', 'Stichtag', 'Date de référence'],
            'shelfLife.rules.priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'shelfLife.rules.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'shelfLife.rules.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'shelfLife.rules.empty' => ['Nessuna regola definita', 'No rules defined', 'Keine Regeln definiert', 'Aucune règle définie'],
            'shelfLife.rules.customerTab' => ['Vita utile minima', 'Minimum shelf life', 'Minimale Restlaufzeit', 'Durée de vie minimale'],
            'shelfLife.channel.GDO' => ['GDO', 'GDO (retail chains)', 'GDO (Handelsketten)', 'GDO (grande distribution)'],
            'shelfLife.channel.PHARMA' => ['PHARMA', 'PHARMA', 'PHARMA', 'PHARMA'],
            'shelfLife.channel.HORECA' => ['HORECA', 'HORECA', 'HORECA', 'HORECA'],
            'shelfLife.channel.B2B' => ['B2B', 'B2B', 'B2B', 'B2B'],
            'shelfLife.channel.RETAIL' => ['Dettaglio', 'Retail', 'Einzelhandel', 'Détail'],
            'shelfLife.enforcement.hard_block' => ['Blocco assoluto', 'Hard block', 'Harte Sperre', 'Blocage strict'],
            'shelfLife.enforcement.warn_with_override' => ['Avviso con deroga del responsabile', 'Warn with manager override', 'Warnung mit Ausnahme durch Verantwortlichen', 'Avertissement avec dérogation du responsable'],
            'shelfLife.referenceDate.order_date' => ['Data ordine', 'Order date', 'Bestelldatum', 'Date de commande'],
            'shelfLife.referenceDate.shipment_date' => ['Data di spedizione', 'Shipment date', 'Versanddatum', 'Date d’expédition'],
            'shelfLife.referenceDate.delivery_date' => ['Data di consegna', 'Delivery date', 'Lieferdatum', 'Date de livraison'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function picking(): array
    {
        return [
            'shelfLife.allocation.title' => ['Allocazione lotti', 'Lot allocation', 'Chargenzuteilung', 'Allocation de lots'],
            'shelfLife.allocation.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'shelfLife.allocation.salesOrder' => ['Ordine di vendita', 'Sales order', 'Verkaufsauftrag', 'Commande client'],
            'shelfLife.allocation.pickList' => ['Lista di prelievo', 'Pick list', 'Pickliste', 'Liste de prélèvement'],
            'shelfLife.allocation.simulate' => ['Simula allocazione', 'Simulate allocation', 'Zuteilung simulieren', 'Simuler l’allocation'],
            'shelfLife.allocation.execute' => ['Alloca e crea lista di prelievo', 'Allocate and create pick list', 'Zuteilen und Pickliste erstellen', 'Allouer et créer la liste de prélèvement'],
            'shelfLife.allocation.strategy' => ['Strategia', 'Strategy', 'Strategie', 'Stratégie'],
            'shelfLife.allocation.requested' => ['Richiesta', 'Requested', 'Angefordert', 'Demandée'],
            'shelfLife.allocation.allocated' => ['Allocata', 'Allocated', 'Zugeteilt', 'Allouée'],
            'shelfLife.allocation.short' => ['Mancante', 'Short', 'Fehlmenge', 'Manquante'],
            'shelfLife.allocation.requirement' => ['Requisito di vita utile', 'Shelf-life requirement', 'Restlaufzeit-Anforderung', 'Exigence de durée de vie'],
            'shelfLife.allocation.requirementSource.rule' => ['Regola cliente / canale', 'Customer / channel rule', 'Kunden-/Kanalregel', 'Règle client / canal'],
            'shelfLife.allocation.requirementSource.item_default' => ['Valori predefiniti articolo', 'Item defaults', 'Artikelstandard', 'Valeurs par défaut de l’article'],
            'shelfLife.allocation.requirementSource.none' => ['Nessun requisito', 'No requirement', 'Keine Anforderung', 'Aucune exigence'],
            'shelfLife.allocation.suggestedLots' => ['Lotti suggeriti (ordine FEFO)', 'Suggested lots (FEFO order)', 'Vorgeschlagene Chargen (FEFO-Reihenfolge)', 'Lots suggérés (ordre FEFO)'],
            'shelfLife.allocation.created' => ['Lista di prelievo {number} creata', 'Pick list {number} created', 'Pickliste {number} erstellt', 'Liste de prélèvement {number} créée'],
            'shelfLife.shortfall.title' => ['Giacenza insufficiente', 'Insufficient stock', 'Unzureichender Bestand', 'Stock insuffisant'],
            'shelfLife.shortfall.stockFailsShelfLife' => ['La merce c’è fisicamente ma non rispetta la vita utile minima concordata', 'Stock exists physically but fails the agreed minimum shelf life', 'Ware ist physisch vorhanden, erfüllt aber die vereinbarte Mindestrestlaufzeit nicht', 'Le stock existe physiquement mais ne respecte pas la durée de vie minimale convenue'],
            'shelfLife.shortfall.physical' => ['Disponibile fisicamente', 'Physically available', 'Physisch verfügbar', 'Disponible physiquement'],
            'shelfLife.shortfall.compliant' => ['Disponibile e conforme', 'Available and compliant', 'Verfügbar und konform', 'Disponible et conforme'],
            'shelfLife.shortfall.excluded.bin_locked' => ['Ubicazione bloccata', 'Locked bin', 'Gesperrter Lagerplatz', 'Emplacement verrouillé'],
            'shelfLife.shortfall.excluded.restricted_zone' => ['Zona di quarantena / scarto / transito', 'Quarantine / scrap / transit zone', 'Quarantäne-/Ausschuss-/Transitzone', 'Zone de quarantaine / rebut / transit'],
            'shelfLife.shortfall.excluded.lot_blocked' => ['Lotto bloccato o in quarantena', 'Blocked or quarantined lot', 'Gesperrte oder in Quarantäne befindliche Charge', 'Lot bloqué ou en quarantaine'],
            'shelfLife.shortfall.excluded.expired' => ['Lotto scaduto', 'Expired lot', 'Abgelaufene Charge', 'Lot périmé'],
            'shelfLife.shortfall.excluded.below_min_shelf_life' => ['Sotto la vita utile minima', 'Below minimum shelf life', 'Unter der minimalen Restlaufzeit', 'Sous la durée de vie minimale'],
            'shelfLife.pick.suggestedLot' => ['Lotto suggerito', 'Suggested lot', 'Vorgeschlagene Charge', 'Lot suggéré'],
            'shelfLife.pick.pickedLot' => ['Lotto prelevato', 'Picked lot', 'Entnommene Charge', 'Lot prélevé'],
            'shelfLife.pick.confirm' => ['Conferma prelievo', 'Confirm pick', 'Entnahme bestätigen', 'Confirmer le prélèvement'],
            'shelfLife.pick.quantity' => ['Quantità prelevata', 'Quantity picked', 'Entnommene Menge', 'Quantité prélevée'],
            'shelfLife.pick.hardBlockTitle' => ['Prelievo bloccato', 'Pick blocked', 'Entnahme gesperrt', 'Prélèvement bloqué'],
            'shelfLife.pick.hardBlockBody' => ['Questo lotto viola una regola di vita utile o la sequenza FEFO. Serve la deroga di un responsabile per procedere.', 'This lot breaks a shelf-life rule or the FEFO sequence. A manager override is required to continue.', 'Diese Charge verletzt eine Restlaufzeit-Regel oder die FEFO-Reihenfolge. Zum Fortfahren ist die Ausnahme eines Verantwortlichen nötig.', 'Ce lot enfreint une règle de durée de vie ou la séquence FEFO. La dérogation d’un responsable est nécessaire pour continuer.'],
            'shelfLife.pick.warnTitle' => ['Conferma richiesta', 'Confirmation required', 'Bestätigung erforderlich', 'Confirmation requise'],
            'shelfLife.pick.warnBody' => ['Questo prelievo si discosta dalla regola. Confermalo con l’autorizzazione di un responsabile e una motivazione.', 'This pick departs from the rule. Confirm it with a manager’s authorization and a justification.', 'Diese Entnahme weicht von der Regel ab. Bestätigen Sie sie mit der Freigabe eines Verantwortlichen und einer Begründung.', 'Ce prélèvement s’écarte de la règle. Confirmez-le avec l’autorisation d’un responsable et une justification.'],
            'shelfLife.pick.overrideTitle' => ['Deroga autorizzata', 'Authorized override', 'Autorisierte Ausnahme', 'Dérogation autorisée'],
            'shelfLife.pick.reasonCode' => ['Motivo della deroga', 'Override reason', 'Ausnahmegrund', 'Motif de la dérogation'],
            'shelfLife.pick.justification' => ['Giustificazione', 'Justification notes', 'Begründung', 'Justification'],
            'shelfLife.pick.authorizer' => ['Responsabile autorizzante', 'Authorizing manager', 'Freigebender Verantwortlicher', 'Responsable autorisant'],
            'shelfLife.pick.authorizerSelf' => ['Autorizzo io come responsabile', 'I authorize as a manager', 'Ich gebe als Verantwortlicher frei', 'J’autorise en tant que responsable'],
            'shelfLife.pick.authorizerOther' => ['Autorizza un altro responsabile', 'Another manager authorizes', 'Anderer Verantwortlicher gibt frei', 'Un autre responsable autorise'],
            'shelfLife.pick.authorizerId' => ['Identificativo del responsabile', 'Manager user ID', 'Benutzer-ID des Verantwortlichen', 'Identifiant du responsable'],
            'shelfLife.pick.authorizerPassword' => ['Password del responsabile', 'Manager password', 'Passwort des Verantwortlichen', 'Mot de passe du responsable'],
            'shelfLife.pick.overrideSubmit' => ['Conferma con deroga', 'Confirm with override', 'Mit Ausnahme bestätigen', 'Confirmer avec dérogation'],
            'shelfLife.pick.residualVsRequired' => ['Vita residua {actual} contro {required} richiesta', 'Residual life {actual} against {required} required', 'Restlaufzeit {actual} gegenüber geforderten {required}', 'Durée restante {actual} contre {required} exigée'],
            'shelfLife.pick.recommendedExpires' => ['Il lotto {lot} scade prima ({date})', 'Lot {lot} expires sooner ({date})', 'Charge {lot} läuft früher ab ({date})', 'Le lot {lot} expire plus tôt ({date})'],
            'shelfLife.violation.shelf_life' => ['Vita utile minima non rispettata', 'Minimum shelf life not met', 'Minimale Restlaufzeit nicht eingehalten', 'Durée de vie minimale non respectée'],
            'shelfLife.violation.fefo_sequence' => ['Sequenza FEFO non rispettata', 'FEFO sequence not respected', 'FEFO-Reihenfolge nicht eingehalten', 'Séquence FEFO non respectée'],
            'shelfLife.reason.customer_agreement' => ['Accordo con il cliente', 'Customer agreement', 'Vereinbarung mit dem Kunden', 'Accord avec le client'],
            'shelfLife.reason.damaged_packaging' => ['Imballo danneggiato', 'Damaged packaging', 'Beschädigte Verpackung', 'Emballage endommagé'],
            'shelfLife.reason.accessibility' => ['Lotto non accessibile', 'Lot not accessible', 'Charge nicht zugänglich', 'Lot inaccessible'],
            'shelfLife.reason.sample_request' => ['Richiesta di campione', 'Sample request', 'Musteranfrage', 'Demande d’échantillon'],
            'shelfLife.reason.manager_exception' => ['Eccezione del responsabile', 'Manager exception', 'Ausnahme des Verantwortlichen', 'Exception du responsable'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function overrideLog(): array
    {
        return [
            'shelfLife.log.title' => ['Deroghe a FEFO e vita utile', 'FEFO and shelf-life overrides', 'FEFO- und Restlaufzeit-Ausnahmen', 'Dérogations FEFO et durée de vie'],
            'shelfLife.log.timestamp' => ['Data e ora', 'Timestamp', 'Zeitpunkt', 'Date et heure'],
            'shelfLife.log.reference' => ['Ordine / lista di prelievo', 'Order / pick list', 'Auftrag / Pickliste', 'Commande / liste de prélèvement'],
            'shelfLife.log.product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'shelfLife.log.suggestedLot' => ['Lotto FEFO suggerito', 'Suggested FEFO lot', 'Vorgeschlagene FEFO-Charge', 'Lot FEFO suggéré'],
            'shelfLife.log.pickedLot' => ['Lotto prelevato', 'Picked lot', 'Entnommene Charge', 'Lot prélevé'],
            'shelfLife.log.percentDelta' => ['Scarto % vita residua', 'Residual % delta', 'Abweichung Rest-%', 'Écart % durée restante'],
            'shelfLife.log.residualDays' => ['Giorni residui / richiesti', 'Remaining / required days', 'Resttage / gefordert', 'Jours restants / exigés'],
            'shelfLife.log.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'shelfLife.log.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'shelfLife.log.operator' => ['Operatore', 'Operator', 'Bediener', 'Opérateur'],
            'shelfLife.log.authorizer' => ['Autorizzato da', 'Authorized by', 'Freigegeben von', 'Autorisé par'],
            'shelfLife.log.violation' => ['Violazione', 'Violation', 'Verstoß', 'Infraction'],
            'shelfLife.log.dateFrom' => ['Dal', 'From', 'Von', 'Du'],
            'shelfLife.log.dateTo' => ['Al', 'To', 'Bis', 'Au'],
            'shelfLife.log.empty' => ['Nessuna deroga registrata', 'No overrides recorded', 'Keine Ausnahmen erfasst', 'Aucune dérogation enregistrée'],
            'shelfLife.log.immutable' => ['Registro non modificabile: ogni deroga resta tracciata.', 'Immutable record: every override stays traceable.', 'Unveränderliches Protokoll: jede Ausnahme bleibt nachvollziehbar.', 'Journal immuable : chaque dérogation reste traçable.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function itemSettings(): array
    {
        return [
            'shelfLife.item.section' => ['Vita utile e scadenze', 'Shelf life and expiry', 'Haltbarkeit und Verfall', 'Durée de vie et péremption'],
            'shelfLife.item.trackingMode' => ['Gestione scadenze', 'Expiry tracking mode', 'Verfallsverwaltung', 'Gestion des péremptions'],
            'shelfLife.item.totalShelfLife' => ['Vita utile totale (giorni)', 'Total shelf life (days)', 'Gesamte Haltbarkeit (Tage)', 'Durée de vie totale (jours)'],
            'shelfLife.item.minResidualDays' => ['Giorni minimi residui predefiniti', 'Default minimum remaining days', 'Standard-Mindestresttage', 'Jours restants minimaux par défaut'],
            'shelfLife.item.minResidualPercent' => ['Vita utile minima predefinita (%)', 'Default minimum residual shelf life (%)', 'Standard-Mindestrestlaufzeit (%)', 'Durée de vie minimale par défaut (%)'],
            'shelfLife.item.alertLeadDays' => ['Giorni di preavviso', 'Alert lead days', 'Vorwarntage', 'Jours de préavis'],
            'shelfLife.item.expiryBasis' => ['Data determinante', 'Governing date', 'Maßgebliches Datum', 'Date déterminante'],
            'shelfLife.trackingMode.none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'shelfLife.trackingMode.fifo' => ['FIFO', 'FIFO', 'FIFO', 'FIFO'],
            'shelfLife.trackingMode.fefo' => ['FEFO (avviso se fuori sequenza)', 'FEFO (warn when out of sequence)', 'FEFO (Warnung bei falscher Reihenfolge)', 'FEFO (avertissement hors séquence)'],
            'shelfLife.trackingMode.fefo_strict' => ['FEFO rigoroso (blocco se fuori sequenza)', 'Strict FEFO (block when out of sequence)', 'Striktes FEFO (Sperre bei falscher Reihenfolge)', 'FEFO strict (blocage hors séquence)'],
            'shelfLife.expiryBasis.expiry_date' => ['Data di scadenza', 'Expiry date', 'Verfallsdatum', 'Date de péremption'],
            'shelfLife.expiryBasis.best_before_date' => ['TMC / Mindesthaltbarkeitsdatum', 'Best-before date (TMC / MHD)', 'Mindesthaltbarkeitsdatum (MHD)', 'Date de durabilité minimale (DDM / TMC)'],
            'shelfLife.lot.bestBeforeDate' => ['Termine minimo di conservazione (TMC)', 'Best-before date (TMC / MHD)', 'Mindesthaltbarkeitsdatum (MHD)', 'Date de durabilité minimale (DDM)'],
            'shelfLife.lot.removalAlertDate' => ['Data di rimozione / allerta', 'Removal / alert date', 'Entnahme-/Warndatum', 'Date de retrait / d’alerte'],
            'shelfLife.lot.removalAlertHint' => ['Se vuota: data determinante meno i giorni di preavviso dell’articolo', 'If empty: governing date minus the item’s alert lead days', 'Wenn leer: maßgebliches Datum minus Vorwarntage des Artikels', 'Si vide : date déterminante moins les jours de préavis de l’article'],
            'shelfLife.lot.serialOrSscc' => ['Seriale / SSCC', 'Serial / SSCC', 'Seriennummer / SSCC', 'Numéro de série / SSCC'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'shelfLife.message.sweepDone' => ['Verifica completata: {lots} lotti in quarantena', 'Sweep completed: {lots} lots quarantined', 'Prüfung abgeschlossen: {lots} Chargen in Quarantäne', 'Contrôle terminé : {lots} lots en quarantaine'],
            'shelfLife.message.quarantineDone' => ['Lotto spostato in quarantena', 'Lot moved to quarantine', 'Charge in Quarantäne verschoben', 'Lot mis en quarantaine'],
            'shelfLife.message.ruleSaved' => ['Regola salvata', 'Rule saved', 'Regel gespeichert', 'Règle enregistrée'],
            'shelfLife.message.ruleDeleted' => ['Regola eliminata', 'Rule deleted', 'Regel gelöscht', 'Règle supprimée'],
            'shelfLife.message.confirmDeleteRule' => ['Eliminare questa regola?', 'Delete this rule?', 'Diese Regel löschen?', 'Supprimer cette règle ?'],
            'shelfLife.message.confirmSweep' => ['Spostare in quarantena i lotti scaduti e rilasciarne le prenotazioni?', 'Quarantine the expired lots and release their reservations?', 'Abgelaufene Chargen in Quarantäne setzen und ihre Reservierungen freigeben?', 'Mettre en quarantaine les lots périmés et libérer leurs réservations ?'],
            'shelfLife.message.pickConfirmed' => ['Prelievo confermato', 'Pick confirmed', 'Entnahme bestätigt', 'Prélèvement confirmé'],
            'shelfLife.message.pickConfirmedWithOverride' => ['Prelievo confermato con deroga registrata', 'Pick confirmed, override recorded', 'Entnahme bestätigt, Ausnahme protokolliert', 'Prélèvement confirmé, dérogation enregistrée'],
            'shelfLife.message.overrideNotAuthorized' => ['La deroga non è stata autorizzata da un responsabile', 'The override was not authorized by a manager', 'Die Ausnahme wurde nicht von einem Verantwortlichen freigegeben', 'La dérogation n’a pas été autorisée par un responsable'],
            'shelfLife.message.loadFailed' => ['Impossibile caricare i dati di vita utile', 'Could not load the shelf-life data', 'Die Restlaufzeitdaten konnten nicht geladen werden', 'Impossible de charger les données de durée de vie'],
            'shelfLife.message.saveFailed' => ['Impossibile salvare', 'Could not save', 'Speichern nicht möglich', 'Enregistrement impossible'],
            'shelfLife.message.forbidden' => ['Operazione riservata ai responsabili di magazzino', 'This action is reserved for warehouse managers', 'Diese Aktion ist Lagerverantwortlichen vorbehalten', 'Cette action est réservée aux responsables d’entrepôt'],
            'shelfLife.message.noData' => ['Nessun lotto con data di scadenza', 'No dated lots', 'Keine Chargen mit Verfallsdatum', 'Aucun lot daté'],
            'shelfLife.common.days' => ['{count} giorni', '{count} days', '{count} Tage', '{count} jours'],
            'shelfLife.common.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'shelfLife.common.no' => ['No', 'No', 'Nein', 'Non'],
            'shelfLife.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'shelfLife.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'shelfLife.common.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'shelfLife.common.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'shelfLife.common.close' => ['Chiudi', 'Close', 'Schließen', 'Fermer'],
            'shelfLife.common.optional' => ['facoltativo', 'optional', 'optional', 'facultatif'],
        ];
    }

    /**
     * Strings added while building the screens.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function extra(): array
    {
        return [
            'shelfLife.rules.error.scopeRequired' => ['Indica un cliente o un canale di vendita', 'Select a customer or a sales channel', 'Wählen Sie einen Kunden oder einen Vertriebskanal', 'Indiquez un client ou un canal de vente'],
            'shelfLife.rules.error.thresholdRequired' => ['Indica i giorni minimi o la percentuale minima di vita residua', 'Enter the minimum days or the minimum percentage of remaining life', 'Geben Sie die Mindesttage oder den Mindestprozentsatz der Restlaufzeit an', 'Indiquez le nombre de jours minimal ou le pourcentage minimal de durée de vie restante'],
            'shelfLife.rules.error.percentRange' => ['La percentuale deve essere compresa tra 0 e 100', 'The percentage must be between 0 and 100', 'Der Prozentsatz muss zwischen 0 und 100 liegen', 'Le pourcentage doit être compris entre 0 et 100'],
            'shelfLife.rules.error.daysRange' => ['I giorni minimi non possono essere negativi', 'The minimum days cannot be negative', 'Die Mindesttage dürfen nicht negativ sein', 'Le nombre de jours minimal ne peut pas être négatif'],
            'shelfLife.allocation.source' => ['Origine della richiesta', 'Request source', 'Quelle der Anforderung', 'Origine de la demande'],
            'shelfLife.allocation.manualItems' => ['Articoli manuali', 'Manual items', 'Manuelle Artikel', 'Articles manuels'],
            'shelfLife.allocation.addItem' => ['Aggiungi articolo', 'Add item', 'Artikel hinzufügen', 'Ajouter un article'],
            'shelfLife.allocation.removeItem' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'shelfLife.allocation.loadPickList' => ['Apri lista di prelievo', 'Open pick list', 'Pickliste öffnen', 'Ouvrir la liste de prélèvement'],
            'shelfLife.allocation.simulated' => ['Simulazione: nessuna giacenza è stata impegnata', 'Simulation: no stock has been held', 'Simulation: Es wurde kein Bestand reserviert', 'Simulation : aucun stock n’a été réservé'],
            'shelfLife.allocation.executed' => ['Allocazione eseguita: giacenza impegnata e lista di prelievo creata', 'Allocation executed: stock held and pick list created', 'Zuteilung ausgeführt: Bestand reserviert und Pickliste erstellt', 'Allocation exécutée : stock réservé et liste de prélèvement créée'],
            'shelfLife.allocation.noLines' => ['Nessun lotto conforme disponibile', 'No compliant lot available', 'Keine konforme Charge verfügbar', 'Aucun lot conforme disponible'],
            'shelfLife.pick.toPick' => ['Quantità da prelevare', 'Quantity to pick', 'Zu entnehmende Menge', 'Quantité à prélever'],
            'shelfLife.pick.violations' => ['Violazioni rilevate', 'Violations found', 'Festgestellte Verstöße', 'Infractions constatées'],
            'shelfLife.pick.justificationTooShort' => ['La giustificazione deve contenere almeno {min} caratteri', 'The justification must have at least {min} characters', 'Die Begründung muss mindestens {min} Zeichen enthalten', 'La justification doit comporter au moins {min} caractères'],
            'RES.V.fefo_strict' => ['FEFO rigoroso', 'Strict FEFO', 'Striktes FEFO', 'FEFO strict'],
            'RES.V.expiry_date' => ['Data di scadenza', 'Expiry date', 'Verfallsdatum', 'Date de péremption'],
            'RES.V.best_before_date' => ['TMC / Mindesthaltbarkeitsdatum', 'Best-before date (TMC / MHD)', 'Mindesthaltbarkeitsdatum (MHD)', 'Date de durabilité minimale (DDM / TMC)'],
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
