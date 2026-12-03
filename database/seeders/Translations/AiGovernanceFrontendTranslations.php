<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the AI governance and PII gateway screens (Mod 208 / Issue #454): navigation, the FinOps overview, the policy settings, the DPO
 * sandbox, the sovereign router matrix, the budgets, the transparency register with the human review queue and the opt-out controls, plus every
 * enumeration label (sensitivity classes, features, providers, regions, redaction modes, audit and review statuses, subjects, kinds of personal data).
 * Each entry is [it, en, de, fr]. Legal and technical acronyms (AVS, UID, IDE, CF, P.IVA, IBAN, nLPD, GDPR, DPO, HITL, PII, ZDR) stay untranslated.
 */
final class AiGovernanceFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::enumerations(),
            self::overview(),
            self::policy(),
            self::sandbox(),
            self::routing(),
            self::budgets(),
            self::audit(),
            self::optOuts(),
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
            'NAV.AI_GOVERNANCE' => ['Governance IA', 'AI Governance', 'KI-Governance', 'Gouvernance IA'],
            'NAV.AI_GOVERNANCE_OVERVIEW' => ['Panoramica e FinOps', 'Overview & FinOps', 'Übersicht & FinOps', 'Aperçu et FinOps'],
            'NAV.AI_GOVERNANCE_POLICY' => ['Policy e redazione PII', 'Policy & PII redaction', 'Richtlinie & PII-Schwärzung', 'Politique et rédaction PII'],
            'NAV.AI_GOVERNANCE_SANDBOX' => ['Simulatore redazione', 'Redaction simulator', 'Schwärzungssimulator', 'Simulateur de rédaction'],
            'NAV.AI_GOVERNANCE_ROUTING' => ['Router LLM sovrano', 'Sovereign LLM router', 'Souveräner LLM-Router', 'Routeur LLM souverain'],
            'NAV.AI_GOVERNANCE_BUDGETS' => ['Budget token', 'Token budgets', 'Token-Budgets', 'Budgets de jetons'],
            'NAV.AI_GOVERNANCE_AUDIT' => ['Registro e HITL', 'Register & HITL', 'Register & HITL', 'Registre et HITL'],
            'NAV.AI_GOVERNANCE_OPT_OUTS' => ['Opposizioni', 'Opt-outs', 'Widersprüche', 'Oppositions'],
            'AI_GOV.TITLE' => ['Governance IA e Privacy Shield', 'AI Governance & Privacy Shield', 'KI-Governance & Privacy Shield', 'Gouvernance IA et Privacy Shield'],
            'AI_GOV.SUBTITLE' => ['Pseudonimizzazione reversibile dei dati personali, router LLM sovrano, budget token e registro di trasparenza (nLPD, GDPR, AI Act UE).', 'Reversible pseudonymisation of personal data, sovereign LLM router, token budgets and the transparency register (nLPD, GDPR, EU AI Act).', 'Umkehrbare Pseudonymisierung personenbezogener Daten, souveräner LLM-Router, Token-Budgets und Transparenzregister (nLPD, DSGVO, EU-KI-Verordnung).', 'Pseudonymisation réversible des données personnelles, routeur LLM souverain, budgets de jetons et registre de transparence (nLPD, RGPD, AI Act UE).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'AI_GOV.LOAD_ERROR' => ['Impossibile caricare i dati della governance IA.', 'The AI governance data could not be loaded.', 'Die KI-Governance-Daten konnten nicht geladen werden.', 'Impossible de charger les données de gouvernance IA.'],
            'AI_GOV.ERROR_GENERIC' => ['Operazione non riuscita. Riprovare.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L\'opération a échoué. Réessayez.'],
            'AI_GOV.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'AI_GOV.SAVED' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'AI_GOV.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'AI_GOV.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'AI_GOV.DELETED' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'AI_GOV.CONFIRM_DELETE' => ['Eliminare questo elemento?', 'Delete this item?', 'Dieses Element löschen?', 'Supprimer cet élément ?'],
            'AI_GOV.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'AI_GOV.ADD' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'AI_GOV.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'AI_GOV.YES' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'AI_GOV.NO' => ['No', 'No', 'Nein', 'Non'],
            'AI_GOV.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'AI_GOV.INACTIVE' => ['Inattivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'AI_GOV.REFRESH' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'AI_GOV.PERIOD' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'AI_GOV.NONE' => ['Nessuno', 'None', 'Keine', 'Aucun'],
            'AI_GOV.UNASSIGNED' => ['Non assegnato', 'Unassigned', 'Nicht zugewiesen', 'Non attribué'],
            'AI_GOV.NO_DATA' => ['Nessun dato per il periodo.', 'No data for the period.', 'Keine Daten für den Zeitraum.', 'Aucune donnée pour la période.'],
            'AI_GOV.SECONDS' => ['secondi', 'seconds', 'Sekunden', 'secondes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'AI_GOV.SENSITIVITY_PUBLIC' => ['Pubblico', 'Public', 'Öffentlich', 'Public'],
            'AI_GOV.SENSITIVITY_INTERNAL' => ['Interno', 'Internal', 'Intern', 'Interne'],
            'AI_GOV.SENSITIVITY_CONFIDENTIAL' => ['Riservato', 'Confidential', 'Vertraulich', 'Confidentiel'],
            'AI_GOV.SENSITIVITY_RESTRICTED_HR_HEALTH_LEGAL' => ['Ristretto (HR, salute, legale)', 'Restricted (HR, health, legal)', 'Eingeschränkt (HR, Gesundheit, Recht)', 'Restreint (RH, santé, juridique)'],
            'AI_GOV.FEATURE_OCR' => ['OCR documenti', 'Document OCR', 'Dokumenten-OCR', 'OCR de documents'],
            'AI_GOV.FEATURE_COPILOT' => ['Copilot', 'Copilot', 'Copilot', 'Copilot'],
            'AI_GOV.FEATURE_EMAIL_DRAFTING' => ['Redazione e-mail', 'E-mail drafting', 'E-Mail-Entwürfe', 'Rédaction d\'e-mails'],
            'AI_GOV.FEATURE_RAG' => ['Ricerca nella conoscenza (RAG)', 'Knowledge search (RAG)', 'Wissenssuche (RAG)', 'Recherche de connaissances (RAG)'],
            'AI_GOV.FEATURE_ACCOUNTING_ASSISTANT' => ['Assistente contabile', 'Accounting assistant', 'Buchhaltungsassistent', 'Assistant comptable'],
            'AI_GOV.FEATURE_ALL' => ['Tutte le funzioni', 'All features', 'Alle Funktionen', 'Toutes les fonctions'],
            'AI_GOV.PROVIDER_OLLAMA' => ['Ollama (on-premise)', 'Ollama (on-premise)', 'Ollama (On-Premise)', 'Ollama (sur site)'],
            'AI_GOV.PROVIDER_VLLM' => ['vLLM (on-premise)', 'vLLM (on-premise)', 'vLLM (On-Premise)', 'vLLM (sur site)'],
            'AI_GOV.PROVIDER_AZURE_OPENAI_CH_NORTH' => ['Azure OpenAI Svizzera Nord', 'Azure OpenAI Switzerland North', 'Azure OpenAI Schweiz Nord', 'Azure OpenAI Suisse Nord'],
            'AI_GOV.PROVIDER_VERTEX_AI_EU' => ['Vertex AI UE', 'Vertex AI EU', 'Vertex AI EU', 'Vertex AI UE'],
            'AI_GOV.PROVIDER_ANTHROPIC_EU' => ['Anthropic UE', 'Anthropic EU', 'Anthropic EU', 'Anthropic UE'],
            'AI_GOV.PROVIDER_OPENAI_ZDR' => ['OpenAI (zero data retention)', 'OpenAI (zero data retention)', 'OpenAI (Zero Data Retention)', 'OpenAI (zéro rétention)'],
            'AI_GOV.REGION_CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'AI_GOV.REGION_EU' => ['Unione europea', 'European Union', 'Europäische Union', 'Union européenne'],
            'AI_GOV.REGION_US' => ['Stati Uniti', 'United States', 'Vereinigte Staaten', 'États-Unis'],
            'AI_GOV.REGION_GLOBAL' => ['Globale (incl. USA)', 'Global (incl. US)', 'Global (inkl. USA)', 'Mondial (y c. États-Unis)'],
            'AI_GOV.MODE_STRICT' => ['Rigida', 'Strict', 'Streng', 'Stricte'],
            'AI_GOV.MODE_BALANCED' => ['Bilanciata', 'Balanced', 'Ausgewogen', 'Équilibrée'],
            'AI_GOV.MODE_AUDIT_ONLY' => ['Solo audit', 'Audit only', 'Nur Audit', 'Audit seul'],
            'AI_GOV.MODE_STRICT_HINT' => ['Tutti i dati personali rilevati sono sostituiti.', 'Every detected personal datum is replaced.', 'Alle erkannten personenbezogenen Daten werden ersetzt.', 'Toutes les données personnelles détectées sont remplacées.'],
            'AI_GOV.MODE_BALANCED_HINT' => ['Identificativi, contatti e nomi sono sostituiti; organizzazioni, indirizzi, date di nascita e IP restano leggibili.', 'Identifiers, contacts and names are replaced; organisations, addresses, birth dates and IPs stay readable.', 'Kennungen, Kontakte und Namen werden ersetzt; Organisationen, Adressen, Geburtsdaten und IPs bleiben lesbar.', 'Identifiants, contacts et noms sont remplacés ; organisations, adresses, dates de naissance et IP restent lisibles.'],
            'AI_GOV.MODE_AUDIT_ONLY_HINT' => ['Rileva e registra senza sostituire, solo su modelli on-premise e dati non riservati; altrimenti vale la modalità rigida.', 'Detects and records without replacing, only on on-premise models and non confidential data; otherwise strict applies.', 'Erkennt und protokolliert ohne Ersetzen, nur bei On-Premise-Modellen und nicht vertraulichen Daten; sonst gilt streng.', 'Détecte et enregistre sans remplacer, uniquement sur des modèles sur site et des données non confidentielles ; sinon la mode stricte s\'applique.'],
            'AI_GOV.ACTION_NONE' => ['Nessuna modifica ai dati', 'No data change', 'Keine Datenänderung', 'Aucune modification de données'],
            'AI_GOV.ACTION_ACCOUNTING' => ['Registrazioni contabili', 'Accounting entries', 'Buchungen', 'Écritures comptables'],
            'AI_GOV.ACTION_TAX' => ['Dichiarazioni fiscali', 'Tax filings', 'Steuererklärungen', 'Déclarations fiscales'],
            'AI_GOV.ACTION_HR' => ['Decisioni HR', 'HR decisions', 'HR-Entscheidungen', 'Décisions RH'],
            'AI_GOV.STATUS_COMPLETED' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'AI_GOV.STATUS_BLOCKED_BUDGET' => ['Bloccato: budget', 'Blocked: budget', 'Blockiert: Budget', 'Bloqué : budget'],
            'AI_GOV.STATUS_BLOCKED_OPT_OUT' => ['Bloccato: opposizione', 'Blocked: opt-out', 'Blockiert: Widerspruch', 'Bloqué : opposition'],
            'AI_GOV.STATUS_BLOCKED_SOVEREIGNTY_POLICY' => ['Bloccato: sovranità', 'Blocked: sovereignty', 'Blockiert: Souveränität', 'Bloqué : souveraineté'],
            'AI_GOV.STATUS_PENDING_HITL_APPROVAL' => ['In attesa di revisione', 'Awaiting review', 'Wartet auf Prüfung', 'En attente de revue'],
            'AI_GOV.STATUS_HITL_APPROVED' => ['Approvato', 'Approved', 'Freigegeben', 'Approuvé'],
            'AI_GOV.STATUS_HITL_REJECTED' => ['Respinto', 'Rejected', 'Abgelehnt', 'Rejeté'],
            'AI_GOV.STATUS_ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'AI_GOV.HITL_NOT_REQUIRED' => ['Non richiesta', 'Not required', 'Nicht erforderlich', 'Non requise'],
            'AI_GOV.HITL_PENDING' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
            'AI_GOV.HITL_APPROVED' => ['Approvata', 'Approved', 'Freigegeben', 'Approuvée'],
            'AI_GOV.HITL_REJECTED' => ['Respinta', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'AI_GOV.SUBJECT_USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'AI_GOV.SUBJECT_CUSTOMER' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'AI_GOV.SUBJECT_SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'AI_GOV.SUBJECT_EMPLOYEE' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Employé'],
            'AI_GOV.LEVEL_USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'AI_GOV.LEVEL_DEPARTMENT' => ['Reparto', 'Department', 'Abteilung', 'Département'],
            'AI_GOV.LEVEL_FEATURE' => ['Funzione', 'Feature', 'Funktion', 'Fonction'],
            'AI_GOV.LEVEL_TENANT' => ['Azienda', 'Company', 'Unternehmen', 'Entreprise'],
            'AI_GOV.PII_IBAN' => ['IBAN e QR-IBAN', 'IBAN and QR-IBAN', 'IBAN und QR-IBAN', 'IBAN et QR-IBAN'],
            'AI_GOV.PII_AVS' => ['Numero AVS 756', 'AVS number 756', 'AHV-Nummer 756', 'Numéro AVS 756'],
            'AI_GOV.PII_UID' => ['UID CHE (IDE)', 'UID CHE (IDE)', 'UID CHE (IDE)', 'IDE CHE (UID)'],
            'AI_GOV.PII_CF' => ['Codice Fiscale', 'Codice Fiscale', 'Codice Fiscale', 'Codice Fiscale'],
            'AI_GOV.PII_PIVA' => ['Partita IVA', 'Partita IVA', 'Partita IVA', 'Partita IVA'],
            'AI_GOV.PII_EMAIL' => ['E-mail', 'E-mail', 'E-Mail', 'E-mail'],
            'AI_GOV.PII_PHONE' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'AI_GOV.PII_CARD' => ['Carta di pagamento', 'Payment card', 'Zahlungskarte', 'Carte de paiement'],
            'AI_GOV.PII_DOB' => ['Data di nascita', 'Date of birth', 'Geburtsdatum', 'Date de naissance'],
            'AI_GOV.PII_IP' => ['Indirizzo IP', 'IP address', 'IP-Adresse', 'Adresse IP'],
            'AI_GOV.PII_ADDR' => ['Indirizzo e NPA/CAP', 'Address and postal code', 'Adresse und PLZ', 'Adresse et NPA'],
            'AI_GOV.PII_PER' => ['Nomi di persone', 'Person names', 'Personennamen', 'Noms de personnes'],
            'AI_GOV.PII_ORG' => ['Organizzazioni', 'Organisations', 'Organisationen', 'Organisations'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function overview(): array
    {
        return [
            'AI_GOV.OVERVIEW_TITLE' => ['Panoramica e FinOps', 'Overview & FinOps', 'Übersicht & FinOps', 'Aperçu et FinOps'],
            'AI_GOV.KPI_TOKENS' => ['Token utilizzati', 'Tokens used', 'Verbrauchte Tokens', 'Jetons utilisés'],
            'AI_GOV.KPI_COST' => ['Costo stimato', 'Estimated cost', 'Geschätzte Kosten', 'Coût estimé'],
            'AI_GOV.KPI_PII' => ['Dati personali redatti', 'Personal data redacted', 'Geschwärzte personenbezogene Daten', 'Données personnelles rédigées'],
            'AI_GOV.KPI_SOVEREIGN' => ['Traffico sovrano', 'Sovereign traffic', 'Souveräner Verkehr', 'Trafic souverain'],
            'AI_GOV.KPI_CLOUD' => ['Traffico cloud', 'Cloud traffic', 'Cloud-Verkehr', 'Trafic cloud'],
            'AI_GOV.KPI_HITL' => ['Revisioni in attesa', 'Pending reviews', 'Ausstehende Prüfungen', 'Revues en attente'],
            'AI_GOV.KPI_BLOCKED' => ['Richieste bloccate', 'Blocked requests', 'Blockierte Anfragen', 'Requêtes bloquées'],
            'AI_GOV.KPI_REQUESTS' => ['Richieste', 'Requests', 'Anfragen', 'Requêtes'],
            'AI_GOV.BY_FEATURE' => ['Per funzione', 'By feature', 'Nach Funktion', 'Par fonction'],
            'AI_GOV.BY_DEPARTMENT' => ['Per reparto', 'By department', 'Nach Abteilung', 'Par département'],
            'AI_GOV.BY_USER' => ['Per utente', 'By user', 'Nach Benutzer', 'Par utilisateur'],
            'AI_GOV.BY_MODEL' => ['Per modello', 'By model', 'Nach Modell', 'Par modèle'],
            'AI_GOV.COL_NAME' => ['Voce', 'Item', 'Eintrag', 'Élément'],
            'AI_GOV.COL_TOKENS' => ['Token', 'Tokens', 'Tokens', 'Jetons'],
            'AI_GOV.COL_COST' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'AI_GOV.COL_REQUESTS' => ['Richieste', 'Requests', 'Anfragen', 'Requêtes'],
            'AI_GOV.BUDGET_PROGRESS' => ['Budget e soglie', 'Budgets and thresholds', 'Budgets und Schwellen', 'Budgets et seuils'],
            'AI_GOV.BUDGET_STATE_OK' => ['Nei limiti', 'Within limits', 'Im Rahmen', 'Dans les limites'],
            'AI_GOV.BUDGET_STATE_WARNING' => ['Soglia di allerta superata', 'Alert threshold reached', 'Warnschwelle erreicht', 'Seuil d\'alerte atteint'],
            'AI_GOV.BUDGET_STATE_EXCEEDED' => ['Budget esaurito', 'Budget exhausted', 'Budget aufgebraucht', 'Budget épuisé'],
            'AI_GOV.NO_BUDGETS' => ['Nessun budget definito.', 'No budget defined.', 'Kein Budget definiert.', 'Aucun budget défini.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function policy(): array
    {
        return [
            'AI_GOV.POLICY_TITLE' => ['Policy IA e redazione PII', 'AI policy & PII redaction', 'KI-Richtlinie & PII-Schwärzung', 'Politique IA et rédaction PII'],
            'AI_GOV.AI_ENABLED' => ['Elaborazione IA attiva per l\'azienda', 'AI processing enabled for the company', 'KI-Verarbeitung für das Unternehmen aktiv', 'Traitement IA activé pour l\'entreprise'],
            'AI_GOV.REDACTION_MODE' => ['Modalità di redazione', 'Redaction mode', 'Schwärzungsmodus', 'Mode de rédaction'],
            'AI_GOV.VAULT_TTL' => ['Durata del vault (secondi)', 'Vault lifetime (seconds)', 'Lebensdauer des Vaults (Sekunden)', 'Durée du coffre (secondes)'],
            'AI_GOV.VAULT_TTL_HINT' => ['La mappatura dei segnaposto vive solo in cache cifrata e viene distrutta dopo la risposta.', 'The placeholder mapping lives only in an encrypted cache and is destroyed after the answer.', 'Die Platzhalter-Zuordnung lebt nur in einem verschlüsselten Cache und wird nach der Antwort vernichtet.', 'La correspondance des espaces réservés ne vit que dans un cache chiffré et est détruite après la réponse.'],
            'AI_GOV.ZDR_ENFORCED' => ['Impone zero data retention sui modelli cloud', 'Enforce zero data retention on cloud models', 'Zero Data Retention bei Cloud-Modellen erzwingen', 'Imposer la zéro rétention sur les modèles cloud'],
            'AI_GOV.HITL_SECTION' => ['Revisione umana obbligatoria (AI Act art. 14, nLPD art. 21)', 'Mandatory human review (EU AI Act art. 14, nLPD art. 21)', 'Verbindliche menschliche Prüfung (EU-KI-VO Art. 14, nLPD Art. 21)', 'Revue humaine obligatoire (AI Act art. 14, nLPD art. 21)'],
            'AI_GOV.HITL_ACCOUNTING' => ['Registrazioni contabili', 'Accounting entries', 'Buchungen', 'Écritures comptables'],
            'AI_GOV.HITL_TAX' => ['Dichiarazioni fiscali', 'Tax filings', 'Steuererklärungen', 'Déclarations fiscales'],
            'AI_GOV.HITL_HR' => ['Decisioni HR', 'HR decisions', 'HR-Entscheidungen', 'Décisions RH'],
            'AI_GOV.DETECTORS' => ['Rilevatori di dati personali', 'Personal data detectors', 'Detektoren für personenbezogene Daten', 'Détecteurs de données personnelles'],
            'AI_GOV.DETECTORS_HINT' => ['Disattivare un rilevatore lascia quel tipo di dato in chiaro nel prompt.', 'Switching a detector off leaves that kind of data readable in the prompt.', 'Das Abschalten eines Detektors lässt diese Datenart im Prompt lesbar.', 'Désactiver un détecteur laisse ce type de donnée lisible dans le prompt.'],
            'AI_GOV.ALLOWED_REGIONS' => ['Regioni consentite', 'Allowed regions', 'Erlaubte Regionen', 'Régions autorisées'],
            'AI_GOV.CUSTOM_PATTERNS' => ['Espressioni personalizzate (una per riga, con delimitatori)', 'Custom patterns (one per line, with delimiters)', 'Eigene Muster (eines pro Zeile, mit Delimitern)', 'Motifs personnalisés (un par ligne, avec délimiteurs)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sandbox(): array
    {
        return [
            'AI_GOV.SANDBOX_TITLE' => ['Simulatore di redazione (sandbox DPO)', 'Redaction simulator (DPO sandbox)', 'Schwärzungssimulator (DPO-Sandbox)', 'Simulateur de rédaction (bac à sable DPO)'],
            'AI_GOV.SANDBOX_HINT' => ['Nessun modello viene chiamato e il testo non viene salvato.', 'No model is called and the text is not stored.', 'Es wird kein Modell aufgerufen und der Text nicht gespeichert.', 'Aucun modèle n\'est appelé et le texte n\'est pas conservé.'],
            'AI_GOV.SAMPLE_TEXT' => ['Testo di prova (fattura, scheda HR, documento finanziario)', 'Sample text (invoice, HR file, financial document)', 'Beispieltext (Rechnung, HR-Akte, Finanzdokument)', 'Texte d\'essai (facture, dossier RH, document financier)'],
            'AI_GOV.RUN' => ['Simula', 'Simulate', 'Simulieren', 'Simuler'],
            'AI_GOV.SENSITIVITY' => ['Classe di sensibilità', 'Sensitivity class', 'Sensitivitätsklasse', 'Classe de sensibilité'],
            'AI_GOV.FEATURE' => ['Funzione', 'Feature', 'Funktion', 'Fonction'],
            'AI_GOV.ACTION_CATEGORY' => ['Azione sui dati', 'Data action', 'Datenaktion', 'Action sur les données'],
            'AI_GOV.ORIGINAL' => ['Originale', 'Original', 'Original', 'Original'],
            'AI_GOV.REDACTED' => ['Prompt redatto', 'Redacted prompt', 'Geschwärzter Prompt', 'Prompt rédigé'],
            'AI_GOV.DETECTED_ENTITIES' => ['Dati personali rilevati', 'Personal data detected', 'Erkannte personenbezogene Daten', 'Données personnelles détectées'],
            'AI_GOV.NO_ENTITIES' => ['Nessun dato personale rilevato.', 'No personal data detected.', 'Keine personenbezogenen Daten erkannt.', 'Aucune donnée personnelle détectée.'],
            'AI_GOV.OCCURRENCES' => ['Occorrenze', 'Occurrences', 'Vorkommen', 'Occurrences'],
            'AI_GOV.TOKEN' => ['Segnaposto', 'Placeholder', 'Platzhalter', 'Espace réservé'],
            'AI_GOV.ROUTE' => ['Rotta scelta', 'Chosen route', 'Gewählte Route', 'Route choisie'],
            'AI_GOV.ROUTE_ALLOWED' => ['Rotta conforme disponibile', 'Compliant route available', 'Konforme Route verfügbar', 'Route conforme disponible'],
            'AI_GOV.ROUTE_BLOCKED' => ['Nessuna rotta conforme: la richiesta sarebbe bloccata.', 'No compliant route: the request would be blocked.', 'Keine konforme Route: die Anfrage würde blockiert.', 'Aucune route conforme : la requête serait bloquée.'],
            'AI_GOV.SOVEREIGN' => ['Sovrana', 'Sovereign', 'Souverän', 'Souveraine'],
            'AI_GOV.NOT_SOVEREIGN' => ['Cloud non sovrana', 'Non sovereign cloud', 'Nicht souveräne Cloud', 'Cloud non souveraine'],
            'AI_GOV.HITL_WOULD_REQUIRE' => ['Il risultato richiederebbe la revisione umana.', 'The result would require a human review.', 'Das Ergebnis würde eine menschliche Prüfung erfordern.', 'Le résultat exigerait une revue humaine.'],
            'AI_GOV.MODEL' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'AI_GOV.PROVIDER' => ['Provider', 'Provider', 'Anbieter', 'Fournisseur'],
            'AI_GOV.REGION' => ['Regione', 'Region', 'Region', 'Région'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function routing(): array
    {
        return [
            'AI_GOV.ROUTING_TITLE' => ['Matrice del router LLM sovrano', 'Sovereign LLM router matrix', 'Matrix des souveränen LLM-Routers', 'Matrice du routeur LLM souverain'],
            'AI_GOV.ROUTING_HINT' => ['I dati riservati e ristretti raggiungono solo modelli on-premise o regioni CH/UE con zero data retention; senza rotta conforme la richiesta è bloccata.', 'Confidential and restricted data only reach on-premise models or CH/EU regions with zero data retention; without a compliant route the request is blocked.', 'Vertrauliche und eingeschränkte Daten erreichen nur On-Premise-Modelle oder CH/EU-Regionen mit Zero Data Retention; ohne konforme Route wird die Anfrage blockiert.', 'Les données confidentielles et restreintes n\'atteignent que des modèles sur site ou des régions CH/UE avec zéro rétention ; sans route conforme la requête est bloquée.'],
            'AI_GOV.COL_CLASS' => ['Classe', 'Class', 'Klasse', 'Classe'],
            'AI_GOV.COL_FEATURE' => ['Funzione', 'Feature', 'Funktion', 'Fonction'],
            'AI_GOV.COL_PRIMARY' => ['Primario', 'Primary', 'Primär', 'Principal'],
            'AI_GOV.COL_FALLBACK' => ['Fallback', 'Fallback', 'Fallback', 'Repli'],
            'AI_GOV.COL_MODEL' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'AI_GOV.COL_REGION' => ['Regione', 'Region', 'Region', 'Région'],
            'AI_GOV.COL_SOVEREIGNTY' => ['Sovranità', 'Sovereignty', 'Souveränität', 'Souveraineté'],
            'AI_GOV.COL_STATE' => ['Stato', 'State', 'Status', 'État'],
            'AI_GOV.ALL_FEATURES' => ['Tutte le funzioni', 'All features', 'Alle Funktionen', 'Toutes les fonctions'],
            'AI_GOV.ADD_RULE' => ['Aggiungi regola', 'Add rule', 'Regel hinzufügen', 'Ajouter une règle'],
            'AI_GOV.EDIT_RULE' => ['Modifica regola', 'Edit rule', 'Regel bearbeiten', 'Modifier la règle'],
            'AI_GOV.PRIMARY_PROVIDER' => ['Provider primario', 'Primary provider', 'Primärer Anbieter', 'Fournisseur principal'],
            'AI_GOV.FALLBACK_PROVIDER' => ['Provider di fallback', 'Fallback provider', 'Fallback-Anbieter', 'Fournisseur de repli'],
            'AI_GOV.ENDPOINT' => ['Endpoint', 'Endpoint', 'Endpunkt', 'Point d\'accès'],
            'AI_GOV.LOCAL_INFRA' => ['Esegue su infrastruttura aziendale (on-premise)', 'Runs on company infrastructure (on-premise)', 'Läuft auf Unternehmensinfrastruktur (On-Premise)', 'Fonctionne sur l\'infrastructure de l\'entreprise (sur site)'],
            'AI_GOV.ZDR' => ['Zero data retention', 'Zero data retention', 'Zero Data Retention', 'Zéro rétention des données'],
            'AI_GOV.API_KEY' => ['Chiave API', 'API key', 'API-Schlüssel', 'Clé API'],
            'AI_GOV.API_KEY_HINT' => ['Salvata cifrata e mai mostrata; lasciare vuoto per mantenere quella esistente.', 'Stored encrypted and never shown; leave empty to keep the existing one.', 'Verschlüsselt gespeichert und nie angezeigt; leer lassen, um den bestehenden zu behalten.', 'Stockée chiffrée et jamais affichée ; laisser vide pour conserver l\'existante.'],
            'AI_GOV.HAS_KEY' => ['Chiave presente', 'Key stored', 'Schlüssel vorhanden', 'Clé présente'],
            'AI_GOV.MAX_TOKENS' => ['Token massimi per richiesta', 'Max tokens per request', 'Maximale Tokens pro Anfrage', 'Jetons maximum par requête'],
            'AI_GOV.TEMPERATURE_CAP' => ['Temperatura massima', 'Temperature cap', 'Maximale Temperatur', 'Température maximale'],
            'AI_GOV.TEST_CONNECTION' => ['Prova connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'AI_GOV.TEST_OK' => ['Connessione riuscita ({ms} ms).', 'Connection succeeded ({ms} ms).', 'Verbindung erfolgreich ({ms} ms).', 'Connexion réussie ({ms} ms).'],
            'AI_GOV.TEST_FAILED' => ['Connessione non riuscita ({error}).', 'Connection failed ({error}).', 'Verbindung fehlgeschlagen ({error}).', 'Connexion échouée ({error}).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function budgets(): array
    {
        return [
            'AI_GOV.BUDGETS_TITLE' => ['Budget token e allerte', 'Token budgets & alerts', 'Token-Budgets & Warnungen', 'Budgets de jetons et alertes'],
            'AI_GOV.ADD_BUDGET' => ['Nuovo budget', 'New budget', 'Neues Budget', 'Nouveau budget'],
            'AI_GOV.EDIT_BUDGET' => ['Modifica budget', 'Edit budget', 'Budget bearbeiten', 'Modifier le budget'],
            'AI_GOV.COL_SCOPE' => ['Ambito', 'Scope', 'Geltungsbereich', 'Périmètre'],
            'AI_GOV.COL_TOKEN_LIMIT' => ['Limite token / mese', 'Token limit / month', 'Token-Limit / Monat', 'Limite de jetons / mois'],
            'AI_GOV.COL_COST_LIMIT' => ['Limite di costo / mese', 'Cost limit / month', 'Kostenlimit / Monat', 'Limite de coût / mois'],
            'AI_GOV.COL_USAGE' => ['Utilizzo', 'Usage', 'Nutzung', 'Utilisation'],
            'AI_GOV.TOKEN_LIMIT' => ['Limite mensile di token', 'Monthly token limit', 'Monatliches Token-Limit', 'Limite mensuelle de jetons'],
            'AI_GOV.COST_LIMIT' => ['Limite mensile di costo', 'Monthly cost limit', 'Monatliches Kostenlimit', 'Limite mensuelle de coût'],
            'AI_GOV.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'AI_GOV.ALERT_THRESHOLD' => ['Soglia di allerta (%)', 'Alert threshold (%)', 'Warnschwelle (%)', 'Seuil d\'alerte (%)'],
            'AI_GOV.HARD_CAP' => ['Blocco rigido al 100%', 'Hard cap at 100%', 'Hartes Limit bei 100 %', 'Plafond strict à 100 %'],
            'AI_GOV.USER_ID' => ['Utente (ID)', 'User (ID)', 'Benutzer (ID)', 'Utilisateur (ID)'],
            'AI_GOV.DEPARTMENT_ID' => ['Reparto (ID)', 'Department (ID)', 'Abteilung (ID)', 'Département (ID)'],
            'AI_GOV.UNLIMITED' => ['Illimitato', 'Unlimited', 'Unbegrenzt', 'Illimité'],
            'AI_GOV.A_LIMIT_IS_REQUIRED' => ['Indicare almeno un limite di token o di costo.', 'Enter at least a token or a cost limit.', 'Mindestens ein Token- oder Kostenlimit angeben.', 'Indiquez au moins une limite de jetons ou de coût.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function audit(): array
    {
        return [
            'AI_GOV.AUDIT_TITLE' => ['Registro di trasparenza e coda HITL', 'Transparency register & HITL queue', 'Transparenzregister & HITL-Warteschlange', 'Registre de transparence et file HITL'],
            'AI_GOV.AUDIT_HINT' => ['Registro immutabile con catena di hash (AI Act UE, nLPD). Contiene solo conteggi e anteprime redatte, mai dati personali.', 'Immutable register with a hash chain (EU AI Act, nLPD). It holds only counts and redacted previews, never personal data.', 'Unveränderliches Register mit Hash-Kette (EU-KI-VO, nLPD). Es enthält nur Zählungen und geschwärzte Vorschauen, nie personenbezogene Daten.', 'Registre immuable avec chaîne de hachage (AI Act UE, nLPD). Il ne contient que des comptages et des aperçus rédigés, jamais de données personnelles.'],
            'AI_GOV.COL_WHEN' => ['Data e ora', 'Date and time', 'Datum und Zeit', 'Date et heure'],
            'AI_GOV.COL_USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'AI_GOV.COL_ROUTE' => ['Rotta', 'Route', 'Route', 'Route'],
            'AI_GOV.COL_PII' => ['Dati personali', 'Personal data', 'Personenbezogene Daten', 'Données personnelles'],
            'AI_GOV.COL_STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'AI_GOV.COL_HITL' => ['Revisione', 'Review', 'Prüfung', 'Revue'],
            'AI_GOV.FILTER_STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'AI_GOV.FILTER_HITL' => ['Revisione', 'Review', 'Prüfung', 'Revue'],
            'AI_GOV.FILTER_FEATURE' => ['Funzione', 'Feature', 'Funktion', 'Fonction'],
            'AI_GOV.SEARCH' => ['Cerca per ID di correlazione', 'Search by correlation ID', 'Nach Korrelations-ID suchen', 'Rechercher par ID de corrélation'],
            'AI_GOV.EXPORT' => ['Esporta (CSV)', 'Export (CSV)', 'Exportieren (CSV)', 'Exporter (CSV)'],
            'AI_GOV.VERIFY_CHAIN' => ['Verifica catena di hash', 'Verify hash chain', 'Hash-Kette prüfen', 'Vérifier la chaîne de hachage'],
            'AI_GOV.CHAIN_OK' => ['Catena integra: {count} record verificati.', 'Chain intact: {count} records verified.', 'Kette intakt: {count} Einträge geprüft.', 'Chaîne intègre : {count} enregistrements vérifiés.'],
            'AI_GOV.CHAIN_BROKEN' => ['Catena interrotta al record {sequence}.', 'Chain broken at record {sequence}.', 'Kette unterbrochen bei Eintrag {sequence}.', 'Chaîne rompue à l\'enregistrement {sequence}.'],
            'AI_GOV.INTEGRITY_OK' => ['Integro', 'Intact', 'Intakt', 'Intègre'],
            'AI_GOV.INTEGRITY_BAD' => ['Alterato', 'Tampered', 'Verändert', 'Altéré'],
            'AI_GOV.DETAIL_TITLE' => ['Dettaglio esecuzione IA', 'AI execution detail', 'Details der KI-Ausführung', 'Détail de l\'exécution IA'],
            'AI_GOV.PROMPT_PREVIEW' => ['Prompt redatto', 'Redacted prompt', 'Geschwärzter Prompt', 'Prompt rédigé'],
            'AI_GOV.RESPONSE_PREVIEW' => ['Risposta redatta', 'Redacted response', 'Geschwärzte Antwort', 'Réponse rédigée'],
            'AI_GOV.PII_SUMMARY' => ['Dati personali per tipo', 'Personal data by kind', 'Personenbezogene Daten nach Art', 'Données personnelles par type'],
            'AI_GOV.LATENCY' => ['Latenza (ms)', 'Latency (ms)', 'Latenz (ms)', 'Latence (ms)'],
            'AI_GOV.SEQUENCE' => ['Posizione nella catena', 'Chain position', 'Position in der Kette', 'Position dans la chaîne'],
            'AI_GOV.HASH' => ['Hash del record', 'Record hash', 'Eintrags-Hash', 'Hachage de l\'enregistrement'],
            'AI_GOV.PREVIOUS_HASH' => ['Hash precedente', 'Previous hash', 'Vorheriger Hash', 'Hachage précédent'],
            'AI_GOV.CORRELATION' => ['ID di correlazione', 'Correlation ID', 'Korrelations-ID', 'ID de corrélation'],
            'AI_GOV.SOVEREIGN_PROOF' => ['Prova di sovranità', 'Sovereignty proof', 'Souveränitätsnachweis', 'Preuve de souveraineté'],
            'AI_GOV.HITL_QUEUE' => ['Solo in attesa di revisione', 'Pending review only', 'Nur ausstehende Prüfungen', 'En attente de revue uniquement'],
            'AI_GOV.APPROVE' => ['Approva', 'Approve', 'Freigeben', 'Approuver'],
            'AI_GOV.REJECT' => ['Respingi', 'Reject', 'Ablehnen', 'Rejeter'],
            'AI_GOV.REVIEW_NOTES' => ['Note della revisione', 'Review notes', 'Prüfnotizen', 'Notes de revue'],
            'AI_GOV.NOTES_REQUIRED' => ['Le note sono obbligatorie per respingere.', 'Notes are required to reject.', 'Zum Ablehnen sind Notizen erforderlich.', 'Les notes sont obligatoires pour rejeter.'],
            'AI_GOV.REVIEWED_BY' => ['Revisore', 'Reviewer', 'Prüfende Person', 'Réviseur'],
            'AI_GOV.APPROVED_DONE' => ['Risultato approvato.', 'Result approved.', 'Ergebnis freigegeben.', 'Résultat approuvé.'],
            'AI_GOV.REJECTED_DONE' => ['Risultato respinto.', 'Result rejected.', 'Ergebnis abgelehnt.', 'Résultat rejeté.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function optOuts(): array
    {
        return [
            'AI_GOV.OPT_OUTS_TITLE' => ['Registro delle opposizioni al trattamento IA', 'AI processing opt-out registry', 'Register der Widersprüche gegen KI-Verarbeitung', 'Registre des oppositions au traitement IA'],
            'AI_GOV.OPT_OUTS_HINT' => ['L\'opposizione è efficace subito: le richieste che riguardano il soggetto vengono bloccate.', 'An opt-out is effective immediately: requests that involve the subject are blocked.', 'Ein Widerspruch gilt sofort: Anfragen, die das Subjekt betreffen, werden blockiert.', 'L\'opposition est effective immédiatement : les requêtes concernant le sujet sont bloquées.'],
            'AI_GOV.ADD_OPT_OUT' => ['Registra opposizione', 'Register opt-out', 'Widerspruch erfassen', 'Enregistrer une opposition'],
            'AI_GOV.SUBJECT_TYPE' => ['Tipo di soggetto', 'Subject type', 'Subjekttyp', 'Type de sujet'],
            'AI_GOV.SUBJECT_ID' => ['ID del soggetto', 'Subject ID', 'Subjekt-ID', 'ID du sujet'],
            'AI_GOV.REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'AI_GOV.OPTED_OUT_AT' => ['Opposizione del', 'Opted out on', 'Widerspruch am', 'Opposition du'],
            'AI_GOV.REVOKED_AT' => ['Revocata il', 'Revoked on', 'Widerrufen am', 'Révoquée le'],
            'AI_GOV.REVOKE' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'AI_GOV.ACTIVE_ONLY' => ['Solo attive', 'Active only', 'Nur aktive', 'Actives uniquement'],
            'AI_GOV.SELF_TITLE' => ['Le mie preferenze IA', 'My AI preferences', 'Meine KI-Einstellungen', 'Mes préférences IA'],
            'AI_GOV.SELF_HINT' => ['Puoi opporti in qualsiasi momento all\'elaborazione IA delle tue richieste.', 'You can object at any time to the AI processing of your requests.', 'Sie können der KI-Verarbeitung Ihrer Anfragen jederzeit widersprechen.', 'Vous pouvez vous opposer à tout moment au traitement IA de vos requêtes.'],
            'AI_GOV.TOGGLE_LABEL' => ['Escludi dall\'elaborazione IA', 'Exclude from AI processing', 'Von der KI-Verarbeitung ausnehmen', 'Exclure du traitement IA'],
            'AI_GOV.TOGGLE_ON' => ['Escluso dall\'IA', 'Excluded from AI', 'Von KI ausgenommen', 'Exclu de l\'IA'],
            'AI_GOV.TOGGLE_OFF' => ['Elaborazione IA consentita', 'AI processing allowed', 'KI-Verarbeitung erlaubt', 'Traitement IA autorisé'],
            'AI_GOV.TOGGLE_ERROR' => ['Impossibile aggiornare la preferenza IA.', 'The AI preference could not be updated.', 'Die KI-Einstellung konnte nicht aktualisiert werden.', 'Impossible de mettre à jour la préférence IA.'],
        ];
    }
}
