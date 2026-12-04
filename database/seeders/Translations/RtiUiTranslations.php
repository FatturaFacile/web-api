<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the returnable transport items module (Mod 234, issue 480) in it / en / de / fr: navigation (NAV.RTI*), page titles
 * (PAGE_TITLE.RTI*), interface texts (RTI.UI), enumeration labels (RTI.V) and the aging buckets of the portal (RTI.PORTAL.BUCKET_*). Each entry is
 * [it, en, de, fr]. Legal and technical acronyms (ADR, IBC, KLT, FIFO, CHEP, LPR, IFCO, RFID, EPC, QR) stay untranslated. Placeholders are written {name}.
 * The API texts (RTI.ERR, RTI.MSG, RTI.DOC, RTI.STATEMENT, RTI.NOTIFY, RTI.PORTAL) live in RtiTranslations.
 */
final class RtiUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::depositsAndEpal(),
            self::screens(),
            self::columns(),
            self::forms(),
            self::actions(),
            self::values(),
        );
    }

    /**
     * Deposits view, EPAL pallet categories and the deposit field of the container type (Mod 234 gap-fill).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function depositsAndEpal(): array
    {
        return [
            'NAV.RTI_DEPOSITS' => ['Cauzioni', 'Deposits', 'Pfand', 'Consignes'],
            'PAGE_TITLE.RTI_DEPOSITS' => ['Cauzioni dei contenitori', 'Container deposits', 'Behälterpfand', 'Consignes des contenants'],
            'RTI.UI.deposits_hint' => ['Cauzioni addebitate alla spedizione, rimborsate al rientro o trattenute in caso di smarrimento, con il regime IVA dell’azienda (art. 15 DPR 633/72 natura N1 in Italia, art. 18 LIVA in Svizzera).', 'Deposits charged at the shipment, refunded at the return or kept when the containers are lost, with the VAT regime of the company (art. 15 DPR 633/72 nature N1 in Italy, art. 18 LIVA in Switzerland).', 'Bei Versand berechnetes, bei Rückgabe erstattetes oder bei Verlust einbehaltenes Pfand, mit dem MwSt-Regime des Unternehmens (Art. 15 DPR 633/72 Natur N1 in Italien, Art. 18 MWSTG in der Schweiz).', 'Consignes facturées à l’expédition, remboursées au retour ou conservées en cas de perte, avec le régime de TVA de l’entreprise (art. 15 DPR 633/72 nature N1 en Italie, art. 18 LTVA en Suisse).'],
            'RTI.UI.deposit_balances' => ['Cauzioni in essere per cliente', 'Deposits held per customer', 'Gehaltenes Pfand pro Kunde', 'Consignes détenues par client'],
            'RTI.UI.deposit_ledger' => ['Registro delle cauzioni', 'Deposit ledger', 'Pfandjournal', 'Registre des consignes'],
            'RTI.UI.deposit_charged' => ['Addebitata', 'Charged', 'Berechnet', 'Facturée'],
            'RTI.UI.deposit_refunded' => ['Rimborsata', 'Refunded', 'Erstattet', 'Remboursée'],
            'RTI.UI.deposit_forfeited' => ['Trattenuta', 'Forfeited', 'Einbehalten', 'Conservée'],
            'RTI.UI.deposit_held' => ['In essere', 'Held', 'Gehalten', 'Détenue'],
            'RTI.UI.deposit_entry_type' => ['Tipo di movimento', 'Entry type', 'Buchungsart', 'Type d’écriture'],
            'RTI.UI.deposit_entry_number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'RTI.UI.deposit_date' => ['Data', 'Date', 'Datum', 'Date'],
            'RTI.UI.deposit_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'RTI.UI.deposit_vat' => ['IVA / natura', 'VAT / nature', 'MwSt / Natur', 'TVA / nature'],
            'RTI.UI.col_deposit_amount' => ['Cauzione per pezzo', 'Deposit per piece', 'Pfand pro Stück', 'Consigne par pièce'],
            'RTI.V.DEPOSIT_ENTRY.charge' => ['Addebito', 'Charge', 'Berechnung', 'Facturation'],
            'RTI.V.DEPOSIT_ENTRY.refund' => ['Rimborso', 'Refund', 'Erstattung', 'Remboursement'],
            'RTI.V.DEPOSIT_ENTRY.forfeit' => ['Trattenuta', 'Forfeit', 'Einbehalt', 'Conservation'],
            'RTI.V.CATEGORY.epal_eur1' => ['Pallet EPAL EUR 1', 'EPAL EUR 1 pallet', 'EPAL-Palette EUR 1', 'Palette EPAL EUR 1'],
            'RTI.V.CATEGORY.epal_eur2' => ['Pallet EPAL EUR 2', 'EPAL EUR 2 pallet', 'EPAL-Palette EUR 2', 'Palette EPAL EUR 2'],
            'RTI.V.CATEGORY.epal_eur3' => ['Pallet EPAL EUR 3', 'EPAL EUR 3 pallet', 'EPAL-Palette EUR 3', 'Palette EPAL EUR 3'],
            'RTI.V.CATEGORY.epal_eur6' => ['Pallet EPAL EUR 6', 'EPAL EUR 6 pallet', 'EPAL-Palette EUR 6', 'Palette EPAL EUR 6'],
            'RTI.V.CATEGORY.stillage' => ['Cavalletto in acciaio', 'Steel stillage', 'Stahlgestell', 'Support en acier'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.RTI' => ['Contenitori riutilizzabili', 'Returnable containers', 'Mehrwegbehälter', 'Contenants réutilisables'],
            'NAV.RTI_DASHBOARD' => ['Cruscotto', 'Dashboard', 'Übersicht', 'Tableau de bord'],
            'NAV.RTI_TYPES' => ['Tipi e franchigie', 'Types and free days', 'Typen und Freitage', 'Types et franchises'],
            'NAV.RTI_UNITS' => ['Registro unità', 'Unit registry', 'Einheitenregister', 'Registre des unités'],
            'NAV.RTI_CUSTODY' => ['Consegne e resi', 'Dispatch and returns', 'Versand und Rückgaben', 'Expéditions et retours'],
            'NAV.RTI_BALANCES' => ['Saldi e ritiri', 'Balances and pickups', 'Salden und Abholungen', 'Soldes et enlèvements'],
            'NAV.RTI_SANITATION' => ['Sanificazione e collaudi ADR', 'Sanitation and ADR inspections', 'Reinigung und ADR-Prüfungen', 'Désinfection et contrôles ADR'],
            'NAV.RTI_BILLING' => ['Sosta e riscatti', 'Demurrage and buyouts', 'Standgeld und Rückkäufe', 'Surestarie et rachats'],
            'PAGE_TITLE.RTI_DASHBOARD' => ['Contenitori riutilizzabili: cruscotto', 'Returnable containers: dashboard', 'Mehrwegbehälter: Übersicht', 'Contenants réutilisables : tableau de bord'],
            'PAGE_TITLE.RTI_TYPES' => ['Tipi di contenitore e regole di franchigia', 'Container types and free-days rules', 'Behältertypen und Freitage-Regeln', 'Types de contenants et règles de franchise'],
            'PAGE_TITLE.RTI_UNITS' => ['Registro delle unità con matricola', 'Registry of serialized units', 'Register der Einheiten mit Seriennummer', 'Registre des unités sérialisées'],
            'PAGE_TITLE.RTI_CUSTODY' => ['Consegne, resi e custodia', 'Dispatch, returns and custody', 'Versand, Rückgaben und Verwahrung', 'Expéditions, retours et garde'],
            'PAGE_TITLE.RTI_BALANCES' => ['Saldi per controparte e richieste di ritiro', 'Balances per counterparty and pickup requests', 'Salden je Gegenpartei und Abholaufträge', 'Soldes par contrepartie et demandes d’enlèvement'],
            'PAGE_TITLE.RTI_SANITATION' => ['Sanificazione e collaudi ADR', 'Sanitation and ADR inspections', 'Reinigung und ADR-Prüfungen', 'Désinfection et contrôles ADR'],
            'PAGE_TITLE.RTI_BILLING' => ['Fatturazione di sosta e riscatti', 'Demurrage and buyout billing', 'Abrechnung von Standgeld und Rückkäufen', 'Facturation de surestarie et de rachats'],
            'PAGE_TITLE.RTI_PORTAL' => ['Contenitori riutilizzabili presso di voi', 'Returnable containers at your premises', 'Mehrwegbehälter bei Ihnen', 'Contenants réutilisables chez vous'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'RTI.UI.dashboard_hint' => ['Unità per stato, merce fuori sede, giacenze oltre franchigia, sosta maturata e ritiri aperti.', 'Units by state, items out, stock beyond the free days, accrued demurrage and open pickups.', 'Einheiten nach Status, ausser Haus, Bestände über den Freitagen, aufgelaufenes Standgeld und offene Abholungen.', 'Unités par statut, articles dehors, stock au-delà de la franchise, surestarie accumulée et enlèvements ouverts.'],
            'RTI.UI.types_hint' => ['Catalogo dei contenitori, giorni di franchigia, tariffa di sosta, valore di riscatto e regole per cliente.', 'Container catalog, free days, demurrage rate, buyout value and per-customer rules.', 'Behälterkatalog, Freitage, Standgeldsatz, Rückkaufwert und Regeln je Kunde.', 'Catalogue des contenants, jours de franchise, tarif de surestarie, valeur de rachat et règles par client.'],
            'RTI.UI.units_hint' => ['Cerca per matricola, QR o RFID; storico completo di ogni cisterna, bobina o cavalletto.', 'Search by serial, QR or RFID; full history of every tank, reel or rack.', 'Suche nach Seriennummer, QR oder RFID; vollständige Historie jedes Tanks, jeder Spule und jedes Gestells.', 'Recherche par numéro de série, QR ou RFID ; historique complet de chaque cuve, bobine ou chevalet.'],
            'RTI.UI.custody_hint' => ['Registra spedizioni e resi con scansione o quantità; i blocchi di conformità compaiono subito.', 'Record dispatches and returns by scan or quantity; compliance blocks show at once.', 'Versand und Rückgaben per Scan oder Menge erfassen; Compliance-Sperren erscheinen sofort.', 'Enregistrez expéditions et retours par scan ou quantité ; les blocages de conformité apparaissent aussitôt.'],
            'RTI.UI.balances_hint' => ['Conto corrente contenitori di clienti e vettori, anzianità FIFO, estratti e richieste di ritiro dei vuoti.', 'Container current account of customers and carriers, FIFO aging, statements and empty pickup requests.', 'Behälterkonto von Kunden und Spediteuren, FIFO-Alterung, Auszüge und Abholaufträge für Leergut.', 'Compte courant des contenants des clients et transporteurs, ancienneté FIFO, relevés et demandes d’enlèvement des vides.'],
            'RTI.UI.sanitation_hint' => ['Unità in attesa di lavaggio, decontaminazione allergeni o collaudo ADR periodico.', 'Units waiting for a wash, allergen decontamination or periodic ADR inspection.', 'Einheiten, die auf Wäsche, Allergen-Dekontamination oder die wiederkehrende ADR-Prüfung warten.', 'Unités en attente de lavage, de décontamination des allergènes ou du contrôle ADR périodique.'],
            'RTI.UI.billing_hint' => ['Anteprima del calcolo mensile giorno per giorno, bozze, approvazione, fattura e riscatto dei contenitori persi.', 'Day-by-day preview of the monthly run, drafts, approval, invoice and buyout of lost containers.', 'Tagesgenaue Vorschau des Monatslaufs, Entwürfe, Genehmigung, Rechnung und Rückkauf verlorener Behälter.', 'Aperçu jour par jour du calcul mensuel, brouillons, approbation, facture et rachat des contenants perdus.'],
            'RTI.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'RTI.UI.save_error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'RTI.UI.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'RTI.UI.generated' => ['Unità generate.', 'Units generated.', 'Einheiten erzeugt.', 'Unités générées.'],
            'RTI.UI.statement_sent' => ['Estratto inviato.', 'Statement sent.', 'Auszug gesendet.', 'Relevé envoyé.'],
            'RTI.UI.drafts_generated' => ['Fatturazioni in bozza generate.', 'Draft billings generated.', 'Abrechnungsentwürfe erzeugt.', 'Facturations en brouillon générées.'],
            'RTI.UI.buyout_prepared' => ['Riscatto registrato: fatturazione in bozza.', 'Buyout recorded: billing prepared as a draft.', 'Rückkauf erfasst: Abrechnung im Entwurf erstellt.', 'Rachat enregistré : facturation préparée en brouillon.'],
            'RTI.UI.done_count' => ['{count} movimenti registrati.', '{count} movements recorded.', '{count} Bewegungen erfasst.', '{count} mouvements enregistrés.'],
            'RTI.UI.no_open_cycle' => ['Nessun ciclo aperto per questa unità.', 'There is no open cycle for this unit.', 'Für diese Einheit gibt es keinen offenen Zyklus.', 'Aucun cycle ouvert pour cette unité.'],
            'RTI.UI.section_units' => ['Unità con matricola', 'Serialized units', 'Einheiten mit Seriennummer', 'Unités sérialisées'],
            'RTI.UI.section_custody' => ['Custodia presso terzi e sosta', 'Custody at third parties and demurrage', 'Verwahrung bei Dritten und Standgeld', 'Garde chez des tiers et surestarie'],
            'RTI.UI.section_top_holders' => ['Maggiori detentori', 'Largest holders', 'Grösste Halter', 'Principaux détenteurs'],
            'RTI.UI.kpi_available_clean' => ['Pulite e disponibili', 'Clean and available', 'Sauber und verfügbar', 'Propres et disponibles'],
            'RTI.UI.kpi_at_customers' => ['Presso clienti e fornitori', 'At customers and suppliers', 'Bei Kunden und Lieferanten', 'Chez clients et fournisseurs'],
            'RTI.UI.kpi_pending_sanitation' => ['In attesa di sanificazione', 'Waiting for sanitation', 'Warten auf Reinigung', 'En attente de désinfection'],
            'RTI.UI.kpi_adr_quarantine' => ['ADR scaduto o in quarantena', 'ADR expired or quarantined', 'ADR abgelaufen oder in Quarantäne', 'ADR expiré ou en quarantaine'],
            'RTI.UI.kpi_inspection_due' => ['{count} collaudi in scadenza entro 30 giorni', '{count} inspections due within 30 days', '{count} Prüfungen fällig innerhalb von 30 Tagen', '{count} contrôles à échéance sous 30 jours'],
            'RTI.UI.kpi_pool_out' => ['Pool presso terzi (quantità)', 'Pool items out (quantity)', 'Pool-Bestand bei Dritten (Menge)', 'Pool chez des tiers (quantité)'],
            'RTI.UI.kpi_counterparties' => ['{count} controparti', '{count} counterparties', '{count} Gegenparteien', '{count} contreparties'],
            'RTI.UI.kpi_overdue' => ['Oltre franchigia (quantità)', 'Beyond free days (quantity)', 'Über den Freitagen (Menge)', 'Au-delà de la franchise (quantité)'],
            'RTI.UI.kpi_overdue_units' => ['{count} unità con matricola oltre franchigia', '{count} serialized units beyond the free days', '{count} Einheiten mit Seriennummer über den Freitagen', '{count} unités sérialisées au-delà de la franchise'],
            'RTI.UI.kpi_accrued' => ['Sosta maturata non fatturata', 'Accrued unbilled demurrage', 'Aufgelaufenes, nicht berechnetes Standgeld', 'Surestarie accumulée non facturée'],
            'RTI.UI.kpi_drafts' => ['{draft} bozze, {approved} approvate', '{draft} drafts, {approved} approved', '{draft} Entwürfe, {approved} genehmigt', '{draft} brouillons, {approved} approuvées'],
            'RTI.UI.kpi_pickups' => ['Ritiri vuoti in attesa', 'Empty pickups waiting', 'Wartende Leergut-Abholungen', 'Enlèvements de vides en attente'],
            'RTI.UI.kpi_pickups_scheduled' => ['{count} già sul giro', '{count} already on a route', '{count} bereits auf Tour', '{count} déjà sur une tournée'],
            'RTI.UI.open_queue' => ['Apri la coda', 'Open the queue', 'Warteschlange öffnen', 'Ouvrir la file'],
            'RTI.UI.resolver_title' => ['Quale regola vince?', 'Which rule wins?', 'Welche Regel gilt?', 'Quelle règle l’emporte ?'],
            'RTI.UI.resolver_hint' => ['Ordine: cliente e tipo, cliente, fascia e tipo, fascia, valori del tipo.', 'Order: customer and type, customer, tier and type, tier, defaults of the type.', 'Reihenfolge: Kunde und Typ, Kunde, Stufe und Typ, Stufe, Vorgaben des Typs.', 'Ordre : client et type, client, palier et type, palier, valeurs du type.'],
            'RTI.UI.resolved_text' => ['{free} giorni di franchigia + {grace} di tolleranza, poi {rate} {currency} al giorno.', '{free} free days + {grace} grace days, then {rate} {currency} per day.', '{free} Freitage + {grace} Karenztage, danach {rate} {currency} pro Tag.', '{free} jours de franchise + {grace} de grâce, puis {rate} {currency} par jour.'],
            'RTI.UI.resolved_buyout' => ['Riscatto dopo {days} giorni a {price} {currency}.', 'Buyout after {days} days at {price} {currency}.', 'Rückkauf nach {days} Tagen zu {price} {currency}.', 'Rachat après {days} jours à {price} {currency}.'],
            'RTI.UI.timeline_title' => ['Storico di {serial}', 'History of {serial}', 'Historie von {serial}', 'Historique de {serial}'],
            'RTI.UI.history' => ['Storico', 'History', 'Historie', 'Historique'],
            'RTI.UI.demurrage_state' => ['Stato della sosta', 'Demurrage status', 'Standgeld-Status', 'État de la surestarie'],
            'RTI.UI.demurrage_text' => ['Fuori dal {since}: {held} giorni, {free} di franchigia.', 'Out since {since}: {held} days, {free} free.', 'Ausser Haus seit {since}: {held} Tage, {free} frei.', 'Dehors depuis le {since} : {held} jours, {free} de franchise.'],
            'RTI.UI.days_left' => ['{count} giorni di franchigia residui', '{count} free days left', '{count} Freitage übrig', '{count} jours de franchise restants'],
            'RTI.UI.days_overdue' => ['{count} giorni oltre franchigia', '{count} days beyond the free period', '{count} Tage über den Freitagen', '{count} jours au-delà de la franchise'],
            'RTI.UI.unbilled_allocations' => ['{count} rese ancora da fatturare', '{count} returns not billed yet', '{count} Rückgaben noch nicht berechnet', '{count} retours pas encore facturés'],
            'RTI.UI.last_load' => ['Ultimo carico (pericolo / allergeni)', 'Last load (hazard / allergens)', 'Letzte Ladung (Gefahr / Allergene)', 'Dernière charge (danger / allergènes)'],
            'RTI.UI.certificate' => ['Certificato', 'Certificate', 'Zertifikat', 'Certificat'],
            'RTI.UI.statement_title' => ['Estratto di {name}', 'Statement of {name}', 'Auszug von {name}', 'Relevé de {name}'],
            'RTI.UI.statement_detail' => ['Dettaglio dal più vecchio (FIFO)', 'Detail, oldest first (FIFO)', 'Detail, älteste zuerst (FIFO)', 'Détail, le plus ancien d’abord (FIFO)'],
            'RTI.UI.aging' => ['Anzianità della giacenza', 'Aging of the stock', 'Altersstruktur des Bestands', 'Ancienneté du stock'],
            'RTI.UI.compliance_block' => ['Blocco di conformità:', 'Compliance block:', 'Compliance-Sperre:', 'Blocage de conformité :'],
            'RTI.UI.blocked_units' => ['{count} unità non possono essere spedite.', '{count} units cannot be dispatched.', '{count} Einheiten können nicht versendet werden.', '{count} unités ne peuvent pas être expédiées.'],
            'RTI.UI.scan_hint' => ['Scansiona matricola, QR o RFID e premi Invio', 'Scan serial, QR or RFID and press Enter', 'Seriennummer, QR oder RFID scannen und Enter drücken', 'Scannez le numéro de série, le QR ou le RFID puis Entrée'],
            'RTI.UI.run_title' => ['Calcolo del periodo', 'Run of the period', 'Lauf des Zeitraums', 'Calcul de la période'],
            'RTI.UI.billings_title' => ['Fatturazioni', 'Billings', 'Abrechnungen', 'Facturations'],
            'RTI.UI.preview_empty' => ['Nulla da fatturare nel periodo.', 'Nothing to bill in the period.', 'Im Zeitraum ist nichts abzurechnen.', 'Rien à facturer sur la période.'],
            'RTI.UI.buyout_hint' => ['Dichiara persi i contenitori: la custodia si chiude, la sosta fino a oggi resta addebitabile e si prepara la bozza di riscatto.', 'Declares the containers lost: custody closes, the demurrage up to today stays billable and the buyout draft is prepared.', 'Erklärt die Behälter für verloren: die Verwahrung endet, das Standgeld bis heute bleibt abrechenbar und der Rückkaufentwurf wird erstellt.', 'Déclare les contenants perdus : la garde se clôture, la surestarie jusqu’à aujourd’hui reste facturable et le brouillon de rachat est préparé.'],
            'RTI.UI.codes_lost' => ['Matricole perse (una per riga)', 'Lost serial numbers (one per line)', 'Verlorene Seriennummern (eine je Zeile)', 'Numéros de série perdus (un par ligne)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'RTI.UI.col_code' => ['Codice', 'Code', 'Code', 'Code'],
            'RTI.UI.col_name' => ['Nome', 'Name', 'Name', 'Nom'],
            'RTI.UI.col_category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'RTI.UI.col_tracking' => ['Tracciamento', 'Tracking', 'Führung', 'Suivi'],
            'RTI.UI.col_free_days' => ['Giorni di franchigia', 'Free days', 'Freitage', 'Jours de franchise'],
            'RTI.UI.col_grace_days' => ['Tolleranza (gg)', 'Grace (days)', 'Karenz (Tage)', 'Grâce (jours)'],
            'RTI.UI.col_daily_rate' => ['Tariffa giornaliera', 'Daily rate', 'Tagessatz', 'Tarif journalier'],
            'RTI.UI.col_replacement_value' => ['Valore di riscatto', 'Buyout value', 'Rückkaufwert', 'Valeur de rachat'],
            'RTI.UI.col_replacement_price' => ['Prezzo di riscatto', 'Buyout price', 'Rückkaufpreis', 'Prix de rachat'],
            'RTI.UI.col_buyout_days' => ['Riscatto dopo (gg)', 'Buyout after (days)', 'Rückkauf nach (Tagen)', 'Rachat après (jours)'],
            'RTI.UI.col_sanitation' => ['Sanificazione / collaudo', 'Sanitation / inspection', 'Reinigung / Prüfung', 'Désinfection / contrôle'],
            'RTI.UI.col_units' => ['Unità', 'Units', 'Einheiten', 'Unités'],
            'RTI.UI.col_validity' => ['Validità', 'Validity', 'Gültigkeit', 'Validité'],
            'RTI.UI.col_type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'RTI.UI.col_serial' => ['Matricola', 'Serial', 'Seriennummer', 'N° de série'],
            'RTI.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'RTI.UI.col_holder' => ['Detentore', 'Holder', 'Halter', 'Détenteur'],
            'RTI.UI.col_cycles' => ['Usi (dal lavaggio / totali)', 'Uses (since wash / total)', 'Nutzungen (seit Wäsche / gesamt)', 'Utilisations (depuis lavage / total)'],
            'RTI.UI.col_adr_expiry' => ['Scadenza collaudo ADR', 'ADR inspection due', 'ADR-Prüfung fällig', 'Échéance du contrôle ADR'],
            'RTI.UI.col_last_sanitized' => ['Ultima sanificazione', 'Last sanitized', 'Zuletzt gereinigt', 'Dernière désinfection'],
            'RTI.UI.col_number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'RTI.UI.col_movement_type' => ['Tipo di movimento', 'Movement type', 'Bewegungsart', 'Type de mouvement'],
            'RTI.UI.col_counterparty' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'RTI.UI.col_counterparty_type' => ['Tipo di controparte', 'Counterparty type', 'Art der Gegenpartei', 'Type de contrepartie'],
            'RTI.UI.col_quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'RTI.UI.col_open_quantity' => ['Ancora aperta', 'Still open', 'Noch offen', 'Encore ouverte'],
            'RTI.UI.col_free_until' => ['Franchigia fino al', 'Free until', 'Frei bis', 'Franchise jusqu’au'],
            'RTI.UI.col_overdue_quantity' => ['Oltre franchigia', 'Beyond free days', 'Über den Freitagen', 'Au-delà de la franchise'],
            'RTI.UI.col_accrued' => ['Sosta maturata', 'Accrued demurrage', 'Aufgelaufenes Standgeld', 'Surestarie accumulée'],
            'RTI.UI.col_serialized' => ['Con matricola', 'Serialized', 'Mit Seriennummer', 'Sérialisés'],
            'RTI.UI.col_last_statement' => ['Ultimo estratto', 'Last statement', 'Letzter Auszug', 'Dernier relevé'],
            'RTI.UI.col_since' => ['Dal', 'Since', 'Seit', 'Depuis'],
            'RTI.UI.col_days_left' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'RTI.UI.col_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'RTI.UI.col_kind' => ['Origine', 'Origin', 'Herkunft', 'Origine'],
            'RTI.UI.col_days_held' => ['Giorni fuori', 'Days out', 'Tage ausser Haus', 'Jours dehors'],
            'RTI.UI.col_free_deducted' => ['Franchigia detratta', 'Free days deducted', 'Freitage abgezogen', 'Franchise déduite'],
            'RTI.UI.col_billable_days' => ['Giorni addebitati', 'Billable days', 'Abrechenbare Tage', 'Jours facturés'],
            'RTI.UI.col_total' => ['Totale', 'Total', 'Total', 'Total'],
            'RTI.UI.col_billing_type' => ['Tipo di fatturazione', 'Billing type', 'Abrechnungsart', 'Type de facturation'],
            'RTI.UI.col_period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'RTI.UI.col_invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'RTI.UI.pickup_items' => ['Contenitori da ritirare', 'Containers to collect', 'Abzuholende Behälter', 'Contenants à enlever'],
            'RTI.UI.requested_date' => ['Data richiesta', 'Requested date', 'Gewünschtes Datum', 'Date demandée'],
            'RTI.UI.requested_via' => ['Richiesto da', 'Requested via', 'Angefordert über', 'Demandé via'],
            'RTI.UI.route' => ['Giro', 'Route', 'Tour', 'Tournée'],
            'RTI.UI.all_counterparties' => ['Tutte (fascia di default)', 'All (default tier)', 'Alle (Standardstufe)', 'Toutes (palier par défaut)'],
            'RTI.UI.all_types' => ['Tutti i tipi', 'All types', 'Alle Typen', 'Tous les types'],
            'RTI.UI.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'RTI.UI.on_return' => ['Dopo ogni reso', 'After each return', 'Nach jeder Rückgabe', 'Après chaque retour'],
            'RTI.UI.months' => ['mesi', 'months', 'Monate', 'mois'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function forms(): array
    {
        return [
            'RTI.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'RTI.UI.search_codes' => ['Matricola, QR o RFID', 'Serial, QR or RFID', 'Seriennummer, QR oder RFID', 'N° de série, QR ou RFID'],
            'RTI.UI.search_number' => ['Cerca per numero', 'Search by number', 'Nach Nummer suchen', 'Rechercher par numéro'],
            'RTI.UI.filter_adr_expired' => ['Collaudo ADR scaduto', 'ADR inspection expired', 'ADR-Prüfung abgelaufen', 'Contrôle ADR expiré'],
            'RTI.UI.filter_sanitation_due' => ['Sanificazione dovuta', 'Sanitation due', 'Reinigung fällig', 'Désinfection due'],
            'RTI.UI.open_only' => ['Solo aperti', 'Open only', 'Nur offene', 'Ouverts uniquement'],
            'RTI.UI.overdue_only' => ['Solo oltre franchigia', 'Only beyond free days', 'Nur über den Freitagen', 'Uniquement au-delà de la franchise'],
            'RTI.UI.new_type' => ['Nuovo tipo', 'New type', 'Neuer Typ', 'Nouveau type'],
            'RTI.UI.edit_type' => ['Modifica tipo', 'Edit type', 'Typ bearbeiten', 'Modifier le type'],
            'RTI.UI.new_rule' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'RTI.UI.edit_rule' => ['Modifica regola', 'Edit rule', 'Regel bearbeiten', 'Modifier la règle'],
            'RTI.UI.new_unit' => ['Nuova unità', 'New unit', 'Neue Einheit', 'Nouvelle unité'],
            'RTI.UI.edit_unit' => ['Modifica unità', 'Edit unit', 'Einheit bearbeiten', 'Modifier l’unité'],
            'RTI.UI.new_pickup' => ['Nuova richiesta di ritiro', 'New pickup request', 'Neuer Abholauftrag', 'Nouvelle demande d’enlèvement'],
            'RTI.UI.generate_batch' => ['Genera lotto di matricole', 'Generate a batch of serials', 'Stapel von Seriennummern erzeugen', 'Générer un lot de numéros de série'],
            'RTI.UI.tab_types' => ['Tipi di contenitore', 'Container types', 'Behältertypen', 'Types de contenants'],
            'RTI.UI.tab_rules' => ['Regole di franchigia', 'Free-days rules', 'Freitage-Regeln', 'Règles de franchise'],
            'RTI.UI.tab_console' => ['Console', 'Console', 'Konsole', 'Console'],
            'RTI.UI.tab_ledger' => ['Registro movimenti', 'Movement ledger', 'Bewegungsregister', 'Registre des mouvements'],
            'RTI.UI.tab_balances' => ['Saldi', 'Balances', 'Salden', 'Soldes'],
            'RTI.UI.tab_pickups' => ['Richieste di ritiro', 'Pickup requests', 'Abholaufträge', 'Demandes d’enlèvement'],
            'RTI.UI.mode_dispatch' => ['Spedizione', 'Dispatch', 'Versand', 'Expédition'],
            'RTI.UI.mode_return' => ['Reso', 'Return', 'Rückgabe', 'Retour'],
            'RTI.UI.mode_transfer' => ['Trasferimento', 'Transfer', 'Umlagerung', 'Transfert'],
            'RTI.UI.mode_lost' => ['Perso', 'Lost', 'Verloren', 'Perdu'],
            'RTI.UI.mode_adjust' => ['Rettifica pool', 'Pool adjustment', 'Pool-Korrektur', 'Ajustement du pool'],
            'RTI.UI.submit_dispatch' => ['Registra spedizione', 'Record dispatch', 'Versand erfassen', 'Enregistrer l’expédition'],
            'RTI.UI.submit_return' => ['Registra reso', 'Record return', 'Rückgabe erfassen', 'Enregistrer le retour'],
            'RTI.UI.submit_transfer' => ['Registra trasferimento', 'Record transfer', 'Umlagerung erfassen', 'Enregistrer le transfert'],
            'RTI.UI.submit_lost' => ['Dichiara persi e prepara riscatto', 'Declare lost and prepare buyout', 'Als verloren erklären und Rückkauf vorbereiten', 'Déclarer perdus et préparer le rachat'],
            'RTI.UI.submit_adjust' => ['Registra rettifica', 'Record adjustment', 'Korrektur erfassen', 'Enregistrer l’ajustement'],
            'RTI.UI.serialized_units' => ['Unità con matricola', 'Serialized units', 'Einheiten mit Seriennummer', 'Unités sérialisées'],
            'RTI.UI.pool_items' => ['Pool a quantità', 'Pool items by quantity', 'Pool-Artikel nach Menge', 'Articles pool par quantité'],
            'RTI.UI.add_pool_line' => ['Aggiungi riga pool', 'Add pool line', 'Pool-Zeile hinzufügen', 'Ajouter une ligne pool'],
            'RTI.UI.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'RTI.UI.warehouse_origin' => ['Magazzino di partenza', 'Warehouse of origin', 'Ausgangslager', 'Entrepôt d’origine'],
            'RTI.UI.warehouse_receiving' => ['Magazzino di ricevimento', 'Receiving warehouse', 'Empfangslager', 'Entrepôt de réception'],
            'RTI.UI.warehouse_target' => ['Magazzino di destinazione', 'Target warehouse', 'Ziellager', 'Entrepôt de destination'],
            'RTI.UI.date' => ['Data', 'Date', 'Datum', 'Date'],
            'RTI.UI.hazard_class' => ['Classe di pericolo del carico', 'Hazard class of the load', 'Gefahrenklasse der Ladung', 'Classe de danger de la charge'],
            'RTI.UI.allergens' => ['Allergeni del prodotto (separati da virgola)', 'Allergens of the product (comma separated)', 'Allergene des Produkts (kommagetrennt)', 'Allergènes du produit (séparés par des virgules)'],
            'RTI.UI.food_contact' => ['Contatto alimentare', 'Food contact', 'Lebensmittelkontakt', 'Contact alimentaire'],
            'RTI.UI.quarantine_returned' => ['Metti in quarantena le unità rese', 'Quarantine the returned units', 'Zurückgegebene Einheiten in Quarantäne', 'Mettre les unités retournées en quarantaine'],
            'RTI.UI.delta' => ['Variazione (+ trovati / − tolti)', 'Delta (+ found / − removed)', 'Differenz (+ gefunden / − entfernt)', 'Écart (+ trouvés / − retirés)'],
            'RTI.UI.waive_demurrage' => ['Abbuona la sosta delle quantità tolte', 'Waive the demurrage of the removed quantity', 'Standgeld der entfernten Menge erlassen', 'Abandonner la surestarie des quantités retirées'],
            'RTI.UI.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'RTI.UI.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'RTI.UI.optional_serialized' => ['facoltativa per le unità con matricola', 'optional for serialized units', 'optional bei Einheiten mit Seriennummer', 'facultative pour les unités sérialisées'],
            'RTI.UI.optional_default_tier' => ['vuoto = fascia di default', 'empty = default tier', 'leer = Standardstufe', 'vide = palier par défaut'],
            'RTI.UI.optional_any_type' => ['vuoto = tutti i tipi', 'empty = any type', 'leer = alle Typen', 'vide = tous les types'],
            'RTI.UI.pool_provider' => ['Fornitore del pool', 'Pool provider', 'Pool-Anbieter', 'Fournisseur du pool'],
            'RTI.UI.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'RTI.UI.tare_weight_kg' => ['Tara (kg)', 'Tare weight (kg)', 'Taragewicht (kg)', 'Tare (kg)'],
            'RTI.UI.capacity_liters' => ['Capacità (litri)', 'Capacity (liters)', 'Fassungsvermögen (Liter)', 'Capacité (litres)'],
            'RTI.UI.dimensions_cm' => ['Dimensioni (cm)', 'Dimensions (cm)', 'Abmessungen (cm)', 'Dimensions (cm)'],
            'RTI.UI.billing_cycle' => ['Ciclo di fatturazione', 'Billing cycle', 'Abrechnungszyklus', 'Cycle de facturation'],
            'RTI.UI.max_uses' => ['Usi prima della sanificazione', 'Uses before sanitation', 'Nutzungen bis zur Reinigung', 'Utilisations avant désinfection'],
            'RTI.UI.inspection_interval' => ['Intervallo collaudo (mesi)', 'Inspection interval (months)', 'Prüfintervall (Monate)', 'Intervalle de contrôle (mois)'],
            'RTI.UI.requires_sanitation' => ['Sanificazione obbligatoria dopo ogni reso', 'Sanitation required after every return', 'Reinigung nach jeder Rückgabe verpflichtend', 'Désinfection obligatoire après chaque retour'],
            'RTI.UI.requires_inspection' => ['Collaudo periodico obbligatorio (ADR)', 'Periodic inspection required (ADR)', 'Wiederkehrende Prüfung verpflichtend (ADR)', 'Contrôle périodique obligatoire (ADR)'],
            'RTI.UI.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'RTI.UI.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'RTI.UI.valid_from' => ['Valida dal', 'Valid from', 'Gültig ab', 'Valable à partir du'],
            'RTI.UI.valid_to' => ['Valida fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'RTI.UI.last_inspection' => ['Ultimo collaudo', 'Last inspection', 'Letzte Prüfung', 'Dernier contrôle'],
            'RTI.UI.next_inspection' => ['Prossimo collaudo', 'Next inspection', 'Nächste Prüfung', 'Prochain contrôle'],
            'RTI.UI.prefix' => ['Prefisso', 'Prefix', 'Präfix', 'Préfixe'],
            'RTI.UI.start_at' => ['Parti da', 'Start at', 'Beginnen bei', 'Commencer à'],
            'RTI.UI.count' => ['Quantità di unità', 'Number of units', 'Anzahl Einheiten', 'Nombre d’unités'],
            'RTI.UI.padding' => ['Cifre del numero', 'Number digits', 'Stellen der Nummer', 'Chiffres du numéro'],
            'RTI.UI.period_start' => ['Dal', 'From', 'Von', 'Du'],
            'RTI.UI.period_end' => ['Al', 'To', 'Bis', 'Au'],
            'RTI.UI.time_window' => ['Fascia oraria', 'Time window', 'Zeitfenster', 'Plage horaire'],
            'RTI.UI.scheduled_for' => ['Pianificato per', 'Scheduled for', 'Eingeplant für', 'Planifié pour'],
            'RTI.UI.cycle_type' => ['Tipo di ciclo', 'Cycle type', 'Zyklusart', 'Type de cycle'],
            'RTI.UI.performed_by' => ['Eseguito da (operatore o lavaggio certificato)', 'Performed by (operator or certified wash station)', 'Durchgeführt von (Bediener oder zertifizierte Waschanlage)', 'Réalisé par (opérateur ou station de lavage certifiée)'],
            'RTI.UI.previous_residue' => ['Residuo del carico precedente', 'Residue of the previous load', 'Rückstand der vorherigen Ladung', 'Résidu de la charge précédente'],
            'RTI.UI.start_now' => ['Avvia subito il ciclo', 'Start the cycle now', 'Zyklus sofort starten', 'Démarrer le cycle maintenant'],
            'RTI.UI.completed_at' => ['Completato il', 'Completed on', 'Abgeschlossen am', 'Terminé le'],
            'RTI.UI.tax_rate' => ['Aliquota IVA', 'VAT rate', 'MWST-Satz', 'Taux de TVA'],
            'RTI.UI.total' => ['Totale', 'Total', 'Total', 'Total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'RTI.UI.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'RTI.UI.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'RTI.UI.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'RTI.UI.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'RTI.UI.reset' => ['Azzera', 'Clear', 'Zurücksetzen', 'Réinitialiser'],
            'RTI.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'RTI.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'RTI.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'RTI.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'RTI.UI.confirm_delete' => ['Eliminare definitivamente?', 'Delete for good?', 'Endgültig löschen?', 'Supprimer définitivement ?'],
            'RTI.UI.confirm_cancel' => ['Annullare?', 'Cancel it?', 'Stornieren?', 'Annuler ?'],
            'RTI.UI.generate' => ['Genera', 'Generate', 'Erzeugen', 'Générer'],
            'RTI.UI.resolve' => ['Verifica', 'Check', 'Prüfen', 'Vérifier'],
            'RTI.UI.timeline' => ['Storico', 'Timeline', 'Verlauf', 'Historique'],
            'RTI.UI.statement' => ['Estratto', 'Statement', 'Auszug', 'Relevé'],
            'RTI.UI.send_statement' => ['Invia estratto per e-mail', 'E-mail the statement', 'Auszug per E-Mail senden', 'Envoyer le relevé par e-mail'],
            'RTI.UI.download_pdf' => ['Scarica PDF', 'Download PDF', 'PDF herunterladen', 'Télécharger le PDF'],
            'RTI.UI.request_pickup' => ['Richiedi ritiro vuoti', 'Request empty pickup', 'Leergut-Abholung anfordern', 'Demander l’enlèvement des vides'],
            'RTI.UI.schedule' => ['Pianifica sul giro', 'Schedule on a route', 'Auf Tour einplanen', 'Planifier sur une tournée'],
            'RTI.UI.complete' => ['Completa', 'Complete', 'Abschliessen', 'Terminer'],
            'RTI.UI.open_cycle' => ['Apri ciclo', 'Open cycle', 'Zyklus eröffnen', 'Ouvrir un cycle'],
            'RTI.UI.start_cycle' => ['Avvia ciclo', 'Start cycle', 'Zyklus starten', 'Démarrer le cycle'],
            'RTI.UI.complete_cycle' => ['Chiudi ciclo', 'Complete cycle', 'Zyklus abschliessen', 'Clôturer le cycle'],
            'RTI.UI.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'RTI.UI.generate_drafts' => ['Genera bozze', 'Generate drafts', 'Entwürfe erzeugen', 'Générer les brouillons'],
            'RTI.UI.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'RTI.UI.to_invoice' => ['Crea fattura', 'Create invoice', 'Rechnung erstellen', 'Créer la facture'],
            'RTI.UI.lines' => ['Righe', 'Lines', 'Zeilen', 'Lignes'],
            'RTI.UI.buyout' => ['Riscatto contenitori persi', 'Buyout of lost containers', 'Rückkauf verlorener Behälter', 'Rachat de contenants perdus'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return array_merge(
            self::containerValues(),
            self::unitValues(),
            self::movementValues(),
            self::billingValues(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function containerValues(): array
    {
        return [
            'RTI.V.CATEGORY.ibc_tank' => ['Cisterna IBC', 'IBC tank', 'IBC-Tank', 'Cuve IBC'],
            'RTI.V.CATEGORY.cable_reel' => ['Bobina per cavi', 'Cable reel', 'Kabeltrommel', 'Touret à câbles'],
            'RTI.V.CATEGORY.glass_rack' => ['Cavalletto per vetro', 'Glass rack', 'Glasgestell', 'Chevalet à verre'],
            'RTI.V.CATEGORY.klt_box' => ['Contenitore KLT', 'KLT box', 'KLT-Behälter', 'Bac KLT'],
            'RTI.V.CATEGORY.gitterbox' => ['Gitterbox', 'Gitterbox', 'Gitterbox', 'Gitterbox'],
            'RTI.V.CATEGORY.isothermal_box' => ['Contenitore isotermico', 'Isothermal box', 'Isothermbehälter', 'Conteneur isotherme'],
            'RTI.V.CATEGORY.pallet_pool' => ['Pallet in pool', 'Pool pallet', 'Pool-Palette', 'Palette en pool'],
            'RTI.V.CATEGORY.speed_box' => ['Speed box', 'Speed box', 'Speedbox', 'Speed box'],
            'RTI.V.CATEGORY.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'RTI.V.TRACKING.serialized' => ['Per matricola', 'Serialized', 'Per Seriennummer', 'Par numéro de série'],
            'RTI.V.TRACKING.pool_quantitative' => ['Pool a quantità', 'Pool by quantity', 'Pool nach Menge', 'Pool par quantité'],
            'RTI.V.BILLING_CYCLE.monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
            'RTI.V.BILLING_CYCLE.on_return' => ['Alla restituzione', 'On return', 'Bei Rückgabe', 'Au retour'],
            'RTI.V.COUNTERPARTY.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'RTI.V.COUNTERPARTY.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'RTI.V.COUNTERPARTY.carrier' => ['Vettore', 'Carrier', 'Spediteur', 'Transporteur'],
            'RTI.V.HOLDER.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'RTI.V.HOLDER.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'RTI.V.HOLDER.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'RTI.V.HOLDER.carrier' => ['Vettore', 'Carrier', 'Spediteur', 'Transporteur'],
            'RTI.V.SOURCE.counterparty_type_rule' => ['Regola del cliente per questo tipo', 'Rule of the counterparty for this type', 'Regel der Gegenpartei für diesen Typ', 'Règle de la contrepartie pour ce type'],
            'RTI.V.SOURCE.counterparty_rule' => ['Regola del cliente per tutti i tipi', 'Rule of the counterparty for all types', 'Regel der Gegenpartei für alle Typen', 'Règle de la contrepartie pour tous les types'],
            'RTI.V.SOURCE.tier_type_rule' => ['Fascia di default per questo tipo', 'Default tier for this type', 'Standardstufe für diesen Typ', 'Palier par défaut pour ce type'],
            'RTI.V.SOURCE.tier_rule' => ['Fascia di default per tutti i tipi', 'Default tier for all types', 'Standardstufe für alle Typen', 'Palier par défaut pour tous les types'],
            'RTI.V.SOURCE.container_type_default' => ['Valori del tipo di contenitore', 'Defaults of the container type', 'Vorgaben des Behältertyps', 'Valeurs du type de contenant'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function unitValues(): array
    {
        return [
            'RTI.V.UNIT_STATUS.available_clean' => ['Pulita e disponibile', 'Clean and available', 'Sauber und verfügbar', 'Propre et disponible'],
            'RTI.V.UNIT_STATUS.in_use_in_house' => ['In uso interno', 'In use in the house', 'Im Haus in Gebrauch', 'En usage interne'],
            'RTI.V.UNIT_STATUS.at_customer' => ['Presso il cliente', 'At the customer', 'Beim Kunden', 'Chez le client'],
            'RTI.V.UNIT_STATUS.at_supplier' => ['Presso il fornitore', 'At the supplier', 'Beim Lieferanten', 'Chez le fournisseur'],
            'RTI.V.UNIT_STATUS.returned_pending_sanitation' => ['Resa, da sanificare', 'Returned, to sanitize', 'Zurück, zu reinigen', 'Retournée, à désinfecter'],
            'RTI.V.UNIT_STATUS.in_sanitation' => ['In sanificazione', 'In sanitation', 'In Reinigung', 'En désinfection'],
            'RTI.V.UNIT_STATUS.quarantined_incompatible' => ['In quarantena', 'Quarantined', 'In Quarantäne', 'En quarantaine'],
            'RTI.V.UNIT_STATUS.inspection_expired' => ['Collaudo ADR scaduto', 'ADR inspection expired', 'ADR-Prüfung abgelaufen', 'Contrôle ADR expiré'],
            'RTI.V.UNIT_STATUS.maintenance' => ['In manutenzione', 'Under maintenance', 'In Wartung', 'En maintenance'],
            'RTI.V.UNIT_STATUS.lost_billed' => ['Persa e addebitata', 'Lost and billed', 'Verloren und berechnet', 'Perdue et facturée'],
            'RTI.V.UNIT_STATUS.scrapped' => ['Dismessa', 'Scrapped', 'Ausgemustert', 'Mise au rebut'],
            'RTI.V.BLOCK.returned_pending_sanitation' => ['da sanificare', 'needs sanitation', 'Reinigung nötig', 'à désinfecter'],
            'RTI.V.BLOCK.in_sanitation' => ['in sanificazione', 'in sanitation', 'in Reinigung', 'en désinfection'],
            'RTI.V.BLOCK.quarantined_incompatible' => ['in quarantena', 'quarantined', 'in Quarantäne', 'en quarantaine'],
            'RTI.V.BLOCK.inspection_expired' => ['collaudo ADR scaduto', 'ADR inspection expired', 'ADR-Prüfung abgelaufen', 'contrôle ADR expiré'],
            'RTI.V.BLOCK.inspection_overdue' => ['collaudo ADR scaduto', 'ADR inspection overdue', 'ADR-Prüfung überfällig', 'contrôle ADR en retard'],
            'RTI.V.BLOCK.maintenance' => ['in manutenzione', 'under maintenance', 'in Wartung', 'en maintenance'],
            'RTI.V.BLOCK.lost_billed' => ['persa e addebitata', 'lost and billed', 'verloren und berechnet', 'perdue et facturée'],
            'RTI.V.BLOCK.scrapped' => ['dismessa', 'scrapped', 'ausgemustert', 'mise au rebut'],
            'RTI.V.BLOCK.already_out' => ['già fuori sede', 'already out', 'bereits ausser Haus', 'déjà sortie'],
            'RTI.V.CYCLE_TYPE.standard_wash' => ['Lavaggio standard', 'Standard wash', 'Standardwäsche', 'Lavage standard'],
            'RTI.V.CYCLE_TYPE.high_temp_sanitization' => ['Sanificazione ad alta temperatura', 'High temperature sanitization', 'Hochtemperatur-Desinfektion', 'Désinfection à haute température'],
            'RTI.V.CYCLE_TYPE.chemical_neutralization' => ['Neutralizzazione chimica', 'Chemical neutralization', 'Chemische Neutralisation', 'Neutralisation chimique'],
            'RTI.V.CYCLE_TYPE.allergen_decontamination' => ['Decontaminazione allergeni', 'Allergen decontamination', 'Allergen-Dekontamination', 'Décontamination des allergènes'],
            'RTI.V.CYCLE_TYPE.adr_periodic_inspection_2_5y' => ['Collaudo periodico ADR (2,5 anni)', 'Periodic ADR inspection (2.5 years)', 'Wiederkehrende ADR-Prüfung (2,5 Jahre)', 'Contrôle périodique ADR (2,5 ans)'],
            'RTI.V.CYCLE_TYPE.adr_periodic_inspection_5y' => ['Collaudo periodico ADR (5 anni)', 'Periodic ADR inspection (5 years)', 'Wiederkehrende ADR-Prüfung (5 Jahre)', 'Contrôle périodique ADR (5 ans)'],
            'RTI.V.CYCLE_STATUS.scheduled' => ['Pianificato', 'Scheduled', 'Geplant', 'Planifié'],
            'RTI.V.CYCLE_STATUS.in_progress' => ['In corso', 'In progress', 'In Arbeit', 'En cours'],
            'RTI.V.CYCLE_STATUS.passed' => ['Superato', 'Passed', 'Bestanden', 'Réussi'],
            'RTI.V.CYCLE_STATUS.failed_quarantined' => ['Non superato, quarantena', 'Failed, quarantined', 'Nicht bestanden, Quarantäne', 'Échoué, quarantaine'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function movementValues(): array
    {
        return [
            'RTI.V.MOVEMENT.outbound_to_customer' => ['Spedizione al cliente', 'Outbound to customer', 'Versand an Kunden', 'Expédition au client'],
            'RTI.V.MOVEMENT.return_from_customer' => ['Reso dal cliente', 'Return from customer', 'Rückgabe vom Kunden', 'Retour du client'],
            'RTI.V.MOVEMENT.outbound_to_supplier' => ['Spedizione al fornitore', 'Outbound to supplier', 'Versand an Lieferanten', 'Expédition au fournisseur'],
            'RTI.V.MOVEMENT.return_from_supplier' => ['Reso dal fornitore', 'Return from supplier', 'Rückgabe vom Lieferanten', 'Retour du fournisseur'],
            'RTI.V.MOVEMENT.internal_transfer' => ['Trasferimento interno', 'Internal transfer', 'Interne Umlagerung', 'Transfert interne'],
            'RTI.V.MOVEMENT.pool_adjustment' => ['Rettifica pool', 'Pool adjustment', 'Pool-Korrektur', 'Ajustement du pool'],
            'RTI.V.MOVEMENT.declared_lost_buyout' => ['Perso, riscatto', 'Declared lost, buyout', 'Verloren, Rückkauf', 'Perdu, rachat'],
            'RTI.V.BUCKET.within_free' => ['In franchigia', 'Within free days', 'In den Freitagen', 'En franchise'],
            'RTI.V.BUCKET.overdue_1_30' => ['Oltre 1-30 gg', 'Overdue 1-30 d', 'Überfällig 1-30 T', 'Dépassé 1-30 j'],
            'RTI.V.BUCKET.overdue_31_60' => ['Oltre 31-60 gg', 'Overdue 31-60 d', 'Überfällig 31-60 T', 'Dépassé 31-60 j'],
            'RTI.V.BUCKET.overdue_61_90' => ['Oltre 61-90 gg', 'Overdue 61-90 d', 'Überfällig 61-90 T', 'Dépassé 61-90 j'],
            'RTI.V.BUCKET.overdue_over_90' => ['Oltre 90 gg', 'Overdue over 90 d', 'Überfällig über 90 T', 'Dépassé plus de 90 j'],
            'RTI.PORTAL.BUCKET_WITHIN_FREE' => ['In franchigia', 'Within free days', 'In den Freitagen', 'En franchise'],
            'RTI.PORTAL.BUCKET_OVERDUE_1_30' => ['Oltre 1-30 gg', 'Overdue 1-30 d', 'Überfällig 1-30 T', 'Dépassé 1-30 j'],
            'RTI.PORTAL.BUCKET_OVERDUE_31_60' => ['Oltre 31-60 gg', 'Overdue 31-60 d', 'Überfällig 31-60 T', 'Dépassé 31-60 j'],
            'RTI.PORTAL.BUCKET_OVERDUE_61_90' => ['Oltre 61-90 gg', 'Overdue 61-90 d', 'Überfällig 61-90 T', 'Dépassé 61-90 j'],
            'RTI.PORTAL.BUCKET_OVERDUE_OVER_90' => ['Oltre 90 gg', 'Overdue over 90 d', 'Überfällig über 90 T', 'Dépassé plus de 90 j'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function billingValues(): array
    {
        return [
            'RTI.V.BILLING_TYPE.monthly_demurrage_rental' => ['Noleggio e sosta mensile', 'Monthly rental and demurrage', 'Monatliche Miete und Standgeld', 'Location et surestarie mensuelles'],
            'RTI.V.BILLING_TYPE.lost_asset_buyout' => ['Riscatto contenitori persi', 'Buyout of lost containers', 'Rückkauf verlorener Behälter', 'Rachat de contenants perdus'],
            'RTI.V.BILLING_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'RTI.V.BILLING_STATUS.approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'RTI.V.BILLING_STATUS.invoiced' => ['Fatturata', 'Invoiced', 'Berechnet', 'Facturée'],
            'RTI.V.BILLING_STATUS.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'RTI.V.LINE_KIND.open' => ['Ancora fuori', 'Still out', 'Noch ausser Haus', 'Encore dehors'],
            'RTI.V.LINE_KIND.returned' => ['Restituito', 'Returned', 'Zurückgegeben', 'Restitué'],
            'RTI.V.PICKUP_STATUS.pending' => ['In attesa', 'Pending', 'Offen', 'En attente'],
            'RTI.V.PICKUP_STATUS.scheduled_on_route' => ['Pianificato sul giro', 'Scheduled on a route', 'Auf Tour eingeplant', 'Planifié sur une tournée'],
            'RTI.V.PICKUP_STATUS.completed' => ['Ritirato', 'Collected', 'Abgeholt', 'Enlevé'],
            'RTI.V.PICKUP_STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],
            'RTI.V.VIA.internal' => ['Ufficio', 'Office', 'Büro', 'Bureau'],
            'RTI.V.VIA.portal' => ['Portale cliente', 'Customer portal', 'Kundenportal', 'Portail client'],
        ];
    }
}
