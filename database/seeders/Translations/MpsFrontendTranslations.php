<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the Master Production Schedule workspace (Mod 062): the toolbar and filters, the time fence zones, the eight
 * lines of the MPS matrix, the cell governance (lock, override dialog, slushy warning), the horizon drawer, the item dialog, the
 * pre-release validation summary, the RCCP capacity chart and the messages. Each entry is [it, en, de, fr]; the Italian text
 * serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Placeholders are written {name}.
 */
final class MpsFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'MPS.NAV' => ['Piano principale di produzione (MPS)', 'Master production schedule (MPS)', 'Produktionshauptplan (MPS)', 'Plan directeur de production (MPS)'],
            'MPS.TITLE' => ['Piano principale di produzione e previsione della domanda', 'Master production schedule and demand forecasting', 'Produktionshauptplan und Bedarfsprognose', 'Plan directeur de production et prévision de la demande'],
            'MPS.SUBTITLE' => ['Combina previsioni e ordini clienti confermati nel rispetto dei time fence, verifica la capacità di massima e rilascia il piano all\'MRP', 'Combine forecasts and confirmed customer orders within the time fences, check the rough-cut capacity and release the plan to MRP', 'Prognosen und bestätigte Kundenaufträge innerhalb der Zeitzäune verbinden, Grobkapazität prüfen und den Plan an die MRP freigeben', 'Combiner prévisions et commandes clients confirmées dans le respect des time fences, vérifier la capacité globale et libérer le plan vers le MRP'],
            'MPS.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'MPS.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'MPS.NEVER' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'MPS.EMPTY_HORIZON' => ['Nessun orizzonte selezionato: creane uno per iniziare a pianificare.', 'No horizon selected: create one to start planning.', 'Kein Horizont ausgewählt: Legen Sie einen an, um mit der Planung zu beginnen.', 'Aucun horizon sélectionné : créez-en un pour commencer la planification.'],
            'MPS.EMPTY_ROWS' => ['Nessun articolo pianificato in questo orizzonte. Aggiungi un prodotto finito o un semilavorato critico.', 'No item planned in this horizon. Add a finished good or a critical semi-finished item.', 'In diesem Horizont ist kein Artikel geplant. Fügen Sie ein Fertigprodukt oder ein kritisches Halbfabrikat hinzu.', 'Aucun article planifié dans cet horizon. Ajoutez un produit fini ou un semi-fini critique.'],
            'MPS.GRID_LABEL' => ['Matrice del piano principale di produzione', 'Master production schedule matrix', 'Matrix des Produktionshauptplans', 'Matrice du plan directeur de production'],

            'MPS.HORIZON_SELECT' => ['Seleziona un orizzonte', 'Select a horizon', 'Horizont auswählen', 'Sélectionner un horizon'],
            'MPS.HORIZON_NEW' => ['Nuovo orizzonte', 'New horizon', 'Neuer Horizont', 'Nouvel horizon'],
            'MPS.HORIZON_EDIT' => ['Configura orizzonte', 'Configure horizon', 'Horizont konfigurieren', 'Configurer l\'horizon'],
            'MPS.FILTER_GRANULARITY' => ['Granularità dei periodi', 'Bucket granularity', 'Periodengranularität', 'Granularité des périodes'],
            'MPS.FILTER_RULE' => ['Regola di consumo delle previsioni', 'Forecast consumption rule', 'Regel für den Prognoseverbrauch', 'Règle de consommation des prévisions'],
            'MPS.FILTER_WAREHOUSE' => ['Filtra per magazzino', 'Filter by warehouse', 'Nach Lager filtern', 'Filtrer par entrepôt'],
            'MPS.FILTER_SEARCH' => ['Cerca codice o nome articolo', 'Search item code or name', 'Artikelnummer oder Name suchen', 'Rechercher code ou nom d\'article'],
            'MPS.FILTER_SOURCE' => ['Fonte delle previsioni', 'Forecast source', 'Prognosequelle', 'Source des prévisions'],
            'MPS.ALL_WAREHOUSES' => ['Tutti i magazzini', 'All warehouses', 'Alle Lager', 'Tous les entrepôts'],
            'MPS.GRANULARITY_DAILY' => ['Giornaliero', 'Daily', 'Täglich', 'Journalier'],
            'MPS.GRANULARITY_WEEKLY' => ['Settimanale', 'Weekly', 'Wöchentlich', 'Hebdomadaire'],
            'MPS.GRANULARITY_MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
            'MPS.RULE_MAX' => ['Massimo tra previsione e ordini', 'Maximum of forecast or actual orders', 'Maximum aus Prognose und Aufträgen', 'Maximum entre prévision et commandes'],
            'MPS.RULE_PLUS' => ['Previsione più ordini', 'Forecast plus actual orders', 'Prognose plus Aufträge', 'Prévision plus commandes'],
            'MPS.RULE_BACKWARD_FORWARD' => ['Consumo all\'indietro e in avanti', 'Backward and forward consumption', 'Rückwärts- und Vorwärtsverbrauch', 'Consommation arrière et avant'],
            'MPS.SOURCE_AUTO' => ['Previsione IA, altrimenti quote', 'AI forecast, else quotas', 'KI-Prognose, sonst Quoten', 'Prévision IA, sinon quotas'],
            'MPS.SOURCE_AI' => ['Solo previsione statistica IA', 'AI statistical forecast only', 'Nur statistische KI-Prognose', 'Prévision statistique IA uniquement'],
            'MPS.SOURCE_QUOTA' => ['Solo quote di vendita', 'Sales quotas only', 'Nur Verkaufsquoten', 'Quotas de vente uniquement'],

            'MPS.ACTION_ADD_ITEM' => ['Aggiungi articolo', 'Add item', 'Artikel hinzufügen', 'Ajouter un article'],
            'MPS.ACTION_EDIT_ITEM' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'MPS.ACTION_IMPORT' => ['Importa previsioni e ordini', 'Import forecasts and orders', 'Prognosen und Aufträge importieren', 'Importer prévisions et commandes'],
            'MPS.ACTION_RECALCULATE' => ['Ricalcola netting e PAB', 'Recalculate netting and PAB', 'Netting und PAB neu berechnen', 'Recalculer netting et PAB'],
            'MPS.ACTION_RELEASE' => ['Congela e rilascia all\'MRP', 'Freeze and release to MRP', 'Einfrieren und an die MRP freigeben', 'Geler et libérer vers le MRP'],

            'MPS.KPI_SHORTAGES' => ['Periodi con PAB negativo', 'Buckets with negative PAB', 'Perioden mit negativem PAB', 'Périodes avec PAB négatif'],
            'MPS.KPI_OVERLOADS' => ['Sovraccarichi di capacità (RCCP)', 'Capacity overloads (RCCP)', 'Kapazitätsüberlastungen (RCCP)', 'Surcharges de capacité (RCCP)'],
            'MPS.KPI_FROZEN' => ['Periodi in zona congelata', 'Buckets in the frozen zone', 'Perioden in der eingefrorenen Zone', 'Périodes en zone gelée'],
            'MPS.LAST_RECALCULATED' => ['Ultimo ricalcolo', 'Last recalculation', 'Letzte Neuberechnung', 'Dernier recalcul'],
            'MPS.LEGEND_HELP' => ['Congelata: solo ordini confermati e forzature della direzione. Flessibile: modifiche con verifica di capacità. Libera: previsioni e ordini.', 'Frozen: firm orders and management overrides only. Slushy: changes need a capacity check. Liquid: forecasts and orders.', 'Eingefroren: nur feste Aufträge und Management-Eingriffe. Flexibel: Änderungen mit Kapazitätsprüfung. Frei: Prognosen und Aufträge.', 'Gelée : commandes fermes et dérogations de la direction uniquement. Souple : modifications avec contrôle de capacité. Libre : prévisions et commandes.'],

            'MPS.ZONE_FROZEN' => ['Congelata', 'Frozen', 'Eingefroren', 'Gelée'],
            'MPS.ZONE_SLUSHY' => ['Flessibile', 'Slushy', 'Flexibel', 'Souple'],
            'MPS.ZONE_LIQUID' => ['Libera', 'Liquid', 'Frei', 'Libre'],
            'MPS.WORKING_DAYS' => ['{days} gg lav.', '{days} working days', '{days} Arbeitstage', '{days} jours ouvrés'],

            'MPS.COL_ITEM' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'MPS.COL_WAREHOUSE' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'MPS.COL_POLICY' => ['Lottizzazione', 'Lot sizing', 'Losgröße', 'Lotissement'],
            'MPS.COL_SAFETY' => ['Scorta sic.', 'Safety stock', 'Sicherheitsbestand', 'Stock sécurité'],
            'MPS.COL_METRIC' => ['Riga', 'Line', 'Zeile', 'Ligne'],
            'MPS.ROW_ON_HAND' => ['Giacenza iniziale', 'Initial on-hand stock', 'Anfangsbestand', 'Stock initial'],
            'MPS.ROW_FORECAST' => ['Domanda prevista', 'Forecast demand', 'Prognostizierter Bedarf', 'Demande prévue'],
            'MPS.ROW_FIRM_ORDERS' => ['Ordini clienti confermati', 'Confirmed customer orders', 'Bestätigte Kundenaufträge', 'Commandes clients confirmées'],
            'MPS.ROW_NET_DEMAND' => ['Domanda netta', 'Net demand', 'Nettobedarf', 'Demande nette'],
            'MPS.ROW_SUGGESTED' => ['MPS suggerito', 'Suggested MPS', 'Vorgeschlagener MPS', 'MPS suggéré'],
            'MPS.ROW_CONFIRMED' => ['MPS confermato (modificabile)', 'Confirmed MPS (editable)', 'Bestätigter MPS (editierbar)', 'MPS confirmé (modifiable)'],
            'MPS.ROW_PAB' => ['Disponibilità residua prevista (PAB)', 'Projected available balance (PAB)', 'Projizierter Verfügbarkeitssaldo (PAB)', 'Solde disponible projeté (PAB)'],
            'MPS.ROW_ATP' => ['Disponibilità promettibile (ATP)', 'Available to promise (ATP)', 'Lieferzusagebestand (ATP)', 'Disponible à promettre (ATP)'],

            'MPS.POLICY_LOT_FOR_LOT' => ['Lotto per lotto', 'Lot for lot', 'Los für Los', 'Lot pour lot'],
            'MPS.POLICY_FIXED' => ['Quantità d\'ordine fissa', 'Fixed order quantity', 'Feste Bestellmenge', 'Quantité de commande fixe'],
            'MPS.POLICY_EOQ' => ['Quantità economica d\'ordine (EOQ)', 'Economic order quantity (EOQ)', 'Wirtschaftliche Bestellmenge (EOQ)', 'Quantité économique de commande (EOQ)'],
            'MPS.POLICY_PERIOD' => ['Quantità per periodi', 'Period order quantity', 'Periodenbestellmenge', 'Quantité par périodes'],
            'MPS.STATUS_DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'MPS.STATUS_VALIDATED' => ['Validato', 'Validated', 'Validiert', 'Validé'],
            'MPS.STATUS_RELEASED' => ['Rilasciato all\'MRP', 'Released to MRP', 'An die MRP freigegeben', 'Libéré vers le MRP'],

            'MPS.CELL_FROZEN' => ['Zona congelata: serve una forzatura della direzione', 'Frozen zone: a management override is needed', 'Eingefrorene Zone: Management-Eingriff erforderlich', 'Zone gelée : une dérogation de la direction est nécessaire'],
            'MPS.CELL_LOCKED' => ['Periodo bloccato dalla direzione', 'Period locked by management', 'Vom Management gesperrte Periode', 'Période verrouillée par la direction'],
            'MPS.CELL_RELEASED' => ['Già rilasciato all\'MRP: serve una forzatura della direzione', 'Already released to MRP: a management override is needed', 'Bereits an die MRP freigegeben: Management-Eingriff erforderlich', 'Déjà libéré vers le MRP : une dérogation de la direction est nécessaire'],
            'MPS.CELL_SLUSHY_WARNING' => ['Zona flessibile: la modifica richiede una verifica di capacità e materiali', 'Slushy zone: the change needs a capacity and material check', 'Flexible Zone: Die Änderung erfordert eine Kapazitäts- und Materialprüfung', 'Zone souple : la modification demande un contrôle de capacité et de matières'],
            'MPS.CELL_LOCK' => ['Blocca il periodo', 'Lock the period', 'Periode sperren', 'Verrouiller la période'],
            'MPS.CELL_UNLOCK' => ['Sblocca il periodo', 'Unlock the period', 'Periode entsperren', 'Déverrouiller la période'],
            'MPS.WARN_SLUSHY' => ['Zona flessibile: verifica capacità e disponibilità dei materiali', 'Slushy zone: check capacity and material availability', 'Flexible Zone: Kapazität und Materialverfügbarkeit prüfen', 'Zone souple : vérifier la capacité et la disponibilité des matières'],
            'MPS.WARN_OVERRIDE' => ['Forzatura della direzione registrata nel registro di audit', 'Management override recorded in the audit trail', 'Management-Eingriff im Audit-Protokoll erfasst', 'Dérogation de la direction enregistrée dans le journal d\'audit'],

            'MPS.O_TITLE' => ['Forzatura della direzione', 'Management override', 'Management-Eingriff', 'Dérogation de la direction'],
            'MPS.O_TEXT' => ['Il periodo {period} di {item} è congelato o già rilasciato: la modifica richiede una nota di audit.', 'The period {period} of {item} is frozen or already released: the change needs an audit note.', 'Die Periode {period} von {item} ist eingefroren oder bereits freigegeben: Die Änderung erfordert eine Audit-Notiz.', 'La période {period} de {item} est gelée ou déjà libérée : la modification demande une note d\'audit.'],
            'MPS.O_NOTE' => ['Nota di audit', 'Audit note', 'Audit-Notiz', 'Note d\'audit'],
            'MPS.O_NOTE_REQUIRED' => ['La nota è obbligatoria.', 'The note is required.', 'Die Notiz ist erforderlich.', 'La note est obligatoire.'],
            'MPS.O_CONFIRM' => ['Conferma forzatura', 'Confirm override', 'Eingriff bestätigen', 'Confirmer la dérogation'],

            'MPS.H_TITLE_NEW' => ['Nuovo orizzonte di pianificazione', 'New planning horizon', 'Neuer Planungshorizont', 'Nouvel horizon de planification'],
            'MPS.H_TITLE_EDIT' => ['Configura orizzonte di pianificazione', 'Configure planning horizon', 'Planungshorizont konfigurieren', 'Configurer l\'horizon de planification'],
            'MPS.H_CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'MPS.H_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'MPS.H_START' => ['Inizio orizzonte', 'Horizon start', 'Beginn des Horizonts', 'Début de l\'horizon'],
            'MPS.H_END' => ['Fine orizzonte', 'Horizon end', 'Ende des Horizonts', 'Fin de l\'horizon'],
            'MPS.H_END_HELP' => ['Se vuota, è la somma dei tre time fence dalla data di ancoraggio.', 'If empty, it is the sum of the three time fences from the anchor date.', 'Wenn leer, ist es die Summe der drei Zeitzäune ab dem Ankerdatum.', 'Si vide, c\'est la somme des trois time fences à partir de la date d\'ancrage.'],
            'MPS.H_ANCHOR' => ['Data di ancoraggio', 'Anchor date', 'Ankerdatum', 'Date d\'ancrage'],
            'MPS.H_GRANULARITY' => ['Granularità dei periodi', 'Bucket granularity', 'Periodengranularität', 'Granularité des périodes'],
            'MPS.H_HELP_FENCES' => ['I time fence sono zone consecutive a partire dalla data di ancoraggio, espresse in giorni.', 'The time fences are consecutive zones counted in days from the anchor date.', 'Die Zeitzäune sind aufeinanderfolgende Zonen in Tagen ab dem Ankerdatum.', 'Les time fences sont des zones consécutives comptées en jours à partir de la date d\'ancrage.'],
            'MPS.H_FROZEN' => ['Zona congelata (giorni)', 'Frozen time fence (days)', 'Eingefrorene Zone (Tage)', 'Zone gelée (jours)'],
            'MPS.H_SLUSHY' => ['Zona flessibile (giorni)', 'Slushy time fence (days)', 'Flexible Zone (Tage)', 'Zone souple (jours)'],
            'MPS.H_LIQUID' => ['Zona libera (giorni)', 'Liquid time fence (days)', 'Freie Zone (Tage)', 'Zone libre (jours)'],
            'MPS.H_RULE' => ['Regola di consumo delle previsioni', 'Forecast consumption rule', 'Regel für den Prognoseverbrauch', 'Règle de consommation des prévisions'],
            'MPS.H_BACKWARD' => ['Periodi di consumo all\'indietro', 'Backward consumption buckets', 'Verbrauchsperioden rückwärts', 'Périodes de consommation en arrière'],
            'MPS.H_FORWARD' => ['Periodi di consumo in avanti', 'Forward consumption buckets', 'Verbrauchsperioden vorwärts', 'Périodes de consommation en avant'],
            'MPS.H_ACTIVE' => ['Orizzonte attivo', 'Active horizon', 'Aktiver Horizont', 'Horizon actif'],

            'MPS.I_TITLE_NEW' => ['Aggiungi articolo al piano', 'Add an item to the plan', 'Artikel zum Plan hinzufügen', 'Ajouter un article au plan'],
            'MPS.I_TITLE_EDIT' => ['Parametri dell\'articolo', 'Item parameters', 'Artikelparameter', 'Paramètres de l\'article'],
            'MPS.I_ITEM' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'MPS.I_WAREHOUSE' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'MPS.I_POLICY' => ['Politica di lottizzazione', 'Lot sizing policy', 'Losgrößenverfahren', 'Politique de lotissement'],
            'MPS.I_FIXED_QTY' => ['Quantità d\'ordine fissa', 'Fixed order quantity', 'Feste Bestellmenge', 'Quantité de commande fixe'],
            'MPS.I_EOQ_QTY' => ['Quantità economica d\'ordine (EOQ)', 'Economic order quantity (EOQ)', 'Wirtschaftliche Bestellmenge (EOQ)', 'Quantité économique de commande (EOQ)'],
            'MPS.I_PERIOD_BUCKETS' => ['Periodi coperti da un ordine', 'Buckets covered by one order', 'Von einer Bestellung abgedeckte Perioden', 'Périodes couvertes par une commande'],
            'MPS.I_MIN_QTY' => ['Quantità minima d\'ordine', 'Minimum order quantity', 'Mindestbestellmenge', 'Quantité minimale de commande'],
            'MPS.I_MULTIPLE' => ['Multiplo d\'ordine', 'Order multiple', 'Bestellvielfaches', 'Multiple de commande'],
            'MPS.I_LEAD_TIME' => ['Lead time (giorni)', 'Lead time (days)', 'Durchlaufzeit (Tage)', 'Délai (jours)'],
            'MPS.I_SAFETY' => ['Scorta di sicurezza', 'Safety stock', 'Sicherheitsbestand', 'Stock de sécurité'],
            'MPS.I_ON_HAND' => ['Giacenza iniziale', 'Initial on-hand stock', 'Anfangsbestand', 'Stock initial'],
            'MPS.I_ON_HAND_HELP' => ['Se vuota, è letta dalla giacenza del magazzino.', 'If empty, it is read from the warehouse inventory.', 'Wenn leer, wird er aus dem Lagerbestand gelesen.', 'Si vide, elle est lue dans l\'inventaire de l\'entrepôt.'],
            'MPS.I_QUOTA_SHARE' => ['Quota delle vendite assegnata (%)', 'Share of the sales quota (%)', 'Zugeordneter Anteil der Verkaufsquote (%)', 'Part du quota de ventes (%)'],
            'MPS.I_QUOTA_SHARE_HELP' => ['Quota di valore usata per convertire le quote di vendita in quantità quando manca la previsione IA.', 'Share of the quota value used to turn sales quotas into units when the AI forecast is missing.', 'Wertanteil, mit dem Verkaufsquoten in Mengen umgerechnet werden, wenn die KI-Prognose fehlt.', 'Part de la valeur du quota utilisée pour convertir les quotas de vente en quantités quand la prévision IA manque.'],
            'MPS.I_REMOVE' => ['Rimuovi dal piano', 'Remove from the plan', 'Aus dem Plan entfernen', 'Retirer du plan'],

            'MPS.R_TITLE' => ['Congela e rilascia all\'MRP', 'Freeze and release to MRP', 'Einfrieren und an die MRP freigeben', 'Geler et libérer vers le MRP'],
            'MPS.R_CONFIRM' => ['Congela e rilascia', 'Freeze and release', 'Einfrieren und freigeben', 'Geler et libérer'],
            'MPS.R_SUMMARY' => ['Saranno rilasciati {buckets} periodi per {quantity} unità su {items} articoli come domanda indipendente dell\'MRP.', '{buckets} buckets with {quantity} units across {items} items will be released as independent demand to MRP.', '{buckets} Perioden mit {quantity} Einheiten über {items} Artikel werden als unabhängiger Bedarf an die MRP freigegeben.', '{buckets} périodes pour {quantity} unités sur {items} articles seront libérées comme demande indépendante vers le MRP.'],
            'MPS.R_BLOCK_NOT_CALCULATED' => ['Il piano non è mai stato calcolato: esegui prima il ricalcolo.', 'The plan was never calculated: recalculate it first.', 'Der Plan wurde nie berechnet: Berechnen Sie ihn zuerst.', 'Le plan n\'a jamais été calculé : recalculez-le d\'abord.'],
            'MPS.R_BLOCK_NOTHING' => ['Nessun periodo ha una quantità MPS confermata da rilasciare.', 'No bucket has a confirmed MPS quantity to release.', 'Keine Periode hat eine bestätigte MPS-Menge zur Freigabe.', 'Aucune période n\'a de quantité MPS confirmée à libérer.'],
            'MPS.R_NEGATIVE_PAB' => ['{count} periodi con disponibilità residua prevista negativa', '{count} buckets with a negative projected balance', '{count} Perioden mit negativem projiziertem Saldo', '{count} périodes avec un solde projeté négatif'],
            'MPS.R_OVERLOADS' => ['{count} sovraccarichi di capacità nei periodi rilasciati', '{count} capacity overloads in the released buckets', '{count} Kapazitätsüberlastungen in den freigegebenen Perioden', '{count} surcharges de capacité dans les périodes libérées'],
            'MPS.R_BELOW_SAFETY' => ['{count} periodi sotto la scorta di sicurezza (informativo)', '{count} buckets below the safety stock (information)', '{count} Perioden unter dem Sicherheitsbestand (Information)', '{count} périodes sous le stock de sécurité (information)'],
            'MPS.R_NO_FINDINGS' => ['Nessuna anomalia: il piano può essere rilasciato.', 'No findings: the plan can be released.', 'Keine Auffälligkeiten: Der Plan kann freigegeben werden.', 'Aucune anomalie : le plan peut être libéré.'],
            'MPS.R_ACK' => ['Confermo di rilasciare il piano nonostante le anomalie elencate', 'I confirm releasing the plan despite the findings listed', 'Ich bestätige die Freigabe des Plans trotz der aufgeführten Auffälligkeiten', 'Je confirme la libération du plan malgré les anomalies listées'],

            'MPS.RCCP_TITLE' => ['Carico di capacità a livello macro (RCCP)', 'Rough-cut capacity load (RCCP)', 'Grobkapazitätsauslastung (RCCP)', 'Charge de capacité globale (RCCP)'],
            'MPS.RCCP_EMPTY' => ['Nessun carico di capacità: gli articoli non hanno un ciclo attivo o il piano non ha quantità.', 'No capacity load: the items have no active routing or the plan has no quantities.', 'Keine Kapazitätslast: Die Artikel haben keinen aktiven Arbeitsplan oder der Plan hat keine Mengen.', 'Aucune charge de capacité : les articles n\'ont pas de gamme active ou le plan n\'a pas de quantités.'],
            'MPS.RCCP_OVERLOADED' => ['{count} periodi in sovraccarico', '{count} overloaded buckets', '{count} überlastete Perioden', '{count} périodes en surcharge'],
            'MPS.RCCP_WITHIN_CAPACITY' => ['Capacità sufficiente', 'Within capacity', 'Kapazität ausreichend', 'Capacité suffisante'],
            'MPS.RCCP_OVERLOAD_LEGEND' => ['Sovraccarico (oltre 100%)', 'Overload (above 100%)', 'Überlastung (über 100%)', 'Surcharge (au-delà de 100%)'],

            'MPS.MSG_SAVED' => ['Orizzonte salvato', 'Horizon saved', 'Horizont gespeichert', 'Horizon enregistré'],
            'MPS.MSG_ITEM_SAVED' => ['Articolo salvato nel piano', 'Item saved in the plan', 'Artikel im Plan gespeichert', 'Article enregistré dans le plan'],
            'MPS.MSG_ITEM_REMOVED' => ['Articolo rimosso dal piano', 'Item removed from the plan', 'Artikel aus dem Plan entfernt', 'Article retiré du plan'],
            'MPS.MSG_IMPORTED' => ['Previsioni e ordini importati', 'Forecasts and orders imported', 'Prognosen und Aufträge importiert', 'Prévisions et commandes importées'],
            'MPS.MSG_IMPORTED_DETAIL' => ['{forecast} periodi con previsione, {orders} con ordini; {frozen} periodi congelati hanno aggiornato solo gli ordini.', '{forecast} buckets with a forecast, {orders} with orders; {frozen} frozen buckets only had their orders refreshed.', '{forecast} Perioden mit Prognose, {orders} mit Aufträgen; {frozen} eingefrorene Perioden haben nur die Aufträge aktualisiert.', '{forecast} périodes avec prévision, {orders} avec commandes ; {frozen} périodes gelées n\'ont mis à jour que les commandes.'],
            'MPS.MSG_RECALCULATED' => ['Piano ricalcolato', 'Plan recalculated', 'Plan neu berechnet', 'Plan recalculé'],
            'MPS.MSG_RECALCULATED_DETAIL' => ['{shortages} periodi con PAB negativo, {overloads} sovraccarichi di capacità.', '{shortages} buckets with negative PAB, {overloads} capacity overloads.', '{shortages} Perioden mit negativem PAB, {overloads} Kapazitätsüberlastungen.', '{shortages} périodes avec PAB négatif, {overloads} surcharges de capacité.'],
            'MPS.MSG_RELEASED' => ['Piano rilasciato all\'MRP', 'Plan released to MRP', 'Plan an die MRP freigegeben', 'Plan libéré vers le MRP'],
            'MPS.MSG_RELEASED_DETAIL' => ['{buckets} periodi congelati per {quantity} unità.', '{buckets} buckets frozen for {quantity} units.', '{buckets} Perioden mit {quantity} Einheiten eingefroren.', '{buckets} périodes gelées pour {quantity} unités.'],

            'MPS.ERR_FORBIDDEN' => ['Non hai i permessi necessari per questa operazione.', 'You do not have the permissions this operation needs.', 'Ihnen fehlen die für diesen Vorgang nötigen Berechtigungen.', 'Vous n\'avez pas les droits nécessaires pour cette opération.'],
            'MPS.ERR_REQUIRED' => ['Campo obbligatorio', 'Required field', 'Pflichtfeld', 'Champ obligatoire'],
            'MPS.ERR_QTY_POSITIVE' => ['Inserisci una quantità maggiore di zero', 'Enter a quantity greater than zero', 'Geben Sie eine Menge größer als null ein', 'Saisissez une quantité supérieure à zéro'],
            'MPS.ERR_LOAD_HORIZONS' => ['Impossibile caricare gli orizzonti', 'The horizons could not be loaded', 'Die Horizonte konnten nicht geladen werden', 'Impossible de charger les horizons'],
            'MPS.ERR_LOAD_MATRIX' => ['Impossibile caricare la matrice MPS', 'The MPS matrix could not be loaded', 'Die MPS-Matrix konnte nicht geladen werden', 'Impossible de charger la matrice MPS'],
            'MPS.ERR_SAVE_HORIZON' => ['Impossibile salvare l\'orizzonte', 'The horizon could not be saved', 'Der Horizont konnte nicht gespeichert werden', 'Impossible d\'enregistrer l\'horizon'],
            'MPS.ERR_SAVE_ITEM' => ['Impossibile salvare l\'articolo', 'The item could not be saved', 'Der Artikel konnte nicht gespeichert werden', 'Impossible d\'enregistrer l\'article'],
            'MPS.ERR_REMOVE_ITEM' => ['Impossibile rimuovere l\'articolo', 'The item could not be removed', 'Der Artikel konnte nicht entfernt werden', 'Impossible de retirer l\'article'],
            'MPS.ERR_IMPORT' => ['Importazione non riuscita', 'The import failed', 'Der Import ist fehlgeschlagen', 'L\'importation a échoué'],
            'MPS.ERR_RECALCULATE' => ['Ricalcolo non riuscito', 'The recalculation failed', 'Die Neuberechnung ist fehlgeschlagen', 'Le recalcul a échoué'],
            'MPS.ERR_VALIDATE' => ['Impossibile verificare il piano', 'The plan could not be validated', 'Der Plan konnte nicht geprüft werden', 'Impossible de valider le plan'],
            'MPS.ERR_RELEASE' => ['Rilascio non riuscito', 'The release failed', 'Die Freigabe ist fehlgeschlagen', 'La libération a échoué'],
            'MPS.ERR_SAVE_CELL' => ['Modifica non salvata', 'The change was not saved', 'Die Änderung wurde nicht gespeichert', 'La modification n\'a pas été enregistrée'],
        ];
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'de' => 2,
            'fr' => 3,
            default => 1,
        };

        return array_map(static fn (array $values): string => $values[$index], self::definitions());
    }
}
