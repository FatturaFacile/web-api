<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the grants and innovation module (Mod 385): API messages (GRANTS.MSG.*), domain errors (GRANTS.ERR.*), validation rules and field
 * names (GRANTS.VAL.* / GRANTS.FIELD.*), enumeration labels (GRANTS.V.*), regularisation documents and steps (GRANTS.REG.*), pillar reasons
 * (GRANTS.PILLAR.*), granting authorities, academic partners, Innosuisse role categories and F24 tax codes. Each entry is [it, en, de, fr]; the Italian
 * text serves it-CH and it-IT. Legal acronyms (CUP, GSE, ENEA, TEP, TFR, INPS, INAIL, OIC 16, F24, FatturaPA, SDI, TD20, Innosuisse, SEFRI, Innolink) stay
 * untranslated. Placeholders are written {name}.
 */
final class GrantsCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::messages(),
            self::errors(),
            self::validation(),
            self::enums(),
            self::regularization(),
            self::pillars(),
            self::references(),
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
    private static function messages(): array
    {
        return [
            'GRANTS.MSG.listed' => ['Elenco recuperato.', 'List retrieved successfully.', 'Liste erfolgreich abgerufen.', 'Liste récupérée avec succès.'],
            'GRANTS.MSG.accounting_posted' => ['Registrazioni contabili OIC 16 eseguite.', 'OIC 16 ledger entries posted.', 'OIC-16-Buchungen erfasst.', 'Écritures comptables OIC 16 passées.'],
            'GRANTS.MSG.loaded' => ['Dati recuperati.', 'Data retrieved successfully.', 'Daten erfolgreich abgerufen.', 'Données récupérées avec succès.'],
            'GRANTS.MSG.project_saved' => ['Il progetto agevolato è stato salvato.', 'The subsidised project was saved.', 'Das geförderte Projekt wurde gespeichert.', 'Le projet subventionné a été enregistré.'],
            'GRANTS.MSG.project_deleted' => ['Il progetto agevolato è stato eliminato.', 'The subsidised project was deleted.', 'Das geförderte Projekt wurde gelöscht.', 'Le projet subventionné a été supprimé.'],
            'GRANTS.MSG.milestone_saved' => ['La milestone Innolink è stata salvata.', 'The Innolink milestone was saved.', 'Der Innolink-Meilenstein wurde gespeichert.', 'Le jalon Innolink a été enregistré.'],
            'GRANTS.MSG.payment_saved' => ['Il pagamento al partner accademico è stato registrato.', 'The payment to the academic partner was recorded.', 'Die Zahlung an den akademischen Partner wurde erfasst.', 'Le paiement au partenaire académique a été enregistré.'],
            'GRANTS.MSG.order_linked' => ['L\'ordine d\'acquisto è collegato al progetto: riporterà CUP e clausola.', 'The purchase order is linked to the project: it will carry the CUP and the clause.', 'Die Bestellung ist mit dem Projekt verknüpft: sie trägt CUP und Klausel.', 'La commande d\'achat est liée au projet : elle portera le CUP et la clause.'],
            'GRANTS.MSG.simulated' => ['Simulazione calcolata.', 'The simulation was calculated.', 'Die Simulation wurde berechnet.', 'La simulation a été calculée.'],
            'GRANTS.MSG.dossier_saved' => ['Il dossier Transizione 5.0 è stato salvato.', 'The Transizione 5.0 dossier was saved.', 'Das Dossier Transizione 5.0 wurde gespeichert.', 'Le dossier Transizione 5.0 a été enregistré.'],
            'GRANTS.MSG.ex_ante_saved' => ['La comunicazione ex-ante GSE è stata registrata.', 'The GSE ex-ante communication was recorded.', 'Die GSE-Ex-ante-Mitteilung wurde erfasst.', 'La communication ex-ante GSE a été enregistrée.'],
            'GRANTS.MSG.interconnection_saved' => ['L\'interconnessione del bene è stata registrata.', 'The interconnection of the asset was recorded.', 'Die Anbindung des Anlagegutes wurde erfasst.', 'L\'interconnexion du bien a été enregistrée.'],
            'GRANTS.MSG.ex_post_saved' => ['La comunicazione ex-post GSE è stata registrata.', 'The GSE ex-post communication was recorded.', 'Die GSE-Ex-post-Mitteilung wurde erfasst.', 'La communication ex-post GSE a été enregistrée.'],
            'GRANTS.MSG.auditor_saved' => ['La certificazione del revisore è stata registrata.', 'The auditor certification was recorded.', 'Die Zertifizierung des Prüfers wurde erfasst.', 'La certification du réviseur a été enregistrée.'],
            'GRANTS.MSG.dossier_closed' => ['Il dossier è stato chiuso.', 'The dossier was closed.', 'Das Dossier wurde abgeschlossen.', 'Le dossier a été clôturé.'],
            'GRANTS.MSG.synchronised' => ['Risconto passivo OIC 16 e quote F24 sincronizzati.', 'OIC 16 deferred income and F24 quotas synchronised.', 'Passive Rechnungsabgrenzung OIC 16 und F24-Quoten synchronisiert.', 'Produits constatés d\'avance OIC 16 et quotes F24 synchronisés.'],
            'GRANTS.MSG.invoice_scanned' => ['La fattura è stata verificata.', 'The invoice was checked.', 'Die Rechnung wurde geprüft.', 'La facture a été vérifiée.'],
            'GRANTS.MSG.regularization_drafted' => ['Bozza e checklist di regolarizzazione generate.', 'Regularisation draft and checklist generated.', 'Entwurf und Checkliste der Regularisierung erstellt.', 'Brouillon et liste de contrôle de régularisation générés.'],
            'GRANTS.MSG.regularization_completed' => ['La regolarizzazione è stata completata.', 'The regularisation was completed.', 'Die Regularisierung wurde abgeschlossen.', 'La régularisation a été effectuée.'],
            'GRANTS.MSG.timesheet_saved' => ['Le ore sono state registrate.', 'The hours were recorded.', 'Die Stunden wurden erfasst.', 'Les heures ont été enregistrées.'],
            'GRANTS.MSG.timesheet_deleted' => ['Il foglio ore è stato eliminato.', 'The timesheet was deleted.', 'Der Stundenzettel wurde gelöscht.', 'La feuille d\'heures a été supprimée.'],
            'GRANTS.MSG.timesheet_submitted' => ['Il foglio ore è stato inviato alle firme.', 'The timesheet was submitted for signature.', 'Der Stundenzettel wurde zur Unterschrift eingereicht.', 'La feuille d\'heures a été soumise à signature.'],
            'GRANTS.MSG.timesheet_signed' => ['La firma è stata registrata.', 'The signature was recorded.', 'Die Unterschrift wurde erfasst.', 'La signature a été enregistrée.'],
            'GRANTS.MSG.timesheet_certified' => ['Il foglio ore è stato certificato.', 'The timesheet was certified.', 'Der Stundenzettel wurde zertifiziert.', 'La feuille d\'heures a été certifiée.'],
            'GRANTS.MSG.quota_utilized' => ['La compensazione F24 è stata registrata.', 'The F24 compensation was recorded.', 'Die F24-Verrechnung wurde erfasst.', 'La compensation F24 a été enregistrée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'GRANTS.ERR.project_not_found' => ['Progetto non trovato.', 'Project not found.', 'Projekt nicht gefunden.', 'Projet introuvable.'],
            'GRANTS.ERR.project_closed' => ['Il progetto è chiuso e non può essere eliminato.', 'The project is closed and cannot be deleted.', 'Das Projekt ist abgeschlossen und kann nicht gelöscht werden.', 'Le projet est clôturé et ne peut pas être supprimé.'],
            'GRANTS.ERR.project_code_taken' => ['Il codice progetto {code} esiste già.', 'The project code {code} already exists.', 'Der Projektcode {code} existiert bereits.', 'Le code projet {code} existe déjà.'],
            'GRANTS.ERR.cup_required' => ['Il CUP è obbligatorio per i progetti di tipo {type}.', 'The CUP is mandatory for projects of type {type}.', 'Der CUP ist für Projekte des Typs {type} obligatorisch.', 'Le CUP est obligatoire pour les projets de type {type}.'],
            'GRANTS.ERR.milestone_not_found' => ['Milestone non trovata.', 'Milestone not found.', 'Meilenstein nicht gefunden.', 'Jalon introuvable.'],
            'GRANTS.ERR.milestone_code_taken' => ['Il codice milestone {code} esiste già.', 'The milestone code {code} already exists.', 'Der Meilensteincode {code} existiert bereits.', 'Le code de jalon {code} existe déjà.'],
            'GRANTS.ERR.partner_payments_swiss_only' => ['I pagamenti ai partner accademici riguardano solo i progetti svizzeri.', 'Academic partner payments apply only to Swiss projects.', 'Zahlungen an akademische Partner betreffen nur Schweizer Projekte.', 'Les paiements aux partenaires académiques concernent uniquement les projets suisses.'],
            'GRANTS.ERR.order_linked_elsewhere' => ['L\'ordine è già collegato a un altro progetto agevolato.', 'The order is already linked to another subsidised project.', 'Die Bestellung ist bereits mit einem anderen geförderten Projekt verknüpft.', 'La commande est déjà liée à un autre projet subventionné.'],
            'GRANTS.ERR.dossier_not_found' => ['Dossier non trovato.', 'Dossier not found.', 'Dossier nicht gefunden.', 'Dossier introuvable.'],
            'GRANTS.ERR.dossier_closed' => ['Il dossier è chiuso.', 'The dossier is closed.', 'Das Dossier ist abgeschlossen.', 'Le dossier est clôturé.'],
            'GRANTS.ERR.dossier_project_type' => ['Il dossier Transizione 5.0 richiede un progetto Transition50_IT (progetto: {type}).', 'A Transizione 5.0 dossier requires a Transition50_IT project (project: {type}).', 'Ein Dossier Transizione 5.0 erfordert ein Projekt Transition50_IT (Projekt: {type}).', 'Un dossier Transizione 5.0 requiert un projet Transition50_IT (projet : {type}).'],
            'GRANTS.ERR.energy_threshold_not_met' => ['Le soglie minime di riduzione energetica (3% struttura o 5% processo) non sono raggiunte.', 'The minimum energy reduction thresholds (3% facility or 5% process) are not met.', 'Die Mindestschwellen der Energieeinsparung (3% Struktur oder 5% Prozess) sind nicht erreicht.', 'Les seuils minimaux de réduction énergétique (3% structure ou 5% processus) ne sont pas atteints.'],
            'GRANTS.ERR.ex_ante_required' => ['La comunicazione ex-ante GSE deve essere accettata prima.', 'The GSE ex-ante communication must be accepted first.', 'Die GSE-Ex-ante-Mitteilung muss zuerst akzeptiert sein.', 'La communication ex-ante GSE doit d\'abord être acceptée.'],
            'GRANTS.ERR.asset_required' => ['Collega prima il bene strumentale (registro cespiti).', 'Link the fixed asset first (asset register).', 'Verknüpfen Sie zuerst das Anlagegut (Anlagenbuchhaltung).', 'Liez d\'abord l\'immobilisation (registre des immobilisations).'],
            'GRANTS.ERR.asset_not_found' => ['Cespite non trovato.', 'Fixed asset not found.', 'Anlagegut nicht gefunden.', 'Immobilisation introuvable.'],
            'GRANTS.ERR.ex_post_requires_interconnection' => ['L\'interconnessione del bene deve essere verificata prima.', 'The interconnection of the asset must be verified first.', 'Die Anbindung des Anlagegutes muss zuerst verifiziert sein.', 'L\'interconnexion du bien doit d\'abord être vérifiée.'],
            'GRANTS.ERR.close_blocked_invoice_anomalies' => ['Chiusura bloccata: {count} fatture senza CUP o clausola da regolarizzare.', 'Closure blocked: {count} invoices without CUP or clause still to regularise.', 'Abschluss blockiert: {count} Rechnungen ohne CUP oder Klausel sind noch zu regularisieren.', 'Clôture bloquée : {count} factures sans CUP ni clause restent à régulariser.'],
            'GRANTS.ERR.no_credit_to_sync' => ['Il dossier non ha un credito calcolato da sincronizzare.', 'The dossier has no calculated credit to synchronise.', 'Das Dossier hat keinen berechneten Kredit zum Synchronisieren.', 'Le dossier n\'a pas de crédit calculé à synchroniser.'],
            'GRANTS.ERR.depreciation_plan_missing' => ['Il cespite non ha un piano di ammortamento né una aliquota.', 'The asset has no depreciation plan and no rate.', 'Das Anlagegut hat weder einen Abschreibungsplan noch einen Satz.', 'L\'immobilisation n\'a ni plan d\'amortissement ni taux.'],
            'GRANTS.ERR.deferred_posted_changed' => ['Il risconto dell\'anno {year} è già contabilizzato e non può cambiare.', 'The deferred income of year {year} is already posted and cannot change.', 'Die Rechnungsabgrenzung des Jahres {year} ist bereits gebucht und kann sich nicht ändern.', 'Le produit constaté d\'avance de l\'année {year} est déjà comptabilisé et ne peut pas changer.'],
            'GRANTS.ERR.installments_invalid' => ['Il numero di quote deve essere almeno 1.', 'The number of quotas must be at least 1.', 'Die Anzahl der Quoten muss mindestens 1 betragen.', 'Le nombre de quotes doit être d\'au moins 1.'],
            'GRANTS.ERR.f24_not_applicable' => ['Questo tipo di progetto non genera credito F24.', 'This project type generates no F24 credit.', 'Dieser Projekttyp erzeugt keinen F24-Kredit.', 'Ce type de projet ne génère pas de crédit F24.'],
            'GRANTS.ERR.quota_not_found' => ['Quota F24 non trovata.', 'F24 quota not found.', 'F24-Quote nicht gefunden.', 'Quote F24 introuvable.'],
            'GRANTS.ERR.quota_below_utilized' => ['La quota {number} è già stata compensata oltre il nuovo importo.', 'Quota {number} was already compensated beyond the new amount.', 'Die Quote {number} wurde bereits über den neuen Betrag hinaus verrechnet.', 'La quote {number} a déjà été compensée au-delà du nouveau montant.'],
            'GRANTS.ERR.f24_locked' => ['Quota F24 bloccata: servono interconnessione verificata, ex-post GSE e certificazione del revisore.', 'F24 quota locked: verified interconnection, GSE ex-post and auditor certification are required.', 'F24-Quote gesperrt: verifizierte Anbindung, GSE-Ex-post und Zertifizierung des Prüfers sind erforderlich.', 'Quote F24 verrouillée : interconnexion vérifiée, ex-post GSE et certification du réviseur sont requis.'],
            'GRANTS.ERR.f24_quota_not_due' => ['La quota è utilizzabile dal {year}.', 'The quota can be used from {year}.', 'Die Quote kann ab {year} verwendet werden.', 'La quote est utilisable à partir de {year}.'],
            'GRANTS.ERR.f24_exceeds_balance' => ['Importo non valido o superiore al saldo disponibile ({available}).', 'Invalid amount or above the available balance ({available}).', 'Ungültiger Betrag oder über dem verfügbaren Saldo ({available}).', 'Montant invalide ou supérieur au solde disponible ({available}).'],
            'GRANTS.ERR.invoice_xml_invalid' => ['L\'XML della fattura non è valido.', 'The invoice XML is not valid.', 'Das Rechnungs-XML ist ungültig.', 'Le XML de la facture n\'est pas valide.'],
            'GRANTS.ERR.check_not_found' => ['Verifica fattura non trovata.', 'Invoice check not found.', 'Rechnungsprüfung nicht gefunden.', 'Contrôle de facture introuvable.'],
            'GRANTS.ERR.regularization_document_invalid' => ['Tipo di documento di regolarizzazione non valido.', 'Invalid regularisation document type.', 'Ungültiger Dokumenttyp der Regularisierung.', 'Type de document de régularisation invalide.'],
            'GRANTS.ERR.regularization_not_needed' => ['La fattura non richiede regolarizzazione.', 'The invoice needs no regularisation.', 'Die Rechnung erfordert keine Regularisierung.', 'La facture ne nécessite pas de régularisation.'],
            'GRANTS.ERR.regularization_draft_required' => ['Genera prima la bozza di regolarizzazione.', 'Generate the regularisation draft first.', 'Erstellen Sie zuerst den Entwurf der Regularisierung.', 'Générez d\'abord le brouillon de régularisation.'],
            'GRANTS.ERR.timesheet_not_found' => ['Foglio ore non trovato.', 'Timesheet not found.', 'Stundenzettel nicht gefunden.', 'Feuille d\'heures introuvable.'],
            'GRANTS.ERR.timesheet_locked' => ['Il foglio ore è firmato e non può essere modificato.', 'The timesheet is signed and cannot be changed.', 'Der Stundenzettel ist unterschrieben und kann nicht geändert werden.', 'La feuille d\'heures est signée et ne peut pas être modifiée.'],
            'GRANTS.ERR.timesheet_not_draft' => ['Solo un foglio ore in bozza può essere inviato.', 'Only a draft timesheet can be submitted.', 'Nur ein Stundenzettel im Entwurf kann eingereicht werden.', 'Seule une feuille d\'heures en brouillon peut être soumise.'],
            'GRANTS.ERR.timesheet_not_submitted' => ['Il foglio ore deve essere inviato prima di firmare.', 'The timesheet must be submitted before signing.', 'Der Stundenzettel muss vor der Unterschrift eingereicht werden.', 'La feuille d\'heures doit être soumise avant la signature.'],
            'GRANTS.ERR.timesheet_not_signed' => ['Servono entrambe le firme prima della certificazione.', 'Both signatures are required before certification.', 'Beide Unterschriften sind vor der Zertifizierung erforderlich.', 'Les deux signatures sont requises avant la certification.'],
            'GRANTS.ERR.signature_role_invalid' => ['Ruolo di firma non valido.', 'Invalid signature role.', 'Ungültige Unterschriftsrolle.', 'Rôle de signature invalide.'],
            'GRANTS.ERR.researcher_signature_required' => ['Il ricercatore deve firmare per primo.', 'The researcher must sign first.', 'Die Forscherin oder der Forscher muss zuerst unterschreiben.', 'Le chercheur doit signer en premier.'],
            'GRANTS.ERR.signer_not_employee' => ['Solo il dipendente collegato al foglio ore può firmare come ricercatore.', 'Only the user linked to the employee of the timesheet can sign as researcher.', 'Nur die mit dem Mitarbeitenden des Stundenzettels verknüpfte Person kann als Forschende unterschreiben.', "Seul l'utilisateur lié au collaborateur de la feuille d'heures peut signer comme chercheur."],
            'GRANTS.ERR.signer_not_project_manager' => ['Solo il responsabile di progetto indicato può firmare come responsabile.', 'Only the project manager named on the project can sign as manager.', 'Nur die im Projekt benannte Projektleitung kann als Leitung unterschreiben.', 'Seul le responsable de projet désigné sur le projet peut signer comme responsable.'],
            'GRANTS.ERR.four_eyes_violation' => ['La firma del responsabile deve essere di una persona diversa dal dipendente e dal ricercatore firmatario.', 'The manager signature must come from someone other than the employee and the researcher who signed.', 'Die Unterschrift der Leitung muss von einer anderen Person als der Mitarbeitenden und der unterzeichnenden Forschenden stammen.', "La signature du responsable doit provenir d'une personne autre que le collaborateur et le chercheur signataire."],
            'GRANTS.ERR.export_not_innosuisse' => ['L\'esportazione Innosuisse è disponibile solo per i progetti Innosuisse.', 'The Innosuisse export is only available for Innosuisse projects.', 'Der Innosuisse-Export ist nur für Innosuisse-Projekte verfügbar.', 'L\'export Innosuisse n\'est disponible que pour les projets Innosuisse.'],
            'GRANTS.ERR.not_synchronised' => ['Sincronizza prima il risconto OIC 16 del dossier.', 'Synchronise the OIC 16 deferred income of the dossier first.', 'Synchronisieren Sie zuerst die OIC-16-Abgrenzung des Dossiers.', 'Synchronisez d\'abord le produit différé OIC 16 du dossier.'],
            'GRANTS.ERR.already_signed' => ['Questa firma è già stata apposta.', 'This signature was already given.', 'Diese Unterschrift wurde bereits geleistet.', 'Cette signature a déjà été apposée.'],
            'GRANTS.ERR.signature_integrity_failed' => ['L\'impronta di integrità non corrisponde: il foglio ore è stato alterato dopo la firma.', 'The integrity hash does not match: the timesheet changed after signing.', 'Der Integritäts-Hash stimmt nicht überein: Der Stundenzettel wurde nach der Unterschrift verändert.', 'L\'empreinte d\'intégrité ne correspond pas : la feuille d\'heures a été modifiée après la signature.'],
            'GRANTS.ERR.contribution_type_mismatch' => ['Il tipo di contributo {type} non corrisponde al tipo di progetto.', 'The contribution type {type} does not match the project type.', 'Der Beitragstyp {type} passt nicht zum Projekttyp.', 'Le type de contribution {type} ne correspond pas au type de projet.'],
            'GRANTS.ERR.role_category_required' => ['Indica una categoria di ruolo con un tetto Innosuisse.', 'Provide a role category that has an Innosuisse cap.', 'Geben Sie eine Rollenkategorie mit Innosuisse-Obergrenze an.', 'Indiquez une catégorie de rôle avec un plafond Innosuisse.'],
            'GRANTS.ERR.payroll_cost_missing' => ['Nessun cedolino del mese: indica retribuzione lorda e contributi a carico del datore.', 'No payslip for the month: provide the gross salary and the employer contributions.', 'Keine Lohnabrechnung im Monat: Bruttolohn und Arbeitgeberbeiträge angeben.', 'Aucune fiche de paie du mois : indiquez le salaire brut et les cotisations patronales.'],
            'GRANTS.ERR.worked_hours_missing' => ['Ore lavorate del mese non disponibili (presenze / LUL).', 'Worked hours of the month are not available (attendance / LUL).', 'Die Arbeitsstunden des Monats sind nicht verfügbar (Anwesenheit / LUL).', 'Les heures travaillées du mois ne sont pas disponibles (présences / LUL).'],
            'GRANTS.ERR.double_dipping_exceeded' => ['Doppio finanziamento: {logged} h già imputate + {requested} h superano le {worked} h lavorate (residue {remaining} h).', 'Double funding: {logged} h already booked + {requested} h exceed the {worked} h worked ({remaining} h left).', 'Doppelfinanzierung: {logged} h bereits gebucht + {requested} h übersteigen die {worked} geleisteten Stunden ({remaining} h übrig).', 'Double financement : {logged} h déjà imputées + {requested} h dépassent les {worked} h travaillées ({remaining} h restantes).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function validation(): array
    {
        return [
            'GRANTS.VAL.required' => ['Il campo :attribute è obbligatorio.', 'The :attribute field is required.', 'Das Feld :attribute ist erforderlich.', 'Le champ :attribute est obligatoire.'],
            'GRANTS.VAL.string' => ['Il campo :attribute deve essere un testo.', 'The :attribute field must be text.', 'Das Feld :attribute muss ein Text sein.', 'Le champ :attribute doit être un texte.'],
            'GRANTS.VAL.max' => ['Il campo :attribute non può superare :max.', 'The :attribute field may not exceed :max.', 'Das Feld :attribute darf :max nicht überschreiten.', 'Le champ :attribute ne peut pas dépasser :max.'],
            'GRANTS.VAL.min' => ['Il campo :attribute deve essere almeno :min.', 'The :attribute field must be at least :min.', 'Das Feld :attribute muss mindestens :min betragen.', 'Le champ :attribute doit être d\'au moins :min.'],
            'GRANTS.VAL.between' => ['Il campo :attribute deve essere tra :min e :max.', 'The :attribute field must be between :min and :max.', 'Das Feld :attribute muss zwischen :min und :max liegen.', 'Le champ :attribute doit être compris entre :min et :max.'],
            'GRANTS.VAL.numeric' => ['Il campo :attribute deve essere un numero.', 'The :attribute field must be a number.', 'Das Feld :attribute muss eine Zahl sein.', 'Le champ :attribute doit être un nombre.'],
            'GRANTS.VAL.integer' => ['Il campo :attribute deve essere un numero intero.', 'The :attribute field must be a whole number.', 'Das Feld :attribute muss eine ganze Zahl sein.', 'Le champ :attribute doit être un nombre entier.'],
            'GRANTS.VAL.date' => ['Il campo :attribute deve essere una data valida.', 'The :attribute field must be a valid date.', 'Das Feld :attribute muss ein gültiges Datum sein.', 'Le champ :attribute doit être une date valide.'],
            'GRANTS.VAL.after_or_equal' => ['Il campo :attribute deve essere una data uguale o successiva a :date.', 'The :attribute field must be a date on or after :date.', 'Das Feld :attribute muss ein Datum am oder nach :date sein.', 'Le champ :attribute doit être une date égale ou postérieure à :date.'],
            'GRANTS.VAL.uuid' => ['Il campo :attribute deve essere un identificativo valido.', 'The :attribute field must be a valid identifier.', 'Das Feld :attribute muss eine gültige Kennung sein.', 'Le champ :attribute doit être un identifiant valide.'],
            'GRANTS.VAL.boolean' => ['Il campo :attribute deve essere sì o no.', 'The :attribute field must be yes or no.', 'Das Feld :attribute muss Ja oder Nein sein.', 'Le champ :attribute doit être oui ou non.'],
            'GRANTS.VAL.in' => ['Il valore di :attribute non è ammesso.', 'The selected :attribute is not allowed.', 'Der Wert von :attribute ist nicht zulässig.', 'La valeur de :attribute n\'est pas autorisée.'],
            'GRANTS.VAL.enum' => ['Il valore di :attribute non è ammesso.', 'The selected :attribute is not allowed.', 'Der Wert von :attribute ist nicht zulässig.', 'La valeur de :attribute n\'est pas autorisée.'],
            'GRANTS.VAL.regex' => ['Il formato di :attribute non è valido.', 'The :attribute format is invalid.', 'Das Format von :attribute ist ungültig.', 'Le format de :attribute est invalide.'],
            'GRANTS.FIELD.company_id' => ['società', 'company', 'Gesellschaft', 'société'],
            'GRANTS.FIELD.code' => ['codice', 'code', 'Code', 'code'],
            'GRANTS.FIELD.title' => ['titolo', 'title', 'Titel', 'titre'],
            'GRANTS.FIELD.project_type' => ['tipo di progetto', 'project type', 'Projekttyp', 'type de projet'],
            'GRANTS.FIELD.cup_code' => ['CUP', 'CUP', 'CUP', 'CUP'],
            'GRANTS.FIELD.granting_authority' => ['ente erogatore', 'granting authority', 'Fördergeber', 'autorité d\'octroi'],
            'GRANTS.FIELD.external_portal_ref' => ['riferimento portale', 'portal reference', 'Portalreferenz', 'référence du portail'],
            'GRANTS.FIELD.statutory_clause_template' => ['dicitura normativa', 'statutory clause', 'gesetzliche Klausel', 'clause légale'],
            'GRANTS.FIELD.start_date' => ['data di inizio', 'start date', 'Startdatum', 'date de début'],
            'GRANTS.FIELD.end_date' => ['data di fine', 'end date', 'Enddatum', 'date de fin'],
            'GRANTS.FIELD.currency' => ['valuta', 'currency', 'Währung', 'devise'],
            'GRANTS.FIELD.total_approved_budget' => ['budget approvato', 'approved budget', 'genehmigtes Budget', 'budget approuvé'],
            'GRANTS.FIELD.approved_grant_amount' => ['contributo approvato', 'approved grant', 'bewilligter Beitrag', 'subvention approuvée'],
            'GRANTS.FIELD.cash_contribution_budget' => ['budget contributo cash', 'cash contribution budget', 'Budget Cash-Beitrag', 'budget contribution cash'],
            'GRANTS.FIELD.in_kind_contribution_budget' => ['budget contributo in natura', 'in-kind contribution budget', 'Budget Eigenleistung', 'budget contribution en nature'],
            'GRANTS.FIELD.double_dipping_strict_lock' => ['blocco doppio finanziamento', 'double funding lock', 'Sperre Doppelfinanzierung', 'verrou double financement'],
            'GRANTS.FIELD.status' => ['stato', 'status', 'Status', 'statut'],
            'GRANTS.FIELD.fixed_asset_id' => ['cespite', 'fixed asset', 'Anlagegut', 'immobilisation'],
            'GRANTS.FIELD.iot_device_id' => ['dispositivo IoT', 'IoT device', 'IoT-Gerät', 'appareil IoT'],
            'GRANTS.FIELD.investment_amount' => ['importo dell\'investimento', 'investment amount', 'Investitionsbetrag', 'montant de l\'investissement'],
            'GRANTS.FIELD.pv_investment_amount' => ['costo moduli fotovoltaici', 'photovoltaic modules cost', 'Kosten der Photovoltaikmodule', 'coût des modules photovoltaïques'],
            'GRANTS.FIELD.energy_reduction_facility_pct' => ['riduzione consumi struttura (%)', 'facility energy reduction (%)', 'Energieeinsparung Struktur (%)', 'réduction d\'énergie structure (%)'],
            'GRANTS.FIELD.energy_reduction_process_pct' => ['riduzione consumi processo (%)', 'process energy reduction (%)', 'Energieeinsparung Prozess (%)', 'réduction d\'énergie processus (%)'],
            'GRANTS.FIELD.energy_savings_tep' => ['risparmio energetico (TEP)', 'energy savings (TEP)', 'Energieeinsparung (TEP)', 'économie d\'énergie (TEP)'],
            'GRANTS.FIELD.pv_module_enea_registry_tier' => ['fascia registro ENEA moduli FV', 'ENEA registry tier of PV modules', 'ENEA-Registerstufe der PV-Module', 'niveau du registre ENEA des modules PV'],
            'GRANTS.FIELD.protocol' => ['protocollo', 'protocol', 'Protokoll', 'protocole'],
            'GRANTS.FIELD.date' => ['data', 'date', 'Datum', 'date'],
            'GRANTS.FIELD.verified' => ['verificato', 'verified', 'verifiziert', 'vérifié'],
            'GRANTS.FIELD.reference' => ['riferimento', 'reference', 'Referenz', 'référence'],
            'GRANTS.FIELD.certified' => ['certificato', 'certified', 'zertifiziert', 'certifié'],
            'GRANTS.FIELD.project_id' => ['progetto', 'project', 'Projekt', 'projet'],
            'GRANTS.FIELD.xml' => ['XML della fattura', 'invoice XML', 'Rechnungs-XML', 'XML de la facture'],
            'GRANTS.FIELD.dossier_id' => ['dossier', 'dossier', 'Dossier', 'dossier'],
            'GRANTS.FIELD.purchase_order_id' => ['ordine d\'acquisto', 'purchase order', 'Bestellung', 'commande d\'achat'],
            'GRANTS.FIELD.inbound_invoice_id' => ['fattura passiva', 'inbound invoice', 'Eingangsrechnung', 'facture fournisseur'],
            'GRANTS.FIELD.document_type' => ['tipo di documento', 'document type', 'Dokumenttyp', 'type de document'],
            'GRANTS.FIELD.notes' => ['note', 'notes', 'Notizen', 'notes'],
            'GRANTS.FIELD.employee_id' => ['dipendente', 'employee', 'Mitarbeitende', 'employé'],
            'GRANTS.FIELD.period_year' => ['anno', 'year', 'Jahr', 'année'],
            'GRANTS.FIELD.period_month' => ['mese', 'month', 'Monat', 'mois'],
            'GRANTS.FIELD.year' => ['anno', 'year', 'Jahr', 'année'],
            'GRANTS.FIELD.month' => ['mese', 'month', 'Monat', 'mois'],
            'GRANTS.FIELD.contribution_type' => ['tipo di contributo', 'contribution type', 'Beitragstyp', 'type de contribution'],
            'GRANTS.FIELD.role_category' => ['categoria di ruolo', 'role category', 'Rollenkategorie', 'catégorie de rôle'],
            'GRANTS.FIELD.hours_logged' => ['ore imputate', 'hours logged', 'gebuchte Stunden', 'heures imputées'],
            'GRANTS.FIELD.worked_hours' => ['ore lavorate', 'worked hours', 'Arbeitsstunden', 'heures travaillées'],
            'GRANTS.FIELD.gross_salary' => ['retribuzione lorda', 'gross salary', 'Bruttolohn', 'salaire brut'],
            'GRANTS.FIELD.social_contributions' => ['contributi a carico del datore', 'employer contributions', 'Arbeitgeberbeiträge', 'cotisations patronales'],
            'GRANTS.FIELD.tfr_accrual' => ['rateo TFR', 'TFR accrual', 'TFR-Rückstellung', 'provision TFR'],
            'GRANTS.FIELD.extra_month_accruals' => ['ratei 13a / 14a', '13th / 14th accruals', 'Abgrenzung 13./14. Monatslohn', 'provisions 13e / 14e mois'],
            'GRANTS.FIELD.extra_months' => ['mensilità aggiuntive', 'extra months', 'zusätzliche Monatslöhne', 'mensualités supplémentaires'],
            'GRANTS.FIELD.role' => ['ruolo di firma', 'signature role', 'Unterschriftsrolle', 'rôle de signature'],
            'GRANTS.FIELD.first_quota_year' => ['primo anno di utilizzo', 'first usage year', 'erstes Nutzungsjahr', 'première année d\'utilisation'],
            'GRANTS.FIELD.amount' => ['importo', 'amount', 'Betrag', 'montant'],
            'GRANTS.FIELD.due_date' => ['scadenza', 'due date', 'Fälligkeit', 'échéance'],
            'GRANTS.FIELD.cash_budget' => ['budget cash', 'cash budget', 'Cash-Budget', 'budget cash'],
            'GRANTS.FIELD.in_kind_budget' => ['budget in natura', 'in-kind budget', 'Budget Eigenleistung', 'budget en nature'],
            'GRANTS.FIELD.milestone_id' => ['milestone', 'milestone', 'Meilenstein', 'jalon'],
            'GRANTS.FIELD.partner_code' => ['partner accademico', 'academic partner', 'akademischer Partner', 'partenaire académique'],
            'GRANTS.FIELD.invoice_ref' => ['riferimento fattura', 'invoice reference', 'Rechnungsreferenz', 'référence de la facture'],
            'GRANTS.FIELD.paid_at' => ['data di pagamento', 'payment date', 'Zahlungsdatum', 'date de paiement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        return [
            'GRANTS.V.PROJECT_TYPE.Transition50_IT' => ['Transizione 5.0 (IT)', 'Transizione 5.0 (IT)', 'Transizione 5.0 (IT)', 'Transizione 5.0 (IT)'],
            'GRANTS.V.PROJECT_TYPE.Industria40_IT' => ['Industria 4.0 (IT)', 'Industry 4.0 (IT)', 'Industrie 4.0 (IT)', 'Industrie 4.0 (IT)'],
            'GRANTS.V.PROJECT_TYPE.RdTaxCredit_IT' => ['Credito d\'imposta R&S (IT)', 'R&D tax credit (IT)', 'Steuergutschrift F&E (IT)', 'Crédit d\'impôt R&D (IT)'],
            'GRANTS.V.PROJECT_TYPE.Innosuisse_CH' => ['Progetto Innosuisse (CH)', 'Innosuisse project (CH)', 'Innosuisse-Projekt (CH)', 'Projet Innosuisse (CH)'],
            'GRANTS.V.PROJECT_TYPE.SefriHorizon_CH' => ['SEFRI / Horizon (CH)', 'SEFRI / Horizon (CH)', 'SBFI / Horizon (CH)', 'SEFRI / Horizon (CH)'],
            'GRANTS.V.PROJECT_TYPE.RegionalGrant_CUP' => ['Contributo regionale con CUP', 'Regional grant with CUP', 'Regionale Förderung mit CUP', 'Subvention régionale avec CUP'],
            'GRANTS.V.PROJECT_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'GRANTS.V.PROJECT_STATUS.approved' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'GRANTS.V.PROJECT_STATUS.active' => ['In corso', 'Active', 'Laufend', 'En cours'],
            'GRANTS.V.PROJECT_STATUS.completed' => ['Concluso', 'Completed', 'Abgeschlossen', 'Terminé'],
            'GRANTS.V.PROJECT_STATUS.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            'GRANTS.V.CONTRIBUTION_TYPE.RD_IT' => ['Personale R&S (IT)', 'R&D personnel (IT)', 'F&E-Personal (IT)', 'Personnel R&D (IT)'],
            'GRANTS.V.CONTRIBUTION_TYPE.Innosuisse_InKind_CH' => ['Innosuisse in natura (CH)', 'Innosuisse in-kind (CH)', 'Innosuisse Eigenleistung (CH)', 'Innosuisse en nature (CH)'],
            'GRANTS.V.CONTRIBUTION_TYPE.SefriHorizon_CH' => ['SEFRI / Horizon (CH)', 'SEFRI / Horizon (CH)', 'SBFI / Horizon (CH)', 'SEFRI / Horizon (CH)'],
            'GRANTS.V.TIMESHEET_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'GRANTS.V.TIMESHEET_STATUS.submitted' => ['Inviato', 'Submitted', 'Eingereicht', 'Soumis'],
            'GRANTS.V.TIMESHEET_STATUS.signed' => ['Firmato', 'Signed', 'Unterschrieben', 'Signé'],
            'GRANTS.V.TIMESHEET_STATUS.certified' => ['Certificato', 'Certified', 'Zertifiziert', 'Certifié'],
            'GRANTS.V.COMPLIANCE_STATUS.compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'GRANTS.V.COMPLIANCE_STATUS.missing_cup' => ['CUP mancante', 'Missing CUP', 'CUP fehlt', 'CUP manquant'],
            'GRANTS.V.COMPLIANCE_STATUS.missing_clause' => ['Dicitura mancante', 'Missing clause', 'Klausel fehlt', 'Clause manquante'],
            'GRANTS.V.COMPLIANCE_STATUS.missing_both' => ['CUP e dicitura mancanti', 'Missing CUP and clause', 'CUP und Klausel fehlen', 'CUP et clause manquants'],
            'GRANTS.V.COMPLIANCE_STATUS.regularized' => ['Regolarizzata', 'Regularised', 'Regularisiert', 'Régularisée'],
            'GRANTS.V.QUOTA_STATUS.locked' => ['Bloccata', 'Locked', 'Gesperrt', 'Verrouillée'],
            'GRANTS.V.QUOTA_STATUS.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'GRANTS.V.QUOTA_STATUS.partially_used' => ['Parzialmente usata', 'Partially used', 'Teilweise verwendet', 'Partiellement utilisée'],
            'GRANTS.V.QUOTA_STATUS.exhausted' => ['Esaurita', 'Exhausted', 'Aufgebraucht', 'Épuisée'],
            'GRANTS.V.ENERGY_TIER.none' => ['Sotto soglia', 'Below threshold', 'Unter der Schwelle', 'Sous le seuil'],
            'GRANTS.V.ENERGY_TIER.tier_1' => ['Classe I (3-6% struttura / 5-10% processo)', 'Class I (3-6% facility / 5-10% process)', 'Klasse I (3-6% Struktur / 5-10% Prozess)', 'Classe I (3-6% structure / 5-10% processus)'],
            'GRANTS.V.ENERGY_TIER.tier_2' => ['Classe II (6-10% struttura / 10-15% processo)', 'Class II (6-10% facility / 10-15% process)', 'Klasse II (6-10% Struktur / 10-15% Prozess)', 'Classe II (6-10% structure / 10-15% processus)'],
            'GRANTS.V.ENERGY_TIER.tier_3' => ['Classe III (oltre 10% struttura / 15% processo)', 'Class III (above 10% facility / 15% process)', 'Klasse III (über 10% Struktur / 15% Prozess)', 'Classe III (plus de 10% structure / 15% processus)'],
            'GRANTS.V.PV_TIER.none' => ['Nessuna maggiorazione', 'No enhancement', 'Keine Erhöhung', 'Aucune majoration'],
            'GRANTS.V.PV_TIER.tier_130' => ['Registro ENEA: 130%', 'ENEA registry: 130%', 'ENEA-Register: 130%', 'Registre ENEA : 130%'],
            'GRANTS.V.PV_TIER.tier_140' => ['Registro ENEA: 140%', 'ENEA registry: 140%', 'ENEA-Register: 140%', 'Registre ENEA : 140%'],
            'GRANTS.V.PV_TIER.tier_150' => ['Registro ENEA: 150%', 'ENEA registry: 150%', 'ENEA-Register: 150%', 'Registre ENEA : 150%'],
            'GRANTS.V.GSE_STATUS.not_submitted' => ['Non inviata', 'Not submitted', 'Nicht eingereicht', 'Non soumise'],
            'GRANTS.V.GSE_STATUS.submitted' => ['Inviata', 'Submitted', 'Eingereicht', 'Soumise'],
            'GRANTS.V.GSE_STATUS.accepted' => ['Accettata', 'Accepted', 'Akzeptiert', 'Acceptée'],
            'GRANTS.V.GSE_STATUS.rejected' => ['Respinta', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'GRANTS.V.DOSSIER_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'GRANTS.V.DOSSIER_STATUS.ex_ante' => ['Ex-ante accettata', 'Ex-ante accepted', 'Ex-ante akzeptiert', 'Ex-ante acceptée'],
            'GRANTS.V.DOSSIER_STATUS.active' => ['Interconnesso', 'Interconnected', 'Angebunden', 'Interconnecté'],
            'GRANTS.V.DOSSIER_STATUS.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            'GRANTS.V.LIGHT.green' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'GRANTS.V.LIGHT.amber' => ['Da completare', 'To complete', 'Zu vervollständigen', 'À compléter'],
            'GRANTS.V.LIGHT.red' => ['Bloccante', 'Blocking', 'Blockierend', 'Bloquant'],
            'GRANTS.V.PILLAR.order' => ['1. Ordine / acconto', '1. Order / down payment', '1. Bestellung / Anzahlung', '1. Commande / acompte'],
            'GRANTS.V.PILLAR.invoices' => ['2. Fatture fornitori', '2. Supplier invoices', '2. Lieferantenrechnungen', '2. Factures fournisseurs'],
            'GRANTS.V.PILLAR.delivery' => ['3. Consegna e interconnessione', '3. Delivery and interconnection', '3. Lieferung und Anbindung', '3. Livraison et interconnexion'],
            'GRANTS.V.PILLAR.appraisal' => ['4. Perizia / ex-post GSE / revisore', '4. Appraisal / GSE ex-post / auditor', '4. Gutachten / GSE-Ex-post / Prüfer', '4. Expertise / ex-post GSE / réviseur'],
            'GRANTS.V.PILLAR.f24_oic16' => ['5. Quote F24 e risconto OIC 16', '5. F24 quotas and OIC 16 deferral', '5. F24-Quoten und OIC-16-Abgrenzung', '5. Quotes F24 et report OIC 16'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function regularization(): array
    {
        return [
            'GRANTS.REG.DOC.TD20' => ['Autofattura di regolarizzazione (TD20)', 'Self-invoice for regularisation (TD20)', 'Selbstrechnung zur Regularisierung (TD20)', 'Auto-facture de régularisation (TD20)'],
            'GRANTS.REG.DOC.supplier_integration' => ['Integrazione elettronica del fornitore', 'Electronic integration by the supplier', 'Elektronische Ergänzung durch den Lieferanten', 'Intégration électronique du fournisseur'],
            'GRANTS.REG.DOC.credit_debit_note' => ['Nota di credito e riemissione', 'Credit note and re-issue', 'Gutschrift und Neuausstellung', 'Note de crédit et réémission'],
            'GRANTS.REG.STEP.prepare_td20' => ['Predisporre l\'autofattura TD20 con CUP e dicitura', 'Prepare the TD20 self-invoice with CUP and clause', 'Selbstrechnung TD20 mit CUP und Klausel vorbereiten', 'Préparer l\'auto-facture TD20 avec CUP et clause'],
            'GRANTS.REG.STEP.copy_references' => ['Riportare CUP e dicitura indicati nella bozza', 'Copy the CUP and the clause shown in the draft', 'CUP und Klausel aus dem Entwurf übernehmen', 'Reporter le CUP et la clause indiqués dans le brouillon'],
            'GRANTS.REG.STEP.send_to_sdi' => ['Trasmettere il documento allo SDI', 'Send the document to the SDI', 'Das Dokument an das SDI übermitteln', 'Transmettre le document au SDI'],
            'GRANTS.REG.STEP.register_document' => ['Registrare il documento in contabilità', 'Register the document in the books', 'Das Dokument in der Buchhaltung erfassen', 'Enregistrer le document en comptabilité'],
            'GRANTS.REG.STEP.attach_to_dossier' => ['Allegare il documento al dossier', 'Attach the document to the dossier', 'Das Dokument dem Dossier beifügen', 'Joindre le document au dossier'],
            'GRANTS.REG.STEP.request_integration' => ['Richiedere al fornitore l\'integrazione della fattura', 'Ask the supplier for the invoice integration', 'Beim Lieferanten die Rechnungsergänzung anfordern', 'Demander au fournisseur l\'intégration de la facture'],
            'GRANTS.REG.STEP.receive_integration' => ['Ricevere l\'integrazione dallo SDI', 'Receive the integration through the SDI', 'Die Ergänzung über das SDI erhalten', 'Recevoir l\'intégration via le SDI'],
            'GRANTS.REG.STEP.request_credit_note' => ['Richiedere al fornitore la nota di credito', 'Ask the supplier for the credit note', 'Beim Lieferanten die Gutschrift anfordern', 'Demander au fournisseur la note de crédit'],
            'GRANTS.REG.STEP.request_reissue' => ['Richiedere la riemissione con CUP e dicitura', 'Ask for the re-issue with CUP and clause', 'Die Neuausstellung mit CUP und Klausel anfordern', 'Demander la réémission avec CUP et clause'],
            'GRANTS.REG.STEP.receive_documents' => ['Ricevere nota di credito e nuova fattura dallo SDI', 'Receive the credit note and the new invoice through the SDI', 'Gutschrift und neue Rechnung über das SDI erhalten', 'Recevoir la note de crédit et la nouvelle facture via le SDI'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pillars(): array
    {
        return [
            'GRANTS.PILLAR.REASON.no_orders' => ['Nessun ordine collegato al progetto', 'No order linked to the project', 'Keine Bestellung mit dem Projekt verknüpft', 'Aucune commande liée au projet'],
            'GRANTS.PILLAR.REASON.orders_not_annotated' => ['Ordini senza CUP e dicitura stampati', 'Orders without the printed CUP and clause', 'Bestellungen ohne gedruckten CUP und Klausel', 'Commandes sans CUP ni clause imprimés'],
            'GRANTS.PILLAR.REASON.orders_annotated' => ['Ordini con CUP e dicitura', 'Orders carry CUP and clause', 'Bestellungen mit CUP und Klausel', 'Commandes avec CUP et clause'],
            'GRANTS.PILLAR.REASON.invoice_anomalies' => ['Fatture senza CUP o dicitura da regolarizzare', 'Invoices without CUP or clause to regularise', 'Rechnungen ohne CUP oder Klausel zu regularisieren', 'Factures sans CUP ni clause à régulariser'],
            'GRANTS.PILLAR.REASON.no_invoices_checked' => ['Nessuna fattura ancora verificata', 'No invoice checked yet', 'Noch keine Rechnung geprüft', 'Aucune facture encore vérifiée'],
            'GRANTS.PILLAR.REASON.invoices_compliant' => ['Tutte le fatture sono conformi', 'All invoices are compliant', 'Alle Rechnungen sind konform', 'Toutes les factures sont conformes'],
            'GRANTS.PILLAR.REASON.no_asset' => ['Nessun cespite collegato', 'No fixed asset linked', 'Kein Anlagegut verknüpft', 'Aucune immobilisation liée'],
            'GRANTS.PILLAR.REASON.not_interconnected' => ['Interconnessione non verificata', 'Interconnection not verified', 'Anbindung nicht verifiziert', 'Interconnexion non vérifiée'],
            'GRANTS.PILLAR.REASON.iot_missing' => ['Dispositivo IoT non collegato', 'IoT device not linked', 'IoT-Gerät nicht verknüpft', 'Appareil IoT non lié'],
            'GRANTS.PILLAR.REASON.interconnected' => ['Bene consegnato e interconnesso', 'Asset delivered and interconnected', 'Anlagegut geliefert und angebunden', 'Bien livré et interconnecté'],
            'GRANTS.PILLAR.REASON.appraisal_complete' => ['Ex-post GSE e certificazione completi', 'GSE ex-post and certification complete', 'GSE-Ex-post und Zertifizierung vollständig', 'Ex-post GSE et certification complets'],
            'GRANTS.PILLAR.REASON.appraisal_partial' => ['Manca ex-post GSE o certificazione del revisore', 'GSE ex-post or auditor certification missing', 'GSE-Ex-post oder Zertifizierung des Prüfers fehlt', 'Ex-post GSE ou certification du réviseur manquant'],
            'GRANTS.PILLAR.REASON.appraisal_missing' => ['Ex-post GSE e certificazione assenti', 'GSE ex-post and certification missing', 'GSE-Ex-post und Zertifizierung fehlen', 'Ex-post GSE et certification absents'],
            'GRANTS.PILLAR.REASON.not_synchronised' => ['Risconto OIC 16 e quote F24 non sincronizzati', 'OIC 16 deferral and F24 quotas not synchronised', 'OIC-16-Abgrenzung und F24-Quoten nicht synchronisiert', 'Report OIC 16 et quotes F24 non synchronisés'],
            'GRANTS.PILLAR.REASON.quotas_locked' => ['Quote F24 ancora bloccate', 'F24 quotas still locked', 'F24-Quoten noch gesperrt', 'Quotes F24 encore verrouillées'],
            'GRANTS.PILLAR.REASON.quotas_available' => ['Quote F24 utilizzabili e risconto sincronizzato', 'F24 quotas usable and deferral synchronised', 'F24-Quoten nutzbar und Abgrenzung synchronisiert', 'Quotes F24 utilisables et report synchronisé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function references(): array
    {
        return [
            'GRANTS.AUTH.GSE' => ['GSE', 'GSE', 'GSE', 'GSE'],
            'GRANTS.AUTH.MIMIT' => ['MIMIT', 'MIMIT', 'MIMIT', 'MIMIT'],
            'GRANTS.AUTH.Innosuisse' => ['Innosuisse', 'Innosuisse', 'Innosuisse', 'Innosuisse'],
            'GRANTS.AUTH.SEFRI' => ['SEFRI', 'SEFRI', 'SBFI', 'SEFRI'],
            'GRANTS.AUTH.Cantonal' => ['Cantone', 'Canton', 'Kanton', 'Canton'],
            'GRANTS.AUTH.Regional' => ['Regione', 'Region', 'Region', 'Région'],
            'GRANTS.PARTNER.ETH' => ['ETH Zurigo', 'ETH Zurich', 'ETH Zürich', 'ETH Zurich'],
            'GRANTS.PARTNER.EPFL' => ['EPFL', 'EPFL', 'EPFL', 'EPFL'],
            'GRANTS.PARTNER.SUPSI' => ['SUPSI', 'SUPSI', 'SUPSI', 'SUPSI'],
            'GRANTS.PARTNER.ZHAW' => ['ZHAW', 'ZHAW', 'ZHAW', 'ZHAW'],
            'GRANTS.CAP.senior_researcher' => ['Ricercatore senior', 'Senior researcher', 'Senior-Forschende', 'Chercheur senior'],
            'GRANTS.CAP.researcher' => ['Ricercatore', 'Researcher', 'Forschende', 'Chercheur'],
            'GRANTS.CAP.engineer' => ['Ingegnere / sviluppatore', 'Engineer / developer', 'Ingenieur / Entwickler', 'Ingénieur / développeur'],
            'GRANTS.CAP.technician' => ['Tecnico', 'Technician', 'Techniker', 'Technicien'],
            'GRANTS.CAP.project_manager' => ['Project manager', 'Project manager', 'Projektleitung', 'Chef de projet'],
            'GRANTS.F24.7072' => ['7072 - Credito Transizione 5.0', '7072 - Transizione 5.0 credit', '7072 - Kredit Transizione 5.0', '7072 - Crédit Transizione 5.0'],
            'GRANTS.F24.6936' => ['6936 - Credito Industria 4.0', '6936 - Industry 4.0 credit', '6936 - Kredit Industrie 4.0', '6936 - Crédit Industrie 4.0'],
            'GRANTS.F24.6938' => ['6938 - Credito ricerca e sviluppo', '6938 - R&D credit', '6938 - F&E-Kredit', '6938 - Crédit R&D'],
            'GRANTS.CLAUSE.Transition50_IT' => ['Dicitura Transizione 5.0', 'Transizione 5.0 clause', 'Klausel Transizione 5.0', 'Clause Transizione 5.0'],
            'GRANTS.CLAUSE.Industria40_IT' => ['Dicitura Industria 4.0', 'Industry 4.0 clause', 'Klausel Industrie 4.0', 'Clause Industrie 4.0'],
            'GRANTS.CLAUSE.RdTaxCredit_IT' => ['Dicitura credito R&S', 'R&D credit clause', 'Klausel F&E-Kredit', 'Clause crédit R&D'],
            'GRANTS.CLAUSE.RegionalGrant_CUP' => ['Dicitura contributo con CUP', 'Grant clause with CUP', 'Klausel Förderung mit CUP', 'Clause subvention avec CUP'],
            'GRANTS.CLAUSE.Innosuisse_CH' => ['Dicitura Innosuisse', 'Innosuisse clause', 'Innosuisse-Klausel', 'Clause Innosuisse'],
            'GRANTS.CLAUSE.SefriHorizon_CH' => ['Dicitura SEFRI / Horizon', 'SEFRI / Horizon clause', 'Klausel SBFI / Horizon', 'Clause SEFRI / Horizon'],
        ];
    }
}
