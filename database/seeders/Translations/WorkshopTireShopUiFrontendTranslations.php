<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the workshop and tire shop vertical (Mod 124): navigation and page titles, buttons, the vehicle registry and vehicle 360, the service book,
 * the tire hotel (check-in drawer, labels, receipt), the warehouse map, the picking queue, the planner, the work order (intake, damage markers, labour and
 * part lines, invoice preview), the campaigns, the online booking widget and the tariffs. Keys are workshopTireShop.* (and NAV.* / PAGE_TITLE.* for the menu).
 * Legal and technical acronyms (MFK, PFU, vRG, DOT, VIN, AS, AD, PS, PD, IVA, MCTC) stay untranslated. Placeholders are written {name}.
 */
final class WorkshopTireShopUiFrontendTranslations extends WorkshopTireShopTranslationSet
{
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::buttons(),
            self::general(),
            self::dashboard(),
            self::vehicles(),
            self::deposits(),
            self::map(),
            self::picking(),
            self::planner(),
            self::orders(),
            self::booking(),
            self::campaigns(),
            self::tariffs(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        $items = [
            ['WORKSHOP_TIRE_SHOP', 'Officina e gommista', 'Workshop and tire shop', 'Werkstatt und Reifenhandel', 'Atelier et pneus'],
            ['WTS_DASHBOARD', 'Scrivania officina', 'Workshop dashboard', 'Werkstatt-Übersicht', 'Tableau de bord atelier'],
            ['WTS_VEHICLES', 'Anagrafica veicoli', 'Vehicle registry', 'Fahrzeugregister', 'Registre des véhicules'],
            ['WTS_VEHICLE', 'Veicolo 360', 'Vehicle 360', 'Fahrzeug 360', 'Véhicule 360'],
            ['WTS_TIRE_HOTEL', 'Hotel gomme', 'Tire hotel', 'Reifenhotel', 'Hôtel à pneus'],
            ['WTS_WAREHOUSE_MAP', 'Mappa del magazzino gomme', 'Tire warehouse map', 'Reifenlager-Karte', 'Plan du stock de pneus'],
            ['WTS_PICKING', 'Coda di prelievo', 'Picking queue', 'Bereitstellungsliste', 'File de préparation'],
            ['WTS_PLANNER', 'Pianificatore ponti', 'Bay planner', 'Arbeitsplatz-Planer', 'Planning des postes'],
            ['WTS_WORK_ORDERS', 'Ordini di lavoro', 'Work orders', 'Arbeitsaufträge', 'Ordres de travail'],
            ['WTS_WORK_ORDER', 'Ordine di lavoro', 'Work order', 'Arbeitsauftrag', 'Ordre de travail'],
            ['WTS_CAMPAIGNS', 'Campagne stagionali', 'Seasonal campaigns', 'Saisonkampagnen', 'Campagnes saisonnières'],
            ['WTS_BOOKING', 'Prenota un appuntamento', 'Book an appointment', 'Termin buchen', 'Prendre rendez-vous'],
            ['WTS_TARIFFS', 'Tariffe e contributi', 'Tariffs and contributions', 'Tarife und Beiträge', 'Tarifs et contributions'],
        ];

        $entries = [];

        foreach ($items as [$id, $it, $en, $de, $fr]) {
            $entries['NAV.'.$id] = [$it, $en, $de, $fr];
            $entries['PAGE_TITLE.'.$id] = [$it, $en, $de, $fr];
        }

        return $entries;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function buttons(): array
    {
        return self::section('workshopTireShop.btn', [
            ['add', 'Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'], ['addLine', 'Aggiungi riga', 'Add line', 'Zeile hinzufügen', 'Ajouter une ligne'], ['back', 'Indietro', 'Back', 'Zurück', 'Retour'],
            ['book', 'Prenota', 'Book', 'Buchen', 'Réserver'], ['cancel', 'Annulla', 'Cancel', 'Abbrechen', 'Annuler'], ['checkIn', 'Accetta nell\'hotel', 'Check into the hotel', 'Im Hotel einlagern', 'Déposer à l\'hôtel'],
            ['checkOut', 'Consegna al cliente', 'Check out', 'Auslagern', 'Sortir du stock'], ['close', 'Chiudi', 'Close', 'Schliessen', 'Fermer'], ['confirm', 'Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            ['convert', 'Converti in fattura', 'Convert to invoice', 'In Rechnung umwandeln', 'Convertir en facture'], ['create', 'Crea', 'Create', 'Erstellen', 'Créer'], ['delete', 'Elimina', 'Delete', 'Löschen', 'Supprimer'],
            ['dispose', 'Smaltisci', 'Dispose', 'Entsorgen', 'Éliminer'], ['dryRun', 'Simulazione', 'Dry run', 'Testlauf', 'Simulation'], ['edit', 'Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            ['lookup', 'Cerca nel registro', 'Look up in the registry', 'Im Register suchen', 'Rechercher dans le registre'], ['markPrepared', 'Segna come pronto per il ponte', 'Mark as prepared for the bay', 'Als bereit für die Hebebühne markieren', 'Marquer prêt pour le pont'],
            ['newDeposit', 'Nuovo deposito', 'New deposit', 'Neue Einlagerung', 'Nouveau dépôt'], ['newVehicle', 'Nuovo veicolo', 'New vehicle', 'Neues Fahrzeug', 'Nouveau véhicule'], ['newWorkOrder', 'Nuovo ordine di lavoro', 'New work order', 'Neuer Arbeitsauftrag', 'Nouvel ordre de travail'],
            ['previewInvoice', 'Anteprima fattura', 'Invoice preview', 'Rechnungsvorschau', 'Aperçu de la facture'], ['print', 'Stampa', 'Print', 'Drucken', 'Imprimer'], ['printLabels', 'Stampa le 4 etichette', 'Print the 4 labels', 'Die 4 Etiketten drucken', 'Imprimer les 4 étiquettes'],
            ['printReceipt', 'Stampa la ricevuta', 'Print the receipt', 'Beleg drucken', 'Imprimer le reçu'], ['provision', 'Configura officina', 'Set up the workshop', 'Werkstatt einrichten', 'Configurer l\'atelier'], ['refresh', 'Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            ['requestPicking', 'Richiedi il prelievo', 'Request picking', 'Bereitstellung anfordern', 'Demander la préparation'], ['returnToRack', 'Rimetti sullo scaffale', 'Return to the rack', 'Zurück ins Regal', 'Remettre au rayonnage'],
            ['run', 'Esegui ora', 'Run now', 'Jetzt ausführen', 'Exécuter maintenant'], ['save', 'Salva', 'Save', 'Speichern', 'Enregistrer'], ['search', 'Cerca', 'Search', 'Suchen', 'Rechercher'], ['transition', 'Cambia stato', 'Change status', 'Status ändern', 'Changer le statut'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return self::section('workshopTireShop.general', [
            ['loading', 'Caricamento…', 'Loading…', 'Wird geladen…', 'Chargement…'], ['empty', 'Nessun elemento', 'Nothing here yet', 'Noch nichts vorhanden', 'Aucun élément'], ['noResults', 'Nessun risultato', 'No results', 'Keine Ergebnisse', 'Aucun résultat'],
            ['total', 'Totale', 'Total', 'Total', 'Total'], ['net', 'Imponibile', 'Net', 'Netto', 'Net'], ['vat', 'IVA / IVA svizzera', 'VAT', 'MwSt.', 'TVA'], ['gross', 'Totale lordo', 'Gross', 'Brutto', 'Brut'],
            ['status', 'Stato', 'Status', 'Status', 'Statut'], ['actions', 'Azioni', 'Actions', 'Aktionen', 'Actions'], ['date', 'Data', 'Date', 'Datum', 'Date'], ['notes', 'Note', 'Notes', 'Notizen', 'Notes'],
            ['yes', 'Sì', 'Yes', 'Ja', 'Oui'], ['no', 'No', 'No', 'Nein', 'Non'], ['all', 'Tutti', 'All', 'Alle', 'Tous'], ['from', 'Dal', 'From', 'Von', 'Du'], ['to', 'Al', 'To', 'Bis', 'Au'],
            ['customer', 'Cliente', 'Customer', 'Kunde', 'Client'], ['indicative', 'Valori indicativi: verificare con la tariffa ufficiale in vigore prima di fatturare.', 'Indicative values: verify them with the official tariff in force before invoicing.', 'Richtwerte: vor der Fakturierung mit dem gültigen offiziellen Tarif prüfen.', 'Valeurs indicatives : à vérifier avec le tarif officiel en vigueur avant de facturer.'],
            ['mockData', 'Dati dimostrativi del connettore integrato, non dati reali del registro.', 'Demo data of the built-in connector, not real registry data.', 'Demodaten des integrierten Connectors, keine echten Registerdaten.', 'Données de démonstration du connecteur intégré, pas de vraies données du registre.'],
            ['source', 'Fonte', 'Source', 'Quelle', 'Source'], ['fromCache', 'Dalla cache locale', 'From the local cache', 'Aus dem lokalen Cache', 'Depuis le cache local'], ['page', 'Pagina {page} di {pages}', 'Page {page} of {pages}', 'Seite {page} von {pages}', 'Page {page} sur {pages}'],
            ['previous', 'Precedente', 'Previous', 'Zurück', 'Précédent'], ['next', 'Successivo', 'Next', 'Weiter', 'Suivant'], ['today', 'Oggi', 'Today', 'Heute', 'Aujourd’hui'],
            ['error', 'Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return self::section('workshopTireShop.dashboard', [
            ['title', 'Scrivania officina e gommista', 'Workshop and tire shop dashboard', 'Übersicht Werkstatt und Reifenhandel', 'Tableau de bord atelier et pneus'],
            ['vehicles', 'Veicoli in anagrafica', 'Vehicles in the registry', 'Fahrzeuge im Register', 'Véhicules au registre'],
            ['inspectionsDue', 'Revisioni nei prossimi 30 giorni', 'Inspections in the next 30 days', 'Prüfungen in den nächsten 30 Tagen', 'Contrôles dans les 30 prochains jours'],
            ['inspectionsOverdue', 'Revisioni scadute', 'Overdue inspections', 'Überfällige Prüfungen', 'Contrôles dépassés'],
            ['deposits', 'Treni di gomme in magazzino', 'Tire sets in the warehouse', 'Reifensätze im Lager', 'Trains de pneus en stock'],
            ['pickingQueue', 'In coda di prelievo', 'In the picking queue', 'In der Bereitstellung', 'Dans la file de préparation'],
            ['openOrders', 'Ordini di lavoro aperti', 'Open work orders', 'Offene Arbeitsaufträge', 'Ordres de travail ouverts'],
            ['appointmentsToday', 'Appuntamenti di oggi', 'Today\'s appointments', 'Termine heute', 'Rendez-vous du jour'],
            ['toInvoice', 'Da fatturare', 'To invoice', 'Zu fakturieren', 'À facturer'],
            ['lastRun', 'Ultima campagna: {sent} inviati, {failed} falliti', 'Last campaign: {sent} sent, {failed} failed', 'Letzte Kampagne: {sent} gesendet, {failed} fehlgeschlagen', 'Dernière campagne : {sent} envoyés, {failed} échecs'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function vehicles(): array
    {
        return array_merge(
            self::section('workshopTireShop.vehicle', [
                ['title', 'Veicoli', 'Vehicles', 'Fahrzeuge', 'Véhicules'], ['plate', 'Targa', 'License plate', 'Kontrollschild', 'Plaque'], ['vin', 'Telaio (VIN)', 'Chassis (VIN)', 'Fahrgestellnummer (VIN)', 'Châssis (VIN)'],
                ['typeApproval', 'Typenschein (pos. 24) / omologazione', 'Typenschein (pos. 24) / type approval', 'Typenschein (Pos. 24) / Typengenehmigung', 'Typenschein (pos. 24) / réception'],
                ['typeApprovalHint', 'Codice di omologazione del libretto: es. 1234 o e1*2007/46*0123*05', 'Type approval code of the registration certificate, for example 1234 or e1*2007/46*0123*05', 'Typengenehmigungscode des Fahrzeugausweises, z. B. 1234 oder e1*2007/46*0123*05', 'Code de réception du permis de circulation, par exemple 1234 ou e1*2007/46*0123*05'],
                ['country', 'Paese', 'Country', 'Land', 'Pays'], ['class', 'Classe del veicolo', 'Vehicle class', 'Fahrzeugklasse', 'Classe du véhicule'], ['make', 'Marca', 'Make', 'Marke', 'Marque'], ['model', 'Modello', 'Model', 'Modell', 'Modèle'],
                ['version', 'Versione', 'Version', 'Version', 'Version'], ['engineCode', 'Codice motore', 'Engine code', 'Motorcode', 'Code moteur'], ['fuel', 'Alimentazione', 'Fuel', 'Treibstoff', 'Carburant'], ['power', 'Potenza (kW)', 'Power (kW)', 'Leistung (kW)', 'Puissance (kW)'],
                ['firstRegistration', 'Prima immatricolazione', 'First registration', 'Erste Inverkehrsetzung', 'Première immatriculation'], ['mileage', 'Chilometraggio', 'Mileage', 'Kilometerstand', 'Kilométrage'],
                ['nextInspection', 'Prossima revisione', 'Next inspection', 'Nächste Prüfung', 'Prochain contrôle'], ['inspectionRule', 'Regola', 'Rule', 'Regel', 'Règle'], ['tireSizes', 'Misure omologate', 'Homologated tire sizes', 'Zugelassene Reifendimensionen', 'Dimensions de pneus homologuées'],
                ['serviceBook', 'Libretto di servizio digitale', 'Digital service book', 'Digitales Serviceheft', 'Carnet d\'entretien numérique'], ['customer', 'Proprietario', 'Owner', 'Halter', 'Propriétaire'],
                ['lookupPlaceholder', 'Targa, telaio o Typenschein', 'Plate, VIN or Typenschein', 'Kontrollschild, VIN oder Typenschein', 'Plaque, VIN ou Typenschein'], ['lookupFound', 'Veicolo trovato: {make} {model}', 'Vehicle found: {make} {model}', 'Fahrzeug gefunden: {make} {model}', 'Véhicule trouvé : {make} {model}'],
                ['lookupNotFound', 'Nessun veicolo trovato per questa chiave.', 'No vehicle found for this key.', 'Kein Fahrzeug zu diesem Schlüssel gefunden.', 'Aucun véhicule trouvé pour cette clé.'], ['alreadyRegistered', 'Il veicolo è già in anagrafica.', 'The vehicle is already in the registry.', 'Das Fahrzeug ist bereits im Register.', 'Le véhicule est déjà au registre.'],
                ['inspectionIn', 'tra {days} giorni', 'in {days} days', 'in {days} Tagen', 'dans {days} jours'], ['inspectionOverdue', 'scaduta da {days} giorni', 'overdue by {days} days', 'seit {days} Tagen überfällig', 'dépassé de {days} jours'],
                ['sectionSpecs', 'Scheda tecnica', 'Specifications', 'Technische Daten', 'Fiche technique'], ['sectionInspection', 'Revisione', 'Inspection', 'Prüfung', 'Contrôle'], ['sectionDeposits', 'Gomme in deposito', 'Stored tires', 'Eingelagerte Reifen', 'Pneus stockés'],
                ['sectionOrders', 'Ordini di lavoro aperti', 'Open work orders', 'Offene Arbeitsaufträge', 'Ordres de travail ouverts'], ['sectionHistory', 'Storico degli interventi', 'Service history', 'Serviceverlauf', 'Historique des interventions'],
            ]),
            self::section('workshopTireShop.history', [
                ['entryDate', 'Data', 'Date', 'Datum', 'Date'], ['entryType', 'Tipo di intervento', 'Type of work', 'Art der Arbeit', 'Type d\'intervention'], ['mileage', 'Chilometri', 'Mileage', 'Kilometer', 'Kilomètres'],
                ['parts', 'Ricambi montati', 'Installed parts', 'Eingebaute Ersatzteile', 'Pièces montées'], ['batchLots', 'Lotti e numeri di serie', 'Batch and lot numbers', 'Chargen- und Losnummern', 'Numéros de lot'],
                ['batchLot', 'Lotto', 'Lot', 'Los', 'Lot'], ['technicianNotes', 'Note del tecnico', 'Technician notes', 'Notizen des Technikers', 'Notes du technicien'], ['nextDeadlines', 'Prossime scadenze', 'Next deadlines', 'Nächste Fälligkeiten', 'Prochaines échéances'],
                ['deadlineLabel', 'Descrizione della scadenza', 'Deadline description', 'Beschreibung der Fälligkeit', 'Description de l\'échéance'], ['dueDate', 'Scade il', 'Due on', 'Fällig am', 'Échéance le'], ['dueMileage', 'Scade ai km', 'Due at km', 'Fällig bei km', 'Échéance à km'],
                ['newEntry', 'Nuova voce', 'New entry', 'Neuer Eintrag', 'Nouvelle entrée'], ['empty', 'Nessun intervento registrato.', 'No work recorded yet.', 'Noch keine Arbeiten erfasst.', 'Aucune intervention enregistrée.'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function deposits(): array
    {
        return self::section('workshopTireShop.deposit', [
            ['title', 'Hotel gomme', 'Tire hotel', 'Reifenhotel', 'Hôtel à pneus'], ['code', 'Codice deposito', 'Deposit code', 'Einlagerungscode', 'Code du dépôt'], ['season', 'Stagione', 'Season', 'Saison', 'Saison'], ['brand', 'Marca', 'Brand', 'Marke', 'Marque'],
            ['model', 'Modello', 'Model', 'Modell', 'Modèle'], ['size', 'Misura', 'Size', 'Dimension', 'Dimension'], ['dot', 'Codice DOT', 'DOT code', 'DOT-Code', 'Code DOT'], ['tread', 'Profondità del battistrada (mm)', 'Tread depth (mm)', 'Profiltiefe (mm)', 'Profondeur de sculpture (mm)'],
            ['withRims', 'Con cerchi', 'With rims', 'Mit Felgen', 'Avec jantes'], ['rimType', 'Tipo di cerchio', 'Rim type', 'Felgentyp', 'Type de jante'], ['rimNotes', 'Stato dei cerchi', 'Rim condition', 'Zustand der Felgen', 'État des jantes'],
            ['bin', 'Ubicazione', 'Location', 'Lagerort', 'Emplacement'], ['binAuto', 'Assegna automaticamente', 'Assign automatically', 'Automatisch zuweisen', 'Attribuer automatiquement'], ['tariff', 'Tariffa di deposito', 'Storage tariff', 'Einlagerungstarif', 'Tarif de stockage'],
            ['checkedInAt', 'Accettato il', 'Checked in on', 'Eingelagert am', 'Déposé le'], ['pickingRequestedAt', 'Prelievo richiesto il', 'Picking requested on', 'Bereitstellung angefordert am', 'Préparation demandée le'], ['preparedAt', 'Pronto dal', 'Prepared at', 'Bereit seit', 'Prêt depuis'],
            ['checkedOutAt', 'Uscito il', 'Checked out on', 'Ausgelagert am', 'Sorti le'], ['warnings', 'Avvisi sullo stato delle gomme', 'Tire condition warnings', 'Hinweise zum Reifenzustand', 'Avertissements sur l\'état des pneus'],
            ['drawerTitle', 'Accettazione treno di gomme', 'Tire set check-in', 'Einlagerung Reifensatz', 'Dépôt du train de pneus'], ['labels', 'Etichette di magazzino', 'Storage labels', 'Lageretiketten', 'Étiquettes de stockage'],
            ['labelPosition', 'Etichetta {code}', 'Label {code}', 'Etikett {code}', 'Étiquette {code}'], ['receipt', 'Ricevuta di deposito', 'Deposit receipt', 'Einlagerungsbeleg', 'Reçu de dépôt'], ['checkedInDone', 'Treno accettato: {code}', 'Set checked in: {code}', 'Satz eingelagert: {code}', 'Train déposé : {code}'],
            ['noBin', 'Nessuna ubicazione libera: assegnare a mano.', 'No free location: assign by hand.', 'Kein freier Lagerort: von Hand zuweisen.', 'Aucun emplacement libre : attribuer à la main.'],
            ['confirmDispose', 'Smaltire il treno di gomme non ritirato?', 'Dispose of the tire set that was not collected?', 'Den nicht abgeholten Reifensatz entsorgen?', 'Éliminer le train de pneus non retiré ?'],
            ['tireOnly', 'Solo pneumatici', 'Tires only', 'Nur Reifen', 'Pneus seuls'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function map(): array
    {
        return self::section('workshopTireShop.map', [
            ['title', 'Mappa del magazzino gomme', 'Tire warehouse map', 'Reifenlager-Karte', 'Plan du stock de pneus'], ['zone', 'Zona', 'Zone', 'Zone', 'Zone'], ['aisle', 'Corsia', 'Aisle', 'Gang', 'Allée'], ['rack', 'Scaffale', 'Rack', 'Regal', 'Rayonnage'],
            ['shelf', 'Ripiano', 'Shelf', 'Fachboden', 'Étagère'], ['bin', 'Ubicazione', 'Bin', 'Lagerplatz', 'Emplacement'], ['free', 'Libero', 'Free', 'Frei', 'Libre'], ['partial', 'Parzialmente occupato', 'Partly occupied', 'Teilweise belegt', 'Partiellement occupé'],
            ['full', 'Pieno', 'Full', 'Voll', 'Plein'], ['locked', 'Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'], ['capacity', 'Capacità (treni)', 'Capacity (sets)', 'Kapazität (Sätze)', 'Capacité (trains)'], ['occupied', 'Occupati', 'Occupied', 'Belegt', 'Occupés'],
            ['utilisation', 'Occupazione', 'Utilisation', 'Auslastung', 'Taux d\'occupation'], ['filterSearch', 'Targa, codice o cliente', 'Plate, code or customer', 'Kontrollschild, Code oder Kunde', 'Plaque, code ou client'],
            ['filterSeason', 'Stagione', 'Season', 'Saison', 'Saison'], ['filterCustomer', 'Cliente', 'Customer', 'Kunde', 'Client'], ['unassigned', 'Treni senza ubicazione', 'Sets without a location', 'Sätze ohne Lagerort', 'Trains sans emplacement'],
            ['matches', '{count} treni trovati', '{count} sets found', '{count} Sätze gefunden', '{count} trains trouvés'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function picking(): array
    {
        return self::section('workshopTireShop.picking', [
            ['title', 'Coda di prelievo', 'Picking queue', 'Bereitstellungsliste', 'File de préparation'], ['appointment', 'Appuntamento', 'Appointment', 'Termin', 'Rendez-vous'], ['noAppointment', 'Senza appuntamento', 'No appointment', 'Ohne Termin', 'Sans rendez-vous'],
            ['minutesUntil', 'tra {minutes} minuti', 'in {minutes} minutes', 'in {minutes} Minuten', 'dans {minutes} minutes'], ['late', 'in ritardo di {minutes} minuti', '{minutes} minutes late', '{minutes} Minuten verspätet', '{minutes} minutes de retard'],
            ['workOrder', 'Ordine di lavoro', 'Work order', 'Arbeitsauftrag', 'Ordre de travail'], ['bay', 'Ponte', 'Bay', 'Arbeitsplatz', 'Poste'], ['empty', 'Nessun prelievo in coda.', 'Nothing to pick.', 'Nichts bereitzustellen.', 'Rien à préparer.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function planner(): array
    {
        return self::section('workshopTireShop.planner', [
            ['title', 'Pianificatore dei ponti', 'Bay planner', 'Arbeitsplatz-Planer', 'Planning des postes'], ['bays', 'Ponti', 'Bays', 'Arbeitsplätze', 'Postes'], ['bookings', 'Prenotazioni', 'Bookings', 'Buchungen', 'Réservations'],
            ['unscheduled', 'Da pianificare', 'To be scheduled', 'Noch zu planen', 'À planifier'], ['day', 'Giorno', 'Day', 'Tag', 'Jour'], ['week', 'Settimana', 'Week', 'Woche', 'Semaine'], ['capacity', 'Capacità', 'Capacity', 'Kapazität', 'Capacité'],
            ['bayType', 'Tipo di ponte', 'Bay type', 'Arbeitsplatztyp', 'Type de poste'], ['bayCode', 'Codice', 'Code', 'Code', 'Code'], ['bayName', 'Nome', 'Name', 'Name', 'Nom'], ['bayActive', 'Attivo', 'Active', 'Aktiv', 'Actif'],
            ['color', 'Colore', 'Colour', 'Farbe', 'Couleur'], ['newBay', 'Nuovo ponte', 'New bay', 'Neuer Arbeitsplatz', 'Nouveau poste'], ['tireReady', 'Gomme pronte', 'Tires ready', 'Reifen bereit', 'Pneus prêts'],
            ['tireNotReady', 'Gomme non ancora pronte', 'Tires not ready yet', 'Reifen noch nicht bereit', 'Pneus pas encore prêts'], ['conflict', 'Il ponte è occupato in quella fascia oraria.', 'The bay is taken in that time window.', 'Der Arbeitsplatz ist in diesem Zeitfenster belegt.', 'Le poste est occupé sur ce créneau.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function orders(): array
    {
        return array_merge(
            self::section('workshopTireShop.order', [
                ['title', 'Ordini di lavoro', 'Work orders', 'Arbeitsaufträge', 'Ordres de travail'], ['number', 'Numero', 'Number', 'Nummer', 'Numéro'], ['vehicle', 'Veicolo', 'Vehicle', 'Fahrzeug', 'Véhicule'], ['customer', 'Cliente', 'Customer', 'Kunde', 'Client'],
                ['bay', 'Ponte', 'Bay', 'Arbeitsplatz', 'Poste'], ['serviceKind', 'Tipo di lavoro', 'Kind of work', 'Art der Arbeit', 'Type de travail'], ['start', 'Inizio', 'Start', 'Beginn', 'Début'], ['end', 'Fine', 'End', 'Ende', 'Fin'],
                ['intake', 'Accettazione', 'Intake', 'Annahme', 'Réception'], ['mileage', 'Chilometri all\'ingresso', 'Mileage at intake', 'Kilometerstand bei Annahme', 'Kilométrage à la réception'], ['fuel', 'Livello carburante (%)', 'Fuel level (%)', 'Tankinhalt (%)', 'Niveau de carburant (%)'],
                ['courtesyCar', 'Auto di cortesia', 'Courtesy car', 'Ersatzfahrzeug', 'Véhicule de remplacement'], ['timeLogs', 'Ore dei tecnici', 'Technician time logs', 'Zeiterfassung der Techniker', 'Temps des techniciens'],
                ['technician', 'Tecnico', 'Technician', 'Techniker', 'Technicien'], ['startedAt', 'Dalle', 'From', 'Von', 'De'], ['endedAt', 'Alle', 'To', 'Bis', 'À'], ['linkedDeposit', 'Gomme in deposito collegate', 'Linked stored tires', 'Verknüpfte eingelagerte Reifen', 'Pneus stockés liés'],
                ['timerStart', 'Avvia il cronometro', 'Start timer', 'Zeiterfassung starten', 'Démarrer le chronomètre'], ['timerStop', 'Ferma il cronometro', 'Stop timer', 'Zeiterfassung stoppen', 'Arrêter le chronomètre'],
                ['notes', 'Note', 'Notes', 'Notizen', 'Notes'], ['transitionDone', 'Stato aggiornato.', 'Status updated.', 'Status aktualisiert.', 'Statut mis à jour.'], ['warnNotPrepared', 'Le gomme in deposito non sono ancora pronte per il ponte.', 'The stored tires are not prepared for the bay yet.', 'Die eingelagerten Reifen sind noch nicht für die Hebebühne bereit.', 'Les pneus stockés ne sont pas encore prêts pour le pont.'],
            ]),
            self::section('workshopTireShop.damage', [
                ['title', 'Giro di controllo dei danni', 'Walk-around damage check', 'Rundgang Schadenskontrolle', 'Tour de contrôle des dommages'], ['hint', 'Tocca la sagoma per segnare un danno.', 'Tap the outline to mark a damage.', 'Auf die Silhouette tippen, um einen Schaden zu markieren.', 'Touchez la silhouette pour marquer un dommage.'],
                ['add', 'Aggiungi danno', 'Add damage', 'Schaden hinzufügen', 'Ajouter un dommage'], ['zone', 'Zona', 'Zone', 'Zone', 'Zone'], ['type', 'Tipo di danno', 'Type of damage', 'Schadensart', 'Type de dommage'], ['photos', 'Foto', 'Photos', 'Fotos', 'Photos'],
                ['scratch', 'Graffio', 'Scratch', 'Kratzer', 'Rayure'], ['dent', 'Ammaccatura', 'Dent', 'Delle', 'Bosse'], ['crack', 'Crepa', 'Crack', 'Riss', 'Fissure'], ['other', 'Altro', 'Other', 'Andere', 'Autre'],
                ['front', 'Anteriore', 'Front', 'Vorne', 'Avant'], ['rear', 'Posteriore', 'Rear', 'Hinten', 'Arrière'], ['left', 'Sinistra', 'Left', 'Links', 'Gauche'], ['right', 'Destra', 'Right', 'Rechts', 'Droite'], ['roof', 'Tetto', 'Roof', 'Dach', 'Toit'],
            ]),
            self::section('workshopTireShop.labor', [
                ['title', 'Manodopera', 'Labour', 'Arbeitszeit', 'Main-d\'œuvre'], ['code', 'Codice tempario', 'Labour guide code', 'Arbeitswert-Code', 'Code barème'], ['description', 'Descrizione', 'Description', 'Beschreibung', 'Description'],
                ['hours', 'Ore', 'Hours', 'Stunden', 'Heures'], ['rate', 'Tariffa oraria', 'Hourly rate', 'Stundensatz', 'Taux horaire'], ['vat', 'IVA %', 'VAT %', 'MwSt. %', 'TVA %'],
            ]),
            self::section('workshopTireShop.part', [
                ['title', 'Ricambi e pneumatici', 'Parts and tires', 'Ersatzteile und Reifen', 'Pièces et pneus'], ['product', 'Articolo', 'Article', 'Artikel', 'Article'], ['sku', 'Codice', 'SKU', 'Artikelnummer', 'Référence'],
                ['description', 'Descrizione', 'Description', 'Beschreibung', 'Description'], ['quantity', 'Quantità', 'Quantity', 'Menge', 'Quantité'], ['price', 'Prezzo unitario', 'Unit price', 'Einzelpreis', 'Prix unitaire'], ['vat', 'IVA %', 'VAT %', 'MwSt. %', 'TVA %'],
                ['isTire', 'È un pneumatico', 'Is a tire', 'Ist ein Reifen', 'Est un pneu'], ['isNew', 'Pneumatico nuovo', 'New tire', 'Neureifen', 'Pneu neuf'], ['weight', 'Peso del pneumatico (kg)', 'Tire weight (kg)', 'Reifengewicht (kg)', 'Poids du pneu (kg)'],
                ['category', 'Categoria', 'Category', 'Kategorie', 'Catégorie'], ['lot', 'Lotto', 'Lot', 'Los', 'Lot'], ['reserved', 'Riservato a magazzino', 'Reserved in stock', 'Im Lager reserviert', 'Réservé en stock'], ['issued', 'Scaricato da magazzino', 'Issued from stock', 'Aus dem Lager ausgebucht', 'Sorti du stock'],
            ]),
            self::section('workshopTireShop.readiness', [
                ['title', 'Gomme in deposito', 'Stored tires', 'Eingelagerte Reifen', 'Pneus stockés'], ['ready', 'Pronte per il ponte', 'Ready on the bay', 'Bereit an der Hebebühne', 'Prêts sur le pont'], ['pickingRequested', 'Prelievo richiesto', 'Picking requested', 'Bereitstellung angefordert', 'Préparation demandée'],
                ['pickingTriggered', 'Prelievo richiesto automaticamente per l\'appuntamento.', 'Picking requested automatically for the appointment.', 'Bereitstellung automatisch für den Termin angefordert.', 'Préparation demandée automatiquement pour le rendez-vous.'],
                ['noDeposit', 'Nessun treno di gomme in deposito per questo veicolo.', 'No tire set stored for this vehicle.', 'Für dieses Fahrzeug ist kein Reifensatz eingelagert.', 'Aucun train de pneus stocké pour ce véhicule.'],
            ]),
            self::section('workshopTireShop.invoice', [
                ['title', 'Fattura dell\'ordine di lavoro', 'Work order invoice', 'Rechnung des Arbeitsauftrags', 'Facture de l\'ordre de travail'], ['preview', 'Anteprima', 'Preview', 'Vorschau', 'Aperçu'], ['lines', 'Righe', 'Lines', 'Positionen', 'Lignes'],
                ['regulatory', 'Contributi di legge', 'Statutory contributions', 'Gesetzliche Beiträge', 'Contributions légales'], ['pfuNote', 'Il contributo PFU è esposto in una riga separata, soggetto a IVA come lo pneumatico.', 'The PFU contribution is shown on a separate line, subject to VAT like the tire.', 'Der PFU-Beitrag wird auf einer separaten Zeile ausgewiesen und unterliegt wie der Reifen der MwSt.', 'La contribution PFU figure sur une ligne séparée, soumise à la TVA comme le pneu.'],
                ['vrgNote', 'Il contributo anticipato di smaltimento (vRG) è esposto per categoria di pneumatico.', 'The advance disposal fee (vRG) is shown by tire category.', 'Die vorgezogene Entsorgungsgebühr (vRG) wird je Reifenkategorie ausgewiesen.', 'La taxe d\'élimination anticipée (vRG) figure par catégorie de pneu.'],
                ['invoiced', 'Fatturato: {number}', 'Invoiced: {number}', 'Fakturiert: {number}', 'Facturé : {number}'], ['alreadyInvoiced', 'L\'ordine era già stato fatturato.', 'The work order was already invoiced.', 'Der Arbeitsauftrag war bereits fakturiert.', 'L\'ordre de travail était déjà facturé.'],
                ['date', 'Data della fattura', 'Invoice date', 'Rechnungsdatum', 'Date de la facture'], ['jurisdiction', 'Regime', 'Regime', 'Regime', 'Régime'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function booking(): array
    {
        return self::section('workshopTireShop.booking', [
            ['title', 'Prenota un appuntamento', 'Book an appointment', 'Termin buchen', 'Prendre rendez-vous'], ['selectDate', 'Scegli il giorno', 'Choose the day', 'Tag wählen', 'Choisissez le jour'], ['selectType', 'Che cosa dobbiamo fare?', 'What should we do?', 'Was dürfen wir tun?', 'Que devons-nous faire ?'],
            ['duration', 'Durata (minuti)', 'Duration (minutes)', 'Dauer (Minuten)', 'Durée (minutes)'], ['slots', 'Orari disponibili', 'Available times', 'Verfügbare Zeiten', 'Horaires disponibles'], ['noSlots', 'Nessun orario libero in questo giorno.', 'No free time on this day.', 'An diesem Tag ist keine Zeit frei.', 'Aucun horaire libre ce jour-là.'],
            ['plate', 'Targa del veicolo', 'Vehicle plate', 'Kontrollschild des Fahrzeugs', 'Plaque du véhicule'], ['confirm', 'Conferma la prenotazione', 'Confirm the booking', 'Buchung bestätigen', 'Confirmer la réservation'], ['success', 'Prenotato per il {date}', 'Booked for {date}', 'Gebucht für den {date}', 'Réservé pour le {date}'],
            ['tireReady', 'Le tue gomme in deposito saranno pronte per l\'appuntamento.', 'Your stored tires will be ready for the appointment.', 'Ihre eingelagerten Reifen sind zum Termin bereit.', 'Vos pneus stockés seront prêts pour le rendez-vous.'], ['linkInvalid', 'Il link di prenotazione non è valido o è scaduto.', 'The booking link is not valid or has expired.', 'Der Buchungslink ist ungültig oder abgelaufen.', 'Le lien de réservation n\'est pas valide ou a expiré.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function campaigns(): array
    {
        return self::section('workshopTireShop.campaign', [
            ['title', 'Campagne stagionali', 'Seasonal campaigns', 'Saisonkampagnen', 'Campagnes saisonnières'], ['settings', 'Impostazioni', 'Settings', 'Einstellungen', 'Paramètres'], ['enabled', 'Campagna attiva', 'Campaign enabled', 'Kampagne aktiv', 'Campagne active'],
            ['inspectionWindows', 'Promemoria revisione (giorni prima)', 'Inspection reminders (days before)', 'Prüfungserinnerungen (Tage vorher)', 'Rappels de contrôle (jours avant)'], ['seasonWindows', 'Promemoria cambio stagione (giorni prima)', 'Season change reminders (days before)', 'Erinnerungen Saisonwechsel (Tage vorher)', 'Rappels de changement de saison (jours avant)'],
            ['seasonSwitch', 'Inizio delle stagioni', 'Start of the seasons', 'Beginn der Saisons', 'Début des saisons'], ['summerFrom', 'Estate dal (mese-giorno)', 'Summer from (month-day)', 'Sommer ab (Monat-Tag)', 'Été dès le (mois-jour)'], ['winterFrom', 'Inverno dal (mese-giorno)', 'Winter from (month-day)', 'Winter ab (Monat-Tag)', 'Hiver dès le (mois-jour)'],
            ['channels', 'Canali in ordine di preferenza', 'Channels in order of preference', 'Kanäle nach Präferenz', 'Canaux par ordre de préférence'], ['templates', 'Modelli di messaggio', 'Message templates', 'Nachrichtenvorlagen', 'Modèles de message'],
            ['templateInspection', 'Modello revisione', 'Inspection template', 'Vorlage Prüfung', 'Modèle contrôle'], ['templateSeason', 'Modello cambio stagione', 'Season template', 'Vorlage Saisonwechsel', 'Modèle changement de saison'], ['baseUrl', 'URL di base della prenotazione', 'Booking base URL', 'Basis-URL der Buchung', 'URL de base de la réservation'],
            ['runNow', 'Esegui ora', 'Run now', 'Jetzt ausführen', 'Exécuter maintenant'], ['dryRun', 'Solo simulazione', 'Dry run only', 'Nur Testlauf', 'Simulation seulement'], ['runs', 'Esecuzioni', 'Runs', 'Läufe', 'Exécutions'], ['dispatches', 'Promemoria inviati', 'Reminders sent', 'Gesendete Erinnerungen', 'Rappels envoyés'],
            ['kind', 'Tipo', 'Kind', 'Art', 'Type'], ['window', 'Finestra (giorni)', 'Window (days)', 'Fenster (Tage)', 'Fenêtre (jours)'], ['period', 'Riferimento', 'Reference date', 'Bezugsdatum', 'Date de référence'], ['channel', 'Canale', 'Channel', 'Kanal', 'Canal'],
            ['sentAt', 'Inviato il', 'Sent on', 'Gesendet am', 'Envoyé le'], ['link', 'Link di prenotazione', 'Booking link', 'Buchungslink', 'Lien de réservation'], ['error', 'Errore', 'Error', 'Fehler', 'Erreur'],
            ['candidates', 'Clienti da avvisare', 'Customers to remind', 'Zu erinnernde Kunden', 'Clients à relancer'], ['dispatched', 'Inviati', 'Sent', 'Gesendet', 'Envoyés'], ['skipped', 'Saltati', 'Skipped', 'Übersprungen', 'Ignorés'], ['failed', 'Falliti', 'Failed', 'Fehlgeschlagen', 'Échecs'],
            ['summary', '{dispatched} inviati su {candidates} candidati', '{dispatched} sent out of {candidates} candidates', '{dispatched} von {candidates} Kandidaten gesendet', '{dispatched} envoyés sur {candidates} candidats'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tariffs(): array
    {
        return self::section('workshopTireShop.tariff', [
            ['title', 'Tariffe e contributi', 'Tariffs and contributions', 'Tarife und Beiträge', 'Tarifs et contributions'], ['storageTitle', 'Tariffe di deposito', 'Storage tariffs', 'Einlagerungstarife', 'Tarifs de stockage'], ['pfuTitle', 'Contributo ambientale PFU (Italia)', 'PFU environmental contribution (Italy)', 'Umweltbeitrag PFU (Italien)', 'Contribution environnementale PFU (Italie)'],
            ['vrgTitle', 'Contributo di smaltimento vRG (Svizzera)', 'Disposal fee vRG (Switzerland)', 'Entsorgungsgebühr vRG (Schweiz)', 'Taxe d\'élimination vRG (Suisse)'], ['code', 'Codice', 'Code', 'Code', 'Code'], ['season', 'Stagione', 'Season', 'Saison', 'Saison'],
            ['fee', 'Importo', 'Fee', 'Betrag', 'Montant'], ['perMonths', 'Ogni (mesi)', 'Per (months)', 'Pro (Monate)', 'Par (mois)'], ['currency', 'Valuta', 'Currency', 'Währung', 'Devise'], ['vatKey', 'Regime IVA', 'VAT regime', 'MwSt.-Regime', 'Régime de TVA'],
            ['active', 'Attiva', 'Active', 'Aktiv', 'Active'], ['minWeight', 'Peso minimo (kg)', 'Minimum weight (kg)', 'Mindestgewicht (kg)', 'Poids minimal (kg)'], ['maxWeight', 'Peso massimo (kg)', 'Maximum weight (kg)', 'Höchstgewicht (kg)', 'Poids maximal (kg)'],
            ['contribution', 'Contributo per pneumatico', 'Contribution per tire', 'Beitrag pro Reifen', 'Contribution par pneu'], ['amountPerUnit', 'Importo per pneumatico', 'Amount per tire', 'Betrag pro Reifen', 'Montant par pneu'], ['category', 'Categoria', 'Category', 'Kategorie', 'Catégorie'],
            ['validFrom', 'Valido dal', 'Valid from', 'Gültig ab', 'Valable dès'], ['validTo', 'Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu\'au'], ['readOnly', 'Tariffa di riferimento: sola lettura.', 'Reference tariff: read only.', 'Referenztarif: nur lesbar.', 'Tarif de référence : lecture seule.'],
            ['global', 'Di riferimento', 'Reference', 'Referenz', 'De référence'],
        ]);
    }
}
