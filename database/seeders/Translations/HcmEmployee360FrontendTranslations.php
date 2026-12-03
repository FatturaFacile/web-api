<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * UI strings of the Employee 360 file (issue #170): profile, contracts and compensation, attendance and leave balances,
 * safety and PPE, document versions, plus the approval progress of leave requests. Texts that already exist under
 * HCM_MD.* (roles, permit types, work locations, time bank entry types, decisions, lifecycle actions) are reused by the
 * frontend and not repeated here. Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German
 * text de-CH and the French text fr-CH. Placeholders are written {name}.
 */
final class HcmEmployee360FrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'HCM360.TAB_PROFILE' => ['Profilo', 'Profile', 'Profil', 'Profil'],
            'HCM360.TAB_CONTRACTS' => ['Contratti e retribuzione', 'Contracts and compensation', 'Verträge und Vergütung', 'Contrats et rémunération'],
            'HCM360.TAB_ATTENDANCE' => ['Presenze e saldi ferie', 'Attendance and leave balances', 'Anwesenheit und Ferienguthaben', 'Présence et soldes de congés'],
            'HCM360.TAB_SAFETY' => ['Sicurezza e DPI', 'Safety and PPE', 'Sicherheit und PSA', 'Sécurité et EPI'],
            'HCM360.TAB_DOCUMENTS' => ['Documenti', 'Documents', 'Dokumente', 'Documents'],

            'HCM360.NOT_AVAILABLE' => ['Sezione non disponibile con i tuoi permessi o i moduli attivi', 'This section is not available with your permissions or active modules', 'Dieser Bereich ist mit Ihren Berechtigungen oder den aktiven Modulen nicht verfügbar', 'Cette section n’est pas disponible avec vos autorisations ou modules actifs'],
            'HCM360.SECTION_MISSING' => ['Nessun dato registrato per questa sezione', 'No record exists for this section', 'Für diesen Bereich ist kein Eintrag vorhanden', 'Aucun enregistrement pour cette section'],
            'HCM360.LOAD_ERROR' => ['Impossibile caricare questa sezione', 'This section could not be loaded', 'Dieser Bereich konnte nicht geladen werden', 'Cette section n’a pas pu être chargée'],
            'HCM360.YES' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'HCM360.DAYS_LEFT' => ['Ancora {days} giorni', '{days} days left', 'Noch {days} Tage', 'Encore {days} jours'],
            'HCM360.EXPIRED_DAYS_AGO' => ['Scaduto da {days} giorni', 'Expired {days} days ago', 'Seit {days} Tagen abgelaufen', 'Expiré depuis {days} jours'],
            'HCM360.EXPIRES_TODAY' => ['Scade oggi', 'Expires today', 'Läuft heute ab', 'Expire aujourd’hui'],
            'HCM360.NO_EXPIRY' => ['Nessuna scadenza', 'No expiry', 'Kein Ablaufdatum', 'Sans échéance'],
            'HCM360.DATES_INVERTED' => ['La data finale non può precedere quella iniziale', 'The end date cannot precede the start date', 'Das Enddatum darf nicht vor dem Startdatum liegen', 'La date de fin ne peut pas précéder la date de début'],

            'HCM360.PERSONAL_DATA' => ['Dati anagrafici', 'Personal data', 'Personendaten', 'Données personnelles'],
            'HCM360.PHONE' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'HCM360.ALTERNATE_PHONE' => ['Telefono alternativo', 'Alternate phone', 'Alternative Telefonnummer', 'Téléphone alternatif'],
            'HCM360.EMAIL' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'HCM360.CITIZEN_YES' => ['Cittadino UE/SEE/CH', 'EU/EEA/Swiss citizen', 'Bürgerin oder Bürger der EU/EWR/CH', 'Citoyen UE/EEE/CH'],
            'HCM360.CITIZEN_NO' => ['Cittadino extra UE: permesso di soggiorno richiesto', 'Non-EU citizen: residence permit required', 'Nicht-EU-Bürger: Aufenthaltsbewilligung erforderlich', 'Hors UE : titre de séjour requis'],
            'HCM360.CITIZEN_UNKNOWN' => ['Non registrato', 'Not recorded', 'Nicht erfasst', 'Non renseigné'],
            'HCM360.RESIDENCE_COUNTRY' => ['Paese di residenza', 'Country of residence', 'Wohnsitzland', 'Pays de résidence'],
            'HCM360.ADDRESS' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'HCM360.ORGANISATION' => ['Organizzazione', 'Organisation', 'Organisation', 'Organisation'],
            'HCM360.DEPARTMENT' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'HCM360.POSITION' => ['Posizione', 'Position', 'Position', 'Poste'],
            'HCM360.MANAGER' => ['Responsabile diretto', 'Line manager', 'Vorgesetzte Person', 'Responsable hiérarchique'],

            'HCM360.IDENTIFIERS_AND_BANK' => ['Identificativi e coordinate bancarie', 'Identifiers and bank details', 'Kennzahlen und Bankverbindung', 'Identifiants et coordonnées bancaires'],
            'HCM360.SOCIAL_SECURITY_NUMBER' => ['Numero AVS/AHV (previdenza sociale)', 'Social security number (AVS/AHV)', 'AHV-Nummer (Sozialversicherung)', 'Numéro AVS (sécurité sociale)'],
            'HCM360.TAX_CODE' => ['Codice fiscale (CF)', 'Tax code (CF)', 'Steuernummer (CF)', 'Code fiscal (CF)'],
            'HCM360.IBAN' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'HCM360.REVEAL' => ['Mostra', 'Show', 'Anzeigen', 'Afficher'],
            'HCM360.HIDE' => ['Nascondi', 'Hide', 'Verbergen', 'Masquer'],
            'HCM360.EDIT_BANK' => ['Modifica coordinate bancarie', 'Edit bank details', 'Bankverbindung bearbeiten', 'Modifier les coordonnées bancaires'],
            'HCM360.IBAN_WARNING_CHECKSUM' => ['La somma di controllo dell’IBAN sembra non valida. Verifica il numero: il valore è stato comunque salvato.', 'The IBAN checksum looks invalid. Please check the number; the value was saved anyway.', 'Die Prüfsumme der IBAN scheint ungültig. Bitte die Nummer prüfen; der Wert wurde trotzdem gespeichert.', 'La somme de contrôle de l’IBAN semble invalide. Vérifiez le numéro ; la valeur a tout de même été enregistrée.'],
            'HCM360.IBAN_WARNING_GENERIC' => ['L’IBAN presenta un’anomalia. Verifica il numero.', 'The IBAN raised a warning. Please check the number.', 'Die IBAN gibt Anlass zu einer Warnung. Bitte die Nummer prüfen.', 'L’IBAN présente une anomalie. Vérifiez le numéro.'],
            'HCM360.INVALID_IBAN_FORMAT' => ['Formato IBAN non valido', 'Invalid IBAN format', 'Ungültiges IBAN-Format', 'Format IBAN invalide'],
            'HCM360.INVALID_QR_IBAN_FORMAT' => ['Il QR-IBAN è un IBAN svizzero o del Liechtenstein di 21 caratteri', 'A QR-IBAN is a Swiss or Liechtenstein IBAN of 21 characters', 'Eine QR-IBAN ist eine Schweizer oder liechtensteinische IBAN mit 21 Zeichen', 'Un QR-IBAN est un IBAN suisse ou liechtensteinois de 21 caractères'],
            'HCM360.PAYROLL_UNAVAILABLE' => ['Il profilo paghe non è disponibile', 'The payroll profile is not available', 'Das Lohnprofil ist nicht verfügbar', 'Le profil de paie n’est pas disponible'],

            'HCM360.ADD_CONTACT' => ['Aggiungi contatto di emergenza', 'Add emergency contact', 'Notfallkontakt hinzufügen', 'Ajouter un contact d’urgence'],
            'HCM360.EDIT_CONTACT' => ['Modifica contatto di emergenza', 'Edit emergency contact', 'Notfallkontakt bearbeiten', 'Modifier le contact d’urgence'],

            'HCM360.SWISS_PERMIT' => ['Permesso svizzero (dal profilo paghe)', 'Swiss permit (from the payroll profile)', 'Schweizer Bewilligung (aus dem Lohnprofil)', 'Permis suisse (du profil de paie)'],
            'HCM360.PERMIT_TYPE' => ['Tipo di permesso', 'Permit type', 'Bewilligungsart', 'Type de permis'],
            'HCM360.PERMIT_NUMBER' => ['Numero del permesso', 'Permit number', 'Bewilligungsnummer', 'Numéro du permis'],
            'HCM360.VALID_UNTIL' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'HCM360.ADD_PERMIT' => ['Aggiungi permesso di soggiorno', 'Add residence permit', 'Aufenthaltsbewilligung hinzufügen', 'Ajouter un titre de séjour'],
            'HCM360.EDIT_PERMIT' => ['Modifica permesso di soggiorno', 'Edit residence permit', 'Aufenthaltsbewilligung bearbeiten', 'Modifier le titre de séjour'],
            'HCM360.PERMIT_NOT_REQUIRED' => ['I cittadini UE/SEE/CH non necessitano di un permesso di soggiorno', 'EU/EEA/Swiss citizens do not need a residence permit', 'Bürgerinnen und Bürger der EU/EWR/CH benötigen keine Aufenthaltsbewilligung', 'Les citoyens UE/EEE/CH n’ont pas besoin de titre de séjour'],
            'HCM360.RENEWAL_REQUESTED_ON' => ['Rinnovo richiesto il', 'Renewal requested on', 'Verlängerung beantragt am', 'Renouvellement demandé le'],

            'HCM360.STATUS_HISTORY' => ['Storico degli stati', 'Status history', 'Statusverlauf', 'Historique des statuts'],
            'HCM360.TL_HIRED' => ['Assunzione', 'Hired', 'Eintritt', 'Embauche'],
            'HCM360.TL_PROBATION_END' => ['Fine del periodo di prova', 'End of probation', 'Ende der Probezeit', 'Fin de la période d’essai'],
            'HCM360.TL_TERMINATED' => ['Cessazione del rapporto', 'Employment ended', 'Austritt', 'Fin des rapports de travail'],
            'HCM360.PERIOD_UNTIL' => ['fino al {date}', 'until {date}', 'bis {date}', 'jusqu’au {date}'],
            'HCM360.PERIOD_OPEN_ENDED' => ['senza data di fine', 'open-ended', 'ohne Enddatum', 'sans date de fin'],
            'HCM360.ENDS_ON' => ['Data di fine prevista', 'Expected end date', 'Voraussichtliches Enddatum', 'Date de fin prévue'],
            'HCM360.STATUS_DONE' => ['Stato del dipendente aggiornato', 'Employee status updated', 'Status der Mitarbeitenden aktualisiert', 'Statut du collaborateur mis à jour'],

            'HCM360.ACTIVE_CONTRACT' => ['Contratto attivo', 'Active contract', 'Aktiver Vertrag', 'Contrat actif'],
            'HCM360.OPEN_ENDED' => ['A tempo indeterminato', 'Open-ended', 'Unbefristet', 'Durée indéterminée'],
            'HCM360.NO_ACTIVE_CONTRACT' => ['Nessun contratto attivo', 'No active contract', 'Kein aktiver Vertrag', 'Aucun contrat actif'],
            'HCM360.NOTICE_UNIT' => ['Unità del preavviso', 'Notice period unit', 'Einheit der Kündigungsfrist', 'Unité du délai de congé'],
            'HCM360.NOTICE_EMPLOYER' => ['Preavviso del datore di lavoro', 'Notice by the employer', 'Kündigungsfrist Arbeitgeber', 'Préavis de l’employeur'],
            'HCM360.NOTICE_EMPLOYER_UNIT' => ['Unità del preavviso del datore di lavoro', 'Employer notice unit', 'Einheit der Kündigungsfrist Arbeitgeber', 'Unité du préavis de l’employeur'],
            'HCM360.NOTICE_EMPLOYEE' => ['Preavviso del lavoratore', 'Notice by the employee', 'Kündigungsfrist Arbeitnehmende', 'Préavis du travailleur'],
            'HCM360.NOTICE_EMPLOYEE_UNIT' => ['Unità del preavviso del lavoratore', 'Employee notice unit', 'Einheit der Kündigungsfrist Arbeitnehmende', 'Unité du préavis du travailleur'],
            'HCM360.NOTICE_BASIS' => ['Base del preavviso', 'Basis of the notice period', 'Grundlage der Kündigungsfrist', 'Base du délai de congé'],
            'HCM360.BASIS_CONTRACT' => ['Contratto', 'Contract', 'Vertrag', 'Contrat'],
            'HCM360.BASIS_OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
            'HCM360.UNIT_MONTHS' => ['mesi', 'months', 'Monate', 'mois'],
            'HCM360.UNIT_WEEKS' => ['settimane', 'weeks', 'Wochen', 'semaines'],
            'HCM360.UNIT_DAYS' => ['giorni', 'days', 'Tage', 'jours'],

            'HCM360.LEAVE_REQUESTS' => ['Richieste di assenza recenti', 'Recent leave requests', 'Aktuelle Abwesenheitsgesuche', 'Demandes d’absence récentes'],
            'HCM360.APPROVAL_PROGRESS' => ['Avanzamento dell’approvazione', 'Approval progress', 'Genehmigungsfortschritt', 'Progression de l’approbation'],
            'HCM360.APPROVAL_DETAILS' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'HCM360.APPROVAL_NO_STEPS' => ['Nessuna catena di approvazione', 'No approval chain', 'Keine Genehmigungskette', 'Aucune chaîne d’approbation'],
            'HCM360.DECISION_COMMENT' => ['Commento', 'Comment', 'Kommentar', 'Commentaire'],
            'HCM360.REJECT_COMMENT_REQUIRED' => ['Per rifiutare serve un commento', 'A comment is required to reject', 'Zum Ablehnen ist ein Kommentar erforderlich', 'Un commentaire est requis pour refuser'],
            'HCM360.DECISION_APPROVED_DONE' => ['Passaggio approvato', 'Step approved', 'Schritt genehmigt', 'Étape approuvée'],
            'HCM360.DECISION_REJECTED_DONE' => ['Richiesta rifiutata', 'Request rejected', 'Gesuch abgelehnt', 'Demande refusée'],
            'HCM360.DELEGATE_USER' => ['Sostituto (ID utente)', 'Substitute (user ID)', 'Stellvertretung (Benutzer-ID)', 'Remplaçant (ID utilisateur)'],
            'HCM360.DELEGATE_CREATE' => ['Delega le approvazioni', 'Delegate approvals', 'Genehmigungen delegieren', 'Déléguer les approbations'],
            'HCM360.DELEGATE_DONE' => ['Delega creata', 'Delegation created', 'Delegation erstellt', 'Délégation créée'],
            'HCM360.INVALID_UUID' => ['Inserisci un ID utente valido (UUID)', 'Enter a valid user ID (UUID)', 'Gültige Benutzer-ID (UUID) eingeben', 'Saisissez un ID utilisateur valide (UUID)'],
            'HCM360.ERR_NOT_CURRENT_APPROVER' => ['Non sei l’approvatore del passaggio corrente', 'You are not the approver of the current step', 'Sie sind nicht die genehmigende Person des aktuellen Schritts', 'Vous n’êtes pas l’approbateur de l’étape en cours'],
            'HCM360.ERR_OWN_REQUEST' => ['Non puoi approvare la tua richiesta', 'You cannot approve your own request', 'Sie können Ihr eigenes Gesuch nicht genehmigen', 'Vous ne pouvez pas approuver votre propre demande'],
            'HCM360.ERR_NO_OPEN_STEP' => ['Nessun passaggio di approvazione aperto', 'There is no open approval step', 'Es gibt keinen offenen Genehmigungsschritt', 'Aucune étape d’approbation ouverte'],
            'HCM360.ERR_INVALID_STATE' => ['La richiesta non è più in uno stato in cui si può decidere', 'The request is no longer in a state that can be decided', 'Das Gesuch befindet sich nicht mehr in einem entscheidbaren Zustand', 'La demande n’est plus dans un état permettant une décision'],
            'HCM360.ERR_LOCKED_BY_WORKFLOW' => ['La richiesta è gestita dal motore dei workflow', 'The request is handled by the workflow engine', 'Das Gesuch wird von der Workflow-Engine bearbeitet', 'La demande est gérée par le moteur de workflows'],

            'HCM360.TB_READ_ONLY' => ['Solo titolari e amministratori possono modificare la banca ore', 'Only owners and administrators can change the time bank', 'Nur Inhaber und Administratoren können das Zeitkonto ändern', 'Seuls les propriétaires et administrateurs peuvent modifier la banque d’heures'],
            'HCM360.TB_ADJUST' => ['Rettifica il saldo', 'Adjust the balance', 'Saldo korrigieren', 'Corriger le solde'],
            'HCM360.TB_EXPIRED' => ['Credito scaduto', 'Expired credit', 'Verfallenes Guthaben', 'Crédit expiré'],
            'HCM360.TB_NO_CAP' => ['Nessun limite', 'No cap', 'Keine Obergrenze', 'Sans plafond'],
            'HCM360.TB_EXPIRING' => ['Crediti in scadenza', 'Credits about to expire', 'Bald verfallende Guthaben', 'Crédits bientôt échus'],
            'HCM360.TB_MINUTES' => ['Minuti (positivi per accreditare, negativi per addebitare)', 'Minutes (positive to credit, negative to debit)', 'Minuten (positiv gutschreiben, negativ belasten)', 'Minutes (positif pour créditer, négatif pour débiter)'],
            'HCM360.TB_MINUTES_INVALID' => ['Inserisci un numero intero di minuti diverso da zero', 'Enter a whole number of minutes other than zero', 'Ganze Minutenzahl ungleich null eingeben', 'Saisissez un nombre entier de minutes différent de zéro'],
            'HCM360.TB_EXPIRES_ON' => ['Scade il', 'Expires on', 'Verfällt am', 'Expire le'],
            'HCM360.TB_ACTOR' => ['Registrato da', 'Booked by', 'Erfasst von', 'Enregistré par'],
            'HCM360.TB_CAPPED' => ['{minutes} min oltre il limite', '{minutes} min over the cap', '{minutes} Min. über der Obergrenze', '{minutes} min au-dessus du plafond'],
            'HCM360.TB_MONTH' => ['Mese', 'Month', 'Monat', 'Mois'],
            'HCM360.TB_ADJUST_DONE' => ['Saldo rettificato', 'Balance adjusted', 'Saldo korrigiert', 'Solde corrigé'],
            'HCM360.TB_CONVERT_DONE' => ['Accreditati {credited} min ({capped} min oltre il limite)', 'Credited {credited} min ({capped} min over the cap)', '{credited} Min. gutgeschrieben ({capped} Min. über der Obergrenze)', '{credited} min créditées ({capped} min au-dessus du plafond)'],
            'HCM360.DURATION_HM' => ['{sign}{hours} h {minutes} min', '{sign}{hours} h {minutes} min', '{sign}{hours} Std. {minutes} Min.', '{sign}{hours} h {minutes} min'],
            'HCM360.RECENT_EVENTS' => ['Ultime timbrature', 'Latest clock events', 'Letzte Zeitbuchungen', 'Derniers pointages'],
            'HCM360.WORK_LOCATION_NOTE' => ['Nota sul luogo di lavoro', 'Work location note', 'Notiz zum Arbeitsort', 'Note sur le lieu de travail'],

            'HCM360.ROLE' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'HCM360.APPOINTMENT_REVOKED' => ['Revocata', 'Revoked', 'Widerrufen', 'Révoquée'],
            'HCM360.CERTIFICATES' => ['Attestati e certificazioni', 'Certificates', 'Zertifikate', 'Certificats'],
            'HCM360.CERTIFICATE_NUMBER' => ['Numero attestato', 'Certificate number', 'Zertifikatsnummer', 'Numéro du certificat'],
            'HCM360.PROVIDER' => ['Ente formatore', 'Training provider', 'Ausbildungsanbieter', 'Organisme de formation'],
            'HCM360.ISSUE_PPE' => ['Consegna DPI/PSA', 'Issue PPE', 'PSA abgeben', 'Remettre des EPI'],
            'HCM360.HANDED_OVER_AT' => ['Consegnato il', 'Handed over on', 'Übergeben am', 'Remis le'],
            'HCM360.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'HCM360.CE_STANDARD' => ['Norma CE', 'CE standard', 'CE-Norm', 'Norme CE'],
            'HCM360.REPLACEMENT_DUE' => ['Sostituzione entro', 'Replacement due', 'Ersatz fällig', 'Remplacement dû'],
            'HCM360.MEDICAL_VISITS' => ['Visite mediche', 'Medical visits', 'Arztbesuche', 'Visites médicales'],
            'HCM360.VISIT_DATE' => ['Data della visita', 'Visit date', 'Besuchsdatum', 'Date de la visite'],
            'HCM360.DOCTOR' => ['Medico', 'Physician', 'Arzt oder Ärztin', 'Médecin'],
            'HCM360.FITNESS' => ['Giudizio di idoneità', 'Fitness judgment', 'Eignungsbeurteilung', 'Jugement d’aptitude'],
            'HCM360.RESTRICTIONS' => ['Prescrizioni', 'Restrictions', 'Einschränkungen', 'Restrictions'],
            'HCM360.NEXT_VISIT' => ['Prossima visita', 'Next visit', 'Nächster Besuch', 'Prochaine visite'],

            'HCM360.VERSIONS_IMMUTABLE' => ['Le versioni precedenti restano conservate e non possono essere modificate né eliminate.', 'Previous versions are kept and cannot be edited or deleted.', 'Frühere Versionen bleiben erhalten und können weder bearbeitet noch gelöscht werden.', 'Les versions précédentes sont conservées et ne peuvent être ni modifiées ni supprimées.'],
            'HCM360.VERSION' => ['Versione', 'Version', 'Version', 'Version'],
            'HCM360.VERSION_CURRENT' => ['Corrente', 'Current', 'Aktuell', 'Actuelle'],
            'HCM360.UPLOADED_AT' => ['Caricata il', 'Uploaded on', 'Hochgeladen am', 'Téléversée le'],
            'HCM360.VERSION_UPLOADED' => ['Nuova versione caricata', 'New version uploaded', 'Neue Version hochgeladen', 'Nouvelle version téléversée'],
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
