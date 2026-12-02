<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the outpatient surgery clinic vertical (Mod 309): navigation and page titles, the clinic dashboard, the synoptic board of the operating
 * block with the booking drawer and its availability preview, the operating room registry (WHO checklist wizard, counts, anaesthesia chart, drugs and
 * narcotics, UDI scanner and implants), the multi-payer billing and export center (MediData, Sistema TS, SDO / ASA), the fee split administration, the
 * master data and the doctor portal.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and clinical acronyms (WHO, UDI, GTIN, TARMED, TARDOC, SwissDRG, LAMal, LCA, LAINF, FASI, FASDAC, MediData, Sistema TS, SDO, ASA, ZSR, GLN, AVS, CF,
 * P/IVA, IBAN) stay untranslated. Placeholders are written {name}. The enumeration labels (SURGERY.V.*), the checklist items (SURGERY.CHECKLIST.*), the board
 * block kinds (SURGERY.BLOCK.*), the tariff labels (SURGERY.TARIFF.*) and the API codes (SURGERY.MSG.* and SURGERY.ERR.*) are in
 * SurgeryClinicCatalogTranslations and are not repeated here.
 */
final class SurgeryClinicUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::fields(),
            self::dashboard(),
            self::board(),
            self::registry(),
            self::billing(),
            self::fees(),
            self::master(),
            self::portal(),
        );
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

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.SURGERY_CLINIC' => ['Clinica chirurgica', 'Surgery clinic', 'Operationszentrum', 'Clinique chirurgicale'],
            'NAV.SURGERY_DASHBOARD' => ['Scrivania della clinica', 'Clinic dashboard', 'Klinikübersicht', 'Tableau de bord de la clinique'],
            'NAV.SURGERY_BOARD' => ['Tabellone blocco operatorio', 'Operating block board', 'Übersicht Operationstrakt', 'Tableau du bloc opératoire'],
            'NAV.SURGERY_REGISTRY' => ['Sala operatoria e checklist OMS', 'Operating room and WHO checklist', 'Operationssaal und WHO-Checkliste', 'Salle d’opération et checklist OMS'],
            'NAV.SURGERY_BILLING' => ['Fatturazione multi-pagatore', 'Multi-payer billing', 'Abrechnung mit mehreren Kostenträgern', 'Facturation multi-payeurs'],
            'NAV.SURGERY_FEES' => ['Riparto équipe', 'Team fee split', 'Honorarverteilung des Teams', 'Répartition des honoraires de l’équipe'],
            'NAV.SURGERY_MASTER_DATA' => ['Anagrafiche della clinica', 'Clinic master data', 'Stammdaten der Klinik', 'Données de référence de la clinique'],
            'NAV.SURGERY_DOCTOR_PORTAL' => ['Portale medici', 'Doctor portal', 'Ärzteportal', 'Portail des médecins'],
            'PAGE_TITLE.SURGERY_DASHBOARD' => ['Scrivania della clinica chirurgica', 'Surgery clinic dashboard', 'Übersicht des Operationszentrums', 'Tableau de bord de la clinique chirurgicale'],
            'PAGE_TITLE.SURGERY_BOARD' => ['Tabellone sinottico del blocco operatorio', 'Synoptic board of the operating block', 'Synoptische Übersicht des Operationstrakts', 'Tableau synoptique du bloc opératoire'],
            'PAGE_TITLE.SURGERY_REGISTRY' => ['Registro operatorio e checklist OMS', 'Operative registry and WHO checklist', 'Operationsregister und WHO-Checkliste', 'Registre opératoire et checklist OMS'],
            'PAGE_TITLE.SURGERY_BILLING' => ['Centro di fatturazione e flussi regolatori', 'Billing and regulatory export center', 'Abrechnungs- und Datenaustauschzentrum', 'Centre de facturation et d’échanges réglementaires'],
            'PAGE_TITLE.SURGERY_FEES' => ['Riparto compensi dell’équipe medica', 'Medical team fee splitting', 'Honorarverteilung des Ärzteteams', 'Répartition des honoraires de l’équipe médicale'],
            'PAGE_TITLE.SURGERY_MASTER_DATA' => ['Anagrafiche della clinica', 'Clinic master data', 'Stammdaten der Klinik', 'Données de référence de la clinique'],
            'PAGE_TITLE.SURGERY_DOCTOR_PORTAL' => ['Portale medici: interventi e compensi', 'Doctor portal: surgeries and fees', 'Ärzteportal: Eingriffe und Honorare', 'Portail des médecins : interventions et honoraires'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'SURGERY.UI.btn.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'SURGERY.UI.btn.billing' => ['Fatturazione', 'Billing', 'Abrechnung', 'Facturation'],
            'SURGERY.UI.btn.book' => ['Prenota', 'Book', 'Buchen', 'Réserver'],
            'SURGERY.UI.btn.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'SURGERY.UI.btn.cancelProcedure' => ['Annulla intervento', 'Cancel procedure', 'Eingriff stornieren', 'Annuler l’intervention'],
            'SURGERY.UI.btn.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'SURGERY.UI.btn.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'SURGERY.UI.btn.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'SURGERY.UI.btn.move' => ['Sposta', 'Move', 'Verschieben', 'Déplacer'],
            'SURGERY.UI.btn.no' => ['No', 'No', 'Nein', 'Non'],
            'SURGERY.UI.btn.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'SURGERY.UI.btn.registry' => ['Sala operatoria', 'Operating room', 'Operationssaal', 'Salle d’opération'],
            'SURGERY.UI.btn.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'SURGERY.UI.btn.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'SURGERY.UI.btn.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'SURGERY.UI.feedback.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
            'SURGERY.UI.resource.operating_room' => ['Sala operatoria', 'Operating room', 'Operationssaal', 'Salle d’opération'],
            'SURGERY.UI.resource.recovery_bed' => ['Posto di risveglio', 'Recovery bed', 'Aufwachplatz', 'Lit de réveil'],
            'SURGERY.UI.resource.lead_surgeon_id' => ['Primo operatore', 'Lead surgeon', 'Operateur', 'Chirurgien principal'],
            'SURGERY.UI.resource.assistant_surgeon_id' => ['Aiuto chirurgo', 'Assistant surgeon', 'Assistenzarzt', 'Aide opératoire'],
            'SURGERY.UI.resource.anesthesiologist_id' => ['Anestesista', 'Anaesthesiologist', 'Anästhesist', 'Anesthésiste'],
            'SURGERY.UI.resource.scrub_nurse_id' => ['Ferrista', 'Scrub nurse', 'Instrumentierende Pflegefachperson', 'Instrumentiste'],
            'SURGERY.UI.resource.kit' => ['Kit ferri sterili', 'Sterile instrument kit', 'Steriles Instrumentenset', 'Kit d’instruments stériles'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'SURGERY.UI.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'SURGERY.UI.field.anesthesiologist' => ['Anestesista', 'Anaesthesiologist', 'Anästhesist', 'Anesthésiste'],
            'SURGERY.UI.field.assistantSurgeon' => ['Aiuto chirurgo', 'Assistant surgeon', 'Assistenzarzt', 'Aide opératoire'],
            'SURGERY.UI.field.billableAmount' => ['Importo fatturabile', 'Billable amount', 'Verrechenbarer Betrag', 'Montant facturable'],
            'SURGERY.UI.field.canton' => ['Cantone', 'Canton', 'Kanton', 'Canton'],
            'SURGERY.UI.field.capabilities' => ['Dotazioni', 'Equipment capabilities', 'Ausstattung', 'Équipements'],
            'SURGERY.UI.field.careSetting' => ['Regime di cura', 'Care setting', 'Behandlungsart', 'Régime de soins'],
            'SURGERY.UI.field.ceilingAmount' => ['Massimale', 'Ceiling', 'Höchstbetrag', 'Plafond'],
            'SURGERY.UI.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'SURGERY.UI.field.consignment' => ['Conto deposito', 'Consignment', 'Kommission', 'Dépôt-vente'],
            'SURGERY.UI.field.copayPercent' => ['Scoperto (%)', 'Co-pay (%)', 'Selbstbehalt (%)', 'Quote-part (%)'],
            'SURGERY.UI.field.coveragePercent' => ['Quota coperta (%)', 'Covered quota (%)', 'Gedeckter Anteil (%)', 'Part couverte (%)'],
            'SURGERY.UI.field.deductMaterials' => ['Detrai i materiali', 'Deduct materials', 'Material abziehen', 'Déduire le matériel'],
            'SURGERY.UI.field.deductRoomRental' => ['Detrai l’affitto sala', 'Deduct room rental', 'Saalmiete abziehen', 'Déduire la location de salle'],
            'SURGERY.UI.field.deductibleAmount' => ['Franchigia', 'Deductible', 'Franchise', 'Franchise'],
            'SURGERY.UI.field.deviceName' => ['Dispositivo', 'Device', 'Produkt', 'Dispositif'],
            'SURGERY.UI.field.durationMinutes' => ['Durata (minuti)', 'Duration (minutes)', 'Dauer (Minuten)', 'Durée (minutes)'],
            'SURGERY.UI.field.email' => ['E-mail', 'E-mail', 'E-Mail', 'E-mail'],
            'SURGERY.UI.field.expiryDate' => ['Scadenza', 'Expiry date', 'Verfallsdatum', 'Date de péremption'],
            'SURGERY.UI.field.feeRole' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'SURGERY.UI.field.gln' => ['GLN', 'GLN', 'GLN', 'GLN'],
            'SURGERY.UI.field.gtin' => ['GTIN', 'GTIN', 'GTIN', 'GTIN'],
            'SURGERY.UI.field.instrumentCount' => ['Numero di strumenti', 'Instrument count', 'Anzahl Instrumente', 'Nombre d’instruments'],
            'SURGERY.UI.field.jurisdiction' => ['Giurisdizione', 'Jurisdiction', 'Rechtsordnung', 'Juridiction'],
            'SURGERY.UI.field.kit' => ['Kit ferri sterili', 'Sterile instrument kit', 'Steriles Instrumentenset', 'Kit d’instruments stériles'],
            'SURGERY.UI.field.leadSurgeon' => ['Primo operatore', 'Lead surgeon', 'Operateur', 'Chirurgien principal'],
            'SURGERY.UI.field.licenseNumber' => ['Numero di albo', 'Licence number', 'Berufsnummer', 'Numéro de licence'],
            'SURGERY.UI.field.lotNumber' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'SURGERY.UI.field.manufacturer' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'SURGERY.UI.field.materials' => ['Materiali di consumo', 'Consumable materials', 'Verbrauchsmaterial', 'Matériel de consommation'],
            'SURGERY.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'SURGERY.UI.field.operatingRoom' => ['Sala operatoria', 'Operating room', 'Operationssaal', 'Salle d’opération'],
            'SURGERY.UI.field.patientBirthDate' => ['Data di nascita del paziente', 'Patient birth date', 'Geburtsdatum der Patientin oder des Patienten', 'Date de naissance du patient'],
            'SURGERY.UI.field.patientInsuranceNumber' => ['Numero assicurativo o CF', 'Insurance number or tax code', 'Versichertennummer oder Steuernummer', 'Numéro d’assuré ou code fiscal'],
            'SURGERY.UI.field.patientName' => ['Paziente', 'Patient', 'Patientin oder Patient', 'Patient'],
            'SURGERY.UI.field.payerType' => ['Tipo di pagatore', 'Payer type', 'Art des Kostenträgers', 'Type de payeur'],
            'SURGERY.UI.field.prepMinutes' => ['Preparazione (minuti)', 'Preparation (minutes)', 'Vorbereitung (Minuten)', 'Préparation (minutes)'],
            'SURGERY.UI.field.procedureName' => ['Intervento', 'Procedure', 'Eingriff', 'Intervention'],
            'SURGERY.UI.field.quantityOnHand' => ['Giacenza', 'Quantity on hand', 'Bestand', 'Stock'],
            'SURGERY.UI.field.recoveryBed' => ['Posto di risveglio', 'Recovery bed', 'Aufwachplatz', 'Lit de réveil'],
            'SURGERY.UI.field.recoveryMinutes' => ['Degenza in risveglio (minuti)', 'Recovery stay (minutes)', 'Aufenthalt im Aufwachraum (Minuten)', 'Séjour en réveil (minutes)'],
            'SURGERY.UI.field.role' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'SURGERY.UI.field.roomRental' => ['Affitto sala', 'Room rental', 'Saalmiete', 'Location de salle'],
            'SURGERY.UI.field.roomType' => ['Tipo di locale', 'Room type', 'Raumtyp', 'Type de local'],
            'SURGERY.UI.field.ruleType' => ['Tipo di regola', 'Rule type', 'Regeltyp', 'Type de règle'],
            'SURGERY.UI.field.ruleValue' => ['Valore (% o tariffa fissa)', 'Value (% or fixed tariff)', 'Wert (% oder fester Tarif)', 'Valeur (% ou tarif fixe)'],
            'SURGERY.UI.field.sanitizationMinutes' => ['Sanificazione (minuti)', 'Sanitisation (minutes)', 'Desinfektion (Minuten)', 'Désinfection (minutes)'],
            'SURGERY.UI.field.scrubNurse' => ['Ferrista', 'Scrub nurse', 'Instrumentierende Pflegefachperson', 'Instrumentiste'],
            'SURGERY.UI.field.serialNumber' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'SURGERY.UI.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'SURGERY.UI.field.sterileUntil' => ['Sterile fino al', 'Sterile until', 'Steril bis', 'Stérile jusqu’au'],
            'SURGERY.UI.field.structureCode' => ['Codice struttura (SDO / ASA)', 'Structure code (SDO / ASA)', 'Strukturcode (SDO / ASA)', 'Code structure (SDO / ASA)'],
            'SURGERY.UI.field.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'SURGERY.UI.field.surgeryStart' => ['Inizio intervento', 'Surgery start', 'Beginn des Eingriffs', 'Début de l’intervention'],
            'SURGERY.UI.field.tariffCode' => ['Codice tariffa', 'Tariff code', 'Tarifcode', 'Code tarifaire'],
            'SURGERY.UI.field.tariffSystem' => ['Sistema tariffario', 'Tariff system', 'Tarifsystem', 'Système tarifaire'],
            'SURGERY.UI.field.turnoverMinutes' => ['Turnover (minuti)', 'Turnover (minutes)', 'Wechselzeit (Minuten)', 'Rotation (minutes)'],
            'SURGERY.UI.field.unitCost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'SURGERY.UI.field.userId' => ['Utente del portale', 'Portal user', 'Portalbenutzer', 'Utilisateur du portail'],
            'SURGERY.UI.field.zsrNumber' => ['Numero ZSR', 'ZSR number', 'ZSR-Nummer', 'Numéro ZSR'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'SURGERY.UI.dashboard.subtitle' => ['Interventi del giorno, kit da sterilizzare, crediti e compensi da liquidare', 'Procedures of the day, kits to sterilise, claims and fees to settle', 'Eingriffe des Tages, zu sterilisierende Sets, Forderungen und auszuzahlende Honorare', 'Interventions du jour, kits à stériliser, créances et honoraires à régler'],
            'SURGERY.UI.dashboard.today' => ['Interventi di oggi', 'Procedures today', 'Eingriffe heute', 'Interventions aujourd’hui'],
            'SURGERY.UI.dashboard.inSurgery' => ['In sala ora', 'In surgery now', 'Jetzt im Operationssaal', 'En salle maintenant'],
            'SURGERY.UI.dashboard.kitsToSterilize' => ['Kit da sterilizzare', 'Kits to sterilise', 'Zu sterilisierende Sets', 'Kits à stériliser'],
            'SURGERY.UI.dashboard.kitsExpiring' => ['Kit in scadenza', 'Kits expiring', 'Ablaufende Sets', 'Kits bientôt périmés'],
            'SURGERY.UI.dashboard.draftClaims' => ['Crediti in bozza', 'Draft claims', 'Forderungen im Entwurf', 'Créances en brouillon'],
            'SURGERY.UI.dashboard.liquidatableFees' => ['Compensi liquidabili', 'Fees payable now', 'Auszahlbare Honorare', 'Honoraires payables'],
            'SURGERY.UI.dashboard.narcoticsToday' => ['Stupefacenti oggi', 'Narcotics today', 'Betäubungsmittel heute', 'Stupéfiants aujourd’hui'],
            'SURGERY.UI.dashboard.procedures' => ['Interventi', 'Procedures', 'Eingriffe', 'Interventions'],
            'SURGERY.UI.dashboard.search' => ['Cerca per codice, riferimento o intervento', 'Search by code, reference or procedure', 'Suche nach Code, Referenz oder Eingriff', 'Rechercher par code, référence ou intervention'],
            'SURGERY.UI.dashboard.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'SURGERY.UI.dashboard.code' => ['Codice', 'Code', 'Code', 'Code'],
            'SURGERY.UI.dashboard.procedure' => ['Intervento', 'Procedure', 'Eingriff', 'Intervention'],
            'SURGERY.UI.dashboard.when' => ['Quando', 'When', 'Wann', 'Quand'],
            'SURGERY.UI.dashboard.room' => ['Sala', 'Room', 'Saal', 'Salle'],
            'SURGERY.UI.dashboard.surgeon' => ['Primo operatore', 'Lead surgeon', 'Operateur', 'Chirurgien principal'],
            'SURGERY.UI.dashboard.empty' => ['Nessun intervento trovato.', 'No procedure found.', 'Kein Eingriff gefunden.', 'Aucune intervention trouvée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function board(): array
    {
        return [
            'SURGERY.UI.board.subtitle' => ['Sale operatorie e posti di risveglio sulle ore del giorno', 'Operating rooms and recovery beds over the hours of the day', 'Operationssäle und Aufwachplätze über die Stunden des Tages', 'Salles d’opération et lits de réveil sur les heures de la journée'],
            'SURGERY.UI.board.date' => ['Giorno', 'Day', 'Tag', 'Jour'],
            'SURGERY.UI.board.prevDay' => ['Giorno precedente', 'Previous day', 'Vorheriger Tag', 'Jour précédent'],
            'SURGERY.UI.board.nextDay' => ['Giorno successivo', 'Next day', 'Nächster Tag', 'Jour suivant'],
            'SURGERY.UI.board.today' => ['Oggi', 'Today', 'Heute', 'Aujourd’hui'],
            'SURGERY.UI.board.newProcedure' => ['Nuovo intervento', 'New procedure', 'Neuer Eingriff', 'Nouvelle intervention'],
            'SURGERY.UI.board.noRooms' => ['Nessuna sala o posto di risveglio attivo: creali nelle anagrafiche.', 'No active room or recovery bed: create them in the master data.', 'Kein aktiver Saal oder Aufwachplatz: Legen Sie sie in den Stammdaten an.', 'Aucune salle ou lit de réveil actif : créez-les dans les données de référence.'],
            'SURGERY.UI.schedule.titleNew' => ['Prenota un intervento', 'Book a procedure', 'Eingriff buchen', 'Réserver une intervention'],
            'SURGERY.UI.schedule.titleMove' => ['Sposta la prenotazione', 'Move the booking', 'Buchung verschieben', 'Déplacer la réservation'],
            'SURGERY.UI.schedule.availability' => ['Disponibilità in tempo reale', 'Real-time availability', 'Verfügbarkeit in Echtzeit', 'Disponibilité en temps réel'],
            'SURGERY.UI.schedule.availabilityHint' => ['Compila orario, sala, équipe e kit: la disponibilità viene verificata subito.', 'Fill in time, room, team and kit: the availability is checked at once.', 'Füllen Sie Zeit, Saal, Team und Set aus: die Verfügbarkeit wird sofort geprüft.', 'Renseignez l’heure, la salle, l’équipe et le kit : la disponibilité est vérifiée aussitôt.'],
            'SURGERY.UI.schedule.available' => ['Tutte le risorse sono disponibili.', 'All the resources are available.', 'Alle Ressourcen sind verfügbar.', 'Toutes les ressources sont disponibles.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function registry(): array
    {
        return [
            'SURGERY.UI.registry.tabChecklist' => ['Checklist OMS e conteggi', 'WHO checklist and counts', 'WHO-Checkliste und Zählungen', 'Checklist OMS et comptages'],
            'SURGERY.UI.registry.tabAnesthesia' => ['Scheda anestesiologica', 'Anaesthesia chart', 'Anästhesieprotokoll', 'Feuille d’anesthésie'],
            'SURGERY.UI.registry.tabDrugs' => ['Farmaci e stupefacenti', 'Drugs and narcotics', 'Medikamente und Betäubungsmittel', 'Médicaments et stupéfiants'],
            'SURGERY.UI.registry.tabImplants' => ['Impianti e UDI', 'Implants and UDI', 'Implantate und UDI', 'Implants et UDI'],
            'SURGERY.UI.registry.checkIn' => ['Accetta il paziente', 'Check in the patient', 'Patient aufnehmen', 'Accueillir le patient'],
            'SURGERY.UI.registry.incision' => ['Inizia l’incisione cutanea', 'Start the skin incision', 'Hautschnitt beginnen', 'Commencer l’incision cutanée'],
            'SURGERY.UI.registry.close' => ['Chiudi l’intervento', 'Close the procedure', 'Eingriff abschliessen', 'Clôturer l’intervention'],
            'SURGERY.UI.registry.counts' => ['Conteggio garze e strumenti', 'Gauze and instrument count', 'Kompressen- und Instrumentenzählung', 'Comptage des compresses et instruments'],
            'SURGERY.UI.registry.countsState' => ['Iniziale: {gauzeInitial} garze, {instrumentsInitial} strumenti. Finale: {gauzeFinal} garze, {instrumentsFinal} strumenti.', 'Initial: {gauzeInitial} gauze, {instrumentsInitial} instruments. Final: {gauzeFinal} gauze, {instrumentsFinal} instruments.', 'Anfang: {gauzeInitial} Kompressen, {instrumentsInitial} Instrumente. Schluss: {gauzeFinal} Kompressen, {instrumentsFinal} Instrumente.', 'Initial : {gauzeInitial} compresses, {instrumentsInitial} instruments. Final : {gauzeFinal} compresses, {instrumentsFinal} instruments.'],
            'SURGERY.UI.registry.countStage' => ['Conteggio', 'Count', 'Zählung', 'Comptage'],
            'SURGERY.UI.registry.stageInitial' => ['Iniziale', 'Initial', 'Anfang', 'Initial'],
            'SURGERY.UI.registry.stageFinal' => ['Finale', 'Final', 'Schluss', 'Final'],
            'SURGERY.UI.registry.gauze' => ['Garze', 'Gauze', 'Kompressen', 'Compresses'],
            'SURGERY.UI.registry.instruments' => ['Strumenti', 'Instruments', 'Instrumente', 'Instruments'],
            'SURGERY.UI.registry.saveCounts' => ['Registra il conteggio', 'Record the count', 'Zählung erfassen', 'Enregistrer le comptage'],
            'SURGERY.UI.registry.countsMismatch' => ['Il conteggio finale non corrisponde: differenza di {gauze} garze e {instruments} strumenti. Sign-Out e chiusura sono bloccati.', 'The final count does not match: difference of {gauze} gauze and {instruments} instruments. Sign-Out and closure are blocked.', 'Die Schlusszählung stimmt nicht überein: Differenz von {gauze} Kompressen und {instruments} Instrumenten. Sign-Out und Abschluss sind gesperrt.', 'Le comptage final ne correspond pas : écart de {gauze} compresses et {instruments} instruments. Le Sign-Out et la clôture sont bloqués.'],
            'SURGERY.UI.registry.countsOk' => ['I conteggi finale e iniziale corrispondono.', 'The final and the initial counts match.', 'Schluss- und Anfangszählung stimmen überein.', 'Les comptages final et initial correspondent.'],
            'SURGERY.UI.checklist.mandatory' => ['obbligatoria', 'mandatory', 'obligatorisch', 'obligatoire'],
            'SURGERY.UI.checklist.sign' => ['Firma {phase}', 'Sign {phase}', '{phase} unterzeichnen', 'Signer {phase}'],
            'SURGERY.UI.checklist.signed' => ['Fase firmata', 'Phase signed', 'Phase unterzeichnet', 'Phase signée'],
            'SURGERY.UI.checklist.blocked.status' => ['La fase non può essere firmata nello stato attuale dell’intervento: segui l’ordine Sign-In, Time-Out, Sign-Out.', 'The phase cannot be signed in the current state of the procedure: follow the order Sign-In, Time-Out, Sign-Out.', 'Die Phase kann im aktuellen Zustand des Eingriffs nicht unterzeichnet werden: Reihenfolge Sign-In, Time-Out, Sign-Out einhalten.', 'La phase ne peut pas être signée dans l’état actuel de l’intervention : suivez l’ordre Sign-In, Time-Out, Sign-Out.'],
            'SURGERY.UI.checklist.blocked.mandatory' => ['Conferma tutte le voci obbligatorie prima di firmare (ne mancano {count}).', 'Confirm every mandatory item before signing ({count} missing).', 'Bestätigen Sie alle obligatorischen Punkte vor dem Unterzeichnen ({count} fehlen).', 'Confirmez tous les points obligatoires avant de signer ({count} manquants).'],
            'SURGERY.UI.checklist.blocked.counts' => ['Il Sign-Out è bloccato: i conteggi di garze e strumenti non corrispondono.', 'The Sign-Out is blocked: the gauze and instrument counts do not match.', 'Das Sign-Out ist gesperrt: die Zählungen von Kompressen und Instrumenten stimmen nicht überein.', 'Le Sign-Out est bloqué : les comptages de compresses et d’instruments ne correspondent pas.'],
            'SURGERY.UI.checklist.blocked.completed' => ['Questa fase è già stata firmata.', 'This phase was already signed.', 'Diese Phase wurde bereits unterzeichnet.', 'Cette phase a déjà été signée.'],
            'SURGERY.UI.anesthesia.asaClass' => ['Classe ASA', 'ASA class', 'ASA-Klasse', 'Classe ASA'],
            'SURGERY.UI.anesthesia.technique' => ['Tecnica anestesiologica', 'Anaesthesia technique', 'Anästhesietechnik', 'Technique d’anesthésie'],
            'SURGERY.UI.anesthesia.airway' => ['Gestione delle vie aeree', 'Airway management', 'Atemwegsmanagement', 'Gestion des voies aériennes'],
            'SURGERY.UI.anesthesia.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'SURGERY.UI.anesthesia.vitals' => ['Parametri vitali', 'Vital signs', 'Vitalzeichen', 'Signes vitaux'],
            'SURGERY.UI.anesthesia.at' => ['Ora', 'Time', 'Zeit', 'Heure'],
            'SURGERY.UI.anesthesia.heartRate' => ['Frequenza cardiaca', 'Heart rate', 'Herzfrequenz', 'Fréquence cardiaque'],
            'SURGERY.UI.anesthesia.systolic' => ['Pressione sistolica', 'Systolic pressure', 'Systolischer Druck', 'Pression systolique'],
            'SURGERY.UI.anesthesia.diastolic' => ['Pressione diastolica', 'Diastolic pressure', 'Diastolischer Druck', 'Pression diastolique'],
            'SURGERY.UI.anesthesia.spo2' => ['SpO2 (%)', 'SpO2 (%)', 'SpO2 (%)', 'SpO2 (%)'],
            'SURGERY.UI.anesthesia.temperature' => ['Temperatura (°C)', 'Temperature (°C)', 'Temperatur (°C)', 'Température (°C)'],
            'SURGERY.UI.anesthesia.addVital' => ['Aggiungi rilevazione', 'Add reading', 'Messwert hinzufügen', 'Ajouter une mesure'],
            'SURGERY.UI.anesthesia.save' => ['Salva la scheda anestesiologica', 'Save the anaesthesia chart', 'Anästhesieprotokoll speichern', 'Enregistrer la feuille d’anesthésie'],
            'SURGERY.UI.drug.name' => ['Farmaco', 'Drug', 'Medikament', 'Médicament'],
            'SURGERY.UI.drug.atc' => ['Codice ATC', 'ATC code', 'ATC-Code', 'Code ATC'],
            'SURGERY.UI.drug.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'SURGERY.UI.drug.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'SURGERY.UI.drug.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'SURGERY.UI.drug.route' => ['Via di somministrazione', 'Route', 'Applikationsweg', 'Voie d’administration'],
            'SURGERY.UI.drug.administeredBy' => ['Somministrato da', 'Given by', 'Verabreicht von', 'Administré par'],
            'SURGERY.UI.drug.witness' => ['Testimone', 'Witness', 'Zeuge', 'Témoin'],
            'SURGERY.UI.drug.narcotic' => ['Stupefacente', 'Narcotic', 'Betäubungsmittel', 'Stupéfiant'],
            'SURGERY.UI.drug.log' => ['Registra la somministrazione', 'Record the administration', 'Verabreichung erfassen', 'Enregistrer l’administration'],
            'SURGERY.UI.drug.witnessRequired' => ['Uno stupefacente richiede un testimone diverso da chi lo somministra.', 'A narcotic needs a witness other than the person who gives it.', 'Ein Betäubungsmittel braucht einen anderen Zeugen als die verabreichende Person.', 'Un stupéfiant nécessite un témoin autre que la personne qui l’administre.'],
            'SURGERY.UI.drug.registerNumber' => ['N. registro', 'Register no.', 'Registernr.', 'N° de registre'],
            'SURGERY.UI.drug.register' => ['Registro stupefacenti', 'Narcotics register', 'Betäubungsmittelkontrolle', 'Registre des stupéfiants'],
            'SURGERY.UI.drug.loadRegister' => ['Carica il registro', 'Load the register', 'Register laden', 'Charger le registre'],
            'SURGERY.UI.udi.scan' => ['Scansiona il codice a barre UDI (il lettore termina con Invio)', 'Scan the UDI barcode (the scanner ends with Enter)', 'UDI-Barcode scannen (der Scanner schliesst mit Enter ab)', 'Scannez le code-barres UDI (le lecteur termine par Entrée)'],
            'SURGERY.UI.udi.invalid' => ['Codice non riconosciuto come UDI GS1: deve iniziare con (01) o 01 e il GTIN di 14 cifre.', 'Code not recognised as a GS1 UDI: it must start with (01) or 01 and the 14 digit GTIN.', 'Code nicht als GS1-UDI erkannt: er muss mit (01) oder 01 und der 14-stelligen GTIN beginnen.', 'Code non reconnu comme UDI GS1 : il doit commencer par (01) ou 01 et le GTIN à 14 chiffres.'],
            'SURGERY.UI.udi.gtin' => ['GTIN {gtin}', 'GTIN {gtin}', 'GTIN {gtin}', 'GTIN {gtin}'],
            'SURGERY.UI.udi.log' => ['Registra l’impianto', 'Log the implant', 'Implantat erfassen', 'Enregistrer l’implant'],
            'SURGERY.UI.udi.onlyInSurgery' => ['Gli impianti si registrano solo durante l’intervento, dopo l’incisione.', 'Implants are logged only during the surgery, after the incision.', 'Implantate werden nur während des Eingriffs nach dem Hautschnitt erfasst.', 'Les implants ne sont enregistrés que pendant l’intervention, après l’incision.'],
            'SURGERY.UI.udi.logged' => ['Impianto registrato: {device}, lotto {lot}. La giacenza è stata scalata.', 'Implant logged: {device}, lot {lot}. The stock was deducted.', 'Implantat erfasst: {device}, Charge {lot}. Der Bestand wurde abgebucht.', 'Implant enregistré : {device}, lot {lot}. Le stock a été déduit.'],
            'SURGERY.UI.udi.device' => ['Dispositivo', 'Device', 'Produkt', 'Dispositif'],
            'SURGERY.UI.udi.gtinLabel' => ['GTIN', 'GTIN', 'GTIN', 'GTIN'],
            'SURGERY.UI.udi.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'SURGERY.UI.udi.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'SURGERY.UI.udi.expiry' => ['Scadenza', 'Expiry', 'Verfall', 'Péremption'],
            'SURGERY.UI.udi.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function billing(): array
    {
        return [
            'SURGERY.UI.billing.total' => ['Importo dell’episodio', 'Episode amount', 'Betrag der Behandlung', 'Montant de l’épisode'],
            'SURGERY.UI.billing.calculateFees' => ['Calcola il riparto dei compensi', 'Calculate the fee split', 'Honorarverteilung berechnen', 'Calculer la répartition des honoraires'],
            'SURGERY.UI.billing.configurator' => ['Ripartizione tra cassa malati, assicurazione integrativa e paziente', 'Split between health insurance, supplementary cover and patient', 'Aufteilung auf Krankenkasse, Zusatzversicherung und Patient', 'Répartition entre assurance maladie, complémentaire et patient'],
            'SURGERY.UI.billing.payer' => ['Pagatore {n}', 'Payer {n}', 'Kostenträger {n}', 'Payeur {n}'],
            'SURGERY.UI.billing.coveragePercent' => ['Quota coperta (%)', 'Covered quota (%)', 'Gedeckter Anteil (%)', 'Part couverte (%)'],
            'SURGERY.UI.billing.deductible' => ['Franchigia residua', 'Remaining deductible', 'Restfranchise', 'Franchise restante'],
            'SURGERY.UI.billing.copayPercent' => ['Scoperto (%)', 'Co-pay (%)', 'Selbstbehalt (%)', 'Quote-part (%)'],
            'SURGERY.UI.billing.ceiling' => ['Massimale residuo', 'Remaining ceiling', 'Restlicher Höchstbetrag', 'Plafond restant'],
            'SURGERY.UI.billing.addPayer' => ['Aggiungi pagatore', 'Add payer', 'Kostenträger hinzufügen', 'Ajouter un payeur'],
            'SURGERY.UI.billing.saveSplit' => ['Salva la ripartizione', 'Save the split', 'Aufteilung speichern', 'Enregistrer la répartition'],
            'SURGERY.UI.billing.payerName' => ['Pagatore', 'Payer', 'Kostenträger', 'Payeur'],
            'SURGERY.UI.billing.covered' => ['Coperto', 'Covered', 'Gedeckt', 'Couvert'],
            'SURGERY.UI.billing.deductibleShort' => ['Franchigia', 'Deductible', 'Franchise', 'Franchise'],
            'SURGERY.UI.billing.copay' => ['Scoperto', 'Co-pay', 'Selbstbehalt', 'Quote-part'],
            'SURGERY.UI.billing.excess' => ['Oltre massimale e non coperto', 'Over ceiling and uncovered', 'Über Höchstbetrag und ungedeckt', 'Au-delà du plafond et non couvert'],
            'SURGERY.UI.billing.patient' => ['Paziente', 'Patient', 'Patient', 'Patient'],
            'SURGERY.UI.billing.insurerTotal' => ['Totale a carico dei pagatori', 'Total paid by the payers', 'Total zulasten der Kostenträger', 'Total à la charge des payeurs'],
            'SURGERY.UI.billing.patientBalance' => ['Saldo a carico del paziente', 'Patient balance', 'Saldo zulasten des Patienten', 'Solde à la charge du patient'],
            'SURGERY.UI.billing.claims' => ['Crediti dell’episodio', 'Claims of the episode', 'Forderungen der Behandlung', 'Créances de l’épisode'],
            'SURGERY.UI.billing.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'SURGERY.UI.billing.contact' => ['Contatto di fatturazione', 'Billing contact', 'Rechnungskontakt', 'Contact de facturation'],
            'SURGERY.UI.billing.contactPlaceholder' => ['Cerca il pagatore', 'Search the payer', 'Kostenträger suchen', 'Rechercher le payeur'],
            'SURGERY.UI.billing.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'SURGERY.UI.billing.invoice' => ['Crea le fatture dei crediti', 'Create the claim invoices', 'Rechnungen der Forderungen erstellen', 'Créer les factures des créances'],
            'SURGERY.UI.billing.invoiceHint' => ['Le fatture si creano a intervento concluso.', 'The invoices are created once the procedure is completed.', 'Die Rechnungen werden nach Abschluss des Eingriffs erstellt.', 'Les factures sont créées une fois l’intervention terminée.'],
            'SURGERY.UI.billing.exportCenter' => ['Flussi regolatori', 'Regulatory flows', 'Regulatorischer Datenaustausch', 'Flux réglementaires'],
            'SURGERY.UI.billing.flow' => ['Flusso', 'Flow', 'Datenaustausch', 'Flux'],
            'SURGERY.UI.billing.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'SURGERY.UI.billing.paymentTraceable' => ['Pagamento tracciabile', 'Traceable payment', 'Nachvollziehbare Zahlung', 'Paiement traçable'],
            'SURGERY.UI.billing.patientOpposition' => ['Opposizione del paziente all’uso dei dati', 'Patient opposition to the use of the data', 'Widerspruch des Patienten gegen die Datennutzung', 'Opposition du patient à l’usage des données'],
            'SURGERY.UI.billing.generate' => ['Genera il flusso', 'Generate the flow', 'Datenaustausch erzeugen', 'Générer le flux'],
            'SURGERY.UI.billing.checksum' => ['Impronta SHA-256', 'SHA-256 checksum', 'SHA-256-Prüfsumme', 'Empreinte SHA-256'],
            'SURGERY.UI.billing.profile' => ['Identificativi della struttura', 'Identifiers of the structure', 'Kennungen der Einrichtung', 'Identifiants de la structure'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fees(): array
    {
        return [
            'SURGERY.UI.fees.subtitle' => ['Quote maturate, incassate, liquidate e liquidabili per medico', 'Accrued, collected, settled and payable shares per doctor', 'Aufgelaufene, eingegangene, ausbezahlte und auszahlbare Anteile pro Arzt', 'Parts acquises, encaissées, réglées et payables par médecin'],
            'SURGERY.UI.fees.reconcile' => ['Riconcilia con gli incassi', 'Reconcile with the payments', 'Mit den Zahlungen abgleichen', 'Rapprocher des encaissements'],
            'SURGERY.UI.fees.reconcileHint' => ['Un compenso è liquidabile solo per la parte effettivamente incassata sulle fatture.', 'A fee is payable only for the part actually collected on the invoices.', 'Ein Honorar ist nur für den tatsächlich auf den Rechnungen eingegangenen Teil auszahlbar.', 'Un honoraire n’est payable que pour la part réellement encaissée sur les factures.'],
            'SURGERY.UI.fees.tabOverview' => ['Panoramica', 'Overview', 'Übersicht', 'Aperçu'],
            'SURGERY.UI.fees.tabSplits' => ['Quote per intervento', 'Shares per procedure', 'Anteile pro Eingriff', 'Parts par intervention'],
            'SURGERY.UI.fees.tabSettlements' => ['Estratti di liquidazione', 'Settlement statements', 'Auszahlungsabrechnungen', 'Relevés de règlement'],
            'SURGERY.UI.fees.tabRules' => ['Regole di riparto', 'Split rules', 'Verteilregeln', 'Règles de répartition'],
            'SURGERY.UI.fees.party' => ['Parte', 'Party', 'Beteiligter', 'Partie'],
            'SURGERY.UI.fees.accrued' => ['Maturato', 'Accrued', 'Aufgelaufen', 'Acquis'],
            'SURGERY.UI.fees.collected' => ['Incassato', 'Collected', 'Eingegangen', 'Encaissé'],
            'SURGERY.UI.fees.pending' => ['In attesa di incasso', 'Awaiting collection', 'Inkasso ausstehend', 'En attente d’encaissement'],
            'SURGERY.UI.fees.settled' => ['Liquidato', 'Settled', 'Ausbezahlt', 'Réglé'],
            'SURGERY.UI.fees.liquidatable' => ['Liquidabile ora', 'Payable now', 'Jetzt auszahlbar', 'Payable maintenant'],
            'SURGERY.UI.fees.settle' => ['Liquida', 'Settle', 'Auszahlen', 'Régler'],
            'SURGERY.UI.fees.procedure' => ['Intervento', 'Procedure', 'Eingriff', 'Intervention'],
            'SURGERY.UI.fees.collection' => ['Incasso', 'Collection', 'Inkasso', 'Encaissement'],
            'SURGERY.UI.fees.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'SURGERY.UI.fees.statement' => ['Estratto', 'Statement', 'Abrechnung', 'Relevé'],
            'SURGERY.UI.fees.settledOn' => ['Liquidato il', 'Settled on', 'Ausbezahlt am', 'Réglé le'],
            'SURGERY.UI.fees.total' => ['Totale', 'Total', 'Total', 'Total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function master(): array
    {
        return [
            'SURGERY.UI.master.subtitle' => ['Sale e posti di risveglio, personale, kit, convenzioni e giacenze di impianti', 'Rooms and recovery beds, staff, kits, conventions and implant stock', 'Säle und Aufwachplätze, Personal, Sets, Konventionen und Implantatbestände', 'Salles et lits de réveil, personnel, kits, conventions et stocks d’implants'],
            'SURGERY.UI.master.tab.rooms' => ['Sale e posti di risveglio', 'Rooms and recovery beds', 'Säle und Aufwachplätze', 'Salles et lits de réveil'],
            'SURGERY.UI.master.tab.staff' => ['Personale', 'Staff', 'Personal', 'Personnel'],
            'SURGERY.UI.master.tab.kits' => ['Kit ferri sterili', 'Sterile instrument kits', 'Sterile Instrumentensets', 'Kits d’instruments stériles'],
            'SURGERY.UI.master.tab.payer-conventions' => ['Convenzioni dei pagatori', 'Payer conventions', 'Konventionen der Kostenträger', 'Conventions des payeurs'],
            'SURGERY.UI.master.tab.stock-lots' => ['Giacenze impianti (UDI)', 'Implant stock (UDI)', 'Implantatbestand (UDI)', 'Stock d’implants (UDI)'],
            'SURGERY.UI.master.formTitle' => ['Anagrafica', 'Record', 'Datensatz', 'Fiche'],
            'SURGERY.UI.master.confirmDelete' => ['Eliminare questo record?', 'Delete this record?', 'Diesen Datensatz löschen?', 'Supprimer cet enregistrement ?'],
            'SURGERY.UI.master.global' => ['Riferimento globale', 'Global reference', 'Globale Referenz', 'Référence globale'],
            'SURGERY.UI.master.sterilize' => ['Sterilizza', 'Sterilise', 'Sterilisieren', 'Stériliser'],
            'SURGERY.UI.master.sterilizeTitle' => ['Ciclo di sterilizzazione', 'Sterilisation cycle', 'Sterilisationszyklus', 'Cycle de stérilisation'],
            'SURGERY.UI.master.autoclave' => ['Autoclave', 'Autoclave', 'Autoklav', 'Autoclave'],
            'SURGERY.UI.master.cyclePassed' => ['Ciclo superato', 'Cycle passed', 'Zyklus bestanden', 'Cycle réussi'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function portal(): array
    {
        return [
            'SURGERY.UI.portal.accrued' => ['Compensi maturati', 'Accrued fees', 'Aufgelaufene Honorare', 'Honoraires acquis'],
            'SURGERY.UI.portal.collected' => ['Incassati dalla clinica', 'Collected by the clinic', 'Von der Klinik eingenommen', 'Encaissés par la clinique'],
            'SURGERY.UI.portal.pending' => ['Incassi in attesa', 'Collections pending', 'Ausstehende Inkassi', 'Encaissements en attente'],
            'SURGERY.UI.portal.liquidatable' => ['Liquidabili ora', 'Payable now', 'Jetzt auszahlbar', 'Payables maintenant'],
            'SURGERY.UI.portal.settled' => ['Liquidati', 'Settled', 'Ausbezahlt', 'Réglés'],
            'SURGERY.UI.portal.upcoming' => ['Interventi programmati', 'Scheduled surgeries', 'Geplante Eingriffe', 'Interventions programmées'],
            'SURGERY.UI.portal.past' => ['Interventi eseguiti', 'Past surgeries', 'Durchgeführte Eingriffe', 'Interventions réalisées'],
            'SURGERY.UI.portal.fees' => ['Compensi per intervento', 'Fees per procedure', 'Honorare pro Eingriff', 'Honoraires par intervention'],
            'SURGERY.UI.portal.statements' => ['Estratti di liquidazione', 'Settlement statements', 'Auszahlungsabrechnungen', 'Relevés de règlement'],
        ];
    }
}
