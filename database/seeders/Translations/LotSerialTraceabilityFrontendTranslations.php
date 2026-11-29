<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings for Lot & Serial Number Traceability, Bidirectional Genealogy DAG,
 * Precautionary Block/Quarantine, Warranty Tracking, and Instant Recall Management (Mod 053, #156).
 *
 * Each entry is [it, en, de, fr].
 */
final class LotSerialTraceabilityFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.WMS_LOTS' => ['Lotti e Matricole', 'Lots & Serials', 'Chargen & Seriennummern', 'Lots & Numéros de série'],
            'NAV.WMS_TRACEABILITY' => ['Tracciabilità & Richiami', 'Traceability & Recalls', 'Rückverfolgbarkeit & Rückrufe', 'Traçabilité & Rappels'],
            'PAGE_TITLE.WMS_LOTS' => ['Registro Lotti, Matricole e Tracciabilità', 'Lot, Serial & Traceability Registry', 'Chargen-, Seriennummern- und Rückverfolgbarkeitsregister', 'Registre des Lots, Séries et Traçabilité'],

            'INVENTORY.TRACEABILITY.TITLE' => ['Tracciabilità Lotti e Matricole', 'Lot & Serial Number Traceability', 'Chargen- & Seriennummern-Rückverfolgbarkeit', 'Traçabilité des Lots et Numéros de Série'],
            'INVENTORY.TRACEABILITY.SUBTITLE' => ['Genealogia bidirezionale monte/valle, blocco precauzionale e gestione richiami', 'Bidirectional upstream/downstream genealogy, precautionary block and recall management', 'Bidirektionale Vorwärts-/Rückwärts-Genealogie, Vorsichtssperre und Rückrufmanagement', 'Généalogie bidirectionnelle amont/aval, blocage préventif et gestion des rappels'],
            'INVENTORY.TRACEABILITY.TAB_LOTS' => ['Registro Lotti', 'Lot Registry', 'Chargenregister', 'Registre des Lots'],
            'INVENTORY.TRACEABILITY.TAB_SERIALS' => ['Registro Matricole', 'Serial Registry', 'Seriennummernregister', 'Registre des Séries'],
            'INVENTORY.TRACEABILITY.TAB_GENEALOGY' => ['Esploratore Genealogia (DAG)', 'Genealogy Explorer (DAG)', 'Genealogie-Explorer (DAG)', 'Explorateur de Généalogie (DAG)'],
            'INVENTORY.TRACEABILITY.TAB_RECALL' => ['Gestione Richiami & Dossier', 'Recall Management & Dossier', 'Rückrufmanagement & Dossier', 'Gestion des Rappels & Dossier'],

            'INVENTORY.TRACEABILITY.STATUS_RELEASED' => ['Rilasciato', 'Released', 'Freigegeben', 'Libéré'],
            'INVENTORY.TRACEABILITY.STATUS_QUARANTINE' => ['In Quarantena', 'Quarantine', 'Quarantäne', 'En Quarantaine'],
            'INVENTORY.TRACEABILITY.STATUS_BLOCKED' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            'INVENTORY.TRACEABILITY.STATUS_EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],

            'INVENTORY.TRACEABILITY.SERIAL_IN_STOCK' => ['In Magazzino', 'In Stock', 'Auf Lager', 'En Stock'],
            'INVENTORY.TRACEABILITY.SERIAL_RESERVED' => ['Riservato', 'Reserved', 'Reserviert', 'Réservé'],
            'INVENTORY.TRACEABILITY.SERIAL_SHIPPED' => ['Spedito', 'Shipped', 'Versendet', 'Expédié'],
            'INVENTORY.TRACEABILITY.SERIAL_DELIVERED' => ['Consegnato', 'Delivered', 'Geliefert', 'Livré'],
            'INVENTORY.TRACEABILITY.SERIAL_RETURNED' => ['Reso / RMA', 'Returned / RMA', 'Retoure / RMA', 'Retourné / RMA'],
            'INVENTORY.TRACEABILITY.SERIAL_SCRAPPED' => ['Scartato', 'Scrapped', 'Verschrottet', 'Rebuté'],
            'INVENTORY.TRACEABILITY.SERIAL_IN_REPAIR' => ['In Riparazione', 'In Repair', 'In Reparatur', 'En Réparation'],

            'INVENTORY.TRACEABILITY.SEARCH_LOTS' => ['Cerca lotto, SKU, lotto fornitore o CoA...', 'Search lot, SKU, supplier lot or CoA...', 'Charge, SKU, Lieferantencharge oder CoA suchen...', 'Rechercher lot, SKU, lot fournisseur ou CoA...'],
            'INVENTORY.TRACEABILITY.SEARCH_SERIALS' => ['Cerca matricola, SKU o lotto...', 'Search serial, SKU or lot...', 'Seriennummer, SKU oder Charge suchen...', 'Rechercher numéro de série, SKU ou lot...'],
            'INVENTORY.TRACEABILITY.FILTER_COMPLIANCE' => ['Stato Conformità', 'Compliance Status', 'Compliance-Status', 'Statut de Conformité'],
            'INVENTORY.TRACEABILITY.FILTER_LIFECYCLE' => ['Stato Ciclo di Vita', 'Lifecycle Status', 'Lebenszyklusstatus', 'Statut du Cycle de Vie'],
            'INVENTORY.TRACEABILITY.FILTER_ALL' => ['Tutti', 'All', 'Alle', 'Tous'],
            'INVENTORY.TRACEABILITY.NEW_LOT' => ['Nuovo Lotto', 'New Lot', 'Neue Charge', 'Nouveau Lot'],
            'INVENTORY.TRACEABILITY.NEW_SERIAL' => ['Nuova Matricola', 'New Serial', 'Neue Seriennummer', 'Nouveau Numéro de Série'],

            'INVENTORY.TRACEABILITY.COL_LOT_NUMBER' => ['Numero Lotto', 'Lot Number', 'Chargennummer', 'Numéro de Lot'],
            'INVENTORY.TRACEABILITY.COL_SERIAL_NUMBER' => ['Numero di Serie', 'Serial Number', 'Seriennummer', 'Numéro de Série'],
            'INVENTORY.TRACEABILITY.COL_ITEM' => ['Articolo / SKU', 'Item / SKU', 'Artikel / SKU', 'Article / SKU'],
            'INVENTORY.TRACEABILITY.COL_SUPPLIER' => ['Fornitore / Lotto Fornitore', 'Supplier / Supplier Lot', 'Lieferant / Lieferantencharge', 'Fournisseur / Lot Fournisseur'],
            'INVENTORY.TRACEABILITY.COL_PRODUCTION_DATE' => ['Data Produzione', 'Production Date', 'Produktionsdatum', 'Date de Production'],
            'INVENTORY.TRACEABILITY.COL_EXPIRATION_DATE' => ['Data Scadenza', 'Expiration Date', 'Ablaufdatum', 'Date d’Expiration'],
            'INVENTORY.TRACEABILITY.COL_COA' => ['Certificato Analisi (CoA)', 'Certificate of Analysis (CoA)', 'Analysezertifikat (CoA)', 'Certificat d’Analyse (CoA)'],
            'INVENTORY.TRACEABILITY.COL_STOCK' => ['Giacenza / Disponibile', 'On Hand / Available', 'Bestand / Verfügbar', 'En Stock / Disponible'],
            'INVENTORY.TRACEABILITY.COL_COMPLIANCE' => ['Conformità', 'Compliance', 'Compliance', 'Conformité'],
            'INVENTORY.TRACEABILITY.COL_LOCATION' => ['Magazzino / Ubicazione', 'Warehouse / Location', 'Lager / Lagerplatz', 'Entrepôt / Emplacement'],
            'INVENTORY.TRACEABILITY.COL_CUSTOMER_DDT' => ['Cliente / DDT / Fattura', 'Customer / DDT / Invoice', 'Kunde / Lieferschein / Rechnung', 'Client / BL / Facture'],
            'INVENTORY.TRACEABILITY.COL_WARRANTY' => ['Garanzia', 'Warranty', 'Garantie', 'Garantie'],
            'INVENTORY.TRACEABILITY.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],

            'INVENTORY.TRACEABILITY.ACTION_INSPECT' => ['Dettagli', 'Inspect', 'Details', 'Détails'],
            'INVENTORY.TRACEABILITY.ACTION_GENEALOGY' => ['Genealogia', 'Genealogy', 'Genealogie', 'Généalogie'],
            'INVENTORY.TRACEABILITY.ACTION_BLOCK' => ['Blocco Precauzionale', 'Precautionary Block', 'Vorsichtssperre', 'Blocage Préventif'],
            'INVENTORY.TRACEABILITY.ACTION_RELEASE' => ['Rilascia', 'Release', 'Freigeben', 'Libérer'],
            'INVENTORY.TRACEABILITY.ACTION_RECALL' => ['Dossier Richiamo', 'Recall Dossier', 'Rückruf-Dossier', 'Dossier de Rappel'],
            'INVENTORY.TRACEABILITY.ACTION_UPLOAD_COA' => ['Carica CoA', 'Upload CoA', 'CoA hochladen', 'Téléverser CoA'],
            'INVENTORY.TRACEABILITY.ACTION_DOWNLOAD_COA' => ['Scarica CoA', 'Download CoA', 'CoA herunterladen', 'Télécharger CoA'],

            'INVENTORY.TRACEABILITY.BLOCK_MODAL_TITLE' => ['Blocco Precauzionale / Quarantena Globale', 'Global Precautionary Block / Quarantine', 'Globale Vorsichtssperre / Quarantäne', 'Blocage Préventif / Quarantaine Globale'],
            'INVENTORY.TRACEABILITY.BLOCK_MODAL_WARNING' => ['Il blocco impedirà immediatamente qualsiasi prelievo, trasferimento, consumo in produzione o spedizione DDT in tutti i magazzini.', 'Blocking immediately prevents picking, transfers, production consumption or DDT shipping across all warehouses.', 'Die Sperrung verhindert sofort jede Entnahme, Umlagerung, Produktionsverbrauch oder Lieferscheinversand.', 'Le blocage empêche immédiatement tout prélèvement, transfert, consommation en production ou expédition BL.'],
            'INVENTORY.TRACEABILITY.BLOCK_STATUS_LABEL' => ['Stato Target', 'Target Status', 'Zielstatus', 'Statut Cible'],
            'INVENTORY.TRACEABILITY.BLOCK_REASON_LABEL' => ['Motivazione Obbligatoria (Audit / Conformità)', 'Mandatory Reason (Audit / Compliance)', 'Pflichtbegründung (Audit / Compliance)', 'Motif Obligatoire (Audit / Conformité)'],
            'INVENTORY.TRACEABILITY.BLOCK_REASON_PLACEHOLDER' => ['Es. Deviazione qualità riscontrata su analisi laboratorio...', 'e.g. Quality deviation detected in lab inspection...', 'z. B. Qualitätsabweichung bei Laborprüfung festgestellt...', 'Ex. Écart qualité détecté lors du contrôle laboratoire...'],
            'INVENTORY.TRACEABILITY.BLOCK_CASCADE_LABEL' => ['Estendi blocco/quarantena ai lotti e matricole derivati a valle', 'Cascade block/quarantine to downstream derived lots and serials', 'Sperre/Quarantäne auf nachgelagerte abgeleitete Chargen & Seriennummern ausweiten', 'Étendre le blocage/quarantaine aux lots et séries dérivés en aval'],
            'INVENTORY.TRACEABILITY.BLOCK_CONFIRM_BTN' => ['Esegui Blocco Immediato', 'Execute Immediate Block', 'Sofortige Sperre ausführen', 'Exécuter le Blocage Immédiat'],

            'INVENTORY.TRACEABILITY.DAG_DIRECTION_BOTH' => ['Bidirezionale (Monte + Valle)', 'Bidirectional (Upstream + Downstream)', 'Bidirektional (Rückwärts + Vorwärts)', 'Bidirectionnel (Amont + Aval)'],
            'INVENTORY.TRACEABILITY.DAG_DIRECTION_BACKWARD' => ['A Monte (Origine Fornitore & Materie Prime)', 'Backward / Upstream (Raw Materials & Suppliers)', 'Rückwärts / Upstream (Rohstoffe & Lieferanten)', 'Amont (Matières Premières & Fournisseurs)'],
            'INVENTORY.TRACEABILITY.DAG_DIRECTION_FORWARD' => ['A Valle (Produzione, Magazzino, DDT & Clienti)', 'Forward / Downstream (Production, Stock & Customers)', 'Vorwärts / Downstream (Produktion, Bestand & Kunden)', 'Aval (Production, Stock, BL & Clients)'],
            'INVENTORY.TRACEABILITY.DAG_ROOT_TYPE' => ['Origine Analisi', 'Analysis Root', 'Analyse-Ursprung', 'Origine de l’Analyse'],
            'INVENTORY.TRACEABILITY.DAG_STAGE_UPSTREAM' => ['Fornitori, Ordini, DDT Ingresso & Materie Prime', 'Suppliers, POs, Receipts & Raw Lots', 'Lieferanten, Bestellungen & Rohstoffchargen', 'Fournisseurs, Commandes & Matières Premières'],
            'INVENTORY.TRACEABILITY.DAG_STAGE_ROOT' => ['Nodo Selezionato / Trasformazione', 'Selected Root / Transformation', 'Ausgewählter Knoten / Transformation', 'Nœud Sélectionné / Transformation'],
            'INVENTORY.TRACEABILITY.DAG_STAGE_DOWNSTREAM' => ['Lotti Derivati, Giacenze, DDT & Clienti', 'Derived Lots, Stock, DDTs & Customers', 'Abgeleitete Chargen, Bestand, Lieferscheine & Kunden', 'Lots Dérivés, Stock, BL & Clients'],
            'INVENTORY.TRACEABILITY.DAG_NO_EDGES' => ['Nessun collegamento genealogico registrato per questo nodo.', 'No genealogy links recorded for this node.', 'Keine Genealogie-Verknüpfungen für diesen Knoten vorhanden.', 'Aucun lien généalogique enregistré pour ce nœud.'],

            'INVENTORY.TRACEABILITY.RECALL_KPI_RECEIVED' => ['Totale Ricevuto / Prodotto', 'Total Received / Produced', 'Gesamt Erhalten / Produziert', 'Total Reçu / Produit'],
            'INVENTORY.TRACEABILITY.RECALL_KPI_CONSUMED' => ['Consumato in Produzione', 'Consumed in Production', 'In Produktion verbraucht', 'Consommé en Production'],
            'INVENTORY.TRACEABILITY.RECALL_KPI_SHIPPED' => ['Spedito ai Clienti', 'Shipped to Customers', 'An Kunden versendet', 'Expédié aux Clients'],
            'INVENTORY.TRACEABILITY.RECALL_KPI_REMAINING' => ['Giacenza Residua Magazzino', 'Remaining Warehouse Stock', 'Verbleibender Lagerbestand', 'Stock Restant en Entrepôt'],
            'INVENTORY.TRACEABILITY.RECALL_KPI_BLOCKED' => ['Quantità Bloccata / Quarantena', 'Quarantined / Blocked Qty', 'Gesperrte / Quarantäne-Menge', 'Quantité Bloquée / Quarantaine'],
            'INVENTORY.TRACEABILITY.RECALL_KPI_CUSTOMERS' => ['Clienti Impattati', 'Affected Customers', 'Betroffene Kunden', 'Clients Impactés'],
            'INVENTORY.TRACEABILITY.RECALL_EXPORT_PDF' => ['Esporta Dossier PDF', 'Export PDF Dossier', 'PDF-Dossier exportieren', 'Exporter Dossier PDF'],
            'INVENTORY.TRACEABILITY.RECALL_EXPORT_CSV' => ['Esporta Report CSV', 'Export CSV Report', 'CSV-Bericht exportieren', 'Exporter Rapport CSV'],
            'INVENTORY.TRACEABILITY.RECALL_TRIGGER_QUARANTINE' => ['Quarantena & Aggiorna Dossier', 'Quarantine & Refresh Dossier', 'Quarantäne & Dossier aktualisieren', 'Quarantaine & Actualiser Dossier'],
            'INVENTORY.TRACEABILITY.RECALL_CUSTOMERS_TITLE' => ['Clienti, DDT e Fatture Impattati', 'Affected Customers, Sales DDTs & Invoices', 'Betroffene Kunden, Lieferscheine & Rechnungen', 'Clients, BL et Factures Impactés'],
            'INVENTORY.TRACEABILITY.RECALL_STOCK_TITLE' => ['Giacenza Residua per Magazzino e Ubicazione', 'Remaining Stock by Warehouse & Location', 'Verbleibender Bestand nach Lager & Lagerplatz', 'Stock Restant par Entrepôt et Emplacement'],

            'INVENTORY.TRACEABILITY.WARRANTY_ACTIVE' => ['Garanzia Attiva', 'Warranty Active', 'Garantie Aktiv', 'Garantie Active'],
            'INVENTORY.TRACEABILITY.WARRANTY_EXPIRED' => ['Garanzia Scaduta', 'Warranty Expired', 'Garantie Abgelaufen', 'Garantie Expirée'],
            'INVENTORY.TRACEABILITY.WARRANTY_NONE' => ['Non Attivata', 'Not Activated', 'Nicht Aktiviert', 'Non Activée'],
            'INVENTORY.TRACEABILITY.WARRANTY_DAYS_LEFT' => ['giorni residui', 'days remaining', 'Tage verbleibend', 'jours restants'],
            'INVENTORY.TRACEABILITY.WARRANTY_EDIT' => ['Estendi / Aggiorna Garanzia', 'Extend / Update Warranty', 'Garantie verlängern / aktualisieren', 'Prolonger / Mettre à jour la Garantie'],
            'INVENTORY.TRACEABILITY.WARRANTY_LOOKUP_PLACEHOLDER' => ['Verifica rapida garanzia per matricola...', 'Quick warranty lookup by serial number...', 'Schnelle Garantieprüfung per Seriennummer...', 'Vérification rapide garantie par numéro de série...'],

            'INVENTORY.TRACEABILITY.GUARD_RESTRICTED_WARNING' => ['Attenzione: il lotto o la matricola selezionata è in stato di Quarantena, Blocco o Scaduto e non può essere movimentata o spedita.', 'Warning: the selected lot or serial is Quarantined, Blocked or Expired and cannot be picked, moved or shipped.', 'Warnung: Die ausgewählte Charge oder Seriennummer ist in Quarantäne, gesperrt oder abgelaufen.', 'Attention : le lot ou le numéro de série sélectionné est en quarantaine, bloqué ou expiré.'],
            'INVENTORY.TRACEABILITY.TRACKING_REQUIRED_INFO' => ['Articolo tracciato: inserire o scansionare il numero di lotto / matricola.', 'Tracked item: enter or scan a valid lot / serial number.', 'Verfolgter Artikel: Chargen- oder Seriennummer eingeben/scannen.', 'Article suivi : saisir ou scanner un numéro de lot / série valide.'],
            'INVENTORY.TRACEABILITY.DAG_METRIC_NODES' => ['Nodi Totali', 'Total Nodes', 'Knoten gesamt', 'Nœuds Totaux'],
            'INVENTORY.TRACEABILITY.DAG_METRIC_UPSTREAM' => ['Profondità Monte', 'Upstream Depth', 'Upstream-Tiefe', 'Profondeur Amont'],
            'INVENTORY.TRACEABILITY.DAG_METRIC_DOWNSTREAM' => ['Profondità Valle', 'Downstream Depth', 'Downstream-Tiefe', 'Profondeur Aval'],
            'INVENTORY.TRACEABILITY.COL_DDT' => ['DDT', 'DDT', 'Lieferschein', 'BL'],
            'INVENTORY.TRACEABILITY.COL_INVOICE' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'INVENTORY.TRACEABILITY.COL_QTY' => ['Quantità', 'Qty', 'Menge', 'Qté'],
            'INVENTORY.TRACEABILITY.COL_ON_HAND' => ['Giacenza', 'On Hand', 'Bestand', 'En Stock'],
            'INVENTORY.TRACEABILITY.COL_RESERVED' => ['Riservato', 'Reserved', 'Reserviert', 'Réservé'],
            'INVENTORY.TRACEABILITY.COL_AVAILABLE' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'INVENTORY.TRACEABILITY.WARRANTY_MONTHS' => ['Mesi', 'Months', 'Monate', 'Mois'],
            'INVENTORY.TRACEABILITY.WARRANTY_START' => ['Inizio', 'Start', 'Beginn', 'Début'],
            'INVENTORY.TRACEABILITY.WARRANTY_END' => ['Fine', 'End', 'Ende', 'Fin'],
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
            default => 1,
        };

        $result = [];
        foreach (self::definitions() as $key => $values) {
            $result[$key] = $values[$index];
        }

        return $result;
    }
}
