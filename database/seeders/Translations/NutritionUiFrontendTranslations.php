<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the nutrition practice vertical (Mod 270): navigation and page titles, the practice dashboard, the patient record form, the anthropometry
 * and BIA lab with its live calculation, the weekly meal plan builder and app publisher, the food diary, the care packages, the healthcare billing
 * (ENPAB / ENPAM, Sistema TS, tariff 590) and the patient portal.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and clinical acronyms (ENPAB, ENPAM, Sistema TS, SDI, AVS, ZSR, GLN, QR-Bill, IBAN, P/IVA, CF, BIA, BMI, BMR, TDEE) stay untranslated.
 * Placeholders are written {name}; counts use the ICU plural form. The enumeration labels (NUTRITION.V.*), the tariff 590 services (NUTRITION.TARIFF.*),
 * the activity levels (NUTRITION.PAL.*), the skinfold sites (NUTRITION.SKINFOLD.*), the weekdays (NUTRITION.DAY.*), the food names (NUTRITION.FOOD.*), the
 * report headings (NUTRITION.REPORT.*) and the API codes (NUTRITION.MSG.* and NUTRITION.ERR.*) are in NutritionCatalogTranslations and are not repeated here.
 */
final class NutritionUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::buttons(),
            self::general(),
            self::fields(),
            self::dashboard(),
            self::lab(),
            self::plans(),
            self::diary(),
            self::packages(),
            self::billing(),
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
            'NAV.NUTRITION' => ['Studio nutrizionale', 'Nutrition practice', 'Ernährungspraxis', 'Cabinet de nutrition'],
            'NAV.NUTRITION_DASHBOARD' => ['Scrivania dello studio', 'Practice dashboard', 'Praxisübersicht', 'Tableau de bord du cabinet'],
            'NAV.NUTRITION_PATIENTS' => ['Pazienti', 'Patients', 'Patientinnen und Patienten', 'Patients'],
            'NAV.NUTRITION_PATIENT' => ['Cartella paziente', 'Patient record', 'Patientendossier', 'Dossier patient'],
            'NAV.NUTRITION_BILLING_PROFILE' => ['Profilo fiscale sanitario', 'Healthcare billing profile', 'Steuer- und Abrechnungsprofil', 'Profil de facturation médicale'],
            'NAV.NUTRITION_PORTAL' => ['Area paziente (app)', 'Patient portal', 'Patientenportal', 'Espace patient'],
            'PAGE_TITLE.NUTRITION_DASHBOARD' => ['Scrivania dello studio di nutrizione', 'Nutrition practice dashboard', 'Übersicht der Ernährungspraxis', 'Tableau de bord du cabinet de nutrition'],
            'PAGE_TITLE.NUTRITION_PATIENTS' => ['Pazienti dello studio', 'Practice patients', 'Patientinnen und Patienten der Praxis', 'Patients du cabinet'],
            'PAGE_TITLE.NUTRITION_PATIENT' => ['Cartella clinica e nutrizionale', 'Clinical and nutrition record', 'Klinisches und Ernährungsdossier', 'Dossier clinique et nutritionnel'],
            'PAGE_TITLE.NUTRITION_BILLING_PROFILE' => ['Profilo fiscale della fatturazione sanitaria', 'Fiscal profile of the healthcare billing', 'Steuerprofil der medizinischen Abrechnung', 'Profil fiscal de la facturation médicale'],
            'PAGE_TITLE.NUTRITION_PORTAL' => ['Area paziente: piano, lista della spesa e diario', 'Patient portal: plan, shopping list and diary', 'Patientenportal: Plan, Einkaufsliste und Tagebuch', 'Espace patient : plan, liste de courses et journal'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function buttons(): array
    {
        return [
            'NUTRITION.BTN.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'NUTRITION.BTN.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'NUTRITION.BTN.backToPatients' => ['Torna ai pazienti', 'Back to the patients', 'Zurück zu den Patienten', 'Retour aux patients'],
            'NUTRITION.BTN.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'NUTRITION.BTN.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'NUTRITION.BTN.create' => ['Crea', 'Create', 'Erstellen', 'Créer'],
            'NUTRITION.BTN.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'NUTRITION.BTN.downloadReport' => ['Scarica il referto PDF del paziente', 'Download patient PDF report', 'PDF-Bericht der Patientin oder des Patienten herunterladen', 'Télécharger le rapport PDF du patient'],
            'NUTRITION.BTN.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'NUTRITION.BTN.generateInvoice' => ['Genera fattura sanitaria (ENPAB 4% / Tariffa 590)', 'Generate healthcare invoice (ENPAB 4% / Tariff 590)', 'Medizinische Rechnung erstellen (ENPAB 4% / Tarif 590)', 'Générer la facture médicale (ENPAB 4 % / Tarif 590)'],
            'NUTRITION.BTN.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'NUTRITION.BTN.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'NUTRITION.BTN.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'NUTRITION.BTN.saveVisit' => ['Registra la visita', 'Save the visit', 'Besuch speichern', 'Enregistrer la consultation'],
            'NUTRITION.BTN.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'NUTRITION.FILTER.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'NUTRITION.FILTER.from' => ['Dal', 'From', 'Von', 'Du'],
            'NUTRITION.FILTER.to' => ['Al', 'To', 'Bis', 'Au'],
            'NUTRITION.COL.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'NUTRITION.COL.age' => ['Età', 'Age', 'Alter', 'Âge'],
            'NUTRITION.COL.code' => ['Codice', 'Code', 'Code', 'Code'],
            'NUTRITION.COL.consent' => ['Consenso', 'Consent', 'Einwilligung', 'Consentement'],
            'NUTRITION.COL.contribution' => ['Contributo', 'Contribution', 'Beitrag', 'Cotisation'],
            'NUTRITION.COL.date' => ['Data', 'Date', 'Datum', 'Date'],
            'NUTRITION.COL.delta' => ['Variazione', 'Change', 'Veränderung', 'Variation'],
            'NUTRITION.COL.deltaPct' => ['Variazione %', 'Change %', 'Veränderung %', 'Variation %'],
            'NUTRITION.COL.document' => ['Documento', 'Document', 'Dokument', 'Document'],
            'NUTRITION.COL.metric' => ['Parametro', 'Parameter', 'Parameter', 'Paramètre'],
            'NUTRITION.COL.nextVisit' => ['Prossima visita', 'Next visit', 'Nächster Besuch', 'Prochaine consultation'],
            'NUTRITION.COL.package' => ['Pacchetto', 'Package', 'Paket', 'Forfait'],
            'NUTRITION.COL.patient' => ['Paziente', 'Patient', 'Patient/in', 'Patient'],
            'NUTRITION.COL.remainingVisits' => ['Visite residue', 'Visits left', 'Verbleibende Besuche', 'Consultations restantes'],
            'NUTRITION.COL.state' => ['Stato', 'Status', 'Status', 'Statut'],
            'NUTRITION.COL.validUntil' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'NUTRITION.COL.vat' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'NUTRITION.COL.visits' => ['Visite', 'Visits', 'Besuche', 'Consultations'],
            'NUTRITION.STATE.consentGiven' => ['Consenso informato firmato', 'Informed consent given', 'Einwilligung erteilt', 'Consentement éclairé donné'],
            'NUTRITION.STATE.consentMissing' => ['Consenso informato mancante', 'Informed consent missing', 'Einwilligung fehlt', 'Consentement éclairé manquant'],
            'NUTRITION.STATE.sistemaTsActive' => ['Sistema TS attivo', 'Sistema TS active', 'Sistema TS aktiv', 'Sistema TS actif'],
            'NUTRITION.STATE.sistemaTsOptedOut' => ['Opposizione al Sistema TS', 'Opposed to Sistema TS', 'Widerspruch gegen Sistema TS', 'Opposition au Sistema TS'],
            'NUTRITION.TAB.bia' => ['Antropometria e BIA', 'Anthropometry and BIA', 'Anthropometrie und BIA', 'Anthropométrie et BIA'],
            'NUTRITION.TAB.plans' => ['Piano alimentare', 'Meal plan', 'Ernährungsplan', 'Plan alimentaire'],
            'NUTRITION.TAB.diary' => ['Diario alimentare', 'Food diary', 'Ernährungstagebuch', 'Journal alimentaire'],
            'NUTRITION.TAB.packages' => ['Pacchetti e controlli', 'Packages and follow-ups', 'Pakete und Kontrollen', 'Forfaits et suivis'],
            'NUTRITION.TAB.billing' => ['Fatturazione sanitaria', 'Healthcare billing', 'Medizinische Abrechnung', 'Facturation médicale'],
            'NUTRITION.EMPTY.activePackage' => ['Nessun pacchetto attivo.', 'No active package.', 'Kein aktives Paket.', 'Aucun forfait actif.'],
            'NUTRITION.EMPTY.compare' => ['Servono due visite per il confronto.', 'Two visits are needed for a comparison.', 'Für einen Vergleich sind zwei Besuche nötig.', 'Deux consultations sont nécessaires pour une comparaison.'],
            'NUTRITION.EMPTY.diary' => ['Nessun pasto registrato.', 'No meal logged.', 'Keine Mahlzeit erfasst.', 'Aucun repas enregistré.'],
            'NUTRITION.EMPTY.documents' => ['Nessun documento fiscale.', 'No billing document.', 'Kein Abrechnungsdokument.', 'Aucun document de facturation.'],
            'NUTRITION.EMPTY.expiring' => ['Nessun pacchetto in scadenza.', 'No package about to expire.', 'Kein Paket läuft bald ab.', 'Aucun forfait n’arrive à échéance.'],
            'NUTRITION.EMPTY.followUps' => ['Nessun controllo in scadenza.', 'No follow-up due.', 'Keine Kontrolle fällig.', 'Aucun suivi à planifier.'],
            'NUTRITION.EMPTY.packageVisits' => ['Nessuna visita ha ancora consumato questo pacchetto.', 'No visit has used this package yet.', 'Noch kein Besuch hat dieses Paket verbraucht.', 'Aucune consultation n’a encore utilisé ce forfait.'],
            'NUTRITION.EMPTY.packages' => ['Nessun pacchetto assegnato al paziente.', 'No package assigned to the patient.', 'Der Patientin oder dem Patienten ist kein Paket zugewiesen.', 'Aucun forfait attribué au patient.'],
            'NUTRITION.EMPTY.patients' => ['Nessun paziente trovato.', 'No patient found.', 'Keine Patienten gefunden.', 'Aucun patient trouvé.'],
            'NUTRITION.EMPTY.plans' => ['Nessun piano alimentare: creane uno per iniziare.', 'No meal plan: create one to start.', 'Kein Ernährungsplan: Erstellen Sie einen, um zu beginnen.', 'Aucun plan alimentaire : créez-en un pour commencer.'],
            'NUTRITION.EMPTY.shopping' => ['La lista della spesa è vuota.', 'The shopping list is empty.', 'Die Einkaufsliste ist leer.', 'La liste de courses est vide.'],
            'NUTRITION.EMPTY.trend' => ['Registra almeno una visita per vedere i grafici.', 'Record at least one visit to see the charts.', 'Erfassen Sie mindestens einen Besuch, um die Diagramme zu sehen.', 'Enregistrez au moins une consultation pour voir les graphiques.'],
            'NUTRITION.EMPTY.visits' => ['Nessuna visita registrata.', 'No visit recorded.', 'Kein Besuch erfasst.', 'Aucune consultation enregistrée.'],
            'NUTRITION.FEEDBACK.diaryReviewed' => ['Voce del diario revisionata.', 'Diary entry reviewed.', 'Tagebucheintrag geprüft.', 'Entrée du journal vérifiée.'],
            'NUTRITION.FEEDBACK.invoiceCreated' => ['Fattura sanitaria creata.', 'Healthcare invoice created.', 'Medizinische Rechnung erstellt.', 'Facture médicale créée.'],
            'NUTRITION.FEEDBACK.mealLogged' => ['Pasto registrato.', 'Meal logged.', 'Mahlzeit erfasst.', 'Repas enregistré.'],
            'NUTRITION.FEEDBACK.packageCancelled' => ['Pacchetto annullato.', 'Package cancelled.', 'Paket storniert.', 'Forfait annulé.'],
            'NUTRITION.FEEDBACK.packageSaved' => ['Pacchetto salvato.', 'Package saved.', 'Paket gespeichert.', 'Forfait enregistré.'],
            'NUTRITION.FEEDBACK.planArchived' => ['Piano archiviato.', 'Plan archived.', 'Plan archiviert.', 'Plan archivé.'],
            'NUTRITION.FEEDBACK.planPublished' => ['Piano pubblicato sull’app del paziente.', 'Plan published to the patient app.', 'Plan in der Patienten-App veröffentlicht.', 'Plan publié dans l’application du patient.'],
            'NUTRITION.FEEDBACK.planSaved' => ['Piano salvato.', 'Plan saved.', 'Plan gespeichert.', 'Plan enregistré.'],
            'NUTRITION.FEEDBACK.profileSaved' => ['Profilo fiscale salvato.', 'Billing profile saved.', 'Abrechnungsprofil gespeichert.', 'Profil de facturation enregistré.'],
            'NUTRITION.FEEDBACK.recordArchived' => ['Cartella archiviata.', 'Record archived.', 'Dossier archiviert.', 'Dossier archivé.'],
            'NUTRITION.FEEDBACK.recordSaved' => ['Cartella salvata.', 'Record saved.', 'Dossier gespeichert.', 'Dossier enregistré.'],
            'NUTRITION.FEEDBACK.reminderSent' => ['Promemoria inviato.', 'Reminder sent.', 'Erinnerung gesendet.', 'Rappel envoyé.'],
            'NUTRITION.FEEDBACK.reportDownloaded' => ['Referto PDF scaricato.', 'PDF report downloaded.', 'PDF-Bericht heruntergeladen.', 'Rapport PDF téléchargé.'],
            'NUTRITION.FEEDBACK.transmissionRecorded' => ['Esito della trasmissione registrato.', 'Transmission outcome recorded.', 'Ergebnis der Übermittlung erfasst.', 'Résultat de la transmission enregistré.'],
            'NUTRITION.FEEDBACK.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
            'NUTRITION.FEEDBACK.visitDeleted' => ['Visita eliminata.', 'Visit deleted.', 'Besuch gelöscht.', 'Consultation supprimée.'],
            'NUTRITION.FEEDBACK.visitSaved' => ['Visita registrata.', 'Visit recorded.', 'Besuch erfasst.', 'Consultation enregistrée.'],
            'NUTRITION.FEEDBACK.visitScheduled' => ['Prossima visita fissata.', 'Next visit scheduled.', 'Nächster Besuch festgelegt.', 'Prochaine consultation planifiée.'],
            'NUTRITION.FEEDBACK.xmlDownloaded' => ['XML scaricato.', 'XML downloaded.', 'XML heruntergeladen.', 'XML téléchargé.'],
            'NUTRITION.HINT.biaRaw' => ['Con resistenza e reattanza l’angolo di fase si calcola da solo; i valori di composizione corporea e acqua del bioimpedenziometro hanno la precedenza sui calcoli.', 'With resistance and reactance the phase angle is calculated automatically; the body composition and water values of the BIA device take precedence over the calculations.', 'Mit Widerstand und Reaktanz wird der Phasenwinkel automatisch berechnet; die Werte des BIA-Geräts für Körperzusammensetzung und Wasser haben Vorrang vor den Berechnungen.', 'Avec la résistance et la réactance, l’angle de phase est calculé automatiquement ; les valeurs de composition corporelle et d’eau de l’appareil BIA priment sur les calculs.'],
            'NUTRITION.HINT.billLines' => ['Senza righe si fattura il prezzo del pacchetto scelto.', 'Without lines the price of the chosen package is billed.', 'Ohne Positionen wird der Preis des gewählten Pakets abgerechnet.', 'Sans lignes, le prix du forfait choisi est facturé.'],
            'NUTRITION.HINT.billPackage' => ['Nessun pacchetto', 'No package', 'Kein Paket', 'Aucun forfait'],
            'NUTRITION.HINT.linkedContact' => ['Serve per emettere la fattura sanitaria.', 'Needed to issue the healthcare invoice.', 'Wird für die medizinische Rechnung benötigt.', 'Nécessaire pour émettre la facture médicale.'],
            'NUTRITION.HINT.noPackage' => ['Nessun pacchetto', 'No package', 'Kein Paket', 'Aucun forfait'],
            'NUTRITION.HINT.pantry' => ['Alimenti già in dispensa, separati da virgola', 'Foods already in the pantry, separated by commas', 'Lebensmittel, die schon im Vorrat sind, durch Komma getrennt', 'Aliments déjà en réserve, séparés par des virgules'],
            'NUTRITION.HINT.portalRecord' => ['L’identificativo della cartella è nel link che ti ha inviato lo studio.', 'The record identifier is in the link the practice sent you.', 'Die Dossier-Kennung steht im Link, den Ihnen die Praxis geschickt hat.', 'L’identifiant du dossier figure dans le lien envoyé par le cabinet.'],
            'NUTRITION.HINT.recordCode' => ['Lascia vuoto per generarlo in automatico.', 'Leave blank to generate it automatically.', 'Leer lassen, um ihn automatisch zu erzeugen.', 'Laisser vide pour le générer automatiquement.'],
            'NUTRITION.HINT.searchPatients' => ['Nome o codice cartella', 'Name or record code', 'Name oder Dossiercode', 'Nom ou code du dossier'],
            'NUTRITION.HINT.sistemaTsOptOut' => ['Se il paziente si oppone, le spese sanitarie non vengono comunicate al Sistema Tessera Sanitaria.', 'If the patient opposes, the health expenses are not reported to the Sistema Tessera Sanitaria.', 'Widerspricht die Patientin oder der Patient, werden die Gesundheitsausgaben nicht an das Sistema Tessera Sanitaria gemeldet.', 'Si le patient s’oppose, les dépenses de santé ne sont pas transmises au Sistema Tessera Sanitaria.'],
            'NUTRITION.HINT.tags' => ['Scrivi e premi invio', 'Type and press enter', 'Eingeben und Eingabetaste drücken', 'Saisir puis appuyer sur Entrée'],
            'NUTRITION.HINT.visitTypeAuto' => ['Automatico: prima visita o controllo', 'Automatic: initial visit or follow-up', 'Automatisch: Erstbesuch oder Kontrolle', 'Automatique : première consultation ou suivi'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'NUTRITION.FIELD.activityLevel' => ['Livello di attività fisica (PAL)', 'Physical activity level (PAL)', 'Aktivitätsniveau (PAL)', 'Niveau d’activité physique (PAL)'],
            'NUTRITION.FIELD.adherenceStatus' => ['Aderenza al piano', 'Adherence to the plan', 'Einhaltung des Plans', 'Respect du plan'],
            'NUTRITION.FIELD.allergies' => ['Allergie e intolleranze', 'Allergies and intolerances', 'Allergien und Unverträglichkeiten', 'Allergies et intolérances'],
            'NUTRITION.FIELD.biologicalSex' => ['Sesso biologico', 'Biological sex', 'Biologisches Geschlecht', 'Sexe biologique'],
            'NUTRITION.FIELD.birthDate' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'NUTRITION.FIELD.carbsPct' => ['Carboidrati', 'Carbohydrates', 'Kohlenhydrate', 'Glucides'],
            'NUTRITION.FIELD.carePackage' => ['Pacchetto di cura', 'Care package', 'Betreuungspaket', 'Forfait de suivi'],
            'NUTRITION.FIELD.clinicalNotes' => ['Note cliniche', 'Clinical notes', 'Klinische Notizen', 'Notes cliniques'],
            'NUTRITION.FIELD.conditions' => ['Patologie e condizioni', 'Conditions', 'Erkrankungen und Zustände', 'Pathologies et conditions'],
            'NUTRITION.FIELD.fatsPct' => ['Grassi', 'Fats', 'Fette', 'Lipides'],
            'NUTRITION.FIELD.informedConsentAt' => ['Consenso informato (data e ora)', 'Informed consent (date and time)', 'Einwilligung (Datum und Uhrzeit)', 'Consentement éclairé (date et heure)'],
            'NUTRITION.FIELD.linkedContact' => ['Contatto collegato (intestatario della fattura)', 'Linked contact (billed party)', 'Verknüpfter Kontakt (Rechnungsempfänger)', 'Contact lié (destinataire de la facture)'],
            'NUTRITION.FIELD.macroSum' => ['Somma dei macronutrienti', 'Sum of the macronutrients', 'Summe der Makronährstoffe', 'Somme des macronutriments'],
            'NUTRITION.FIELD.mealSlot' => ['Pasto', 'Meal', 'Mahlzeit', 'Repas'],
            'NUTRITION.FIELD.measuredAt' => ['Data e ora della visita', 'Date and time of the visit', 'Datum und Uhrzeit des Besuchs', 'Date et heure de la consultation'],
            'NUTRITION.FIELD.nextVisitDate' => ['Prossima visita consigliata', 'Recommended next visit', 'Empfohlener nächster Besuch', 'Prochaine consultation recommandée'],
            'NUTRITION.FIELD.patientName' => ['Nome e cognome del paziente', 'Patient name', 'Name der Patientin oder des Patienten', 'Nom du patient'],
            'NUTRITION.FIELD.physiologicalState' => ['Stato fisiologico', 'Physiological state', 'Physiologischer Zustand', 'État physiologique'],
            'NUTRITION.FIELD.practitionerCategory' => ['Categoria professionale', 'Practitioner category', 'Berufskategorie', 'Catégorie professionnelle'],
            'NUTRITION.FIELD.practitionerNotes' => ['Note del professionista', 'Practitioner notes', 'Notizen der Fachperson', 'Notes du praticien'],
            'NUTRITION.FIELD.privacyVersion' => ['Versione dell’informativa privacy', 'Privacy policy version', 'Version der Datenschutzerklärung', 'Version de la politique de confidentialité'],
            'NUTRITION.FIELD.proteinsPct' => ['Proteine', 'Proteins', 'Proteine', 'Protéines'],
            'NUTRITION.FIELD.recordCode' => ['Codice cartella', 'Record code', 'Dossiercode', 'Code du dossier'],
            'NUTRITION.FIELD.registerNumber' => ['Numero di iscrizione all’albo', 'Professional register number', 'Registernummer', 'Numéro d’inscription à l’ordre'],
            'NUTRITION.FIELD.sistemaTsOptOut' => ['Il paziente si oppone alla trasmissione al Sistema TS', 'The patient opposes the transmission to Sistema TS', 'Die Patientin oder der Patient widerspricht der Übermittlung an Sistema TS', 'Le patient s’oppose à la transmission au Sistema TS'],
            'NUTRITION.FIELD.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'NUTRITION.FIELD.targetKcal' => ['Obiettivo energetico', 'Energy target', 'Energieziel', 'Objectif énergétique'],
            'NUTRITION.FIELD.targetWeight' => ['Peso obiettivo', 'Target weight', 'Zielgewicht', 'Poids cible'],
            'NUTRITION.FIELD.visitType' => ['Tipo di visita', 'Visit type', 'Besuchsart', 'Type de consultation'],
            'NUTRITION.FIELD.weight_kg' => ['Peso', 'Weight', 'Gewicht', 'Poids'],
            'NUTRITION.FIELD.height_cm' => ['Altezza', 'Height', 'Körpergrösse', 'Taille'],
            'NUTRITION.FIELD.waist_cm' => ['Circonferenza vita', 'Waist circumference', 'Taillenumfang', 'Tour de taille'],
            'NUTRITION.FIELD.hip_cm' => ['Circonferenza fianchi', 'Hip circumference', 'Hüftumfang', 'Tour de hanches'],
            'NUTRITION.FIELD.neck_cm' => ['Circonferenza collo', 'Neck circumference', 'Halsumfang', 'Tour de cou'],
            'NUTRITION.FIELD.arm_circumference_cm' => ['Circonferenza braccio', 'Arm circumference', 'Oberarmumfang', 'Tour de bras'],
            'NUTRITION.FIELD.thigh_circumference_cm' => ['Circonferenza coscia', 'Thigh circumference', 'Oberschenkelumfang', 'Tour de cuisse'],
            'NUTRITION.FIELD.resistance_rz_ohm' => ['Resistenza (Rz)', 'Resistance (Rz)', 'Widerstand (Rz)', 'Résistance (Rz)'],
            'NUTRITION.FIELD.reactance_xc_ohm' => ['Reattanza (Xc)', 'Reactance (Xc)', 'Reaktanz (Xc)', 'Réactance (Xc)'],
            'NUTRITION.FIELD.frequency_khz' => ['Frequenza', 'Frequency', 'Frequenz', 'Fréquence'],
            'NUTRITION.FIELD.phase_angle_deg' => ['Angolo di fase (se misurato)', 'Phase angle (if measured)', 'Phasenwinkel (falls gemessen)', 'Angle de phase (si mesuré)'],
            'NUTRITION.FIELD.fat_mass_kg' => ['Massa grassa', 'Fat mass', 'Fettmasse', 'Masse grasse'],
            'NUTRITION.FIELD.fat_mass_pct' => ['Massa grassa', 'Fat mass', 'Fettmasse', 'Masse grasse'],
            'NUTRITION.FIELD.fat_free_mass_kg' => ['Massa magra', 'Fat free mass', 'Fettfreie Masse', 'Masse maigre'],
            'NUTRITION.FIELD.fat_free_mass_pct' => ['Massa magra', 'Fat free mass', 'Fettfreie Masse', 'Masse maigre'],
            'NUTRITION.FIELD.skeletal_muscle_mass_kg' => ['Massa muscolare scheletrica', 'Skeletal muscle mass', 'Skelettmuskelmasse', 'Masse musculaire squelettique'],
            'NUTRITION.FIELD.bcm_kg' => ['Massa cellulare (BCM)', 'Body cell mass (BCM)', 'Körperzellmasse (BCM)', 'Masse cellulaire (BCM)'],
            'NUTRITION.FIELD.tbw_liters' => ['Acqua totale (TBW)', 'Total body water (TBW)', 'Gesamtkörperwasser (TBW)', 'Eau corporelle totale (TBW)'],
            'NUTRITION.FIELD.tbw_pct' => ['Acqua totale (TBW)', 'Total body water (TBW)', 'Gesamtkörperwasser (TBW)', 'Eau corporelle totale (TBW)'],
            'NUTRITION.FIELD.ecw_liters' => ['Acqua extracellulare (ECW)', 'Extracellular water (ECW)', 'Extrazelluläres Wasser (ECW)', 'Eau extracellulaire (ECW)'],
            'NUTRITION.FIELD.ecw_pct' => ['Acqua extracellulare (ECW)', 'Extracellular water (ECW)', 'Extrazelluläres Wasser (ECW)', 'Eau extracellulaire (ECW)'],
            'NUTRITION.FIELD.icw_liters' => ['Acqua intracellulare (ICW)', 'Intracellular water (ICW)', 'Intrazelluläres Wasser (ICW)', 'Eau intracellulaire (ICW)'],
            'NUTRITION.FIELD.icw_pct' => ['Acqua intracellulare (ICW)', 'Intracellular water (ICW)', 'Intrazelluläres Wasser (ICW)', 'Eau intracellulaire (ICW)'],
            'NUTRITION.FIELD.ecw_tbw_ratio' => ['Rapporto ECW/TBW', 'ECW/TBW ratio', 'ECW/TBW-Verhältnis', 'Rapport ECW/TBW'],
            'NUTRITION.PATIENTS.archive' => ['Archivia il paziente', 'Archive the patient', 'Patient archivieren', 'Archiver le patient'],
            'NUTRITION.PATIENTS.confirmArchive' => ['Archiviare la cartella? Non potrà più essere modificata.', 'Archive the record? It can no longer be changed.', 'Dossier archivieren? Es kann danach nicht mehr geändert werden.', 'Archiver le dossier ? Il ne pourra plus être modifié.'],
            'NUTRITION.PATIENTS.edit' => ['Modifica la cartella del paziente', 'Edit the patient record', 'Patientendossier bearbeiten', 'Modifier le dossier du patient'],
            'NUTRITION.PATIENTS.new' => ['Nuovo paziente', 'New patient', 'Neue Patientin oder neuer Patient', 'Nouveau patient'],
            'NUTRITION.PATIENTS.subtitle' => ['Cartelle cliniche e nutrizionali dello studio.', 'Clinical and nutrition records of the practice.', 'Klinische und Ernährungsdossiers der Praxis.', 'Dossiers cliniques et nutritionnels du cabinet.'],
            'NUTRITION.REC.sectionClinical' => ['Dati clinici', 'Clinical data', 'Klinische Daten', 'Données cliniques'],
            'NUTRITION.REC.sectionPatient' => ['Paziente', 'Patient', 'Patient/in', 'Patient'],
            'NUTRITION.REC.sectionPractice' => ['Studio, consenso e Sistema TS', 'Practice, consent and Sistema TS', 'Praxis, Einwilligung und Sistema TS', 'Cabinet, consentement et Sistema TS'],
            'NUTRITION.REC.sectionTargets' => ['Obiettivi nutrizionali', 'Nutrition targets', 'Ernährungsziele', 'Objectifs nutritionnels'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'NUTRITION.KPI.activePatients' => ['Pazienti attivi', 'Active patients', 'Aktive Patienten', 'Patients actifs'],
            'NUTRITION.KPI.expiringPackages' => ['Pacchetti in scadenza', 'Packages expiring', 'Ablaufende Pakete', 'Forfaits arrivant à échéance'],
            'NUTRITION.KPI.followUpsDue' => ['Controlli da fissare', 'Follow-ups due', 'Fällige Kontrollen', 'Suivis à planifier'],
            'NUTRITION.KPI.pendingTransmissions' => ['Trasmissioni Sistema TS in attesa', 'Sistema TS transmissions pending', 'Ausstehende Sistema-TS-Übermittlungen', 'Transmissions Sistema TS en attente'],
            'NUTRITION.KPI.publishedPlans' => ['Piani pubblicati', 'Published plans', 'Veröffentlichte Pläne', 'Plans publiés'],
            'NUTRITION.KPI.unreviewedDiary' => ['Voci del diario da rivedere', 'Diary entries to review', 'Zu prüfende Tagebucheinträge', 'Entrées du journal à vérifier'],
            'NUTRITION.DASH.dueIn' => ['{days, plural, =0 {Oggi} one {Tra # giorno} other {Tra # giorni}}', '{days, plural, =0 {Today} one {In # day} other {In # days}}', '{days, plural, =0 {Heute} one {In # Tag} other {In # Tagen}}', '{days, plural, =0 {Aujourd’hui} one {Dans # jour} other {Dans # jours}}'],
            'NUTRITION.DASH.expiring' => ['Pacchetti in scadenza o quasi esauriti', 'Packages about to expire or run out', 'Pakete kurz vor Ablauf oder Verbrauch', 'Forfaits bientôt échus ou épuisés'],
            'NUTRITION.DASH.followUps' => ['Controlli da fissare', 'Follow-ups due', 'Fällige Kontrollen', 'Suivis à planifier'],
            'NUTRITION.DASH.newPatient' => ['Nuovo paziente', 'New patient', 'Neue Patientin oder neuer Patient', 'Nouveau patient'],
            'NUTRITION.DASH.overdue' => ['{days, plural, one {In ritardo di # giorno} other {In ritardo di # giorni}}', '{days, plural, one {# day overdue} other {# days overdue}}', '{days, plural, one {# Tag überfällig} other {# Tage überfällig}}', '{days, plural, one {# jour de retard} other {# jours de retard}}'],
            'NUTRITION.DASH.subtitle' => ['Pazienti, controlli in scadenza, diari da rivedere e trasmissioni al Sistema TS.', 'Patients, follow-ups due, diaries to review and Sistema TS transmissions.', 'Patienten, fällige Kontrollen, zu prüfende Tagebücher und Sistema-TS-Übermittlungen.', 'Patients, suivis à planifier, journaux à vérifier et transmissions au Sistema TS.'],
            'NUTRITION.DASH.toReview' => ['Da rivedere', 'To review', 'Zu prüfen', 'À vérifier'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function lab(): array
    {
        return [
            'NUTRITION.BIA.chartComposition' => ['Massa grassa e massa magra', 'Fat mass and fat free mass', 'Fettmasse und fettfreie Masse', 'Masse grasse et masse maigre'],
            'NUTRITION.BIA.chartPhase' => ['Angolo di fase e percentile', 'Phase angle and percentile', 'Phasenwinkel und Perzentile', 'Angle de phase et percentile'],
            'NUTRITION.BIA.chartWater' => ['Acqua totale, extracellulare e intracellulare', 'Total, extracellular and intracellular water', 'Gesamtes, extrazelluläres und intrazelluläres Wasser', 'Eau totale, extracellulaire et intracellulaire'],
            'NUTRITION.BIA.chartWeight' => ['Peso e BMI', 'Weight and BMI', 'Gewicht und BMI', 'Poids et BMI'],
            'NUTRITION.BIA.compare' => ['Confronto tra visite', 'Visit-to-visit comparison', 'Vergleich zwischen Besuchen', 'Comparaison entre consultations'],
            'NUTRITION.BIA.compareCurrent' => ['Visita attuale', 'Current visit', 'Aktueller Besuch', 'Consultation actuelle'],
            'NUTRITION.BIA.comparePrevious' => ['Visita precedente', 'Previous visit', 'Vorheriger Besuch', 'Consultation précédente'],
            'NUTRITION.BIA.confirmDelete' => ['Eliminare la visita? La visita del pacchetto consumata viene restituita.', 'Delete the visit? The package visit it used is given back.', 'Besuch löschen? Der verbrauchte Paketbesuch wird zurückgegeben.', 'Supprimer la consultation ? La consultation du forfait consommée est restituée.'],
            'NUTRITION.BIA.history' => ['Storico delle visite', 'Visit history', 'Besuchsverlauf', 'Historique des consultations'],
            'NUTRITION.BIA.newVisit' => ['Nuova visita', 'New visit', 'Neuer Besuch', 'Nouvelle consultation'],
            'NUTRITION.BIA.sectionBody' => ['Misure corporee', 'Body measurements', 'Körpermasse', 'Mesures corporelles'],
            'NUTRITION.BIA.sectionComposition' => ['Composizione corporea (bioimpedenziometro)', 'Body composition (BIA device)', 'Körperzusammensetzung (BIA-Gerät)', 'Composition corporelle (appareil BIA)'],
            'NUTRITION.BIA.sectionRaw' => ['Bioimpedenza grezza', 'Raw bioimpedance', 'Rohwerte der Bioimpedanz', 'Bioimpédance brute'],
            'NUTRITION.BIA.sectionSkinfolds' => ['Pliche cutanee', 'Skinfolds', 'Hautfalten', 'Plis cutanés'],
            'NUTRITION.BIA.sectionVisit' => ['Visita', 'Visit', 'Besuch', 'Consultation'],
            'NUTRITION.BIA.sectionWater' => ['Compartimenti idrici', 'Water compartments', 'Wasserkompartimente', 'Compartiments hydriques'],
            'NUTRITION.BIA.trends' => ['Andamento', 'Trends', 'Verlauf', 'Évolution'],
            'NUTRITION.CALC.basis.katch_mcardle' => ['Katch-McArdle (massa magra)', 'Katch-McArdle (fat free mass)', 'Katch-McArdle (fettfreie Masse)', 'Katch-McArdle (masse maigre)'],
            'NUTRITION.CALC.basis.mifflin_st_jeor' => ['Mifflin-St Jeor', 'Mifflin-St Jeor', 'Mifflin-St Jeor', 'Mifflin-St Jeor'],
            'NUTRITION.CALC.empty' => ['Inserisci il peso per vedere i calcoli in tempo reale.', 'Enter the weight to see the live calculations.', 'Geben Sie das Gewicht ein, um die Berechnungen live zu sehen.', 'Saisissez le poids pour voir les calculs en temps réel.'],
            'NUTRITION.CALC.hydration' => ['Idratazione', 'Hydration', 'Hydratation', 'Hydratation'],
            'NUTRITION.CALC.sectionBia' => ['Bioimpedenza', 'Bioimpedance', 'Bioimpedanz', 'Bioimpédance'],
            'NUTRITION.CALC.sectionBody' => ['Indici corporei', 'Body indices', 'Körperindizes', 'Indices corporels'],
            'NUTRITION.CALC.sectionEnergy' => ['Metabolismo e fabbisogno', 'Metabolism and energy needs', 'Stoffwechsel und Energiebedarf', 'Métabolisme et besoins énergétiques'],
            'NUTRITION.CALC.sectionSkinfolds' => ['Massa grassa dalle pliche', 'Body fat from skinfolds', 'Körperfett aus Hautfalten', 'Masse grasse selon les plis'],
            'NUTRITION.CALC.tdeeBasis' => ['Il TDEE usa il BMR {basis} per un livello di attività (PAL) di {pal}.', 'The TDEE uses the {basis} BMR with an activity level (PAL) of {pal}.', 'Der TDEE verwendet den BMR nach {basis} bei einem Aktivitätsniveau (PAL) von {pal}.', 'Le TDEE utilise le BMR {basis} avec un niveau d’activité (PAL) de {pal}.'],
            'NUTRITION.CALC.title' => ['Calcoli in tempo reale', 'Live calculations', 'Live-Berechnungen', 'Calculs en temps réel'],
            'NUTRITION.CALC.whrRisk' => ['Rischio vita/fianchi', 'Waist-hip risk', 'Taille-Hüfte-Risiko', 'Risque tour de taille/hanches'],
            'NUTRITION.CALC.whtrRisk' => ['Rischio vita/altezza', 'Waist-height risk', 'Taille-Grösse-Risiko', 'Risque tour de taille/taille'],
            'NUTRITION.METRIC.weight_kg' => ['Peso', 'Weight', 'Gewicht', 'Poids'],
            'NUTRITION.METRIC.bmi' => ['BMI', 'BMI', 'BMI', 'BMI'],
            'NUTRITION.METRIC.waist_cm' => ['Vita', 'Waist', 'Taille', 'Tour de taille'],
            'NUTRITION.METRIC.hip_cm' => ['Fianchi', 'Hips', 'Hüfte', 'Hanches'],
            'NUTRITION.METRIC.whr' => ['Rapporto vita/fianchi (WHR)', 'Waist-hip ratio (WHR)', 'Taille-Hüfte-Verhältnis (WHR)', 'Rapport taille/hanches (WHR)'],
            'NUTRITION.METRIC.whtr' => ['Rapporto vita/altezza (WHtR)', 'Waist-height ratio (WHtR)', 'Taille-Grösse-Verhältnis (WHtR)', 'Rapport taille/hauteur (WHtR)'],
            'NUTRITION.METRIC.fat_mass_kg' => ['Massa grassa', 'Fat mass', 'Fettmasse', 'Masse grasse'],
            'NUTRITION.METRIC.fat_mass_pct' => ['Massa grassa %', 'Fat mass %', 'Fettmasse %', 'Masse grasse %'],
            'NUTRITION.METRIC.fat_free_mass_kg' => ['Massa magra', 'Fat free mass', 'Fettfreie Masse', 'Masse maigre'],
            'NUTRITION.METRIC.skeletal_muscle_mass_kg' => ['Massa muscolare scheletrica', 'Skeletal muscle mass', 'Skelettmuskelmasse', 'Masse musculaire squelettique'],
            'NUTRITION.METRIC.skinfold_fat_pct_jp3' => ['Grasso corporeo % (Jackson-Pollock 3)', 'Body fat % (Jackson-Pollock 3)', 'Körperfett % (Jackson-Pollock 3)', 'Masse grasse % (Jackson-Pollock 3)'],
            'NUTRITION.METRIC.skinfold_fat_pct_jp7' => ['Grasso corporeo % (Jackson-Pollock 7)', 'Body fat % (Jackson-Pollock 7)', 'Körperfett % (Jackson-Pollock 7)', 'Masse grasse % (Jackson-Pollock 7)'],
            'NUTRITION.METRIC.skinfold_fat_pct_dw' => ['Grasso corporeo % (Durnin-Womersley)', 'Body fat % (Durnin-Womersley)', 'Körperfett % (Durnin-Womersley)', 'Masse grasse % (Durnin-Womersley)'],
            'NUTRITION.METRIC.bmr_mifflin_kcal' => ['BMR (Mifflin-St Jeor)', 'BMR (Mifflin-St Jeor)', 'BMR (Mifflin-St Jeor)', 'BMR (Mifflin-St Jeor)'],
            'NUTRITION.METRIC.bmr_harris_benedict_kcal' => ['BMR (Harris-Benedict)', 'BMR (Harris-Benedict)', 'BMR (Harris-Benedict)', 'BMR (Harris-Benedict)'],
            'NUTRITION.METRIC.bmr_katch_mcardle_kcal' => ['BMR (Katch-McArdle)', 'BMR (Katch-McArdle)', 'BMR (Katch-McArdle)', 'BMR (Katch-McArdle)'],
            'NUTRITION.METRIC.tdee_kcal' => ['TDEE', 'TDEE', 'TDEE', 'TDEE'],
            'NUTRITION.METRIC.tbw_liters' => ['Acqua totale (TBW)', 'Total body water (TBW)', 'Gesamtkörperwasser (TBW)', 'Eau corporelle totale (TBW)'],
            'NUTRITION.METRIC.ecw_liters' => ['Acqua extracellulare (ECW)', 'Extracellular water (ECW)', 'Extrazelluläres Wasser (ECW)', 'Eau extracellulaire (ECW)'],
            'NUTRITION.METRIC.icw_liters' => ['Acqua intracellulare (ICW)', 'Intracellular water (ICW)', 'Intrazelluläres Wasser (ICW)', 'Eau intracellulaire (ICW)'],
            'NUTRITION.METRIC.ecw_tbw_ratio' => ['Rapporto ECW/TBW', 'ECW/TBW ratio', 'ECW/TBW-Verhältnis', 'Rapport ECW/TBW'],
            'NUTRITION.METRIC.phase_angle_deg' => ['Angolo di fase', 'Phase angle', 'Phasenwinkel', 'Angle de phase'],
            'NUTRITION.METRIC.phase_angle_percentile' => ['Percentile dell’angolo di fase', 'Phase angle percentile', 'Perzentile des Phasenwinkels', 'Percentile de l’angle de phase'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function plans(): array
    {
        return [
            'NUTRITION.PLAN.addFood' => ['Aggiungi un alimento', 'Add a food', 'Lebensmittel hinzufügen', 'Ajouter un aliment'],
            'NUTRITION.PLAN.archive' => ['Archivia il piano', 'Archive the plan', 'Plan archivieren', 'Archiver le plan'],
            'NUTRITION.PLAN.basis.kcal' => ['Isocalorico (stesse kcal)', 'Isocaloric (same kcal)', 'Isokalorisch (gleiche kcal)', 'Isocalorique (mêmes kcal)'],
            'NUTRITION.PLAN.basis.macro' => ['Stesso macronutriente dominante', 'Same dominant macronutrient', 'Gleicher dominanter Makronährstoff', 'Même macronutriment dominant'],
            'NUTRITION.PLAN.basisLabel' => ['Criterio di equivalenza', 'Equivalence basis', 'Äquivalenzbasis', 'Base d’équivalence'],
            'NUTRITION.PLAN.calculate' => ['Calcola la quantità', 'Calculate the quantity', 'Menge berechnen', 'Calculer la quantité'],
            'NUTRITION.PLAN.carbs' => ['Carboidrati', 'Carbs', 'Kohlenhydrate', 'Glucides'],
            'NUTRITION.PLAN.category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'NUTRITION.PLAN.confirmArchive' => ['Archiviare il piano? Non potrà più essere modificato né pubblicato.', 'Archive the plan? It can no longer be changed or published.', 'Plan archivieren? Er kann danach weder geändert noch veröffentlicht werden.', 'Archiver le plan ? Il ne pourra plus être modifié ni publié.'],
            'NUTRITION.PLAN.confirmText' => ['Il piano viene salvato e pubblicato sull’app del paziente con una nuova versione di sincronizzazione; il piano pubblicato in precedenza viene archiviato e la lista della spesa viene rigenerata.', 'The plan is saved and published to the patient app with a new sync version; the previously published plan is archived and the shopping list is regenerated.', 'Der Plan wird gespeichert und mit einer neuen Synchronisationsversion in der Patienten-App veröffentlicht; der zuvor veröffentlichte Plan wird archiviert und die Einkaufsliste neu erstellt.', 'Le plan est enregistré et publié dans l’application du patient avec une nouvelle version de synchronisation ; le plan publié précédemment est archivé et la liste de courses est régénérée.'],
            'NUTRITION.PLAN.confirmedByApi' => ['Confermato dall’API', 'Confirmed by the API', 'Von der API bestätigt', 'Confirmé par l’API'],
            'NUTRITION.PLAN.copyDay' => ['Copia il giorno', 'Copy the day', 'Tag kopieren', 'Copier le jour'],
            'NUTRITION.PLAN.copyFrom' => ['Copia dal giorno', 'Copy from day', 'Kopieren von Tag', 'Copier depuis le jour'],
            'NUTRITION.PLAN.copyTo' => ['Nei giorni', 'To days', 'Auf Tage', 'Vers les jours'],
            'NUTRITION.PLAN.dailyAverage' => ['Media giornaliera', 'Daily average', 'Tagesdurchschnitt', 'Moyenne journalière'],
            'NUTRITION.PLAN.dayKcal' => ['Energia del giorno', 'Energy of the day', 'Energie des Tages', 'Énergie du jour'],
            'NUTRITION.PLAN.dayMacros' => ['Proteine / carboidrati / grassi', 'Proteins / carbs / fats', 'Proteine / Kohlenhydrate / Fette', 'Protéines / glucides / lipides'],
            'NUTRITION.PLAN.endDate' => ['Fine', 'End', 'Ende', 'Fin'],
            'NUTRITION.PLAN.equivalent' => ['{grams} g di {food} ({kcal} kcal) sostituiscono l’alimento previsto.', '{grams} g of {food} ({kcal} kcal) replace the planned food.', '{grams} g {food} ({kcal} kcal) ersetzen das geplante Lebensmittel.', '{grams} g de {food} ({kcal} kcal) remplacent l’aliment prévu.'],
            'NUTRITION.PLAN.fats' => ['Grassi', 'Fats', 'Fette', 'Lipides'],
            'NUTRITION.PLAN.food' => ['Alimento', 'Food', 'Lebensmittel', 'Aliment'],
            'NUTRITION.PLAN.foodName' => ['Nome dell’alimento', 'Food name', 'Name des Lebensmittels', 'Nom de l’aliment'],
            'NUTRITION.PLAN.freeText' => ['Alimento libero con valori nutrizionali manuali', 'Free text food with manual nutrients', 'Freies Lebensmittel mit manuellen Nährwerten', 'Aliment libre avec valeurs nutritionnelles manuelles'],
            'NUTRITION.PLAN.hydrationTarget' => ['Obiettivo di idratazione', 'Hydration target', 'Hydratationsziel', 'Objectif d’hydratation'],
            'NUTRITION.PLAN.inSync' => ['Salvato: i totali coincidono', 'Saved: the totals match', 'Gespeichert: die Summen stimmen überein', 'Enregistré : les totaux correspondent'],
            'NUTRITION.PLAN.kcalTarget' => ['Obiettivo energetico giornaliero', 'Daily energy target', 'Tägliches Energieziel', 'Objectif énergétique journalier'],
            'NUTRITION.PLAN.new' => ['Nuovo piano settimanale', 'New weekly plan', 'Neuer Wochenplan', 'Nouveau plan hebdomadaire'],
            'NUTRITION.PLAN.noPlan' => ['Seleziona un piano', 'Select a plan', 'Plan auswählen', 'Sélectionner un plan'],
            'NUTRITION.PLAN.pantry' => ['Alimenti già in dispensa', 'Foods already in the pantry', 'Bereits vorhandene Lebensmittel', 'Aliments déjà en réserve'],
            'NUTRITION.PLAN.plan' => ['Piano alimentare', 'Meal plan', 'Ernährungsplan', 'Plan alimentaire'],
            'NUTRITION.PLAN.plannerLabel' => ['Pianificatore settimanale: pasti per giorno', 'Weekly planner: meals by day', 'Wochenplaner: Mahlzeiten pro Tag', 'Planificateur hebdomadaire : repas par jour'],
            'NUTRITION.PLAN.preparationNotes' => ['Note di preparazione', 'Preparation notes', 'Zubereitungshinweise', 'Notes de préparation'],
            'NUTRITION.PLAN.proteins' => ['Proteine', 'Proteins', 'Proteine', 'Protéines'],
            'NUTRITION.PLAN.publish' => ['Pubblica sull’app del paziente', 'Publish to patient app', 'In der Patienten-App veröffentlichen', 'Publier dans l’application du patient'],
            'NUTRITION.PLAN.publishSavesFirst' => ['Le modifiche non salvate vengono salvate prima della pubblicazione.', 'Unsaved changes are saved before publishing.', 'Nicht gespeicherte Änderungen werden vor der Veröffentlichung gespeichert.', 'Les modifications non enregistrées sont enregistrées avant la publication.'],
            'NUTRITION.PLAN.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'NUTRITION.PLAN.refreshTotals' => ['Verifica con l’API', 'Verify with the API', 'Mit der API prüfen', 'Vérifier avec l’API'],
            'NUTRITION.PLAN.regenerate' => ['Rigenera senza gli alimenti in dispensa', 'Regenerate without the pantry foods', 'Ohne die vorhandenen Lebensmittel neu erstellen', 'Régénérer sans les aliments en réserve'],
            'NUTRITION.PLAN.reviewText' => ['Il piano ha {items} voci e verrà pubblicato come versione {version} dell’app.', 'The plan has {items} items and will be published as app version {version}.', 'Der Plan hat {items} Einträge und wird als App-Version {version} veröffentlicht.', 'Le plan compte {items} éléments et sera publié comme version {version} de l’application.'],
            'NUTRITION.PLAN.saveSubstitution' => ['Salva tra le sostituzioni consentite', 'Save as an allowed substitution', 'Als erlaubten Ersatz speichern', 'Enregistrer comme substitution autorisée'],
            'NUTRITION.PLAN.shoppingList' => ['Lista della spesa', 'Shopping list', 'Einkaufsliste', 'Liste de courses'],
            'NUTRITION.PLAN.shoppingTotal' => ['Totale: {grams} g, {units} confezioni o pezzi.', 'Total: {grams} g, {units} packs or pieces.', 'Total: {grams} g, {units} Packungen oder Stück.', 'Total : {grams} g, {units} paquets ou pièces.'],
            'NUTRITION.PLAN.shoppingUnsaved' => ['La lista rispecchia il piano salvato: salva le modifiche per aggiornarla.', 'The list reflects the saved plan: save your changes to update it.', 'Die Liste entspricht dem gespeicherten Plan: Speichern Sie Ihre Änderungen, um sie zu aktualisieren.', 'La liste reflète le plan enregistré : enregistrez vos modifications pour la mettre à jour.'],
            'NUTRITION.PLAN.slot' => ['Pasto', 'Meal', 'Mahlzeit', 'Repas'],
            'NUTRITION.PLAN.startDate' => ['Inizio', 'Start', 'Beginn', 'Début'],
            'NUTRITION.PLAN.stepConfirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'NUTRITION.PLAN.stepHydration' => ['Idratazione', 'Hydration', 'Hydratation', 'Hydratation'],
            'NUTRITION.PLAN.stepReview' => ['Controllo', 'Review', 'Prüfung', 'Vérification'],
            'NUTRITION.PLAN.substituteWith' => ['Sostituisci con', 'Substitute with', 'Ersetzen durch', 'Remplacer par'],
            'NUTRITION.PLAN.substitutions' => ['Sostituzioni', 'Substitutions', 'Ersatzmöglichkeiten', 'Substitutions'],
            'NUTRITION.PLAN.syncNever' => ['Mai pubblicato sull’app', 'Never published to the app', 'Noch nie in der App veröffentlicht', 'Jamais publié dans l’application'],
            'NUTRITION.PLAN.syncOk' => ['App sincronizzata il {date} (versione {version})', 'App in sync since {date} (version {version})', 'App synchron seit {date} (Version {version})', 'Application synchronisée le {date} (version {version})'],
            'NUTRITION.PLAN.syncOutdated' => ['App non aggiornata: pubblicato il {date} (versione {version}), ripubblica per aggiornare', 'App out of sync: published on {date} (version {version}), publish again to update', 'App nicht aktuell: veröffentlicht am {date} (Version {version}), erneut veröffentlichen zum Aktualisieren', 'Application non à jour : publié le {date} (version {version}), republier pour mettre à jour'],
            'NUTRITION.PLAN.target' => ['obiettivo', 'target', 'Ziel', 'objectif'],
            'NUTRITION.PLAN.title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'NUTRITION.PLAN.units' => ['{count, plural, one {# confezione o pezzo} other {# confezioni o pezzi}}', '{count, plural, one {# pack or piece} other {# packs or pieces}}', '{count, plural, one {# Packung oder Stück} other {# Packungen oder Stück}}', '{count, plural, one {# paquet ou pièce} other {# paquets ou pièces}}'],
            'NUTRITION.PLAN.unsaved' => ['Modifiche non salvate', 'Unsaved changes', 'Nicht gespeicherte Änderungen', 'Modifications non enregistrées'],
            'NUTRITION.PLAN.waterInterval' => ['Promemoria dell’acqua ogni', 'Water reminder every', 'Wassererinnerung alle', 'Rappel d’eau toutes les'],
            'NUTRITION.PLAN.weeklyMacros' => ['Totale della settimana: proteine {proteins} g, carboidrati {carbs} g, grassi {fats} g', 'Week total: proteins {proteins} g, carbs {carbs} g, fats {fats} g', 'Wochensumme: Proteine {proteins} g, Kohlenhydrate {carbs} g, Fette {fats} g', 'Total de la semaine : protéines {proteins} g, glucides {carbs} g, lipides {fats} g'],
            'NUTRITION.PLAN.weeklyTotal' => ['Totale settimanale', 'Weekly total', 'Wochensumme', 'Total hebdomadaire'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function diary(): array
    {
        return [
            'NUTRITION.DIARY.adherence' => ['Aderenza', 'Adherence', 'Einhaltung', 'Observance'],
            'NUTRITION.DIARY.avgHunger' => ['Fame media', 'Average hunger', 'Durchschnittlicher Hunger', 'Faim moyenne'],
            'NUTRITION.DIARY.avgSatiety' => ['Sazietà media', 'Average satiety', 'Durchschnittliche Sättigung', 'Satiété moyenne'],
            'NUTRITION.DIARY.avgWater' => ['Acqua media al giorno', 'Average water per day', 'Durchschnittliche Wassermenge pro Tag', 'Eau moyenne par jour'],
            'NUTRITION.DIARY.entries' => ['Pasti registrati', 'Meals logged', 'Erfasste Mahlzeiten', 'Repas enregistrés'],
            'NUTRITION.DIARY.hunger' => ['Fame', 'Hunger', 'Hunger', 'Faim'],
            'NUTRITION.DIARY.markReviewed' => ['Segna come revisionato', 'Mark as reviewed', 'Als geprüft markieren', 'Marquer comme vérifié'],
            'NUTRITION.DIARY.onlyUnreviewed' => ['Solo da rivedere', 'Only unreviewed', 'Nur ungeprüfte', 'Seulement non vérifiés'],
            'NUTRITION.DIARY.openPhoto' => ['Apri la foto', 'Open the photo', 'Foto öffnen', 'Ouvrir la photo'],
            'NUTRITION.DIARY.photo' => ['Foto del pasto', 'Meal photo', 'Foto der Mahlzeit', 'Photo du repas'],
            'NUTRITION.DIARY.photoAlt' => ['Foto del pasto registrato dal paziente', 'Photo of the meal logged by the patient', 'Foto der von der Patientin oder dem Patienten erfassten Mahlzeit', 'Photo du repas enregistré par le patient'],
            'NUTRITION.DIARY.photoFailed' => ['Foto non disponibile', 'Photo not available', 'Foto nicht verfügbar', 'Photo indisponible'],
            'NUTRITION.DIARY.reply' => ['Risposta al paziente', 'Reply to the patient', 'Antwort an die Patientin oder den Patienten', 'Réponse au patient'],
            'NUTRITION.DIARY.reviewedAt' => ['Revisionato il {date}', 'Reviewed on {date}', 'Geprüft am {date}', 'Vérifié le {date}'],
            'NUTRITION.DIARY.satiety' => ['Sazietà', 'Satiety', 'Sättigung', 'Satiété'],
            'NUTRITION.DIARY.summary' => ['Riepilogo del periodo', 'Period summary', 'Zusammenfassung des Zeitraums', 'Résumé de la période'],
            'NUTRITION.DIARY.toReview' => ['Da rivedere', 'To review', 'Zu prüfen', 'À vérifier'],
            'NUTRITION.DIARY.unreviewed' => ['Da rivedere', 'Unreviewed', 'Ungeprüft', 'Non vérifiés'],
            'NUTRITION.DIARY.water' => ['Acqua', 'Water', 'Wasser', 'Eau'],
            'NUTRITION.DIARY.yourReply' => ['La tua risposta', 'Your reply', 'Ihre Antwort', 'Votre réponse'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function packages(): array
    {
        return [
            'NUTRITION.PKG.active' => ['Pacchetto attivo', 'Active package', 'Aktives Paket', 'Forfait actif'],
            'NUTRITION.PKG.cancel' => ['Annulla il pacchetto', 'Cancel the package', 'Paket stornieren', 'Annuler le forfait'],
            'NUTRITION.PKG.channel' => ['Canale del promemoria', 'Reminder channel', 'Erinnerungskanal', 'Canal du rappel'],
            'NUTRITION.PKG.confirmCancel' => ['Annullare il pacchetto? Le visite residue non potranno più essere usate.', 'Cancel the package? The remaining visits can no longer be used.', 'Paket stornieren? Die verbleibenden Besuche können nicht mehr genutzt werden.', 'Annuler le forfait ? Les consultations restantes ne pourront plus être utilisées.'],
            'NUTRITION.PKG.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'NUTRITION.PKG.days' => ['{count, plural, one {# giorno} other {# giorni}}', '{count, plural, one {# day} other {# days}}', '{count, plural, one {# Tag} other {# Tage}}', '{count, plural, one {# jour} other {# jours}}'],
            'NUTRITION.PKG.editReminders' => ['Modifica i promemoria', 'Edit the reminders', 'Erinnerungen bearbeiten', 'Modifier les rappels'],
            'NUTRITION.PKG.followUps' => ['Controlli inclusi (oltre alla prima visita)', 'Follow-up visits included (besides the first visit)', 'Enthaltene Kontrollen (zusätzlich zum Erstbesuch)', 'Suivis inclus (en plus de la première consultation)'],
            'NUTRITION.PKG.history' => ['Visite consumate', 'Visits used', 'Verbrauchte Besuche', 'Consultations utilisées'],
            'NUTRITION.PKG.interval' => ['Intervallo tra i controlli', 'Interval between follow-ups', 'Abstand zwischen Kontrollen', 'Intervalle entre les suivis'],
            'NUTRITION.PKG.lastReminder' => ['Ultimo promemoria', 'Last reminder', 'Letzte Erinnerung', 'Dernier rappel'],
            'NUTRITION.PKG.name' => ['Nome del pacchetto', 'Package name', 'Name des Pakets', 'Nom du forfait'],
            'NUTRITION.PKG.new' => ['Nuovo pacchetto', 'New package', 'Neues Paket', 'Nouveau forfait'],
            'NUTRITION.PKG.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'NUTRITION.PKG.remindNow' => ['Invia il promemoria ora', 'Send the reminder now', 'Erinnerung jetzt senden', 'Envoyer le rappel maintenant'],
            'NUTRITION.PKG.reminderBefore' => ['Promemoria in anticipo di', 'Reminder in advance by', 'Erinnerung im Voraus um', 'Rappel à l’avance de'],
            'NUTRITION.PKG.scheduleNext' => ['Fissa la prossima visita', 'Schedule the next visit', 'Nächsten Besuch festlegen', 'Planifier la prochaine consultation'],
            'NUTRITION.PKG.totalVisits' => ['{count, plural, one {Il pacchetto comprende # visita in totale} other {Il pacchetto comprende # visite in totale}}', '{count, plural, one {The package holds # visit in total} other {The package holds # visits in total}}', '{count, plural, one {Das Paket umfasst insgesamt # Besuch} other {Das Paket umfasst insgesamt # Besuche}}', '{count, plural, one {Le forfait comprend # consultation au total} other {Le forfait comprend # consultations au total}}'],
            'NUTRITION.PKG.usage' => ['{used} di {total} visite usate, {remaining} residue', '{used} of {total} visits used, {remaining} left', '{used} von {total} Besuchen genutzt, {remaining} übrig', '{used} consultations sur {total} utilisées, {remaining} restantes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function billing(): array
    {
        return [
            'NUTRITION.BILL.accepted' => ['Trasmissione accettata', 'Transmission accepted', 'Übermittlung akzeptiert', 'Transmission acceptée'],
            'NUTRITION.BILL.addLine' => ['Aggiungi una riga', 'Add a line', 'Position hinzufügen', 'Ajouter une ligne'],
            'NUTRITION.BILL.addService' => ['Aggiungi una prestazione del Tariffario 590', 'Add a tariff 590 service', 'Leistung aus Tarif 590 hinzufügen', 'Ajouter une prestation du tarif 590'],
            'NUTRITION.BILL.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'NUTRITION.BILL.contribution' => ['Contributo integrativo {fund} ({rate}%)', 'Integrative contribution {fund} ({rate}%)', 'Integrativbeitrag {fund} ({rate}%)', 'Cotisation intégrative {fund} ({rate} %)'],
            'NUTRITION.BILL.contributionLine' => ['Contributo integrativo {fund} {rate}%', 'Integrative contribution {fund} {rate}%', 'Integrativbeitrag {fund} {rate}%', 'Cotisation intégrative {fund} {rate} %'],
            'NUTRITION.BILL.createInvoice' => ['Crea la fattura', 'Create the invoice', 'Rechnung erstellen', 'Créer la facture'],
            'NUTRITION.BILL.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'NUTRITION.BILL.downloadXml' => ['Scarica XML', 'Download XML', 'XML herunterladen', 'Télécharger le XML'],
            'NUTRITION.BILL.fiscalProfile' => ['Profilo fiscale dello studio', 'Fiscal profile of the practice', 'Steuerprofil der Praxis', 'Profil fiscal du cabinet'],
            'NUTRITION.BILL.history' => ['Storico fiscale', 'Fiscal history', 'Steuerliche Historie', 'Historique fiscal'],
            'NUTRITION.BILL.lines' => ['Righe della fattura', 'Invoice lines', 'Rechnungspositionen', 'Lignes de la facture'],
            'NUTRITION.BILL.net' => ['Onorario netto', 'Net fee', 'Nettohonorar', 'Honoraires nets'],
            'NUTRITION.BILL.newInvoice' => ['Nuova fattura sanitaria', 'New healthcare invoice', 'Neue medizinische Rechnung', 'Nouvelle facture médicale'],
            'NUTRITION.BILL.paymentTraceable' => ['Pagamento tracciabile', 'Traceable payment', 'Rückverfolgbare Zahlung', 'Paiement traçable'],
            'NUTRITION.BILL.pickService' => ['Scegli una prestazione', 'Pick a service', 'Leistung wählen', 'Choisir une prestation'],
            'NUTRITION.BILL.preview' => ['Anteprima della fattura', 'Invoice preview', 'Rechnungsvorschau', 'Aperçu de la facture'],
            'NUTRITION.BILL.previewEmpty' => ['Aggiungi righe o scegli un pacchetto per vedere l’anteprima.', 'Add lines or pick a package to see the preview.', 'Fügen Sie Positionen hinzu oder wählen Sie ein Paket, um die Vorschau zu sehen.', 'Ajoutez des lignes ou choisissez un forfait pour voir l’aperçu.'],
            'NUTRITION.BILL.protocol' => ['Protocollo della ricevuta', 'Receipt protocol', 'Protokoll der Quittung', 'Protocole du reçu'],
            'NUTRITION.BILL.quantity' => ['Quantità', 'Quantity', 'Anzahl', 'Quantité'],
            'NUTRITION.BILL.recordTransmission' => ['Registra l’esito della trasmissione', 'Record the transmission outcome', 'Ergebnis der Übermittlung erfassen', 'Enregistrer le résultat de la transmission'],
            'NUTRITION.BILL.rejectedHint' => ['Registra lo scarto: potrai registrare un nuovo esito dopo la correzione.', 'Record the rejection: you can record a new outcome after the correction.', 'Erfassen Sie die Ablehnung: nach der Korrektur kann ein neues Ergebnis erfasst werden.', 'Enregistrez le rejet : un nouveau résultat pourra être saisi après la correction.'],
            'NUTRITION.BILL.serviceKind' => ['Tipo di prestazione', 'Service kind', 'Art der Leistung', 'Type de prestation'],
            'NUTRITION.BILL.services' => ['Prestazioni del Tariffario 590', 'Tariff 590 services', 'Leistungen nach Tarif 590', 'Prestations du tarif 590'],
            'NUTRITION.BILL.sistemaTsApplies' => ['Spesa sanitaria da trasmettere al Sistema TS (tipo {type})', 'Health expense to report to Sistema TS (type {type})', 'Gesundheitsausgabe, die an Sistema TS zu melden ist (Typ {type})', 'Dépense de santé à transmettre au Sistema TS (type {type})'],
            'NUTRITION.BILL.sistemaTsNone' => ['Nessuna trasmissione al Sistema TS', 'No Sistema TS transmission', 'Keine Übermittlung an Sistema TS', 'Aucune transmission au Sistema TS'],
            'NUTRITION.BILL.sistemaTsOpposed' => ['Il paziente si è opposto: spesa registrata senza invio al Sistema TS (tipo {type})', 'The patient opposed: expense recorded without sending it to Sistema TS (type {type})', 'Die Patientin oder der Patient hat widersprochen: Ausgabe ohne Meldung an Sistema TS erfasst (Typ {type})', 'Le patient s’est opposé : dépense enregistrée sans envoi au Sistema TS (type {type})'],
            'NUTRITION.BILL.stampDuty' => ['Imposta di bollo', 'Stamp duty', 'Stempelsteuer', 'Droit de timbre'],
            'NUTRITION.BILL.stampOnPractice' => ['a carico dello studio', 'borne by the practice', 'zu Lasten der Praxis', 'à la charge du cabinet'],
            'NUTRITION.BILL.tariffCode' => ['Codice tariffa', 'Tariff code', 'Tarifcode', 'Code tarifaire'],
            'NUTRITION.BILL.taxPointValue' => ['Valore del punto tariffario', 'Tax point value', 'Taxpunktwert', 'Valeur du point tarifaire'],
            'NUTRITION.BILL.taxPoints' => ['Punti tariffari', 'Tax points', 'Taxpunkte', 'Points tarifaires'],
            'NUTRITION.BILL.total' => ['Totale', 'Total', 'Total', 'Total'],
            'NUTRITION.BILL.units' => ['Unità da 5 minuti', 'Units of 5 minutes', 'Einheiten zu 5 Minuten', 'Unités de 5 minutes'],
            'NUTRITION.BILL.vat' => ['IVA {rate}%', 'VAT {rate}%', 'MWST {rate}%', 'TVA {rate} %'],
            'NUTRITION.BILL.vatExempt' => ['IVA esente art. 10 n. 18 DPR 633/72 (natura {nature})', 'VAT exempt art. 10 no. 18 DPR 633/72 (nature {nature})', 'MWST-befreit nach Art. 10 Nr. 18 DPR 633/72 (Natur {nature})', 'TVA exonérée art. 10 n° 18 DPR 633/72 (nature {nature})'],
            'NUTRITION.BILL.vatExemptCh' => ['Prestazione medica esente da IVA', 'Medical service exempt from VAT', 'Medizinische Leistung, von der MWST befreit', 'Prestation médicale exonérée de la TVA'],
            'NUTRITION.PROF.bolloCharged' => ['Marca da bollo di {amount} euro addebitata al paziente', 'Stamp duty of EUR {amount} charged to the patient', 'Stempelsteuer von {amount} Euro dem Patienten belastet', 'Droit de timbre de {amount} euros facturé au patient'],
            'NUTRITION.PROF.canton' => ['Cantone', 'Canton', 'Kanton', 'Canton'],
            'NUTRITION.PROF.cassaOverride' => ['Aliquota del contributo integrativo (se diversa da quella della categoria)', 'Integrative contribution rate (if different from the category rate)', 'Satz des Integrativbeitrags (falls abweichend von der Kategorie)', 'Taux de la cotisation intégrative (si différent de celui de la catégorie)'],
            'NUTRITION.PROF.fundHint' => ['Cassa della categoria: {fund}, contributo integrativo {rate}% sull’onorario.', 'Fund of the category: {fund}, integrative contribution {rate}% on the fee.', 'Kasse der Kategorie: {fund}, Integrativbeitrag {rate}% auf das Honorar.', 'Caisse de la catégorie : {fund}, cotisation intégrative de {rate} % sur les honoraires.'],
            'NUTRITION.PROF.glnInvalid' => ['Il GLN ha 13 cifre.', 'The GLN has 13 digits.', 'Die GLN hat 13 Ziffern.', 'Le GLN comporte 13 chiffres.'],
            'NUTRITION.PROF.jurisdiction' => ['Giurisdizione fiscale', 'Fiscal jurisdiction', 'Steuerliche Zuständigkeit', 'Juridiction fiscale'],
            'NUTRITION.PROF.sectionItaly' => ['Italia: cassa, IVA, bollo e Sistema TS', 'Italy: fund, VAT, stamp duty and Sistema TS', 'Italien: Kasse, MWST, Stempel und Sistema TS', 'Italie : caisse, TVA, timbre et Sistema TS'],
            'NUTRITION.PROF.sectionSwitzerland' => ['Svizzera: Tariffa 590', 'Switzerland: Tariff 590', 'Schweiz: Tarif 590', 'Suisse : Tarif 590'],
            'NUTRITION.PROF.sistemaTs' => ['Trasmetti le spese sanitarie al Sistema TS', 'Report the health expenses to Sistema TS', 'Gesundheitsausgaben an Sistema TS melden', 'Transmettre les dépenses de santé au Sistema TS'],
            'NUTRITION.PROF.subtitle' => ['Regime fiscale della fatturazione sanitaria dello studio (Italia o Svizzera).', 'Fiscal regime of the healthcare billing of the practice (Italy or Switzerland).', 'Steuerliches Regime der medizinischen Abrechnung der Praxis (Italien oder Schweiz).', 'Régime fiscal de la facturation médicale du cabinet (Italie ou Suisse).'],
            'NUTRITION.PROF.taxPointValue' => ['Valore del punto tariffario', 'Tax point value', 'Taxpunktwert', 'Valeur du point tarifaire'],
            'NUTRITION.PROF.wellnessVat' => ['Aliquota IVA delle prestazioni di benessere', 'VAT rate of wellness services', 'MWST-Satz für Wellness-Leistungen', 'Taux de TVA des prestations de bien-être'],
            'NUTRITION.PROF.zsrInvalid' => ['Il numero ZSR è una lettera seguita da 6 cifre.', 'The ZSR number is a letter followed by 6 digits.', 'Die ZSR-Nummer besteht aus einem Buchstaben und 6 Ziffern.', 'Le numéro ZSR est une lettre suivie de 6 chiffres.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function portal(): array
    {
        return [
            'NUTRITION.PORTAL.addFood' => ['Aggiungi un alimento mangiato', 'Add a food you ate', 'Gegessenes Lebensmittel hinzufügen', 'Ajouter un aliment consommé'],
            'NUTRITION.PORTAL.comment' => ['Commento per il tuo professionista', 'Comment for your practitioner', 'Kommentar für Ihre Fachperson', 'Commentaire pour votre praticien'],
            'NUTRITION.PORTAL.foodsEaten' => ['Cosa hai mangiato', 'What you ate', 'Was Sie gegessen haben', 'Ce que vous avez mangé'],
            'NUTRITION.PORTAL.logMeal' => ['Registra un pasto', 'Log a meal', 'Mahlzeit erfassen', 'Enregistrer un repas'],
            'NUTRITION.PORTAL.mood' => ['Umore o energia', 'Mood or energy', 'Stimmung oder Energie', 'Humeur ou énergie'],
            'NUTRITION.PORTAL.myDiary' => ['Il mio diario', 'My diary', 'Mein Tagebuch', 'Mon journal'],
            'NUTRITION.PORTAL.noMeals' => ['Nessun pasto previsto.', 'No meal planned.', 'Keine Mahlzeit geplant.', 'Aucun repas prévu.'],
            'NUTRITION.PORTAL.noPlan' => ['Il tuo professionista non ha ancora pubblicato un piano.', 'Your practitioner has not published a plan yet.', 'Ihre Fachperson hat noch keinen Plan veröffentlicht.', 'Votre praticien n’a pas encore publié de plan.'],
            'NUTRITION.PORTAL.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'NUTRITION.PORTAL.openRecord' => ['Apri la tua cartella', 'Open your record', 'Ihr Dossier öffnen', 'Ouvrir votre dossier'],
            'NUTRITION.PORTAL.orInstead' => ['In alternativa:', 'Or instead:', 'Alternativ:', 'Ou bien :'],
            'NUTRITION.PORTAL.photos' => ['Foto del pasto (massimo {max})', 'Meal photos (up to {max})', 'Fotos der Mahlzeit (höchstens {max})', 'Photos du repas (maximum {max})'],
            'NUTRITION.PORTAL.photosSelected' => ['{count, plural, =0 {Nessuna foto selezionata} one {# foto selezionata} other {# foto selezionate}}', '{count, plural, =0 {No photo selected} one {# photo selected} other {# photos selected}}', '{count, plural, =0 {Kein Foto ausgewählt} one {# Foto ausgewählt} other {# Fotos ausgewählt}}', '{count, plural, =0 {Aucune photo sélectionnée} one {# photo sélectionnée} other {# photos sélectionnées}}'],
            'NUTRITION.PORTAL.practitionerReply' => ['Risposta del professionista', 'Practitioner reply', 'Antwort der Fachperson', 'Réponse du praticien'],
            'NUTRITION.PORTAL.recordId' => ['Identificativo della cartella', 'Record identifier', 'Dossier-Kennung', 'Identifiant du dossier'],
            'NUTRITION.PORTAL.send' => ['Invia il pasto', 'Send the meal', 'Mahlzeit senden', 'Envoyer le repas'],
            'NUTRITION.PORTAL.subtitle' => ['Il tuo piano alimentare, la lista della spesa e il diario dei pasti.', 'Your meal plan, shopping list and meal diary.', 'Ihr Ernährungsplan, Ihre Einkaufsliste und Ihr Mahlzeitentagebuch.', 'Votre plan alimentaire, votre liste de courses et votre journal des repas.'],
            'NUTRITION.PORTAL.syncVersion' => ['Versione {version}', 'Version {version}', 'Version {version}', 'Version {version}'],
            'NUTRITION.PORTAL.water' => ['Acqua di oggi', 'Water today', 'Wasser heute', 'Eau aujourd’hui'],
            'NUTRITION.PORTAL.waterDrunk' => ['Acqua bevuta', 'Water drunk', 'Getrunkenes Wasser', 'Eau bue'],
            'NUTRITION.PORTAL.waterReminder' => ['Promemoria dell’acqua ogni {minutes} minuti.', 'Water reminder every {minutes} minutes.', 'Wassererinnerung alle {minutes} Minuten.', 'Rappel d’eau toutes les {minutes} minutes.'],
            'NUTRITION.PORTAL.waterToday' => ['{intake} ml bevuti oggi su un obiettivo di {target} ml.', '{intake} ml drunk today of a {target} ml target.', 'Heute {intake} ml getrunken bei einem Ziel von {target} ml.', '{intake} ml bus aujourd’hui sur un objectif de {target} ml.'],
            'NUTRITION.PORTAL.weekPlan' => ['Piano della settimana', 'Plan of the week', 'Plan der Woche', 'Plan de la semaine'],
        ];
    }
}
