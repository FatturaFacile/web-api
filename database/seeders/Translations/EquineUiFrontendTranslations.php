<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the equine veterinary clinics, riding schools and stables vertical (Mod 377): navigation and page titles, the
 * compliance dashboard, patient dossiers with the FEI silhouette and the food chain lock, the co-ownership syndicate, clinical visits,
 * the medication console with the anti-doping preview, the pre-purchase exam wizard, reproduction and the cryo bank, the stable and the
 * farrier scheduler, and the syndicate billing console.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (UELN, FEI, FISE, FSSN, DPA, REV, OMedV, TVD, Agate, PPE, DICOM, AAEP, LFG, SDI, QR-Bill) stay untranslated.
 * Placeholders are written {name}. The enumeration labels (EQUINE.V.*), the substances, the PPE catalogs and the API codes
 * (EQUINE.MSG.* and EQUINE.ERR.*) are seeded by the equine API module and are not repeated here.
 */
final class EquineUiFrontendTranslations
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
            self::dashboardAndDossiers(),
            self::clinical(),
            self::prepurchaseExam(),
            self::reproduction(),
            self::stable(),
            self::billing(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.EQUINE' => ['Cliniche equine e maneggi', 'Equine clinics and stables', 'Pferdekliniken und Reitställe', 'Cliniques équines et écuries'],
            'NAV.EQUINE_DASHBOARD' => ['Conformità e scadenze', 'Compliance and deadlines', 'Compliance und Fristen', 'Conformité et échéances'],
            'NAV.EQUINE_DOSSIERS' => ['Cartelle cliniche', 'Patient dossiers', 'Patientenakten', 'Dossiers patients'],
            'NAV.EQUINE_DOSSIER' => ['Cartella del cavallo', 'Horse dossier', 'Pferdeakte', 'Dossier du cheval'],
            'NAV.EQUINE_CLINICAL' => ['Clinica e farmaci', 'Clinical and medication', 'Klinik und Medikation', 'Clinique et médicaments'],
            'NAV.EQUINE_REPRODUCTION' => ['Riproduzione e criobanca', 'Reproduction and cryo bank', 'Fortpflanzung und Kryobank', 'Reproduction et cryobanque'],
            'NAV.EQUINE_STABLE' => ['Scuderia e maniscalco', 'Stable and farrier', 'Stall und Hufschmied', 'Écurie et maréchal-ferrant'],
            'NAV.EQUINE_BILLING' => ['Fatturazione sindacato', 'Syndicate billing', 'Syndikatsabrechnung', 'Facturation du syndicat'],
            'PAGE_TITLE.EQUINE_DASHBOARD' => ['Cliniche equine: conformità, antidoping e scadenze', 'Equine clinics: compliance, anti-doping and deadlines', 'Pferdekliniken: Compliance, Anti-Doping und Fristen', 'Cliniques équines : conformité, antidopage et échéances'],
            'PAGE_TITLE.EQUINE_DOSSIERS' => ['Cartelle cliniche dei cavalli', 'Horse patient dossiers', 'Patientenakten der Pferde', 'Dossiers patients des chevaux'],
            'PAGE_TITLE.EQUINE_DOSSIER' => ['Cartella 360 del cavallo', 'Horse 360 dossier', '360-Grad-Akte des Pferdes', 'Dossier 360 du cheval'],
            'PAGE_TITLE.EQUINE_CLINICAL' => ['Visite, farmaci e visita di compravendita (PPE)', 'Visits, medication and pre-purchase exam (PPE)', 'Besuche, Medikation und Ankaufsuntersuchung (PPE)', 'Visites, médicaments et visite d’achat (PPE)'],
            'PAGE_TITLE.EQUINE_REPRODUCTION' => ['Cicli riproduttivi, LFG 48 h e criobanca', 'Breeding cycles, LFG 48 h and cryo bank', 'Zuchtzyklen, LFG 48 h und Kryobank', 'Cycles de reproduction, LFG 48 h et cryobanque'],
            'PAGE_TITLE.EQUINE_STABLE' => ['Box, paddock, razioni e maniscalco', 'Boxes, paddocks, feeding and farrier', 'Boxen, Paddocks, Fütterung und Hufschmied', 'Boxes, paddocks, rations et maréchal-ferrant'],
            'PAGE_TITLE.EQUINE_BILLING' => ['Fatturazione dei sindacati di proprietà', 'Co-ownership syndicate billing', 'Abrechnung der Eigentümersyndikate', 'Facturation des syndicats de copropriété'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'EQUINE.UI.action.addSupplement' => ['Aggiungi integratore', 'Add supplement', 'Ergänzungsfutter hinzufügen', 'Ajouter un complément'],
            'EQUINE.UI.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'EQUINE.UI.action.backToList' => ['Torna all’elenco', 'Back to the list', 'Zurück zur Liste', 'Retour à la liste'],
            'EQUINE.UI.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'EQUINE.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'EQUINE.UI.action.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'EQUINE.UI.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'EQUINE.UI.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'EQUINE.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'EQUINE.UI.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'EQUINE.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'EQUINE.UI.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'EQUINE.UI.no' => ['No', 'No', 'Nein', 'Non'],
            'EQUINE.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'],
            'EQUINE.UI.validation.ueln' => ['L’UELN deve avere 15 caratteri: 3 cifre del paese e 12 caratteri alfanumerici maiuscoli.', 'The UELN must have 15 characters: 3 country digits and 12 uppercase alphanumeric characters.', 'Die UELN muss 15 Zeichen haben: 3 Ländernummern und 12 alphanumerische Grossbuchstaben.', 'L’UELN doit comporter 15 caractères : 3 chiffres du pays et 12 caractères alphanumériques majuscules.'],
            'EQUINE.UI.validation.microchip' => ['Il microchip deve avere esattamente 15 cifre.', 'The microchip must have exactly 15 digits.', 'Der Mikrochip muss genau 15 Ziffern haben.', 'La puce électronique doit comporter exactement 15 chiffres.'],
            'EQUINE.UI.validation.period' => ['La data finale non può precedere quella iniziale.', 'The end date cannot be before the start date.', 'Das Enddatum darf nicht vor dem Startdatum liegen.', 'La date de fin ne peut pas précéder la date de début.'],
            'EQUINE.UI.msg.saved' => ['Cartella salvata.', 'Dossier saved.', 'Akte gespeichert.', 'Dossier enregistré.'],
            'EQUINE.UI.msg.dossierCreated' => ['Cartella creata.', 'Dossier created.', 'Akte erstellt.', 'Dossier créé.'],
            'EQUINE.UI.msg.foodChainSaved' => ['Stato della filiera alimentare aggiornato.', 'Food chain status updated.', 'Status der Lebensmittelkette aktualisiert.', 'Statut de la chaîne alimentaire mis à jour.'],
            'EQUINE.UI.msg.sharesSaved' => ['Quote di proprietà salvate.', 'Ownership shares saved.', 'Eigentumsanteile gespeichert.', 'Parts de propriété enregistrées.'],
            'EQUINE.UI.msg.visitSaved' => ['Visita registrata.', 'Visit recorded.', 'Besuch erfasst.', 'Visite enregistrée.'],
            'EQUINE.UI.msg.lotSaved' => ['Lotto registrato.', 'Lot recorded.', 'Los erfasst.', 'Lot enregistré.'],
            'EQUINE.UI.msg.medicationSaved' => ['Somministrazione registrata.', 'Administration recorded.', 'Verabreichung erfasst.', 'Administration enregistrée.'],
            'EQUINE.UI.msg.ppeStageSaved' => ['Fase salvata.', 'Stage saved.', 'Phase gespeichert.', 'Étape enregistrée.'],
            'EQUINE.UI.msg.ppeCompleted' => ['Visita di compravendita completata e firmata.', 'Pre-purchase exam completed and signed.', 'Ankaufsuntersuchung abgeschlossen und unterzeichnet.', 'Visite d’achat terminée et signée.'],
            'EQUINE.UI.msg.cycleSaved' => ['Ciclo riproduttivo registrato.', 'Breeding cycle recorded.', 'Zuchtzyklus erfasst.', 'Cycle de reproduction enregistré.'],
            'EQUINE.UI.msg.examSaved' => ['Esame follicolare registrato.', 'Follicular exam recorded.', 'Follikeluntersuchung erfasst.', 'Examen folliculaire enregistré.'],
            'EQUINE.UI.msg.foalingSaved' => ['Parto registrato.', 'Foaling recorded.', 'Abfohlung erfasst.', 'Poulinage enregistré.'],
            'EQUINE.UI.msg.strawSaved' => ['Magazzino pagliette aggiornato.', 'Straw stock updated.', 'Strohhalm-Bestand aktualisiert.', 'Stock de paillettes mis à jour.'],
            'EQUINE.UI.msg.shipmentSaved' => ['Spedizione di seme preparata.', 'Semen shipment prepared.', 'Samenversand vorbereitet.', 'Expédition de semence préparée.'],
            'EQUINE.UI.msg.shipmentUpdated' => ['Stato della spedizione aggiornato.', 'Shipment status updated.', 'Versandstatus aktualisiert.', 'Statut de l’expédition mis à jour.'],
            'EQUINE.UI.msg.boxSaved' => ['Box salvato.', 'Box saved.', 'Box gespeichert.', 'Box enregistré.'],
            'EQUINE.UI.msg.boxAssigned' => ['Assegnazione del box aggiornata.', 'Box assignment updated.', 'Boxenzuteilung aktualisiert.', 'Attribution du box mise à jour.'],
            'EQUINE.UI.msg.diarySaved' => ['Annotazione registrata nel diario.', 'Diary entry recorded.', 'Tagebucheintrag erfasst.', 'Entrée du journal enregistrée.'],
            'EQUINE.UI.msg.farrierSaved' => ['Intervento del maniscalco registrato.', 'Farrier service recorded.', 'Hufschmied-Einsatz erfasst.', 'Intervention du maréchal-ferrant enregistrée.'],
            'EQUINE.UI.msg.expenseSaved' => ['Spesa registrata.', 'Expense recorded.', 'Ausgabe erfasst.', 'Dépense enregistrée.'],
            'EQUINE.UI.msg.invoicesGenerated' => ['Fatture generate per ogni comproprietario.', 'Invoices generated for each co-owner.', 'Rechnungen für jeden Miteigentümer erstellt.', 'Factures générées pour chaque copropriétaire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'EQUINE.UI.field.administeredAt' => ['Data e ora di somministrazione', 'Administration date and time', 'Datum und Zeit der Verabreichung', 'Date et heure d’administration'],
            'EQUINE.UI.field.admittedAt' => ['Ricoverato il', 'Admitted at', 'Aufgenommen am', 'Admis le'],
            'EQUINE.UI.field.birthDate' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'EQUINE.UI.field.breed' => ['Razza', 'Breed', 'Rasse', 'Race'],
            'EQUINE.UI.field.carrier' => ['Corriere', 'Carrier', 'Transporteur', 'Transporteur'],
            'EQUINE.UI.field.clinicalNotes' => ['Note cliniche', 'Clinical notes', 'Klinische Notizen', 'Notes cliniques'],
            'EQUINE.UI.field.coatColor' => ['Mantello', 'Coat colour', 'Fellfarbe', 'Robe'],
            'EQUINE.UI.field.contractFeeNet' => ['Compenso del contratto (netto)', 'Contract fee (net)', 'Vertragsgebühr (netto)', 'Honoraires du contrat (net)'],
            'EQUINE.UI.field.contractType' => ['Tipo di contratto', 'Contract type', 'Vertragsart', 'Type de contrat'],
            'EQUINE.UI.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'EQUINE.UI.field.dischargedAt' => ['Dimesso il', 'Discharged at', 'Entlassen am', 'Sorti le'],
            'EQUINE.UI.field.dischargeSummary' => ['Lettera di dimissione', 'Discharge summary', 'Austrittsbericht', 'Compte rendu de sortie'],
            'EQUINE.UI.field.dispatchedAt' => ['Data e ora di spedizione', 'Dispatch date and time', 'Datum und Zeit des Versands', 'Date et heure d’expédition'],
            'EQUINE.UI.field.doseMl' => ['Dose (ml)', 'Dose (ml)', 'Dosis (ml)', 'Dose (ml)'],
            'EQUINE.UI.field.electrolytes' => ['Elettroliti', 'Electrolytes', 'Elektrolyte', 'Électrolytes'],
            'EQUINE.UI.field.expiresOn' => ['Scadenza', 'Expiry date', 'Verfallsdatum', 'Date de péremption'],
            'EQUINE.UI.field.farrierName' => ['Maniscalco', 'Farrier', 'Hufschmied', 'Maréchal-ferrant'],
            'EQUINE.UI.field.feeNet' => ['Onorario (netto)', 'Fee (net)', 'Honorar (netto)', 'Honoraires (net)'],
            'EQUINE.UI.field.foodChainStatus' => ['Filiera alimentare', 'Food chain status', 'Status Lebensmittelkette', 'Statut chaîne alimentaire'],
            'EQUINE.UI.field.hayKg' => ['Fieno (kg)', 'Hay (kg)', 'Heu (kg)', 'Foin (kg)'],
            'EQUINE.UI.field.horse' => ['Cavallo', 'Horse', 'Pferd', 'Cheval'],
            'EQUINE.UI.field.hospitalization' => ['Ricovero', 'Hospitalization', 'Hospitalisation', 'Hospitalisation'],
            'EQUINE.UI.field.intervalWeeks' => ['Intervallo (settimane)', 'Interval (weeks)', 'Intervall (Wochen)', 'Intervalle (semaines)'],
            'EQUINE.UI.field.jurisdiction' => ['Giurisdizione', 'Jurisdiction', 'Rechtsraum', 'Juridiction'],
            'EQUINE.UI.field.lastCoggins' => ['Ultimo test di Coggins', 'Last Coggins test', 'Letzter Coggins-Test', 'Dernier test de Coggins'],
            'EQUINE.UI.field.lastEhv' => ['Ultima vaccinazione EHV', 'Last EHV vaccination', 'Letzte EHV-Impfung', 'Dernière vaccination EHV'],
            'EQUINE.UI.field.lastFeiFlu' => ['Ultima vaccinazione influenza (FEI)', 'Last influenza vaccination (FEI)', 'Letzte Influenza-Impfung (FEI)', 'Dernière vaccination grippe (FEI)'],
            'EQUINE.UI.field.location' => ['Sede', 'Location', 'Standort', 'Emplacement'],
            'EQUINE.UI.field.locationLabel' => ['Nome della sede (clinica o furgone)', 'Location name (clinic or van)', 'Name des Standorts (Klinik oder Transporter)', 'Nom de l’emplacement (clinique ou camionnette)'],
            'EQUINE.UI.field.lot' => ['Lotto', 'Lot', 'Los', 'Lot'],
            'EQUINE.UI.field.mare' => ['Fattrice', 'Mare', 'Stute', 'Jument'],
            'EQUINE.UI.field.microchip' => ['Microchip', 'Microchip', 'Mikrochip', 'Puce électronique'],
            'EQUINE.UI.field.mlRemaining' => ['Volume residuo', 'Volume remaining', 'Restvolumen', 'Volume restant'],
            'EQUINE.UI.field.mlTotal' => ['Volume totale (ml)', 'Total volume (ml)', 'Gesamtvolumen (ml)', 'Volume total (ml)'],
            'EQUINE.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'EQUINE.UI.field.nextCoggins' => ['Prossimo test di Coggins', 'Next Coggins test', 'Nächster Coggins-Test', 'Prochain test de Coggins'],
            'EQUINE.UI.field.nextDentistry' => ['Prossima visita dentale', 'Next dental check', 'Nächste Zahnkontrolle', 'Prochain contrôle dentaire'],
            'EQUINE.UI.field.nextDeworming' => ['Prossima sverminazione', 'Next deworming', 'Nächste Entwurmung', 'Prochain vermifuge'],
            'EQUINE.UI.field.nextEhv' => ['Prossimo richiamo EHV', 'Next EHV booster', 'Nächste EHV-Auffrischung', 'Prochain rappel EHV'],
            'EQUINE.UI.field.nextFarrier' => ['Prossimo maniscalco', 'Next farrier visit', 'Nächster Hufschmied-Termin', 'Prochain passage du maréchal-ferrant'],
            'EQUINE.UI.field.nextFeiFlu' => ['Prossimo richiamo influenza (FEI)', 'Next influenza booster (FEI)', 'Nächste Influenza-Auffrischung (FEI)', 'Prochain rappel grippe (FEI)'],
            'EQUINE.UI.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'EQUINE.UI.field.oatsKg' => ['Avena (kg)', 'Oats (kg)', 'Hafer (kg)', 'Avoine (kg)'],
            'EQUINE.UI.field.owner' => ['Proprietario principale', 'Primary owner', 'Hauptbesitzer', 'Propriétaire principal'],
            'EQUINE.UI.field.passportAuthority' => ['Ente emittente del passaporto', 'Passport authority', 'Passausstellende Stelle', 'Autorité du passeport'],
            'EQUINE.UI.field.passportNumber' => ['Numero di passaporto', 'Passport number', 'Passnummer', 'Numéro de passeport'],
            'EQUINE.UI.field.prescriptionNote' => ['Nota di prescrizione', 'Prescription note', 'Verschreibungsnotiz', 'Note de prescription'],
            'EQUINE.UI.field.productName' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'EQUINE.UI.field.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'EQUINE.UI.field.recipient' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'EQUINE.UI.field.route' => ['Via di somministrazione', 'Route of administration', 'Applikationsweg', 'Voie d’administration'],
            'EQUINE.UI.field.serviceType' => ['Tipo di intervento', 'Service type', 'Art des Einsatzes', 'Type d’intervention'],
            'EQUINE.UI.field.sex' => ['Sesso', 'Sex', 'Geschlecht', 'Sexe'],
            'EQUINE.UI.field.stallion' => ['Stallone', 'Stallion', 'Hengst', 'Étalon'],
            'EQUINE.UI.field.stallionName' => ['Nome dello stallone', 'Stallion name', 'Name des Hengstes', 'Nom de l’étalon'],
            'EQUINE.UI.field.stallionUeln' => ['UELN dello stallone', 'Stallion UELN', 'UELN des Hengstes', 'UELN de l’étalon'],
            'EQUINE.UI.field.substance' => ['Sostanza', 'Substance', 'Substanz', 'Substance'],
            'EQUINE.UI.field.supplement' => ['Integratore', 'Supplement', 'Ergänzungsfutter', 'Complément'],
            'EQUINE.UI.field.trackingCode' => ['Codice di tracciamento', 'Tracking code', 'Sendungsnummer', 'Code de suivi'],
            'EQUINE.UI.field.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'EQUINE.UI.field.unitCostPerMl' => ['Costo per ml', 'Cost per ml', 'Kosten pro ml', 'Coût par ml'],
            'EQUINE.UI.field.vatRate' => ['Aliquota IVA (%)', 'VAT rate (%)', 'MwSt.-Satz (%)', 'Taux de TVA (%)'],
            'EQUINE.UI.field.veterinarian' => ['Veterinario', 'Veterinarian', 'Tierarzt', 'Vétérinaire'],
            'EQUINE.UI.field.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'EQUINE.UI.column.clearance' => ['Via libera antidoping', 'Anti-doping clearance', 'Anti-Doping-Freigabe', 'Autorisation antidopage'],
            'EQUINE.UI.column.date' => ['Data', 'Date', 'Datum', 'Date'],
            'EQUINE.UI.column.daysLeft' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'EQUINE.UI.column.deadline' => ['Scadenza', 'Deadline', 'Frist', 'Échéance'],
            'EQUINE.UI.column.dueDate' => ['Data di scadenza', 'Due date', 'Fälligkeitsdatum', 'Date d’échéance'],
            'EQUINE.UI.column.horse' => ['Cavallo', 'Horse', 'Pferd', 'Cheval'],
            'EQUINE.UI.column.lfgStatus' => ['Garanzia puledro vivo (LFG)', 'Live foal guarantee (LFG)', 'Lebendfohlen-Garantie (LFG)', 'Garantie poulain vivant (LFG)'],
            'EQUINE.UI.column.nextDue' => ['Prossima scadenza', 'Next due', 'Nächste Fälligkeit', 'Prochaine échéance'],
            'EQUINE.UI.column.revStatus' => ['Registro REV / OMedV', 'REV / OMedV register', 'REV- / OMedV-Register', 'Registre REV / OMedV'],
            'EQUINE.UI.column.season' => ['Stagione', 'Season', 'Saison', 'Saison'],
            'EQUINE.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'EQUINE.UI.column.visitType' => ['Tipo di visita', 'Visit type', 'Besuchsart', 'Type de visite'],
            'EQUINE.UI.section.identity' => ['Identità', 'Identity', 'Identität', 'Identité'],
            'EQUINE.UI.section.passport' => ['Passaporto e identificazione', 'Passport and identification', 'Pass und Identifikation', 'Passeport et identification'],
            'EQUINE.UI.section.deadlines' => ['Vaccinazioni e scadenze', 'Vaccinations and deadlines', 'Impfungen und Fristen', 'Vaccinations et échéances'],
            'EQUINE.UI.section.feeding' => ['Piano alimentare', 'Feeding plan', 'Fütterungsplan', 'Plan d’alimentation'],
            'EQUINE.UI.section.silhouette' => ['Silhouette FEI', 'FEI silhouette', 'FEI-Silhouette', 'Silhouette FEI'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboardAndDossiers(): array
    {
        return [
            'EQUINE.UI.dashboard.subtitle' => ['Blocchi antidoping in corso e scadenze di vaccini, maniscalco, Coggins, sverminazione e dentista.', 'Running anti-doping blocks and deadlines for vaccines, farrier, Coggins, deworming and dentistry.', 'Laufende Anti-Doping-Sperren und Fristen für Impfungen, Hufschmied, Coggins, Entwurmung und Zahnpflege.', 'Blocages antidopage en cours et échéances des vaccins, maréchal-ferrant, Coggins, vermifuge et dentiste.'],
            'EQUINE.UI.dashboard.horizon' => ['Orizzonte', 'Horizon', 'Zeithorizont', 'Horizon'],
            'EQUINE.UI.dashboard.horizonDays' => ['{days} giorni', '{days} days', '{days} Tage', '{days} jours'],
            'EQUINE.UI.dashboard.antidopingBlocked' => ['{count} cavalli con blocco antidoping ancora attivo', '{count} horses with an anti-doping block still running', '{count} Pferde mit noch laufender Anti-Doping-Sperre', '{count} chevaux avec un blocage antidopage encore actif'],
            'EQUINE.UI.dashboard.clearance' => ['Via libera dal', 'Cleared from', 'Freigabe ab', 'Autorisé à partir du'],
            'EQUINE.UI.dashboard.kpiBlocked' => ['Blocchi antidoping', 'Anti-doping blocks', 'Anti-Doping-Sperren', 'Blocages antidopage'],
            'EQUINE.UI.dossiers.subtitle' => ['Cerca per UELN, microchip o nome e apri la cartella 360 del cavallo.', 'Search by UELN, microchip or name and open the 360 dossier of the horse.', 'Nach UELN, Mikrochip oder Name suchen und die 360-Grad-Akte des Pferdes öffnen.', 'Recherchez par UELN, puce ou nom et ouvrez le dossier 360 du cheval.'],
            'EQUINE.UI.dossiers.search' => ['Ricerca', 'Search', 'Suche', 'Recherche'],
            'EQUINE.UI.dossiers.searchPlaceholder' => ['UELN, microchip o nome', 'UELN, microchip or name', 'UELN, Mikrochip oder Name', 'UELN, puce ou nom'],
            'EQUINE.UI.dossiers.new' => ['Nuova cartella', 'New dossier', 'Neue Akte', 'Nouveau dossier'],
            'EQUINE.UI.detail.subtitle' => ['Identità, conformità, comproprietà, clinica, maniscalco, riproduzione e fatturazione in un’unica vista.', 'Identity, compliance, co-ownership, clinic, farrier, reproduction and billing in a single view.', 'Identität, Compliance, Miteigentum, Klinik, Hufschmied, Fortpflanzung und Abrechnung in einer Ansicht.', 'Identité, conformité, copropriété, clinique, maréchal-ferrant, reproduction et facturation dans une seule vue.'],
            'EQUINE.UI.detail.endorsements' => ['Annotazioni sul passaporto', 'Passport endorsements', 'Passeinträge', 'Mentions sur le passeport'],
            'EQUINE.UI.detail.unbilledTotal' => ['Spese non ancora fatturate (netto)', 'Unbilled expenses (net)', 'Noch nicht abgerechnete Ausgaben (netto)', 'Dépenses non encore facturées (net)'],
            'EQUINE.UI.foodChain.locked' => ['Stato bloccato: NON_DPA non è reversibile.', 'Status locked: NON_DPA cannot be reverted.', 'Status gesperrt: NON_DPA ist nicht umkehrbar.', 'Statut verrouillé : NON_DPA n’est pas réversible.'],
            'EQUINE.UI.foodChain.antidopingUntil' => ['Blocco antidoping fino al', 'Anti-doping block until', 'Anti-Doping-Sperre bis', 'Blocage antidopage jusqu’au'],
            'EQUINE.UI.foodChain.confirmTitle' => ['Confermare lo stato NON_DPA?', 'Confirm the NON_DPA status?', 'Status NON_DPA bestätigen?', 'Confirmer le statut NON_DPA ?'],
            'EQUINE.UI.foodChain.confirmOk' => ['Imposta NON_DPA per sempre', 'Set NON_DPA permanently', 'NON_DPA dauerhaft setzen', 'Définir NON_DPA définitivement'],
            'EQUINE.UI.foodChain.irreversibleTitle' => ['Operazione irreversibile', 'Irreversible operation', 'Nicht umkehrbarer Vorgang', 'Opération irréversible'],
            'EQUINE.UI.foodChain.irreversible' => ['Un cavallo NON_DPA non entra mai nella filiera alimentare umana. Dopo la conferma lo stato non potrà più tornare DPA e il selettore verrà bloccato.', 'A NON_DPA horse never enters the human food chain. After you confirm, the status can no longer return to DPA and the selector is locked.', 'Ein NON_DPA-Pferd gelangt nie in die menschliche Lebensmittelkette. Nach der Bestätigung kann der Status nicht mehr zu DPA zurückkehren und die Auswahl wird gesperrt.', 'Un cheval NON_DPA n’entre jamais dans la chaîne alimentaire humaine. Après confirmation, le statut ne pourra plus redevenir DPA et le sélecteur sera verrouillé.'],
            'EQUINE.UI.tab.identity' => ['Identità e passaporto', 'Identity and passport', 'Identität und Pass', 'Identité et passeport'],
            'EQUINE.UI.tab.compliance' => ['Linea del tempo conformità', 'Compliance timeline', 'Compliance-Zeitleiste', 'Chronologie de conformité'],
            'EQUINE.UI.tab.shares' => ['Sindacato di comproprietà', 'Co-ownership syndicate', 'Miteigentümer-Syndikat', 'Syndicat de copropriété'],
            'EQUINE.UI.tab.visits' => ['Visite cliniche', 'Clinical visits', 'Klinische Besuche', 'Visites cliniques'],
            'EQUINE.UI.tab.medications' => ['Farmaci', 'Medications', 'Medikamente', 'Médicaments'],
            'EQUINE.UI.tab.farrier' => ['Maniscalco', 'Farrier', 'Hufschmied', 'Maréchal-ferrant'],
            'EQUINE.UI.tab.reproduction' => ['Riproduzione', 'Reproduction', 'Fortpflanzung', 'Reproduction'],
            'EQUINE.UI.tab.billing' => ['Fatturazione', 'Billing', 'Abrechnung', 'Facturation'],
            'EQUINE.UI.empty.compliance' => ['Nessuna scadenza da mostrare.', 'No deadlines to show.', 'Keine Fristen vorhanden.', 'Aucune échéance à afficher.'],
            'EQUINE.UI.empty.dossiers' => ['Nessuna cartella trovata.', 'No dossier found.', 'Keine Akte gefunden.', 'Aucun dossier trouvé.'],
            'EQUINE.UI.empty.endorsements' => ['Nessuna annotazione sul passaporto.', 'No passport endorsements.', 'Keine Passeinträge.', 'Aucune mention sur le passeport.'],
            'EQUINE.UI.empty.visits' => ['Nessuna visita registrata.', 'No visits recorded.', 'Keine Besuche erfasst.', 'Aucune visite enregistrée.'],
            'EQUINE.UI.empty.medications' => ['Nessuna somministrazione registrata.', 'No administrations recorded.', 'Keine Verabreichungen erfasst.', 'Aucune administration enregistrée.'],
            'EQUINE.UI.empty.farrier' => ['Nessun intervento del maniscalco.', 'No farrier services.', 'Keine Hufschmied-Einsätze.', 'Aucune intervention du maréchal-ferrant.'],
            'EQUINE.UI.empty.cycles' => ['Nessun ciclo riproduttivo.', 'No breeding cycles.', 'Keine Zuchtzyklen.', 'Aucun cycle de reproduction.'],
            'EQUINE.UI.shares.owner' => ['Proprietario', 'Owner', 'Besitzer', 'Propriétaire'],
            'EQUINE.UI.shares.percentage' => ['Quota (%)', 'Share (%)', 'Anteil (%)', 'Part (%)'],
            'EQUINE.UI.shares.manager' => ['Gestore del sindacato', 'Syndicate manager', 'Syndikatsverwalter', 'Gestionnaire du syndicat'],
            'EQUINE.UI.shares.validFrom' => ['Valida dal', 'Valid from', 'Gültig ab', 'Valide à partir du'],
            'EQUINE.UI.shares.validTo' => ['Valida fino al', 'Valid until', 'Gültig bis', 'Valide jusqu’au'],
            'EQUINE.UI.shares.add' => ['Aggiungi quota', 'Add share', 'Anteil hinzufügen', 'Ajouter une part'],
            'EQUINE.UI.shares.total' => ['Totale', 'Total', 'Total', 'Total'],
            'EQUINE.UI.shares.empty' => ['Nessuna quota di proprietà.', 'No ownership shares.', 'Keine Eigentumsanteile.', 'Aucune part de propriété.'],
            'EQUINE.UI.shares.notComplete' => ['Le quote sommano {total} %: devono essere esattamente 100,0000 % (differenza {missing} %). Il salvataggio è disabilitato.', 'The shares add up to {total} %: they must total exactly 100.0000 % (difference {missing} %). Saving is disabled.', 'Die Anteile ergeben {total} %: sie müssen genau 100,0000 % betragen (Differenz {missing} %). Speichern ist deaktiviert.', 'Les parts totalisent {total} % : elles doivent faire exactement 100,0000 % (écart {missing} %). L’enregistrement est désactivé.'],
            'EQUINE.UI.silhouette.tool.whorl' => ['Vortice', 'Whorl', 'Wirbel', 'Épi'],
            'EQUINE.UI.silhouette.tool.sock' => ['Balzana', 'Sock', 'Fessel-Abzeichen', 'Balzane'],
            'EQUINE.UI.silhouette.tool.scar' => ['Cicatrice', 'Scar', 'Narbe', 'Cicatrice'],
            'EQUINE.UI.silhouette.hint' => ['Scegli lo strumento e tocca la silhouette per posizionare il segno; le balzane vengono assegnate all’arto più vicino.', 'Choose the tool and tap the silhouette to place the marking; socks are assigned to the nearest limb.', 'Werkzeug wählen und auf die Silhouette tippen, um das Abzeichen zu setzen; Fesselabzeichen werden dem nächsten Bein zugeordnet.', 'Choisissez l’outil et touchez la silhouette pour placer la marque ; les balzanes sont attribuées au membre le plus proche.'],
            'EQUINE.UI.silhouette.note' => ['Nota del segno', 'Marking note', 'Notiz zum Abzeichen', 'Note de la marque'],
            'EQUINE.UI.silhouette.ariaLabel' => ['Silhouette FEI del cavallo con i quattro arti', 'FEI silhouette of the horse with the four limbs', 'FEI-Silhouette des Pferdes mit den vier Beinen', 'Silhouette FEI du cheval avec les quatre membres'],
            'EQUINE.UI.silhouette.lameness' => ['Zoppia per arto (scala AAEP 0-5)', 'Lameness per limb (AAEP scale 0-5)', 'Lahmheit pro Bein (AAEP-Skala 0-5)', 'Boiterie par membre (échelle AAEP 0-5)'],
            'EQUINE.UI.silhouette.markers' => ['Segni particolari', 'Distinguishing markings', 'Besondere Abzeichen', 'Signalement'],
            'EQUINE.UI.silhouette.noMarkers' => ['Nessun segno posizionato.', 'No markings placed.', 'Keine Abzeichen gesetzt.', 'Aucune marque placée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function clinical(): array
    {
        return [
            'EQUINE.UI.clinical.subtitle' => ['Visite, registro dei farmaci con anteprima antidoping, lotti di clinica e furgone, visita di compravendita.', 'Visits, medication register with anti-doping preview, clinic and van lots, pre-purchase exam.', 'Besuche, Medikamentenregister mit Anti-Doping-Vorschau, Klinik- und Transporter-Lose, Ankaufsuntersuchung.', 'Visites, registre des médicaments avec aperçu antidopage, lots de clinique et de camionnette, visite d’achat.'],
            'EQUINE.UI.clinical.newVisit' => ['Nuova visita', 'New visit', 'Neuer Besuch', 'Nouvelle visite'],
            'EQUINE.UI.clinical.newLot' => ['Nuovo lotto', 'New lot', 'Neues Los', 'Nouveau lot'],
            'EQUINE.UI.clinical.administer' => ['Somministra farmaco', 'Administer medication', 'Medikament verabreichen', 'Administrer un médicament'],
            'EQUINE.UI.clinical.openPpe' => ['Visita di compravendita', 'Pre-purchase exam', 'Ankaufsuntersuchung', 'Visite d’achat'],
            'EQUINE.UI.clinical.endorsed' => ['Annotato sul passaporto', 'Endorsed in passport', 'Im Pass vermerkt', 'Mentionné au passeport'],
            'EQUINE.UI.tab.lots' => ['Lotti farmaci', 'Medication lots', 'Medikamentenlose', 'Lots de médicaments'],
            'EQUINE.UI.empty.lots' => ['Nessun lotto registrato.', 'No lots recorded.', 'Keine Lose erfasst.', 'Aucun lot enregistré.'],
            'EQUINE.UI.medication.title' => ['Somministrazione di un farmaco', 'Medication administration', 'Medikamentenverabreichung', 'Administration d’un médicament'],
            'EQUINE.UI.medication.previewTitle' => ['Anteprima antidoping', 'Anti-doping preview', 'Anti-Doping-Vorschau', 'Aperçu antidopage'],
            'EQUINE.UI.medication.previewHint' => ['Compila cavallo, sostanza, via, dose e data per vedere l’anteprima.', 'Fill in horse, substance, route, dose and date to see the preview.', 'Pferd, Substanz, Applikationsweg, Dosis und Datum ausfüllen, um die Vorschau zu sehen.', 'Renseignez cheval, substance, voie, dose et date pour voir l’aperçu.'],
            'EQUINE.UI.medication.administer' => ['Registra somministrazione', 'Record administration', 'Verabreichung erfassen', 'Enregistrer l’administration'],
            'EQUINE.UI.medication.noLot' => ['Nessun lotto valido con volume residuo per questa sostanza.', 'No valid lot with volume left for this substance.', 'Kein gültiges Los mit Restvolumen für diese Substanz.', 'Aucun lot valide avec du volume restant pour cette substance.'],
            'EQUINE.UI.medication.dpaBlock' => ['Somministrazione bloccata: cavallo DPA', 'Administration blocked: DPA horse', 'Verabreichung gesperrt: DPA-Pferd', 'Administration bloquée : cheval DPA'],
            'EQUINE.UI.medication.passportWarning' => ['La sostanza richiede l’annotazione sul passaporto equino.', 'The substance requires an endorsement in the equine passport.', 'Die Substanz erfordert einen Eintrag im Equidenpass.', 'La substance exige une mention dans le passeport équin.'],
            'EQUINE.UI.medication.essentialWarning' => ['Sostanza essenziale: sospensione di {days} giorni prima dell’ingresso nella filiera alimentare.', 'Essential substance: {days} days withdrawal before entering the food chain.', 'Essenzielle Substanz: {days} Tage Wartezeit vor dem Eintritt in die Lebensmittelkette.', 'Substance essentielle : délai d’attente de {days} jours avant l’entrée dans la chaîne alimentaire.'],
            'EQUINE.UI.medication.withdrawalHours' => ['Tempo di sospensione (ore)', 'Withdrawal time (hours)', 'Wartezeit (Stunden)', 'Délai d’attente (heures)'],
            'EQUINE.UI.medication.detectionHours' => ['Tempo di rilevabilità (ore)', 'Detection time (hours)', 'Nachweiszeit (Stunden)', 'Temps de détection (heures)'],
            'EQUINE.UI.medication.feiClearance' => ['Via libera per le gare FEI', 'FEI competition clearance', 'FEI-Wettkampffreigabe', 'Autorisation de compétition FEI'],
            'EQUINE.UI.medication.revChannel' => ['Registro di trasmissione', 'Transmission register', 'Meldeverzeichnis', 'Registre de transmission'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function prePurchaseExam(): array
    {
        return [
            'EQUINE.UI.ppe.title' => ['Visita di compravendita (PPE) in cinque fasi', 'Five-stage pre-purchase exam (PPE)', 'Ankaufsuntersuchung (PPE) in fünf Phasen', 'Visite d’achat (PPE) en cinq étapes'],
            'EQUINE.UI.ppe.conclusion' => ['Conclusione e firma', 'Conclusion and signature', 'Abschluss und Unterschrift', 'Conclusion et signature'],
            'EQUINE.UI.ppe.cardiovascular' => ['Apparato cardiovascolare', 'Cardiovascular system', 'Herz-Kreislauf-System', 'Appareil cardiovasculaire'],
            'EQUINE.UI.ppe.respiratory' => ['Apparato respiratorio', 'Respiratory system', 'Atemwege', 'Appareil respiratoire'],
            'EQUINE.UI.ppe.ophthalmic' => ['Esame oculare', 'Eye examination', 'Augenuntersuchung', 'Examen oculaire'],
            'EQUINE.UI.ppe.musculoskeletal' => ['Apparato muscolo-scheletrico', 'Musculoskeletal system', 'Bewegungsapparat', 'Appareil locomoteur'],
            'EQUINE.UI.ppe.hard_ground' => ['Terreno duro', 'Hard ground', 'Harter Boden', 'Sol dur'],
            'EQUINE.UI.ppe.soft_ground' => ['Terreno morbido', 'Soft ground', 'Weicher Boden', 'Sol souple'],
            'EQUINE.UI.ppe.gait.walk' => ['Passo', 'Walk', 'Schritt', 'Pas'],
            'EQUINE.UI.ppe.gait.trot' => ['Trotto', 'Trot', 'Trab', 'Trot'],
            'EQUINE.UI.ppe.gait.straight_line' => ['Linea retta', 'Straight line', 'Gerade Linie', 'Ligne droite'],
            'EQUINE.UI.ppe.gait.circles' => ['Cerchi', 'Circles', 'Zirkel', 'Cercles'],
            'EQUINE.UI.ppe.flexionTest' => ['Prova di flessione', 'Flexion test', 'Beugeprobe', 'Test de flexion'],
            'EQUINE.UI.ppe.baseline' => ['Base AAEP', 'Baseline AAEP', 'Ausgang AAEP', 'AAEP initial'],
            'EQUINE.UI.ppe.postFlexion' => ['Dopo flessione', 'Post-flexion', 'Nach Beugung', 'Après flexion'],
            'EQUINE.UI.ppe.exerciseMode' => ['Modalità di esercizio', 'Exercise mode', 'Belastungsart', 'Mode d’exercice'],
            'EQUINE.UI.ppe.respiratoryNoise' => ['Rumore respiratorio', 'Respiratory noise', 'Atemgeräusch', 'Bruit respiratoire'],
            'EQUINE.UI.ppe.recoveryHeartRate' => ['Frequenza cardiaca di recupero (bpm)', 'Recovery heart rate (bpm)', 'Erholungsherzfrequenz (Schläge/min)', 'Fréquence cardiaque de récupération (bpm)'],
            'EQUINE.UI.ppe.radiographyProgress' => ['Proiezioni eseguite: {done} su {total}', 'Projections done: {done} of {total}', 'Aufnahmen erledigt: {done} von {total}', 'Projections réalisées : {done} sur {total}'],
            'EQUINE.UI.ppe.projection' => ['Proiezione radiografica', 'Radiographic projection', 'Röntgenaufnahme', 'Projection radiographique'],
            'EQUINE.UI.ppe.projectionDone' => ['Eseguita', 'Done', 'Erledigt', 'Réalisée'],
            'EQUINE.UI.ppe.finding' => ['Reperto', 'Finding', 'Befund', 'Constatation'],
            'EQUINE.UI.ppe.endoscopy' => ['Endoscopia delle vie aeree', 'Airway endoscopy', 'Endoskopie der Atemwege', 'Endoscopie des voies respiratoires'],
            'EQUINE.UI.ppe.laryngealGrade' => ['Grado laringeo (I-IV)', 'Laryngeal grade (I-IV)', 'Kehlkopfgrad (I-IV)', 'Grade laryngé (I-IV)'],
            'EQUINE.UI.ppe.buyerName' => ['Acquirente', 'Buyer', 'Käufer', 'Acheteur'],
            'EQUINE.UI.ppe.buyerContact' => ['Contatto dell’acquirente', 'Buyer contact', 'Käuferkontakt', 'Contact de l’acheteur'],
            'EQUINE.UI.ppe.insuranceNotes' => ['Note per l’assicurazione', 'Insurance notes', 'Notizen für die Versicherung', 'Notes pour l’assurance'],
            'EQUINE.UI.ppe.suitability' => ['Idoneità', 'Suitability', 'Eignung', 'Aptitude'],
            'EQUINE.UI.ppe.finalAssessment' => ['Valutazione finale', 'Final assessment', 'Abschliessende Beurteilung', 'Évaluation finale'],
            'EQUINE.UI.ppe.signedBy' => ['Firmato da', 'Signed by', 'Unterzeichnet von', 'Signé par'],
            'EQUINE.UI.ppe.saveProgress' => ['Salva la fase', 'Save stage', 'Phase speichern', 'Enregistrer l’étape'],
            'EQUINE.UI.ppe.completeAndSign' => ['Completa e firma', 'Complete and sign', 'Abschliessen und unterzeichnen', 'Terminer et signer'],
            'EQUINE.UI.ppe.report' => ['Anteprima del referto', 'Report preview', 'Berichtsvorschau', 'Aperçu du rapport'],
            'EQUINE.UI.ppe.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'EQUINE.UI.ppe.generatedAt' => ['Generato il', 'Generated at', 'Erstellt am', 'Généré le'],
            'EQUINE.UI.ppe.stagesSaved' => ['Fasi salvate', 'Saved stages', 'Gespeicherte Phasen', 'Étapes enregistrées'],
            'EQUINE.UI.empty.flexionTests' => ['Nessuna prova di flessione nel catalogo.', 'No flexion tests in the catalog.', 'Keine Beugeproben im Katalog.', 'Aucun test de flexion dans le catalogue.'],
            'EQUINE.UI.empty.projections' => ['Nessuna proiezione nel catalogo.', 'No projections in the catalog.', 'Keine Aufnahmen im Katalog.', 'Aucune projection dans le catalogue.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reproduction(): array
    {
        return [
            'EQUINE.UI.reproduction.subtitle' => ['Cicli delle fattrici, esami follicolari, garanzia puledro vivo 48 h, criobanca e spedizioni di seme refrigerato.', 'Mare cycles, follicular exams, live foal guarantee 48 h, cryo bank and cooled semen shipments.', 'Stutenzyklen, Follikeluntersuchungen, Lebendfohlen-Garantie 48 h, Kryobank und Versand von gekühltem Samen.', 'Cycles des juments, examens folliculaires, garantie poulain vivant 48 h, cryobanque et expéditions de semence refroidie.'],
            'EQUINE.UI.tab.cycles' => ['Cicli riproduttivi', 'Breeding cycles', 'Zuchtzyklen', 'Cycles de reproduction'],
            'EQUINE.UI.tab.cryo' => ['Criobanca e spedizioni', 'Cryo bank and shipments', 'Kryobank und Versand', 'Cryobanque et expéditions'],
            'EQUINE.UI.reproduction.newCycle' => ['Nuovo ciclo', 'New cycle', 'Neuer Zyklus', 'Nouveau cycle'],
            'EQUINE.UI.reproduction.pregnancy' => ['Gravidanza', 'Pregnancy', 'Trächtigkeit', 'Gestation'],
            'EQUINE.UI.reproduction.lfgHoursLeft' => ['{hours} h alla scadenza LFG', '{hours} h left on the LFG window', 'Noch {hours} h im LFG-Fenster', 'Encore {hours} h dans la fenêtre LFG'],
            'EQUINE.UI.reproduction.lfgTracker' => ['Garanzia puledro vivo: restano {hours} ore (scadenza {deadline}). Registra il parto per chiudere la garanzia.', 'Live foal guarantee: {hours} hours left (deadline {deadline}). Record the foaling to close the guarantee.', 'Lebendfohlen-Garantie: noch {hours} Stunden (Frist {deadline}). Abfohlung erfassen, um die Garantie abzuschliessen.', 'Garantie poulain vivant : il reste {hours} heures (échéance {deadline}). Enregistrez le poulinage pour clore la garantie.'],
            'EQUINE.UI.reproduction.twinAlert' => ['Allerta gemelli', 'Twin alert', 'Zwillingsalarm', 'Alerte jumeaux'],
            'EQUINE.UI.reproduction.twinAlertText' => ['Gravidanza gemellare non ridotta: rischio elevato di aborto, programma la riduzione.', 'Twin pregnancy not reduced: high risk of abortion, schedule the reduction.', 'Nicht reduzierte Zwillingsträchtigkeit: hohes Abortrisiko, Reduktion einplanen.', 'Gestation gémellaire non réduite : risque élevé d’avortement, planifiez la réduction.'],
            'EQUINE.UI.reproduction.strawsTotal' => ['{count} pagliette disponibili', '{count} straws available', '{count} Strohhalme verfügbar', '{count} paillettes disponibles'],
            'EQUINE.UI.reproduction.addStraws' => ['Aggiungi pagliette', 'Add straws', 'Strohhalme hinzufügen', 'Ajouter des paillettes'],
            'EQUINE.UI.reproduction.newShipment' => ['Nuova spedizione di seme', 'New semen shipment', 'Neuer Samenversand', 'Nouvelle expédition de semence'],
            'EQUINE.UI.reproduction.canister' => ['Canister', 'Canister', 'Kanister', 'Canister'],
            'EQUINE.UI.reproduction.strawsFree' => ['{free} libere, {reserved} riservate', '{free} free, {reserved} reserved', '{free} frei, {reserved} reserviert', '{free} libres, {reserved} réservées'],
            'EQUINE.UI.reproduction.adjust' => ['Movimenta pagliette', 'Adjust straws', 'Strohhalme anpassen', 'Ajuster les paillettes'],
            'EQUINE.UI.reproduction.shipments' => ['Spedizioni di seme', 'Semen shipments', 'Samenversand', 'Expéditions de semence'],
            'EQUINE.UI.reproduction.cycleDetail' => ['Dettaglio del ciclo', 'Cycle detail', 'Zyklusdetail', 'Détail du cycle'],
            'EQUINE.UI.reproduction.newExam' => ['Nuovo esame follicolare', 'New follicular exam', 'Neue Follikeluntersuchung', 'Nouvel examen folliculaire'],
            'EQUINE.UI.reproduction.recordFoaling' => ['Registra il parto', 'Record foaling', 'Abfohlung erfassen', 'Enregistrer le poulinage'],
            'EQUINE.UI.reproduction.exams' => ['Esami follicolari', 'Follicular exams', 'Follikeluntersuchungen', 'Examens folliculaires'],
            'EQUINE.UI.reproduction.leftFollicle' => ['Follicolo sinistro (mm)', 'Left follicle (mm)', 'Linker Follikel (mm)', 'Follicule gauche (mm)'],
            'EQUINE.UI.reproduction.rightFollicle' => ['Follicolo destro (mm)', 'Right follicle (mm)', 'Rechter Follikel (mm)', 'Follicule droit (mm)'],
            'EQUINE.UI.reproduction.edema' => ['Edema uterino (0-5)', 'Uterine oedema (0-5)', 'Uterusödem (0-5)', 'Œdème utérin (0-5)'],
            'EQUINE.UI.reproduction.induction' => ['Induzione dell’ovulazione', 'Ovulation induction', 'Ovulationsinduktion', 'Induction de l’ovulation'],
            'EQUINE.UI.reproduction.inductionDrug' => ['Farmaco per l’induzione', 'Induction drug', 'Induktionsmedikament', 'Médicament d’induction'],
            'EQUINE.UI.reproduction.inductionAt' => ['Induzione del', 'Induced at', 'Induziert am', 'Induite le'],
            'EQUINE.UI.reproduction.insemination' => ['Inseminazione', 'Insemination', 'Besamung', 'Insémination'],
            'EQUINE.UI.reproduction.inseminated' => ['Inseminata', 'Inseminated', 'Besamt', 'Inséminée'],
            'EQUINE.UI.reproduction.inseminationAt' => ['Inseminazione del', 'Inseminated at', 'Besamt am', 'Inséminée le'],
            'EQUINE.UI.reproduction.aiType' => ['Tipo di inseminazione', 'Insemination type', 'Besamungsart', 'Type d’insémination'],
            'EQUINE.UI.reproduction.straw' => ['Paglietta', 'Straw', 'Strohhalm', 'Paillette'],
            'EQUINE.UI.reproduction.pregnancyChecks' => ['Controlli di gravidanza', 'Pregnancy checks', 'Trächtigkeitskontrollen', 'Contrôles de gestation'],
            'EQUINE.UI.reproduction.day' => ['Giorno', 'Day', 'Tag', 'Jour'],
            'EQUINE.UI.reproduction.dayOption' => ['Giorno {day}', 'Day {day}', 'Tag {day}', 'Jour {day}'],
            'EQUINE.UI.reproduction.performedOn' => ['Eseguito il', 'Performed on', 'Durchgeführt am', 'Réalisé le'],
            'EQUINE.UI.reproduction.result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'EQUINE.UI.reproduction.positive' => ['Positivo', 'Positive', 'Positiv', 'Positif'],
            'EQUINE.UI.reproduction.negative' => ['Negativo', 'Negative', 'Negativ', 'Négatif'],
            'EQUINE.UI.reproduction.twins' => ['Gemelli', 'Twins', 'Zwillinge', 'Jumeaux'],
            'EQUINE.UI.reproduction.twinReduction' => ['Riduzione eseguita', 'Reduction performed', 'Reduktion durchgeführt', 'Réduction réalisée'],
            'EQUINE.UI.reproduction.foaledAt' => ['Data del parto', 'Foaling date', 'Abfohldatum', 'Date du poulinage'],
            'EQUINE.UI.reproduction.liveFoal' => ['Puledro nato vivo', 'Live foal', 'Lebendes Fohlen', 'Poulain né vivant'],
            'EQUINE.UI.reproduction.aliveAt48h' => ['Vivo a 48 ore', 'Alive at 48 hours', 'Nach 48 Stunden am Leben', 'Vivant à 48 heures'],
            'EQUINE.UI.reproduction.action' => ['Operazione', 'Operation', 'Vorgang', 'Opération'],
            'EQUINE.UI.reproduction.tank' => ['Serbatoio', 'Tank', 'Tank', 'Réservoir'],
            'EQUINE.UI.reproduction.gobletColor' => ['Colore del goblet', 'Goblet colour', 'Goblet-Farbe', 'Couleur du goblet'],
            'EQUINE.UI.reproduction.batch' => ['Lotto di produzione', 'Production batch', 'Produktionscharge', 'Lot de production'],
            'EQUINE.UI.reproduction.cooled' => ['Seme refrigerato', 'Cooled semen', 'Gekühlter Samen', 'Semence refroidie'],
            'EQUINE.UI.reproduction.dispatch' => ['Spedisci', 'Dispatch', 'Versenden', 'Expédier'],
            'EQUINE.UI.empty.cryo' => ['Nessun serbatoio nella criobanca.', 'No tanks in the cryo bank.', 'Keine Tanks in der Kryobank.', 'Aucun réservoir dans la cryobanque.'],
            'EQUINE.UI.empty.shipments' => ['Nessuna spedizione.', 'No shipments.', 'Keine Sendungen.', 'Aucune expédition.'],
            'EQUINE.UI.empty.exams' => ['Nessun esame registrato.', 'No exams recorded.', 'Keine Untersuchungen erfasst.', 'Aucun examen enregistré.'],
            'EQUINE.UI.empty.pregnancyChecks' => ['Nessun controllo di gravidanza pianificato.', 'No pregnancy checks scheduled.', 'Keine Trächtigkeitskontrollen geplant.', 'Aucun contrôle de gestation prévu.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function stable(): array
    {
        return [
            'EQUINE.UI.stable.subtitle' => ['Griglia dei box e dei paddock, scheda razioni, diario di scuderia e pianificazione del maniscalco.', 'Box and paddock grid, feeding sheet, stable diary and farrier scheduling.', 'Boxen- und Paddockraster, Fütterungsblatt, Stalltagebuch und Hufschmied-Planung.', 'Grille des boxes et paddocks, fiche de rations, journal d’écurie et planning du maréchal-ferrant.'],
            'EQUINE.UI.tab.boxes' => ['Box e paddock', 'Boxes and paddocks', 'Boxen und Paddocks', 'Boxes et paddocks'],
            'EQUINE.UI.tab.feeding' => ['Scheda razioni', 'Feeding sheet', 'Fütterungsblatt', 'Fiche de rations'],
            'EQUINE.UI.tab.diary' => ['Diario', 'Diary', 'Tagebuch', 'Journal'],
            'EQUINE.UI.stable.newBox' => ['Nuovo box', 'New box', 'Neue Box', 'Nouveau box'],
            'EQUINE.UI.stable.box' => ['Box', 'Box', 'Box', 'Box'],
            'EQUINE.UI.stable.boxCode' => ['Codice del box', 'Box code', 'Boxcode', 'Code du box'],
            'EQUINE.UI.stable.boxForm' => ['Box o paddock', 'Box or paddock', 'Box oder Paddock', 'Box ou paddock'],
            'EQUINE.UI.stable.capacityNote' => ['Nota sulla capienza', 'Capacity note', 'Hinweis zur Kapazität', 'Note sur la capacité'],
            'EQUINE.UI.stable.assign' => ['Assegna cavallo', 'Assign horse', 'Pferd zuweisen', 'Attribuer un cheval'],
            'EQUINE.UI.stable.reassign' => ['Cambia assegnazione', 'Change assignment', 'Zuteilung ändern', 'Modifier l’attribution'],
            'EQUINE.UI.stable.assignTitle' => ['Assegnazione del box {box}', 'Assignment of box {box}', 'Zuteilung der Box {box}', 'Attribution du box {box}'],
            'EQUINE.UI.stable.vacate' => ['Libera il box', 'Vacate the box', 'Box freigeben', 'Libérer le box'],
            'EQUINE.UI.stable.vacateHint' => ['Lascia vuoto il campo per liberare il box.', 'Leave the field empty to vacate the box.', 'Feld leer lassen, um die Box freizugeben.', 'Laissez le champ vide pour libérer le box.'],
            'EQUINE.UI.stable.morning' => ['Mattino', 'Morning', 'Morgen', 'Matin'],
            'EQUINE.UI.stable.noon' => ['Mezzogiorno', 'Noon', 'Mittag', 'Midi'],
            'EQUINE.UI.stable.evening' => ['Sera', 'Evening', 'Abend', 'Soir'],
            'EQUINE.UI.stable.newEntry' => ['Nuova annotazione', 'New entry', 'Neuer Eintrag', 'Nouvelle entrée'],
            'EQUINE.UI.stable.entry' => ['Annotazione', 'Entry', 'Eintrag', 'Entrée'],
            'EQUINE.UI.stable.cycle5' => ['Ciclo di 5 settimane', '5-week cycle', '5-Wochen-Zyklus', 'Cycle de 5 semaines'],
            'EQUINE.UI.stable.cycle6' => ['Ciclo di 6 settimane', '6-week cycle', '6-Wochen-Zyklus', 'Cycle de 6 semaines'],
            'EQUINE.UI.stable.calendar' => ['Calendario ferratura: prossime scadenze con ciclo di {weeks} settimane', 'Shoeing calendar: next due dates on a {weeks}-week cycle', 'Beschlagkalender: nächste Termine im {weeks}-Wochen-Zyklus', 'Calendrier de ferrure : prochaines échéances sur un cycle de {weeks} semaines'],
            'EQUINE.UI.stable.lastService' => ['Ultimo intervento', 'Last service', 'Letzter Einsatz', 'Dernière intervention'],
            'EQUINE.UI.stable.logFarrier' => ['Registra intervento', 'Log service', 'Einsatz erfassen', 'Enregistrer une intervention'],
            'EQUINE.UI.stable.quickLog' => ['Registra', 'Quick log', 'Schnell erfassen', 'Enregistrer'],
            'EQUINE.UI.empty.boxes' => ['Nessun box configurato.', 'No boxes configured.', 'Keine Boxen eingerichtet.', 'Aucun box configuré.'],
            'EQUINE.UI.empty.feeding' => ['Nessuna razione da mostrare.', 'No feeding plans to show.', 'Keine Fütterungspläne vorhanden.', 'Aucune ration à afficher.'],
            'EQUINE.UI.empty.diary' => ['Nessuna annotazione nel diario.', 'No diary entries.', 'Keine Tagebucheinträge.', 'Aucune entrée dans le journal.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function billing(): array
    {
        return [
            'EQUINE.UI.billing.subtitle' => ['Scegli cavallo e periodo, controlla le spese non fatturate ripartite tra i comproprietari e genera le fatture con un clic.', 'Choose horse and period, review the unbilled expenses split among the co-owners and generate the invoices in one click.', 'Pferd und Zeitraum wählen, die auf die Miteigentümer aufgeteilten Ausgaben prüfen und die Rechnungen mit einem Klick erstellen.', 'Choisissez le cheval et la période, vérifiez les dépenses non facturées réparties entre les copropriétaires et générez les factures en un clic.'],
            'EQUINE.UI.billing.from' => ['Dal', 'From', 'Von', 'Du'],
            'EQUINE.UI.billing.to' => ['Al', 'To', 'Bis', 'Au'],
            'EQUINE.UI.billing.preview' => ['Anteprima della ripartizione', 'Preview the split', 'Aufteilung ansehen', 'Aperçu de la répartition'],
            'EQUINE.UI.billing.noShares' => ['Il cavallo non ha quote di proprietà valide nel periodo: configura il sindacato nella cartella.', 'The horse has no valid ownership shares in the period: set up the syndicate in the dossier.', 'Das Pferd hat im Zeitraum keine gültigen Eigentumsanteile: Syndikat in der Akte einrichten.', 'Le cheval n’a pas de parts de propriété valides sur la période : configurez le syndicat dans le dossier.'],
            'EQUINE.UI.billing.expenses' => ['Spese non fatturate', 'Unbilled expenses', 'Nicht abgerechnete Ausgaben', 'Dépenses non facturées'],
            'EQUINE.UI.billing.addExpense' => ['Aggiungi spesa manuale', 'Add manual expense', 'Manuelle Ausgabe hinzufügen', 'Ajouter une dépense manuelle'],
            'EQUINE.UI.billing.source' => ['Origine', 'Source', 'Herkunft', 'Origine'],
            'EQUINE.UI.billing.net' => ['Netto', 'Net', 'Netto', 'Net'],
            'EQUINE.UI.billing.vat' => ['IVA', 'VAT', 'MwSt.', 'TVA'],
            'EQUINE.UI.billing.gross' => ['Lordo', 'Gross', 'Brutto', 'Brut'],
            'EQUINE.UI.billing.total' => ['Totale', 'Total', 'Total', 'Total'],
            'EQUINE.UI.billing.perOwner' => ['Ripartizione per comproprietario', 'Split per co-owner', 'Aufteilung pro Miteigentümer', 'Répartition par copropriétaire'],
            'EQUINE.UI.billing.generate' => ['Genera le fatture', 'Generate invoices', 'Rechnungen erstellen', 'Générer les factures'],
            'EQUINE.UI.billing.generated' => ['Fatture generate', 'Generated invoices', 'Erstellte Rechnungen', 'Factures générées'],
            'EQUINE.UI.billing.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'EQUINE.UI.billing.channel' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'EQUINE.UI.billing.healthExpense' => ['Spesa sanitaria: Sistema TS', 'Health expense: Sistema TS', 'Gesundheitsausgabe: Sistema TS', 'Dépense de santé : Sistema TS'],
            'EQUINE.UI.empty.expenses' => ['Nessuna spesa da fatturare nel periodo.', 'No expenses to bill in the period.', 'Keine abzurechnenden Ausgaben im Zeitraum.', 'Aucune dépense à facturer sur la période.'],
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
