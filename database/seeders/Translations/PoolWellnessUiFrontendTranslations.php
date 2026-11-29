<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the swimming pools, wellness centers and water treatment vertical (Mod 362): navigation and page titles, the
 * dashboard with the seasonal campaign planner and the weekly route board, installations with their technical room, the chemistry
 * and Langelier saturation index calculator, seasonal contracts and dosing rules, the visit execution with the report and the
 * pending billing, and the sanitary self-control register.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (UNI 10637, SIA 385/9, ASL, ATS, BAG, UFAEG, QR-Bill, FatturaPA, LSI, TAC, TH, ORP) stay untranslated.
 * Placeholders are written {name}. The enumeration labels (POOL.V.*), the parameters (POOL.PARAM.*), the chemicals (POOL.CHEM.*), the
 * checklist steps (POOL.STEP.*), the corrective actions (POOL.ACTION.*), the dosing instructions (POOL.DOSE.*), the campaign skip
 * reasons (POOL.SKIP.*) and the API codes (POOL.MSG.* and POOL.ERR.*) are seeded by the pool wellness API module and are not
 * repeated here.
 */
final class PoolWellnessUiFrontendTranslations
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
            self::dashboardAndCampaign(),
            self::installations(),
            self::calculator(),
            self::contractsAndRules(),
            self::visits(),
            self::register(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.POOL_WELLNESS' => ['Piscine e wellness', 'Pools & wellness', 'Schwimmbäder und Wellness', 'Piscines et bien-être'],
            'NAV.POOL_WELLNESS_DASHBOARD' => ['Cruscotto', 'Dashboard', 'Übersicht', 'Tableau de bord'],
            'NAV.POOL_WELLNESS_INSTALLATIONS' => ['Impianti', 'Installations', 'Anlagen', 'Installations'],
            'NAV.POOL_WELLNESS_INSTALLATION' => ['Scheda impianto', 'Installation file', 'Anlagenakte', 'Fiche installation'],
            'NAV.POOL_WELLNESS_CALCULATOR' => ['Chimica e dosaggi', 'Chemistry & dosing', 'Chemie und Dosierung', 'Chimie et dosage'],
            'NAV.POOL_WELLNESS_CONTRACTS' => ['Contratti stagionali', 'Seasonal contracts', 'Saisonverträge', 'Contrats saisonniers'],
            'NAV.POOL_WELLNESS_VISITS' => ['Interventi e fatturazione', 'Visits & billing', 'Einsätze und Abrechnung', 'Interventions et facturation'],
            'NAV.POOL_WELLNESS_REGISTER' => ['Registro di autocontrollo', 'Self-control register', 'Eigenkontrollregister', 'Registre d’autocontrôle'],
            'PAGE_TITLE.POOL_WELLNESS_DASHBOARD' => ['Piscine e wellness: cruscotto', 'Pools & wellness: dashboard', 'Schwimmbäder und Wellness: Übersicht', 'Piscines et bien-être : tableau de bord'],
            'PAGE_TITLE.POOL_WELLNESS_INSTALLATIONS' => ['Impianti', 'Installations', 'Anlagen', 'Installations'],
            'PAGE_TITLE.POOL_WELLNESS_INSTALLATION' => ['Scheda impianto', 'Installation file', 'Anlagenakte', 'Fiche installation'],
            'PAGE_TITLE.POOL_WELLNESS_CALCULATOR' => ['Calcolatore chimico e indice di Langelier', 'Chemistry and Langelier index calculator', 'Chemie- und Langelier-Index-Rechner', 'Calculateur chimique et indice de Langelier'],
            'PAGE_TITLE.POOL_WELLNESS_CONTRACTS' => ['Contratti stagionali e regole di dosaggio', 'Seasonal contracts and dosing rules', 'Saisonverträge und Dosierregeln', 'Contrats saisonniers et règles de dosage'],
            'PAGE_TITLE.POOL_WELLNESS_VISITS' => ['Interventi, rapporti e fatturazione', 'Visits, reports and billing', 'Einsätze, Berichte und Abrechnung', 'Interventions, rapports et facturation'],
            'PAGE_TITLE.POOL_WELLNESS_REGISTER' => ['Registro di autocontrollo sanitario', 'Sanitary self-control register', 'Sanitäres Eigenkontrollregister', 'Registre d’autocontrôle sanitaire'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'POOL.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'POOL.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'POOL.UI.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'POOL.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'POOL.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'POOL.UI.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'POOL.UI.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'POOL.UI.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'POOL.UI.action.backToList' => ['Torna all’elenco', 'Back to the list', 'Zurück zur Liste', 'Retour à la liste'],
            'POOL.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'POOL.UI.filter.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'POOL.UI.filter.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'POOL.UI.filter.from' => ['Dal', 'From', 'Von', 'Du'],
            'POOL.UI.filter.to' => ['Al', 'To', 'Bis', 'Au'],
            'POOL.UI.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'POOL.UI.column.channel' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'POOL.UI.column.date' => ['Data', 'Date', 'Datum', 'Date'],
            'POOL.UI.column.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'POOL.UI.column.entryType' => ['Tipo di voce', 'Entry type', 'Eintragstyp', 'Type d’entrée'],
            'POOL.UI.column.installation' => ['Impianto', 'Installation', 'Anlage', 'Installation'],
            'POOL.UI.column.lastLog' => ['Ultimo controllo', 'Last water test', 'Letzte Wasserprobe', 'Dernier contrôle'],
            'POOL.UI.column.loggedAt' => ['Data e ora', 'Date and time', 'Datum und Uhrzeit', 'Date et heure'],
            'POOL.UI.column.lsi' => ['Indice di Langelier', 'Langelier index', 'Langelier-Index', 'Indice de Langelier'],
            'POOL.UI.column.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'POOL.UI.column.operator' => ['Operatore', 'Operator', 'Bediener', 'Opérateur'],
            'POOL.UI.column.period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'POOL.UI.column.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'POOL.UI.column.source' => ['Origine', 'Source', 'Herkunft', 'Origine'],
            'POOL.UI.column.state' => ['Stato', 'State', 'Zustand', 'État'],
            'POOL.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'POOL.UI.column.technician' => ['Tecnico', 'Technician', 'Techniker', 'Technicien'],
            'POOL.UI.column.totalNet' => ['Totale netto', 'Net total', 'Netto-Total', 'Total net'],
            'POOL.UI.column.unitPrice' => ['Prezzo unitario', 'Unit price', 'Einzelpreis', 'Prix unitaire'],
            'POOL.UI.column.visit' => ['Intervento', 'Visit', 'Einsatz', 'Intervention'],
            'POOL.UI.column.visits' => ['Interventi', 'Visits', 'Einsätze', 'Interventions'],
            'POOL.UI.column.visitType' => ['Tipo di intervento', 'Visit type', 'Einsatzart', 'Type d’intervention'],
            'POOL.UI.column.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'POOL.UI.empty.actions' => ['Nessuna azione correttiva necessaria: i parametri rispettano lo standard.', 'No corrective action needed: the parameters meet the standard.', 'Keine Korrekturmassnahmen nötig: Die Parameter erfüllen den Standard.', 'Aucune action corrective nécessaire : les paramètres respectent la norme.'],
            'POOL.UI.empty.assets' => ['Nessun componente nel locale tecnico.', 'No technical room assets.', 'Keine Komponenten im Technikraum.', 'Aucun équipement dans le local technique.'],
            'POOL.UI.empty.billableLines' => ['Nessuna riga da fatturare: tutto è incluso nel contratto o prelevato dal furgone.', 'No lines to bill: everything is included in the contract.', 'Keine abzurechnenden Positionen: Alles ist im Vertrag enthalten.', 'Aucune ligne à facturer : tout est inclus dans le contrat.'],
            'POOL.UI.empty.billing' => ['Nessuna riga in attesa di fatturazione.', 'No lines waiting to be invoiced.', 'Keine Positionen zur Abrechnung offen.', 'Aucune ligne en attente de facturation.'],
            'POOL.UI.empty.checklist' => ['Nessuna attività prevista per questo tipo di intervento.', 'No tasks for this type of visit.', 'Keine Aufgaben für diese Einsatzart.', 'Aucune tâche pour ce type d’intervention.'],
            'POOL.UI.empty.chemicals' => ['Nessun prodotto aggiunto.', 'No chemicals added.', 'Keine Produkte zugegeben.', 'Aucun produit ajouté.'],
            'POOL.UI.empty.contracts' => ['Nessun contratto trovato.', 'No contracts found.', 'Keine Verträge gefunden.', 'Aucun contrat trouvé.'],
            'POOL.UI.empty.dosing' => ['Nessun dosaggio necessario.', 'No dosing needed.', 'Keine Dosierung nötig.', 'Aucun dosage nécessaire.'],
            'POOL.UI.empty.installations' => ['Nessun impianto trovato.', 'No installations found.', 'Keine Anlagen gefunden.', 'Aucune installation trouvée.'],
            'POOL.UI.empty.logs' => ['Nessuna misurazione registrata.', 'No water tests logged.', 'Keine Wasserproben erfasst.', 'Aucune mesure enregistrée.'],
            'POOL.UI.empty.noLog' => ['Nessun controllo', 'No test yet', 'Noch keine Probe', 'Aucun contrôle'],
            'POOL.UI.empty.previewVisits' => ['La campagna non creerebbe nessun intervento.', 'The campaign would create no visits.', 'Die Kampagne würde keine Einsätze erstellen.', 'La campagne ne créerait aucune intervention.'],
            'POOL.UI.empty.register' => ['Nessuna voce nel registro con questi filtri.', 'No register entries with these filters.', 'Keine Registereinträge mit diesen Filtern.', 'Aucune entrée du registre avec ces filtres.'],
            'POOL.UI.empty.route' => ['Nessun intervento pianificato in questa settimana.', 'No visits planned this week.', 'Diese Woche sind keine Einsätze geplant.', 'Aucune intervention planifiée cette semaine.'],
            'POOL.UI.empty.rules' => ['Nessuna regola di dosaggio.', 'No dosing rules.', 'Keine Dosierregeln.', 'Aucune règle de dosage.'],
            'POOL.UI.empty.visits' => ['Nessun intervento trovato.', 'No visits found.', 'Keine Einsätze gefunden.', 'Aucune intervention trouvée.'],
            'POOL.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
            'POOL.UI.msg.installationCreated' => ['Impianto creato.', 'Installation created.', 'Anlage erstellt.', 'Installation créée.'],
            'POOL.UI.msg.installationSaved' => ['Impianto aggiornato.', 'Installation updated.', 'Anlage aktualisiert.', 'Installation mise à jour.'],
            'POOL.UI.msg.installationDeleted' => ['Impianto eliminato.', 'Installation deleted.', 'Anlage gelöscht.', 'Installation supprimée.'],
            'POOL.UI.msg.assetSaved' => ['Componente salvato.', 'Asset saved.', 'Komponente gespeichert.', 'Équipement enregistré.'],
            'POOL.UI.msg.assetDeleted' => ['Componente eliminato.', 'Asset deleted.', 'Komponente gelöscht.', 'Équipement supprimé.'],
            'POOL.UI.msg.contractSaved' => ['Contratto salvato.', 'Contract saved.', 'Vertrag gespeichert.', 'Contrat enregistré.'],
            'POOL.UI.msg.ruleSaved' => ['Regola di dosaggio salvata.', 'Dosing rule saved.', 'Dosierregel gespeichert.', 'Règle de dosage enregistrée.'],
            'POOL.UI.msg.readingLogged' => ['Misurazione registrata nel registro di autocontrollo.', 'Reading logged in the self-control register.', 'Messung im Eigenkontrollregister erfasst.', 'Mesure enregistrée dans le registre d’autocontrôle.'],
            'POOL.UI.msg.payloadImported' => ['Dati dello strumento importati e registrati.', 'Instrument data imported and logged.', 'Gerätedaten importiert und erfasst.', 'Données de l’appareil importées et enregistrées.'],
            'POOL.UI.msg.visitRescheduled' => ['Intervento riprogrammato.', 'Visit rescheduled.', 'Einsatz neu geplant.', 'Intervention replanifiée.'],
            'POOL.UI.msg.visitCancelled' => ['Intervento annullato.', 'Visit cancelled.', 'Einsatz storniert.', 'Intervention annulée.'],
            'POOL.UI.msg.entrySaved' => ['Voce registrata nel registro.', 'Entry added to the register.', 'Eintrag im Register erfasst.', 'Entrée ajoutée au registre.'],
            'POOL.UI.severity.WARNING' => ['Attenzione', 'Warning', 'Warnung', 'Avertissement'],
            'POOL.UI.severity.CRITICAL' => ['Critico', 'Critical', 'Kritisch', 'Critique'],
            'POOL.UI.unit.G' => ['g', 'g', 'g', 'g'],
            'POOL.UI.unit.ML' => ['ml', 'ml', 'ml', 'ml'],
            'POOL.UI.unit.KG' => ['kg', 'kg', 'kg', 'kg'],
            'POOL.UI.unit.L' => ['l', 'l', 'l', 'l'],
            'POOL.UI.unit.PCS' => ['pz', 'pcs', 'Stk.', 'pce'],
            'POOL.UI.country.IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
            'POOL.UI.country.CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'POOL.UI.device.POOLLAB' => ['Fotometro PoolLab', 'PoolLab photometer', 'PoolLab-Photometer', 'Photomètre PoolLab'],
            'POOL.UI.device.LOVIBOND' => ['Fotometro Lovibond', 'Lovibond photometer', 'Lovibond-Photometer', 'Photomètre Lovibond'],
            'POOL.UI.device.CONTROLLER' => ['Centralina di dosaggio', 'Dosing controller', 'Dosiersteuerung', 'Centrale de dosage'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'POOL.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'POOL.UI.field.installationType' => ['Tipo di impianto', 'Installation type', 'Anlagentyp', 'Type d’installation'],
            'POOL.UI.field.installation' => ['Impianto', 'Installation', 'Anlage', 'Installation'],
            'POOL.UI.field.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'POOL.UI.field.standardProfile' => ['Norma di riferimento', 'Reference standard', 'Referenznorm', 'Norme de référence'],
            'POOL.UI.field.addressLine' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'POOL.UI.field.postalCode' => ['CAP', 'Postal code', 'PLZ', 'Code postal'],
            'POOL.UI.field.municipality' => ['Comune', 'Municipality', 'Gemeinde', 'Commune'],
            'POOL.UI.field.provinceOrCanton' => ['Provincia o cantone', 'Province or canton', 'Provinz oder Kanton', 'Province ou canton'],
            'POOL.UI.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'POOL.UI.field.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'POOL.UI.field.latitude' => ['Latitudine', 'Latitude', 'Breitengrad', 'Latitude'],
            'POOL.UI.field.longitude' => ['Longitudine', 'Longitude', 'Längengrad', 'Longitude'],
            'POOL.UI.field.defaultTechnician' => ['Tecnico predefinito', 'Default technician', 'Standardtechniker', 'Technicien par défaut'],
            'POOL.UI.field.crewLabel' => ['Squadra', 'Crew', 'Team', 'Équipe'],
            'POOL.UI.field.volume' => ['Volume (m³)', 'Volume (m³)', 'Volumen (m³)', 'Volume (m³)'],
            'POOL.UI.field.volumeShort' => ['Volume m³', 'Volume m³', 'Volumen m³', 'Volume m³'],
            'POOL.UI.field.surface' => ['Superficie (m²)', 'Surface (m²)', 'Fläche (m²)', 'Surface (m²)'],
            'POOL.UI.field.minDepth' => ['Profondità minima (m)', 'Minimum depth (m)', 'Minimale Tiefe (m)', 'Profondeur minimale (m)'],
            'POOL.UI.field.maxDepth' => ['Profondità massima (m)', 'Maximum depth (m)', 'Maximale Tiefe (m)', 'Profondeur maximale (m)'],
            'POOL.UI.field.depth' => ['Profondità min / max (m)', 'Depth min / max (m)', 'Tiefe min / max (m)', 'Profondeur min / max (m)'],
            'POOL.UI.field.targetTemperature' => ['Temperatura dell’acqua desiderata (°C)', 'Target water temperature (°C)', 'Soll-Wassertemperatur (°C)', 'Température d’eau souhaitée (°C)'],
            'POOL.UI.field.lining' => ['Rivestimento', 'Lining', 'Beckenauskleidung', 'Revêtement'],
            'POOL.UI.field.circulation' => ['Circolazione', 'Circulation', 'Umwälzung', 'Circulation'],
            'POOL.UI.field.spaFeatures' => ['Dotazioni spa e trattamento acqua', 'Spa and water treatment features', 'Spa- und Wasseraufbereitungsausstattung', 'Équipements spa et traitement de l’eau'],
            'POOL.UI.field.filter' => ['Filtro', 'Filter', 'Filter', 'Filtre'],
            'POOL.UI.field.filterDiameter' => ['Diametro del filtro (mm)', 'Filter diameter (mm)', 'Filterdurchmesser (mm)', 'Diamètre du filtre (mm)'],
            'POOL.UI.field.filterMedia' => ['Massa filtrante', 'Filter media', 'Filtermaterial', 'Média filtrant'],
            'POOL.UI.field.filterMediaDue' => ['Sostituzione massa filtrante entro', 'Filter media replacement due', 'Filtermaterial-Wechsel fällig', 'Remplacement du média filtrant avant le'],
            'POOL.UI.field.filterMediaDueShort' => ['sostituzione entro il {date}', 'replace by {date}', 'Wechsel bis {date}', 'remplacement avant le {date}'],
            'POOL.UI.field.pumpFlow' => ['Portata della pompa (m³/h)', 'Pump flow rate (m³/h)', 'Pumpenleistung (m³/h)', 'Débit de la pompe (m³/h)'],
            'POOL.UI.field.turnover' => ['Ricircolo completo (ore)', 'Turnover time (hours)', 'Umwälzzeit (Stunden)', 'Temps de renouvellement (heures)'],
            'POOL.UI.field.turnoverHint' => ['Ricircolo completo calcolato: {hours} ore', 'Calculated turnover time: {hours} hours', 'Berechnete Umwälzzeit: {hours} Stunden', 'Temps de renouvellement calculé : {hours} heures'],
            'POOL.UI.field.disinfection' => ['Sistema di disinfezione', 'Disinfection system', 'Desinfektionssystem', 'Système de désinfection'],
            'POOL.UI.field.equipment' => ['Dotazioni', 'Equipment', 'Ausstattung', 'Équipements'],
            'POOL.UI.field.hasHeatPump' => ['Pompa di calore', 'Heat pump', 'Wärmepumpe', 'Pompe à chaleur'],
            'POOL.UI.field.noHeatPump' => ['Senza pompa di calore', 'No heat pump', 'Ohne Wärmepumpe', 'Sans pompe à chaleur'],
            'POOL.UI.field.hasWinterCover' => ['Copertura invernale', 'Winter cover', 'Winterabdeckung', 'Bâche d’hiver'],
            'POOL.UI.field.noWinterCover' => ['Senza copertura invernale', 'No winter cover', 'Ohne Winterabdeckung', 'Sans bâche d’hiver'],
            'POOL.UI.field.hasDosingUnit' => ['Centralina di dosaggio automatica', 'Automatic dosing control unit', 'Automatische Dosiersteuerung', 'Centrale de dosage automatique'],
            'POOL.UI.field.noDosingUnit' => ['Senza centralina di dosaggio', 'No dosing control unit', 'Ohne Dosiersteuerung', 'Sans centrale de dosage'],
            'POOL.UI.field.controllerModel' => ['Modello della centralina', 'Controller model', 'Steuerungsmodell', 'Modèle de la centrale'],
            'POOL.UI.field.redoxProbe' => ['Sonda redox', 'Redox probe', 'Redox-Sonde', 'Sonde redox'],
            'POOL.UI.field.phProbe' => ['Sonda pH', 'pH probe', 'pH-Sonde', 'Sonde pH'],
            'POOL.UI.field.amperometricProbe' => ['Sonda amperometrica', 'Amperometric probe', 'Amperometrische Sonde', 'Sonde ampérométrique'],
            'POOL.UI.field.telemetryEndpoint' => ['Endpoint di telemetria', 'Telemetry endpoint', 'Telemetrie-Endpunkt', 'Point d’accès de télémétrie'],
            'POOL.UI.field.isActive' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'POOL.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'POOL.UI.field.assetType' => ['Tipo di componente', 'Asset type', 'Komponententyp', 'Type d’équipement'],
            'POOL.UI.field.manufacturer' => ['Produttore', 'Manufacturer', 'Hersteller', 'Fabricant'],
            'POOL.UI.field.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'POOL.UI.field.serialNumber' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'POOL.UI.field.installedOn' => ['Installato il', 'Installed on', 'Installiert am', 'Installé le'],
            'POOL.UI.field.warranty' => ['Garanzia', 'Warranty', 'Garantie', 'Garantie'],
            'POOL.UI.field.warrantyExpiresOn' => ['Scadenza della garanzia', 'Warranty expires on', 'Garantie bis', 'Fin de garantie'],
            'POOL.UI.field.maintenanceInterval' => ['Intervallo di manutenzione (mesi)', 'Maintenance interval (months)', 'Wartungsintervall (Monate)', 'Intervalle de maintenance (mois)'],
            'POOL.UI.field.nextMaintenanceDue' => ['Prossima manutenzione', 'Next maintenance due', 'Nächste Wartung', 'Prochaine maintenance'],
            'POOL.UI.field.replacementInterval' => ['Intervallo di sostituzione (mesi)', 'Replacement interval (months)', 'Ersatzintervall (Monate)', 'Intervalle de remplacement (mois)'],
            'POOL.UI.field.replacementDueOn' => ['Sostituzione prevista', 'Replacement due', 'Ersatz fällig', 'Remplacement prévu'],
            'POOL.UI.field.contractNumber' => ['Contratto', 'Contract', 'Vertrag', 'Contrat'],
            'POOL.UI.field.contractType' => ['Tipo di contratto', 'Contract type', 'Vertragsart', 'Type de contrat'],
            'POOL.UI.field.contractTier' => ['Livello di servizio', 'Service tier', 'Servicestufe', 'Niveau de service'],
            'POOL.UI.field.seasonYear' => ['Stagione (anno)', 'Season (year)', 'Saison (Jahr)', 'Saison (année)'],
            'POOL.UI.field.startsOn' => ['Inizio', 'Starts on', 'Beginn', 'Début'],
            'POOL.UI.field.endsOn' => ['Fine', 'Ends on', 'Ende', 'Fin'],
            'POOL.UI.field.priceNet' => ['Prezzo netto', 'Net price', 'Nettopreis', 'Prix net'],
            'POOL.UI.field.vatRate' => ['Aliquota IVA (%)', 'VAT rate (%)', 'MwSt.-Satz (%)', 'Taux de TVA (%)'],
            'POOL.UI.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'POOL.UI.field.weeklyVisits' => ['Interventi per periodo', 'Visits per period', 'Einsätze pro Periode', 'Interventions par période'],
            'POOL.UI.field.visitFrequency' => ['Frequenza', 'Frequency', 'Häufigkeit', 'Fréquence'],
            'POOL.UI.field.shockTreatments' => ['Trattamenti shock inclusi', 'Shock treatments included', 'Inbegriffene Schockbehandlungen', 'Traitements choc inclus'],
            'POOL.UI.field.includesOpening' => ['Include la messa in funzione primaverile', 'Includes the spring opening', 'Inkl. Frühjahrsinbetriebnahme', 'Inclut la remise en service de printemps'],
            'POOL.UI.field.includesWinterizing' => ['Include lo svernamento', 'Includes winterizing', 'Inkl. Einwinterung', 'Inclut l’hivernage'],
            'POOL.UI.field.chemicalsIncluded' => ['Prodotti chimici inclusi nel canone', 'Chemicals included in the fee', 'Chemikalien im Preis inbegriffen', 'Produits chimiques inclus dans le forfait'],
            'POOL.UI.field.billsExtra' => ['Fattura i consumabili extra', 'Bill extra consumables', 'Zusätzliche Verbrauchsmaterialien verrechnen', 'Facturer les consommables supplémentaires'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboardAndCampaign(): array
    {
        return [
            'POOL.UI.dashboard.subtitle' => ['Contratti, aperture e svernamenti da pianificare, impianti non conformi e giro della settimana.', 'Contracts, openings and winterizations to schedule, non-compliant installations and the route of the week.', 'Verträge, zu planende Inbetriebnahmen und Einwinterungen, nicht konforme Anlagen und die Wochenroute.', 'Contrats, remises en service et hivernages à planifier, installations non conformes et tournée de la semaine.'],
            'POOL.UI.dashboard.planCampaign' => ['Pianifica campagna stagionale', 'Plan seasonal campaign', 'Saisonkampagne planen', 'Planifier la campagne saisonnière'],
            'POOL.UI.dashboard.kpiContracts' => ['Contratti attivi', 'Active contracts', 'Aktive Verträge', 'Contrats actifs'],
            'POOL.UI.dashboard.kpiOpenings' => ['Aperture da pianificare', 'Openings to schedule', 'Zu planende Inbetriebnahmen', 'Remises en service à planifier'],
            'POOL.UI.dashboard.kpiWinterizations' => ['Svernamenti da pianificare', 'Winterizations to schedule', 'Zu planende Einwinterungen', 'Hivernages à planifier'],
            'POOL.UI.dashboard.kpiNonCompliant' => ['Impianti non conformi', 'Non-compliant installations', 'Nicht konforme Anlagen', 'Installations non conformes'],
            'POOL.UI.dashboard.kpiInstallations' => ['Impianti totali', 'Total installations', 'Anlagen insgesamt', 'Installations au total'],
            'POOL.UI.dashboard.nonCompliantBanner' => ['{count} impianti con l’ultimo controllo non conforme: intervenire prima di riaprire la vasca ai bagnanti.', '{count} installations failed their latest water test: act before the pool is reopened to bathers.', '{count} Anlagen mit nicht konformer letzter Probe: Vor der Freigabe für Badegäste handeln.', '{count} installations dont le dernier contrôle est non conforme : intervenir avant de rouvrir le bassin aux baigneurs.'],
            'POOL.UI.dashboard.nonCompliantTitle' => ['Impianti da controllare', 'Installations to check', 'Zu prüfende Anlagen', 'Installations à contrôler'],
            'POOL.UI.dashboard.routeTitle' => ['Giro della settimana per zona', 'Weekly route by zone', 'Wochenroute nach Zone', 'Tournée de la semaine par zone'],
            'POOL.UI.dashboard.previousWeek' => ['Settimana precedente', 'Previous week', 'Vorherige Woche', 'Semaine précédente'],
            'POOL.UI.dashboard.thisWeek' => ['Questa settimana', 'This week', 'Diese Woche', 'Cette semaine'],
            'POOL.UI.dashboard.nextWeek' => ['Settimana successiva', 'Next week', 'Nächste Woche', 'Semaine suivante'],
            'POOL.UI.dashboard.weekRange' => ['Settimana dal {from} al {to}', 'Week from {from} to {to}', 'Woche vom {from} bis {to}', 'Semaine du {from} au {to}'],
            'POOL.UI.dashboard.routeProgress' => ['{completed} interventi completati su {planned}', '{completed} of {planned} visits completed', '{completed} von {planned} Einsätzen abgeschlossen', '{completed} interventions terminées sur {planned}'],
            'POOL.UI.dashboard.zoneProgress' => ['{completed}/{planned} completati', '{completed}/{planned} completed', '{completed}/{planned} abgeschlossen', '{completed}/{planned} terminées'],
            'POOL.UI.campaign.title' => ['Campagna stagionale', 'Seasonal campaign', 'Saisonkampagne', 'Campagne saisonnière'],
            'POOL.UI.campaign.type' => ['Tipo di campagna', 'Campaign type', 'Kampagnenart', 'Type de campagne'],
            'POOL.UI.campaign.from' => ['Dal', 'From', 'Von', 'Du'],
            'POOL.UI.campaign.to' => ['Al', 'To', 'Bis', 'Au'],
            'POOL.UI.campaign.periodInvalid' => ['La data finale deve essere uguale o successiva a quella iniziale.', 'The end date must not be before the start date.', 'Das Enddatum darf nicht vor dem Startdatum liegen.', 'La date de fin ne doit pas précéder la date de début.'],
            'POOL.UI.campaign.zones' => ['Zone (vuoto = tutte)', 'Zones (empty = all)', 'Zonen (leer = alle)', 'Zones (vide = toutes)'],
            'POOL.UI.campaign.postalCodes' => ['CAP (vuoto = tutti)', 'Postal codes (empty = all)', 'PLZ (leer = alle)', 'Codes postaux (vide = tous)'],
            'POOL.UI.campaign.contractTiers' => ['Livelli di contratto', 'Contract tiers', 'Vertragsstufen', 'Niveaux de contrat'],
            'POOL.UI.campaign.technicians' => ['Tecnici degli impianti', 'Installation technicians', 'Techniker der Anlagen', 'Techniciens des installations'],
            'POOL.UI.campaign.crewFilter' => ['Squadra degli impianti', 'Installation crew', 'Team der Anlagen', 'Équipe des installations'],
            'POOL.UI.campaign.assignTechnician' => ['Assegna al tecnico', 'Assign to technician', 'Techniker zuweisen', 'Affecter au technicien'],
            'POOL.UI.campaign.assignCrew' => ['Assegna alla squadra', 'Assign to crew', 'Team zuweisen', 'Affecter à l’équipe'],
            'POOL.UI.campaign.preview' => ['Anteprima degli interventi', 'Preview the visits', 'Einsätze ansehen', 'Aperçu des interventions'],
            'POOL.UI.campaign.previewTotal' => ['{count} interventi verrebbero creati', '{count} visits would be created', '{count} Einsätze würden erstellt', '{count} interventions seraient créées'],
            'POOL.UI.campaign.previewStale' => ['I filtri sono cambiati dopo l’anteprima: aggiornala prima di confermare.', 'The filters changed after the preview: refresh it before confirming.', 'Die Filter wurden nach der Vorschau geändert: Vorschau aktualisieren, dann bestätigen.', 'Les filtres ont changé après l’aperçu : actualisez-le avant de confirmer.'],
            'POOL.UI.campaign.skipped' => ['{count} impianti saltati', '{count} installations skipped', '{count} Anlagen übersprungen', '{count} installations ignorées'],
            'POOL.UI.campaign.confirm' => ['Conferma e crea gli interventi', 'Confirm and create the visits', 'Bestätigen und Einsätze erstellen', 'Confirmer et créer les interventions'],
            'POOL.UI.campaign.created' => ['{count} interventi creati', '{count} visits created', '{count} Einsätze erstellt', '{count} interventions créées'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function installations(): array
    {
        return [
            'POOL.UI.installations.subtitle' => ['Piscine, spa, fontane e impianti di trattamento acqua dei clienti, con locale tecnico e storico delle misurazioni.', 'Customer pools, spas, fountains and water treatment plants, with technical room and water test history.', 'Schwimmbäder, Spas, Brunnen und Wasseraufbereitungsanlagen der Kunden mit Technikraum und Probenverlauf.', 'Piscines, spas, fontaines et installations de traitement de l’eau des clients, avec local technique et historique des mesures.'],
            'POOL.UI.installations.search' => ['Ricerca', 'Search', 'Suche', 'Recherche'],
            'POOL.UI.installations.searchPlaceholder' => ['Nome, codice o comune', 'Name, code or municipality', 'Name, Code oder Gemeinde', 'Nom, code ou commune'],
            'POOL.UI.installation.new' => ['Nuovo impianto', 'New installation', 'Neue Anlage', 'Nouvelle installation'],
            'POOL.UI.installation.edit' => ['Modifica impianto', 'Edit installation', 'Anlage bearbeiten', 'Modifier l’installation'],
            'POOL.UI.installation.requiredFields' => ['Compila nome, tipo, volume e norma di riferimento.', 'Fill in name, type, volume and reference standard.', 'Name, Typ, Volumen und Referenznorm ausfüllen.', 'Renseignez le nom, le type, le volume et la norme de référence.'],
            'POOL.UI.installation.volumeRequired' => ['Il volume deve essere maggiore di zero.', 'The volume must be greater than zero.', 'Das Volumen muss grösser als null sein.', 'Le volume doit être supérieur à zéro.'],
            'POOL.UI.installation.sectionGeneral' => ['Dati generali', 'General', 'Allgemein', 'Général'],
            'POOL.UI.installation.sectionLocation' => ['Ubicazione e giro', 'Location and route', 'Standort und Route', 'Emplacement et tournée'],
            'POOL.UI.installation.sectionBasin' => ['Vasca', 'Basin', 'Becken', 'Bassin'],
            'POOL.UI.installation.sectionEquipment' => ['Filtrazione e disinfezione', 'Filtration and disinfection', 'Filtration und Desinfektion', 'Filtration et désinfection'],
            'POOL.UI.installation.sectionController' => ['Centralina di dosaggio e sonde', 'Dosing controller and probes', 'Dosiersteuerung und Sonden', 'Centrale de dosage et sondes'],
            'POOL.UI.installation.sectionOther' => ['Altro', 'Other', 'Weiteres', 'Autre'],
            'POOL.UI.installation.deleteTitle' => ['Eliminare l’impianto?', 'Delete the installation?', 'Anlage löschen?', 'Supprimer l’installation ?'],
            'POOL.UI.installation.deleteBody' => ['L’impianto {name} verrà eliminato. Contratti e storico restano nei dati di audit.', 'The installation {name} will be deleted. Contracts and history stay in the audit data.', 'Die Anlage {name} wird gelöscht. Verträge und Verlauf bleiben in den Audit-Daten.', 'L’installation {name} sera supprimée. Les contrats et l’historique restent dans les données d’audit.'],
            'POOL.UI.detail.tabOverview' => ['Scheda tecnica', 'Specifications', 'Technische Daten', 'Fiche technique'],
            'POOL.UI.detail.tabAssets' => ['Locale tecnico', 'Technical room', 'Technikraum', 'Local technique'],
            'POOL.UI.detail.tabChemistry' => ['Storico chimico', 'Chemistry history', 'Chemieverlauf', 'Historique chimique'],
            'POOL.UI.detail.tabContracts' => ['Contratti', 'Contracts', 'Verträge', 'Contrats'],
            'POOL.UI.asset.new' => ['Nuovo componente', 'New asset', 'Neue Komponente', 'Nouvel équipement'],
            'POOL.UI.asset.edit' => ['Modifica componente', 'Edit asset', 'Komponente bearbeiten', 'Modifier l’équipement'],
            'POOL.UI.asset.requiredFields' => ['Compila tipo e nome del componente.', 'Fill in the asset type and name.', 'Komponententyp und Name ausfüllen.', 'Renseignez le type et le nom de l’équipement.'],
            'POOL.UI.asset.warrantyActive' => ['In garanzia', 'Under warranty', 'In Garantie', 'Sous garantie'],
            'POOL.UI.asset.warrantyExpired' => ['Garanzia scaduta', 'Warranty expired', 'Garantie abgelaufen', 'Garantie expirée'],
            'POOL.UI.asset.maintenanceOverdue' => ['Manutenzione scaduta', 'Maintenance overdue', 'Wartung überfällig', 'Maintenance en retard'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function calculator(): array
    {
        return [
            'POOL.UI.calculator.subtitle' => ['Inserisci le misure dell’acqua: indice di Langelier, conformità, azioni correttive e dosaggi si aggiornano mentre scrivi.', 'Enter the water readings: the Langelier index, compliance, corrective actions and dosing update as you type.', 'Wassermesswerte eingeben: Langelier-Index, Konformität, Korrekturmassnahmen und Dosierung aktualisieren sich während der Eingabe.', 'Saisissez les mesures de l’eau : l’indice de Langelier, la conformité, les actions correctives et les dosages se mettent à jour pendant la saisie.'],
            'POOL.UI.calculator.inputs' => ['Dati e misure', 'Inputs and readings', 'Eingaben und Messwerte', 'Données et mesures'],
            'POOL.UI.calculator.results' => ['Risultati', 'Results', 'Ergebnisse', 'Résultats'],
            'POOL.UI.calculator.installation' => ['Impianto (carica volume e norma)', 'Installation (loads volume and standard)', 'Anlage (lädt Volumen und Norm)', 'Installation (charge le volume et la norme)'],
            'POOL.UI.calculator.customVolume' => ['Volume personalizzato', 'Custom volume', 'Eigenes Volumen', 'Volume personnalisé'],
            'POOL.UI.calculator.readings' => ['Misure dell’acqua', 'Water readings', 'Wassermesswerte', 'Mesures de l’eau'],
            'POOL.UI.calculator.tdsEstimated' => ['TDS stimato: {value}', 'Estimated TDS: {value}', 'Geschätzter TDS: {value}', 'TDS estimé : {value}'],
            'POOL.UI.calculator.logOptions' => ['Registrazione', 'Logging', 'Erfassung', 'Enregistrement'],
            'POOL.UI.calculator.source' => ['Origine della misura', 'Reading source', 'Messquelle', 'Origine de la mesure'],
            'POOL.UI.calculator.deviceId' => ['Identificativo dello strumento', 'Device identifier', 'Gerätekennung', 'Identifiant de l’appareil'],
            'POOL.UI.calculator.importTitle' => ['Importa dati da fotometro o centralina', 'Import photometer or controller data', 'Photometer- oder Steuerungsdaten importieren', 'Importer les données d’un photomètre ou d’une centrale'],
            'POOL.UI.calculator.importDevice' => ['Strumento', 'Device', 'Gerät', 'Appareil'],
            'POOL.UI.calculator.importPayload' => ['JSON del produttore', 'Vendor JSON', 'Hersteller-JSON', 'JSON du fabricant'],
            'POOL.UI.calculator.importNeedsInstallation' => ['Scegli un impianto: i dati importati vengono registrati sul suo registro.', 'Pick an installation: imported data is logged in its register.', 'Anlage wählen: Importierte Daten werden in deren Register erfasst.', 'Choisissez une installation : les données importées sont enregistrées dans son registre.'],
            'POOL.UI.calculator.importSubmit' => ['Importa e registra', 'Import and log', 'Importieren und erfassen', 'Importer et enregistrer'],
            'POOL.UI.calculator.importInvalid' => ['Il testo incollato non è un oggetto JSON valido.', 'The pasted text is not a valid JSON object.', 'Der eingefügte Text ist kein gültiges JSON-Objekt.', 'Le texte collé n’est pas un objet JSON valide.'],
            'POOL.UI.calculator.lsiTitle' => ['Indice di saturazione di Langelier', 'Langelier saturation index', 'Langelier-Sättigungsindex', 'Indice de saturation de Langelier'],
            'POOL.UI.calculator.basis' => ['Calcolato su {volume} m³ secondo {standard}.', 'Computed for {volume} m³ against {standard}.', 'Berechnet für {volume} m³ nach {standard}.', 'Calculé pour {volume} m³ selon {standard}.'],
            'POOL.UI.calculator.complianceTitle' => ['Conformità allo standard', 'Compliance with the standard', 'Konformität mit der Norm', 'Conformité à la norme'],
            'POOL.UI.calculator.actionsTitle' => ['Azioni correttive', 'Corrective actions', 'Korrekturmassnahmen', 'Actions correctives'],
            'POOL.UI.calculator.dosingTitle' => ['Dosaggi consigliati', 'Recommended dosing', 'Empfohlene Dosierung', 'Dosages recommandés'],
            'POOL.UI.calculator.logReading' => ['Registra la misura', 'Log this reading', 'Messung erfassen', 'Enregistrer la mesure'],
            'POOL.UI.calculator.logNeedsInstallation' => ['Scegli un impianto per registrare la misura.', 'Pick an installation to log the reading.', 'Anlage wählen, um die Messung zu erfassen.', 'Choisissez une installation pour enregistrer la mesure.'],
            'POOL.UI.calculator.empty' => ['Inserisci il volume e almeno il pH per vedere i risultati.', 'Enter the volume and at least the pH to see the results.', 'Volumen und mindestens den pH-Wert eingeben, um die Ergebnisse zu sehen.', 'Saisissez le volume et au moins le pH pour voir les résultats.'],
            'POOL.UI.lsi.unavailable' => ['Indice non calcolabile: servono temperatura dell’acqua, durezza calcica e alcalinità (TAC).', 'Index unavailable: water temperature, calcium hardness and alkalinity (TAC) are needed.', 'Index nicht berechenbar: Wassertemperatur, Calciumhärte und Alkalität (TAC) erforderlich.', 'Indice non calculable : la température de l’eau, la dureté calcique et l’alcalinité (TAC) sont nécessaires.'],
            'POOL.UI.lsi.ariaLabel' => ['Indice di Langelier {value}: {state}', 'Langelier index {value}: {state}', 'Langelier-Index {value}: {state}', 'Indice de Langelier {value} : {state}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function contractsAndRules(): array
    {
        return [
            'POOL.UI.contracts.subtitle' => ['Contratti di manutenzione stagionali con aperture, svernamenti, giri settimanali e regole di dosaggio.', 'Seasonal maintenance contracts with openings, winterizations, weekly rounds and dosing rules.', 'Saisonale Wartungsverträge mit Inbetriebnahmen, Einwinterungen, Wochenrunden und Dosierregeln.', 'Contrats de maintenance saisonniers avec remises en service, hivernages, tournées hebdomadaires et règles de dosage.'],
            'POOL.UI.contracts.tabContracts' => ['Contratti', 'Contracts', 'Verträge', 'Contrats'],
            'POOL.UI.contracts.tabRules' => ['Regole di dosaggio', 'Dosing rules', 'Dosierregeln', 'Règles de dosage'],
            'POOL.UI.contract.new' => ['Nuovo contratto', 'New contract', 'Neuer Vertrag', 'Nouveau contrat'],
            'POOL.UI.contract.edit' => ['Modifica contratto', 'Edit contract', 'Vertrag bearbeiten', 'Modifier le contrat'],
            'POOL.UI.contract.requiredFields' => ['Compila impianto, stagione, periodo, prezzo, IVA e interventi.', 'Fill in installation, season, period, price, VAT and visits.', 'Anlage, Saison, Zeitraum, Preis, MwSt. und Einsätze ausfüllen.', 'Renseignez l’installation, la saison, la période, le prix, la TVA et les interventions.'],
            'POOL.UI.contract.periodInvalid' => ['Le date del periodo non sono valide.', 'The period dates are not valid.', 'Die Zeitraumdaten sind ungültig.', 'Les dates de la période ne sont pas valides.'],
            'POOL.UI.contract.scope' => ['Cosa comprende il canone', 'What the fee covers', 'Was der Preis umfasst', 'Ce que couvre le forfait'],
            'POOL.UI.rule.intro' => ['Le regole trasformano le misure in dosaggi. Una regola del tenant sostituisce quella globale con lo stesso obiettivo.', 'Rules turn the readings into dosing. A tenant rule overrides the global one for the same target.', 'Regeln machen aus den Messwerten Dosierungen. Eine Mandantenregel ersetzt die globale für dasselbe Ziel.', 'Les règles transforment les mesures en dosages. Une règle du locataire remplace la règle globale pour le même objectif.'],
            'POOL.UI.rule.new' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'POOL.UI.rule.title' => ['Regola di dosaggio', 'Dosing rule', 'Dosierregel', 'Règle de dosage'],
            'POOL.UI.rule.override' => ['Sostituisci', 'Override', 'Überschreiben', 'Remplacer'],
            'POOL.UI.rule.overrideHint' => ['Questa è una regola globale: salvandola crei una regola del tenant che la sostituisce.', 'This is a global rule: saving creates a tenant rule that overrides it.', 'Dies ist eine globale Regel: Beim Speichern entsteht eine Mandantenregel, die sie überschreibt.', 'Ceci est une règle globale : l’enregistrer crée une règle du locataire qui la remplace.'],
            'POOL.UI.rule.global' => ['Globale', 'Global', 'Global', 'Globale'],
            'POOL.UI.rule.requiredFields' => ['Compila codice, prodotto chimico, obiettivo e quantità.', 'Fill in code, chemical, target and amounts.', 'Code, Chemikalie, Ziel und Mengen ausfüllen.', 'Renseignez le code, le produit chimique, l’objectif et les quantités.'],
            'POOL.UI.rule.code' => ['Codice', 'Code', 'Code', 'Code'],
            'POOL.UI.rule.chemical' => ['Prodotto chimico', 'Chemical', 'Chemikalie', 'Produit chimique'],
            'POOL.UI.rule.product' => ['Articolo a magazzino', 'ERP product', 'ERP-Artikel', 'Article ERP'],
            'POOL.UI.rule.productName' => ['Nome mostrato', 'Display name', 'Anzeigename', 'Nom affiché'],
            'POOL.UI.rule.target' => ['Obiettivo', 'Target', 'Ziel', 'Objectif'],
            'POOL.UI.rule.mode' => ['Modalità di calcolo', 'Calculation mode', 'Berechnungsmodus', 'Mode de calcul'],
            'POOL.UI.rule.amountPerM3' => ['Quantità per m³', 'Amount per m³', 'Menge pro m³', 'Quantité par m³'],
            'POOL.UI.rule.perDelta' => ['Quantità per unità di variazione', 'Amount per unit of change', 'Menge pro Änderungseinheit', 'Quantité par unité de variation'],
            'POOL.UI.rule.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'POOL.UI.rule.concentration' => ['Concentrazione (%)', 'Concentration (%)', 'Konzentration (%)', 'Concentration (%)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function visits(): array
    {
        return [
            'POOL.UI.visits.subtitle' => ['Interventi pianificati e completati: esecuzione sul campo, rapporto al cliente e righe in attesa di fatturazione.', 'Planned and completed visits: field execution, customer report and lines waiting to be invoiced.', 'Geplante und abgeschlossene Einsätze: Ausführung vor Ort, Kundenbericht und offene Abrechnungspositionen.', 'Interventions planifiées et terminées : exécution sur le terrain, rapport au client et lignes en attente de facturation.'],
            'POOL.UI.visits.tabVisits' => ['Interventi', 'Visits', 'Einsätze', 'Interventions'],
            'POOL.UI.visits.tabBilling' => ['Da fatturare', 'To invoice', 'Zu verrechnen', 'À facturer'],
            'POOL.UI.visit.execute' => ['Esegui', 'Execute', 'Ausführen', 'Exécuter'],
            'POOL.UI.visit.executeTitle' => ['Esecuzione dell’intervento', 'Visit execution', 'Einsatzausführung', 'Exécution de l’intervention'],
            'POOL.UI.visit.reschedule' => ['Riprogramma', 'Reschedule', 'Neu planen', 'Replanifier'],
            'POOL.UI.visit.cancel' => ['Annulla intervento', 'Cancel visit', 'Einsatz stornieren', 'Annuler l’intervention'],
            'POOL.UI.visit.cancelConfirm' => ['Annullare questo intervento?', 'Cancel this visit?', 'Diesen Einsatz stornieren?', 'Annuler cette intervention ?'],
            'POOL.UI.visit.viewReport' => ['Rapporto', 'Report', 'Bericht', 'Rapport'],
            'POOL.UI.visit.checklist' => ['Attività da svolgere', 'Checklist', 'Checkliste', 'Liste de contrôle'],
            'POOL.UI.visit.checklistProgress' => ['{done} di {total} attività completate', '{done} of {total} tasks done', '{done} von {total} Aufgaben erledigt', '{done} tâches sur {total} terminées'],
            'POOL.UI.visit.stepNote' => ['Nota', 'Note', 'Notiz', 'Note'],
            'POOL.UI.visit.readings' => ['Misure dell’acqua', 'Water readings', 'Wassermesswerte', 'Mesures de l’eau'],
            'POOL.UI.visit.consumables' => ['Prodotti e materiali usati', 'Products and materials used', 'Verwendete Produkte und Materialien', 'Produits et matériaux utilisés'],
            'POOL.UI.visit.chemical' => ['Prodotto chimico', 'Chemical', 'Chemikalie', 'Produit chimique'],
            'POOL.UI.visit.addConsumable' => ['Aggiungi prodotto', 'Add product', 'Produkt hinzufügen', 'Ajouter un produit'],
            'POOL.UI.visit.fromVanStock' => ['Dal magazzino del furgone', 'From the van stock', 'Ab Lager des Fahrzeugs', 'Du stock du véhicule'],
            'POOL.UI.visit.vanWarehouse' => ['Magazzino del furgone', 'Van warehouse', 'Fahrzeuglager', 'Entrepôt du véhicule'],
            'POOL.UI.visit.vanWarehouseRequired' => ['Scegli il magazzino del furgone per scaricare i prodotti.', 'Pick the van warehouse to draw the products from.', 'Fahrzeuglager wählen, um die Produkte zu entnehmen.', 'Choisissez l’entrepôt du véhicule pour y prélever les produits.'],
            'POOL.UI.visit.photos' => ['Foto prima e dopo', 'Before and after photos', 'Fotos vorher und nachher', 'Photos avant et après'],
            'POOL.UI.visit.photoHint' => ['JPEG, PNG o WebP, al massimo {size} MB per foto.', 'JPEG, PNG or WebP, at most {size} MB per photo.', 'JPEG, PNG oder WebP, höchstens {size} MB pro Foto.', 'JPEG, PNG ou WebP, {size} Mo au maximum par photo.'],
            'POOL.UI.visit.photoRejected' => ['Foto rifiutata: usa JPEG, PNG o WebP fino a {size} MB.', 'Photo rejected: use JPEG, PNG or WebP up to {size} MB.', 'Foto abgelehnt: JPEG, PNG oder WebP bis {size} MB verwenden.', 'Photo refusée : utilisez du JPEG, PNG ou WebP jusqu’à {size} Mo.'],
            'POOL.UI.visit.closing' => ['Chiusura', 'Closing', 'Abschluss', 'Clôture'],
            'POOL.UI.visit.completedAt' => ['Completato il', 'Completed at', 'Abgeschlossen am', 'Terminée le'],
            'POOL.UI.visit.waterMakeup' => ['Acqua di reintegro (m³)', 'Make-up water (m³)', 'Nachspeisewasser (m³)', 'Eau d’appoint (m³)'],
            'POOL.UI.visit.backwash' => ['Controlavaggio del filtro eseguito', 'Filter backwash performed', 'Filterrückspülung durchgeführt', 'Contre-lavage du filtre effectué'],
            'POOL.UI.visit.notes' => ['Note del tecnico', 'Technician notes', 'Notizen des Technikers', 'Notes du technicien'],
            'POOL.UI.visit.complete' => ['Completa l’intervento', 'Complete the visit', 'Einsatz abschliessen', 'Terminer l’intervention'],
            'POOL.UI.visit.completed' => ['Intervento completato', 'Visit completed', 'Einsatz abgeschlossen', 'Intervention terminée'],
            'POOL.UI.visit.stockMovements' => ['Movimenti di magazzino generati: {count}', 'Stock movements created: {count}', 'Erzeugte Lagerbewegungen: {count}', 'Mouvements de stock générés : {count}'],
            'POOL.UI.visit.billableLines' => ['Righe da fatturare', 'Billable lines', 'Abrechenbare Positionen', 'Lignes à facturer'],
            'POOL.UI.billing.intro' => ['Consumabili extra degli interventi completati, raggruppati per cliente e canale di fatturazione.', 'Extra consumables of the completed visits, grouped by customer and invoicing channel.', 'Zusätzliche Verbrauchsmaterialien der abgeschlossenen Einsätze, gruppiert nach Kunde und Rechnungskanal.', 'Consommables supplémentaires des interventions terminées, regroupés par client et canal de facturation.'],
            'POOL.UI.billing.total' => ['Totale netto', 'Net total', 'Netto-Total', 'Total net'],
            'POOL.UI.billing.unknownCustomer' => ['Cliente non indicato', 'Customer not set', 'Kunde nicht angegeben', 'Client non renseigné'],
            'POOL.UI.report.title' => ['Rapporto di intervento', 'Visit report', 'Einsatzbericht', 'Rapport d’intervention'],
            'POOL.UI.report.number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'POOL.UI.report.readings' => ['Misure e conformità', 'Readings and compliance', 'Messwerte und Konformität', 'Mesures et conformité'],
            'POOL.UI.report.parameter' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'POOL.UI.report.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'POOL.UI.report.limits' => ['Limiti', 'Limits', 'Grenzwerte', 'Limites'],
            'POOL.UI.report.chemicals' => ['Prodotti aggiunti', 'Chemicals added', 'Zugegebene Produkte', 'Produits ajoutés'],
            'POOL.UI.report.tasks' => ['Attività svolte', 'Tasks performed', 'Durchgeführte Aufgaben', 'Tâches effectuées'],
            'POOL.UI.report.done' => ['Eseguita', 'Done', 'Erledigt', 'Effectuée'],
            'POOL.UI.report.notDone' => ['Non eseguita', 'Not done', 'Nicht erledigt', 'Non effectuée'],
            'POOL.UI.report.print' => ['Stampa il rapporto', 'Print the report', 'Bericht drucken', 'Imprimer le rapport'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function register(): array
    {
        return [
            'POOL.UI.register.subtitle' => ['Controlli dell’acqua, controlavaggi, reintegri, sanificazioni e azioni correttive, pronti per ASL, ATS, BAG e UFAEG.', 'Water tests, backwashes, make-up water, sanitizations and corrective actions, ready for ASL, ATS, BAG and UFAEG inspections.', 'Wasserproben, Rückspülungen, Nachspeisungen, Sanitisierungen und Korrekturmassnahmen, bereit für ASL, ATS, BAG und UFAEG.', 'Contrôles de l’eau, contre-lavages, appoints, désinfections et actions correctives, prêts pour ASL, ATS, BAG et UFAEG.'],
            'POOL.UI.register.outOfSpecOnly' => ['Solo fuori norma', 'Out of spec only', 'Nur ausserhalb der Norm', 'Hors norme uniquement'],
            'POOL.UI.register.exportCsv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'POOL.UI.register.newEntry' => ['Nuova voce', 'New entry', 'Neuer Eintrag', 'Nouvelle entrée'],
            'POOL.UI.register.entriesTotal' => ['Voci nel periodo', 'Entries in the period', 'Einträge im Zeitraum', 'Entrées sur la période'],
            'POOL.UI.register.outOfSpecTotal' => ['Voci fuori norma', 'Out-of-spec entries', 'Einträge ausserhalb der Norm', 'Entrées hors norme'],
            'POOL.UI.register.backwashTotal' => ['Controlavaggi', 'Backwashes', 'Rückspülungen', 'Contre-lavages'],
            'POOL.UI.register.makeupTotal' => ['Acqua di reintegro (m³)', 'Make-up water (m³)', 'Nachspeisewasser (m³)', 'Eau d’appoint (m³)'],
            'POOL.UI.register.readings' => ['Misure', 'Readings', 'Messwerte', 'Mesures'],
            'POOL.UI.register.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'POOL.UI.register.outOfSpec' => ['Fuori norma', 'Out of spec', 'Ausserhalb der Norm', 'Hors norme'],
            'POOL.UI.register.quantity' => ['Volume (m³)', 'Volume (m³)', 'Volumen (m³)', 'Volume (m³)'],
            'POOL.UI.register.correctiveAction' => ['Azione correttiva adottata', 'Corrective action taken', 'Ergriffene Korrekturmassnahme', 'Action corrective menée'],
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
