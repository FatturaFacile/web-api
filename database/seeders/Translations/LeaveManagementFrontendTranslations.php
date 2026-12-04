<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings for Mod 074 Leave, Permits & Absences Management (#174) across it, en, de, fr.
 */
final class LeaveManagementFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.LEAVE_MANAGEMENT' => ['Ferie, Permessi & Assenze', 'Leave, Permits & Absences', 'Ferien & Absenzen', 'Congés & Absences'],
            'NAV.LEAVE_MANAGEMENT_GANTT' => ['Calendario di Reparto (Gantt)', 'Department Gantt Calendar', 'Abteilungskalender (Gantt)', 'Calendrier Département (Gantt)'],
            'NAV.LEAVE_MANAGEMENT_LEDGER' => ['Estratto Conto Ratei', 'Accrual Ledger', 'Ferienguthaben-Konto', 'Relevé des Soldes'],
            'NAV.LEAVE_MANAGEMENT_REQUESTS' => ['Richieste, PUC & SUVA/INAIL', 'Requests, PUC & SUVA/INAIL', 'Anträge, PUC & SUVA/INAIL', 'Demandes, PUC & SUVA/INAIL'],
            'NAV.LEAVE_MANAGEMENT_COMPORTO' => ['Comporto & Art. 329b CO', 'Comporto & Art. 329b CO', 'Comporto & Art. 329b OR', 'Comporto & Art. 329b CO'],
            'NAV.LEAVE_MANAGEMENT_HOLIDAYS' => ['Festività CH/IT & Patroni', 'CH/IT Holidays & Saints', 'Feiertage CH/IT & Patrone', 'Jours fériés CH/IT & Saints'],
            'NAV.LEAVE_MANAGEMENT_POLICIES' => ['Regole di Maturazione', 'Entitlement Policies', 'Anspruchsrichtlinien', 'Règles d\'Acquisition'],
            'PAGE_TITLE.LEAVE_MANAGEMENT' => ['Gestione Ferie, Permessi e Assenze (Mod 074)', 'Leave, Permits & Absences Management (Mod 074)', 'Ferien- und Absenzenverwaltung (Mod 074)', 'Gestion Congés et Absences (Mod 074)'],

            'leaveMgmt.title' => ['Ferie, Permessi e Assenze (CH / IT)', 'Leave, Permits & Absences (CH / IT)', 'Ferien, Bewilligungen & Absenzen (CH / IT)', 'Congés, Permis & Absences (CH / IT)'],
            'leaveMgmt.subtitle' => ['Calendario Gantt di reparto, ratei Ferie/ROL/Ex-Festività/Art. 329a CO, protocollo INPS PUC, infortuni SUVA/INAIL e comporto', 'Department Gantt calendar, Ferie/ROL/Ex-Festività/Art. 329a CO ledgers, INPS PUC protocol, SUVA/INAIL claims & comporto', 'Gantt-Abteilungskalender, Ferienguthaben Art. 329a OR, INPS-PUC, SUVA/INAIL-Fälle & Ferienkürzung', 'Calendrier Gantt, soldes Art. 329a CO / Ferie / ROL, protocole INPS PUC, SUVA/INAIL & réduction'],

            'leaveMgmt.tab.gantt' => ['Calendario Reparto', 'Department Gantt', 'Abteilungskalender', 'Calendrier Gantt'],
            'leaveMgmt.tab.ledgers' => ['Estratto Conto Ratei', 'Accrual Ledgers', 'Guthaben & Ansprüche', 'Relevé des Droits'],
            'leaveMgmt.tab.requests' => ['Richieste & Malattia/Infortuni', 'Requests & Sick/Accidents', 'Anträge & Krankheit/Unfall', 'Demandes & Maladie/Accidents'],
            'leaveMgmt.tab.comporto' => ['Comporto & Art. 329b CO', 'Comporto & Art. 329b CO', 'Comporto & Art. 329b OR', 'Comporto & Art. 329b CO'],
            'leaveMgmt.tab.holidays' => ['Calendari Festività', 'Holiday Calendars', 'Feiertagskalender', 'Calendriers Fériés'],
            'leaveMgmt.tab.policies' => ['Policy Maturazione', 'Entitlement Policies', 'Richtlinien', 'Politiques'],

            'leaveMgmt.country.CH' => ['Svizzera (CH — CO / LAINF / IJM)', 'Switzerland (CH — CO / UVG / KTG)', 'Schweiz (CH — OR / UVG / KTG)', 'Suisse (CH — CO / LAA / IJM)'],
            'leaveMgmt.country.IT' => ['Italia (IT — CCNL / INPS / INAIL)', 'Italy (IT — CCNL / INPS / INAIL)', 'Italien (IT — CCNL / INPS / INAIL)', 'Italie (IT — CCNL / INPS / INAIL)'],

            'leaveMgmt.type.AnnualVacation_Ferie_Ferien' => ['Ferie / Ferien (Annuali)', 'Annual Vacation (Ferie / Ferien)', 'Ferien / Jahresurlaub', 'Vacances annuelles (Ferien / Ferie)'],
            'leaveMgmt.type.IT_PermessiROL' => ['Permessi ROL (IT)', 'ROL Permits (IT)', 'ROL-Bewilligungen (IT)', 'Permis ROL (IT)'],
            'leaveMgmt.type.IT_ExFestivita' => ['Ex-Festività (IT)', 'Ex-Holidays (IT)', 'Ehemalige Feiertage (IT)', 'Ex-Jours fériés (IT)'],
            'leaveMgmt.type.SickLeave_Malattia' => ['Malattia (INPS PUC / IJM-KTG)', 'Sick Leave (INPS PUC / IJM-KTG)', 'Krankheit (INPS PUC / KTG)', 'Maladie (INPS PUC / IJM)'],
            'leaveMgmt.type.Accident_Infortunio_SUVA_INAIL' => ['Infortunio (SUVA / LAINF / INAIL)', 'Accident (SUVA / UVG / INAIL)', 'Unfall (SUVA / UVG / INAIL)', 'Accident (SUVA / LAA / INAIL)'],
            'leaveMgmt.type.MaternityPaternity_Congedo' => ['Maternità / Paternità / Congedo', 'Maternity / Paternity Leave', 'Mutterschaft / Vaterschaft', 'Maternité / Paternité'],
            'leaveMgmt.type.IT_Legge104_Permessi' => ['Permessi Legge 104/1992 (IT)', 'Law 104/1992 Permits (IT)', 'Gesetz 104/1992 (IT)', 'Loi 104/1992 (IT)'],
            'leaveMgmt.type.CH_MilitaryCivilService_EO_APG' => ['Servizio Militare/Civile IPG / EO (CH)', 'Military/Civil Service EO/APG (CH)', 'Militär-/Zivildienst EO (CH)', 'Service militaire/civil APG (CH)'],
            'leaveMgmt.type.PaidSpecialLeave_MarriageBereavement' => ['Congedo Straordinario (Matrimonio/Lutto)', 'Paid Special Leave (Marriage/Bereavement)', 'Bezahlter Sonderurlaub', 'Congé spécial payé'],
            'leaveMgmt.type.UnpaidLeave' => ['Aspettativa non Retribuita', 'Unpaid Leave', 'Unbezahlter Urlaub', 'Congé sans solde'],

            'leaveMgmt.status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'leaveMgmt.status.pending_approval' => ['In Approvazione', 'Pending Approval', 'Genehmigung ausstehend', 'En attente'],
            'leaveMgmt.status.approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'leaveMgmt.status.rejected' => ['Respinta', 'Rejected', 'Abgelehnt', 'Refusée'],
            'leaveMgmt.status.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],

            'leaveMgmt.action.newRequest' => ['Nuova Richiesta', 'New Leave Request', 'Neuer Antrag', 'Nouvelle Demande'],
            'leaveMgmt.action.registerSick' => ['Registra Malattia / Infortunio (PUC/SUVA)', 'Register Sick / Accident (PUC/SUVA)', 'Krankheit / Unfall melden (PUC/SUVA)', 'Déclarer Maladie / Accident (PUC/SUVA)'],
            'leaveMgmt.action.calculateAccruals' => ['Calcola Ratei Mensili', 'Run Monthly Accruals', 'Monatliche Ansprüche berechnen', 'Calculer les Droits Mensuels'],
            'leaveMgmt.action.configureThreshold' => ['Configura Presidio Minimo', 'Configure Min Staffing', 'Mindestbesetzung festlegen', 'Configurer Effectif Minimum'],
            'leaveMgmt.action.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'leaveMgmt.action.reject' => ['Respingi', 'Reject', 'Ablehnen', 'Refuser'],
            'leaveMgmt.action.cancel' => ['Annulla', 'Cancel', 'Stornieren', 'Annuler'],
            'leaveMgmt.action.evaluate' => ['Valuta Comporto / Art. 329b', 'Evaluate Comporto / Art. 329b', 'Comporto / Art. 329b prüfen', 'Évaluer Comporto / Art. 329b'],
            'leaveMgmt.action.applyCurtailment' => ['Applica Riduzione a Saldo CH', 'Apply CH Reduction to Ledger', 'Ferienkürzung verbuchen', 'Appliquer Réduction au Solde'],
            'leaveMgmt.action.createCalendar' => ['Nuovo Calendario', 'New Calendar', 'Neuer Kalender', 'Nouveau Calendrier'],
            'leaveMgmt.action.createPolicy' => ['Nuova Politica', 'New Policy', 'Neue Richtlinie', 'Nouvelle Politique'],
            'leaveMgmt.action.loadCatalog' => ['Anteprima Festività Ufficiali', 'Preview Official Holidays', 'Offizielle Feiertage prüfen', 'Aperçu Jours Fériés Officiels'],

            'leaveMgmt.field.employee' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Employé'],
            'leaveMgmt.field.department' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'leaveMgmt.field.country' => ['Giurisdizione', 'Country', 'Land', 'Pays'],
            'leaveMgmt.field.leaveType' => ['Tipologia Assenza', 'Leave Type', 'Abwesenheitsart', 'Type d\'Absence'],
            'leaveMgmt.field.startDate' => ['Data Inizio', 'Start Date', 'Startdatum', 'Date Début'],
            'leaveMgmt.field.endDate' => ['Data Fine', 'End Date', 'Enddatum', 'Date Fin'],
            'leaveMgmt.field.duration' => ['Durata (Giorno / Mezza / Ore)', 'Duration (Full / Half / Hours)', 'Dauer (Tag / Halbtag / Std.)', 'Durée (Jour / Demi / Heures)'],
            'leaveMgmt.field.puc' => ['Protocollo INPS (PUC 9 car.)', 'INPS PUC Protocol (9 chars)', 'INPS-PUC-Code (9 Zeichen)', 'Protocole INPS PUC (9 car.)'],
            'leaveMgmt.field.suvaClaim' => ['Numero Sinistro SUVA / LAINF', 'SUVA / UVG Claim Number', 'SUVA / UVG Schadennummer', 'N° Sinistre SUVA / LAA'],
            'leaveMgmt.field.inailClaim' => ['Numero Pratica INAIL', 'INAIL Claim Number', 'INAIL-Fallnummer', 'N° Dossier INAIL'],
            'leaveMgmt.field.medDocId' => ['ID Documento Certificato Medico', 'Medical Certificate Doc ID', 'Arztzeugnis-Dokument-ID', 'ID Document Certificat'],
            'leaveMgmt.field.wartefrist' => ['Wartefrist IJM / KTG (giorni)', 'IJM / KTG Waiting Period (days)', 'IJM / KTG Wartefrist (Tage)', 'Délai d\'attente IJM / KTG (j.)'],
            'leaveMgmt.field.ipgEo' => ['Codice Indennità IPG / EO', 'IPG / EO Allowance Code', 'EO / APG Entschädigungscode', 'Code Allocation APG / EO'],
            'leaveMgmt.field.legge104Ref' => ['Rif. Assistito Legge 104/92', 'Legge 104/92 Beneficiary Ref', 'Gesetz 104/92 Bezugsperson', 'Réf. Bénéficiaire Loi 104/92'],
            'leaveMgmt.field.canton' => ['Cantone CH / Provincia IT', 'Swiss Canton / IT Province', 'CH Kanton / IT Provinz', 'Canton CH / Province IT'],
            'leaveMgmt.field.municipality' => ['Comune (Santo Patrono)', 'Municipality (Patron Saint)', 'Gemeinde (Schutzpatron)', 'Commune (Saint Patron)'],
            'leaveMgmt.field.patronDate' => ['Data Patrono (MM-GG)', 'Patron Saint Date (MM-DD)', 'Patrondatum (MM-TT)', 'Date Saint Patron (MM-JJ)'],
            'leaveMgmt.field.minPresentCount' => ['Minimo Presenti (#)', 'Min Present Headcount', 'Min. Anwesende (Anzahl)', 'Effectif Min. Présent'],
            'leaveMgmt.field.minPresentPercent' => ['Minimo Presidio (%)', 'Min Staffing (%)', 'Mindestbesetzung (%)', 'Présence Min. (%)'],
            'leaveMgmt.field.hardBlock' => ['Blocco Rigido Richieste', 'Enforce Hard Block', 'Harte Sperre erzwingen', 'Blocage Strict'],

            'leaveMgmt.ledger.carryOver' => ['Residuo AP', 'Prior Carry-Over', 'Übertrag Vorjahr', 'Report N-1'],
            'leaveMgmt.ledger.accruedYtd' => ['Maturato YTD', 'Accrued YTD', 'Erworben YTD', 'Acquis YTD'],
            'leaveMgmt.ledger.curtailment' => ['Rid. Art. 329b', 'Art. 329b Red.', 'Kürzung 329b', 'Réd. Art. 329b'],
            'leaveMgmt.ledger.takenYtd' => ['Goduto YTD', 'Taken YTD', 'Bezogen YTD', 'Pris YTD'],
            'leaveMgmt.ledger.plannedFuture' => ['Pianificato Fut.', 'Planned Future', 'Geplant Zukunft', 'Planifié Futur'],
            'leaveMgmt.ledger.pending' => ['In Attesa', 'Pending', 'Ausstehend', 'En Attente'],
            'leaveMgmt.ledger.projected' => ['Saldo Fine Anno', 'Projected Balance', 'Prognose Jahresende', 'Solde Projeté'],
            'leaveMgmt.ledger.deadline' => ['Scadenza 18 Mesi', '18-Mo Deadline', '18-Monats-Frist', 'Échéance 18 Mois'],

            'leaveMgmt.gantt.presentRow' => ['Presidio Reparto (Presenti / Minimo)', 'Department Coverage (Present / Min)', 'Abteilungsbesetzung (Anwesend / Min.)', 'Couverture Département (Présents / Min.)'],
            'leaveMgmt.gantt.sundayHoliday' => ['Festività Domenicale', 'Sunday Holiday', 'Sonntagsfeiertag', 'Férié Dimanche'],
            'leaveMgmt.gantt.breachAlert' => ['Allerta Presidio Minimo: copertura sotto soglia nei giorni evidenziati.', 'Minimum Staffing Alert: coverage falls below threshold on highlighted days.', 'Mindestbesetzung unterschritten an markierten Tagen.', 'Alerte Effectif Minimum : couverture insuffisante sur les jours signalés.'],

            'leaveMgmt.comporto.title' => ['Monitor Periodo di Comporto (Italia)', 'Periodo di Comporto Monitor (Italy)', 'Comporto-Überwachung (Italien)', 'Suivi Période de Comporto (Italie)'],
            'leaveMgmt.curtailment.title' => ['Riduzione Vacanze Art. 329b CO (Svizzera)', 'Art. 329b CO Vacation Curtailment (Switzerland)', 'Ferienkürzung Art. 329b OR (Schweiz)', 'Réduction Vacances Art. 329b CO (Suisse)'],
            'leaveMgmt.payrollFeed.title' => ['Anteprima Integrazione Paghe (Mod 076 CH / Mod 077 IT)', 'Payroll Integration Feed (Mod 076 CH / Mod 077 IT)', 'Lohnbuchhaltungs-Export (Mod 076 CH / Mod 077 IT)', 'Flux Paie (Mod 076 CH / Mod 077 IT)'],

            // Navigation, shared fields, table headers and units (hardcoded English removed from the components).
            'leaveMgmt.nav.ariaLabel' => ['Navigazione Ferie, Permessi e Assenze', 'Leave, Permits & Absences navigation', 'Navigation Ferien, Bewilligungen und Absenzen', 'Navigation Congés, Permis et Absences'],
            'leaveMgmt.field.year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'leaveMgmt.field.month' => ['Mese', 'Month', 'Monat', 'Mois'],
            'leaveMgmt.field.payrollMonth' => ['Mese paghe', 'Payroll Month', 'Lohnmonat', 'Mois de paie'],
            'leaveMgmt.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'leaveMgmt.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'leaveMgmt.field.entitlement' => ['Spettanza annua', 'Annual Entitlement', 'Jahresanspruch', 'Droit annuel'],
            'leaveMgmt.field.unit' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'leaveMgmt.field.accrual' => ['Maturazione', 'Accrual', 'Aufbau', 'Acquisition'],
            'leaveMgmt.field.legalFlags' => ['Flag normativi', 'Legal Flags', 'Gesetzliche Merkmale', 'Indicateurs légaux'],
            'leaveMgmt.field.daysHours' => ['Giorni / Ore', 'Days / Hours', 'Tage / Stunden', 'Jours / Heures'],
            'leaveMgmt.field.days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'leaveMgmt.field.hours' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'leaveMgmt.field.protocols' => ['PUC / SUVA / INAIL', 'PUC / SUVA / INAIL', 'PUC / SUVA / INAIL', 'PUC / SUVA / INAIL'],
            'leaveMgmt.field.date' => ['Data', 'Date', 'Datum', 'Date'],
            'leaveMgmt.field.holiday' => ['Festività', 'Holiday', 'Feiertag', 'Jour férié'],
            'leaveMgmt.field.holidays' => ['Festività', 'Holidays', 'Feiertage', 'Jours fériés'],
            'leaveMgmt.field.scope' => ['Ambito', 'Scope', 'Geltungsbereich', 'Portée'],
            'leaveMgmt.field.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'leaveMgmt.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'leaveMgmt.field.inps18mAlert' => ['Allerta INPS 18 mesi', 'INPS 18-Month Alert', 'INPS-Warnung 18 Monate', 'Alerte INPS 18 mois'],
            'leaveMgmt.field.curtailment329b' => ['Riduzione Art. 329b CO', 'Art. 329b CO Curtailment', 'Kürzung Art. 329b OR', 'Réduction art. 329b CO'],
            'leaveMgmt.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'leaveMgmt.confirm.delete' => ['Eliminare?', 'Delete?', 'Löschen?', 'Supprimer ?'],
            'leaveMgmt.unit.days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'leaveMgmt.unit.hours' => ['Ore', 'Hours', 'Stunden', 'Heures'],
            'leaveMgmt.unit.daysShort' => ['g', 'd', 'T', 'j'],
            'leaveMgmt.unit.hoursShort' => ['h', 'h', 'Std.', 'h'],
            'leaveMgmt.unit.monthsShort' => ['m', 'm', 'M', 'm'],
            'leaveMgmt.accrualFrequency.monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
            'leaveMgmt.accrualFrequency.yearly' => ['Annuale', 'Yearly', 'Jährlich', 'Annuel'],
            'leaveMgmt.accrualFrequency.none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'leaveMgmt.duration.fullDay' => ['Giornata intera', 'Full Day', 'Ganzer Tag', 'Journée entière'],
            'leaveMgmt.duration.halfMorning' => ['Mezza giornata (mattina)', 'Half Day (Morning)', 'Halber Tag (Vormittag)', 'Demi-journée (matin)'],
            'leaveMgmt.duration.halfAfternoon' => ['Mezza giornata (pomeriggio)', 'Half Day (Afternoon)', 'Halber Tag (Nachmittag)', 'Demi-journée (après-midi)'],
            'leaveMgmt.duration.hours2' => ['2 ore', '2 Hours', '2 Stunden', '2 heures'],
            'leaveMgmt.duration.hours4' => ['4 ore', '4 Hours', '4 Stunden', '4 heures'],
            'leaveMgmt.flag.inps18m' => ['INPS 18 mesi', 'INPS 18 months', 'INPS 18 Monate', 'INPS 18 mois'],
            'leaveMgmt.flag.art329b' => ['Art. 329b CO', 'Art. 329b CO', 'Art. 329b OR', 'Art. 329b CO'],
            'leaveMgmt.hint.pucFormat' => ['9 caratteri alfanumerici', '9 alphanumeric characters', '9 alphanumerische Zeichen', '9 caractères alphanumériques'],
            'leaveMgmt.placeholder.puc' => ['es. PUC123456', 'e.g. PUC123456', 'z. B. PUC123456', 'p. ex. PUC123456'],
            'leaveMgmt.placeholder.patronDate' => ['es. 12-07 (MM-GG)', 'e.g. 12-07 (MM-DD)', 'z. B. 12-07 (MM-TT)', 'p. ex. 12-07 (MM-JJ)'],
            'leaveMgmt.placeholder.municipality' => ['es. Milano / Roma', 'e.g. Milan / Rome', 'z. B. Mailand / Rom', 'p. ex. Milan / Rome'],
            'leaveMgmt.placeholder.province' => ['es. MI / RM', 'e.g. MI / RM', 'z. B. MI / RM', 'p. ex. MI / RM'],
            'leaveMgmt.message.error' => ['Si è verificato un errore. Riprova.', 'An error occurred. Please try again.', 'Es ist ein Fehler aufgetreten. Bitte erneut versuchen.', 'Une erreur est survenue. Veuillez réessayer.'],
            'leaveMgmt.message.accrualsProcessed' => ['{count} ratei calcolati', '{count} accruals calculated', '{count} Ansprüche berechnet', '{count} acquisitions calculées'],

            // Comporto (IT) and Ferienkürzung (CH, Art. 329b CO).
            'leaveMgmt.comporto.windowMonths' => ['Finestra di osservazione (mesi)', 'Window (Months)', 'Beobachtungszeitraum (Monate)', 'Période d\'observation (mois)'],
            'leaveMgmt.comporto.maxDays' => ['Giorni massimi di comporto', 'Max Comporto Days', 'Maximale Comporto-Tage', 'Jours de comporto maximum'],
            'leaveMgmt.comporto.sickDays' => ['Giorni di malattia nella finestra', 'Sick Days in Window', 'Krankheitstage im Zeitraum', 'Jours de maladie dans la période'],
            'leaveMgmt.comporto.remainingDays' => ['Giorni residui', 'Remaining Days', 'Verbleibende Tage', 'Jours restants'],
            'leaveMgmt.comporto.status.ok' => ['Nei limiti', 'Within limits', 'Im Rahmen', 'Dans les limites'],
            'leaveMgmt.comporto.status.warning_75' => ['Attenzione (75%)', 'Warning (75%)', 'Warnung (75 %)', 'Attention (75 %)'],
            'leaveMgmt.comporto.status.critical_90' => ['Critico (90%)', 'Critical (90%)', 'Kritisch (90 %)', 'Critique (90 %)'],
            'leaveMgmt.comporto.status.exceeded' => ['Superato', 'Exceeded', 'Überschritten', 'Dépassé'],
            'leaveMgmt.curtailment.art329a' => ['Diritto base Art. 329a CO', 'Art. 329a CO Base Entitlement', 'Grundanspruch Art. 329a OR', 'Droit de base art. 329a CO'],
            'leaveMgmt.curtailment.graceMonths' => ['Mesi di franchigia', 'Grace Months', 'Karenzmonate', 'Mois de franchise'],
            'leaveMgmt.curtailment.qualifyingAbsence' => ['Giorni di assenza rilevanti / mesi interi', 'Qualifying Absence Days / Full Months', 'Massgebende Absenztage / volle Monate', 'Jours d\'absence déterminants / mois entiers'],
            'leaveMgmt.curtailment.fraction' => ['Frazione di riduzione (Art. 329b CO)', 'Curtailment Fraction (Art. 329b CO)', 'Kürzungsbruch (Art. 329b OR)', 'Fraction de réduction (art. 329b CO)'],
            'leaveMgmt.curtailment.netEntitlement' => ['Diritto netto', 'Net Entitlement', 'Nettoanspruch', 'Droit net'],

            // Department Gantt calendar.
            'leaveMgmt.gantt.holidayBadge' => ['F', 'H', 'F', 'J'],
            'leaveMgmt.gantt.tooltipHoliday' => ['{date} — {name}', '{date} — {name}', '{date} — {name}', '{date} — {name}'],
            'leaveMgmt.gantt.tooltipHolidaySunday' => ['{date} — {name} (domenica)', '{date} — {name} (Sunday)', '{date} — {name} (Sonntag)', '{date} — {name} (dimanche)'],
            'leaveMgmt.gantt.tooltipPresence' => ['{date} ({present} presenti / min {min})', '{date} ({present} present / min {min})', '{date} ({present} anwesend / min. {min})', '{date} ({present} présents / min {min})'],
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
