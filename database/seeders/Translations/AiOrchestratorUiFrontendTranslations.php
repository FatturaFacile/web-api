<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the AI Control Plane and Model Router (Mod 119 / issue #365): the data sovereignty and budget card, the task capability
 * router with its connection tests and the PII guardrail switch, and the token, cost and privacy telemetry dashboard.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (AI, API, PII, AHV, CF, P.IVA, UID, IBAN, GDPR, nLPD, RAG) stay untranslated. Placeholders are written {name}. The
 * enumeration labels are the AI_ORCH.V.* keys; the texts of the API (errors) come from the lang/ai_orchestrator.php files.
 */
final class AiOrchestratorUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::values(),
            self::sovereignty(),
            self::matrix(),
            self::telemetry(),
            self::feedback(),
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
            'AI_ORCH.NAV' => ['Control plane AI', 'AI control plane', 'KI-Kontrollebene', 'Plan de contrôle IA'],
            'AI_ORCH.TITLE' => ['Control plane AI e router dei modelli', 'AI control plane and model router', 'KI-Kontrollebene und Modell-Router', 'Plan de contrôle IA et routeur de modèles'],
            'AI_ORCH.SUBTITLE' => ['Scegli per ogni funzione il modello, la sede dei dati, il budget e le protezioni della privacy.', 'Choose the model, the data location, the budget and the privacy safeguards of every function.', 'Wählen Sie für jede Funktion das Modell, den Datenstandort, das Budget und die Datenschutzmassnahmen.', 'Choisissez pour chaque fonction le modèle, l’emplacement des données, le budget et les protections de la vie privée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'AI_ORCH.V.capability.ChatCopilot' => ['Chat e Copilot', 'Chat and Copilot', 'Chat und Copilot', 'Chat et Copilot'],
            'AI_ORCH.V.capability.DocumentVisionOcr' => ['Lettura documenti (visione/OCR)', 'Document reading (vision/OCR)', 'Dokumentenerkennung (Vision/OCR)', 'Lecture de documents (vision/OCR)'],
            'AI_ORCH.V.capability.TextEmbeddingsRag' => ['Embedding di testo e ricerca RAG', 'Text embeddings and RAG search', 'Text-Embeddings und RAG-Suche', 'Embeddings de texte et recherche RAG'],
            'AI_ORCH.V.capability.CodeAndFormulaGeneration' => ['Generazione di formule e codice', 'Formula and code generation', 'Formel- und Codegenerierung', 'Génération de formules et de code'],
            'AI_ORCH.V.capability.AnomalyClassification' => ['Classificazione delle anomalie', 'Anomaly classification', 'Anomalie-Klassifizierung', 'Classification des anomalies'],
            'AI_ORCH.V.provider.GoogleGemini' => ['Google Gemini', 'Google Gemini', 'Google Gemini', 'Google Gemini'],
            'AI_ORCH.V.provider.OpenAi' => ['OpenAI', 'OpenAI', 'OpenAI', 'OpenAI'],
            'AI_ORCH.V.provider.GitHubCopilotModels' => ['GitHub Copilot Models', 'GitHub Copilot Models', 'GitHub Copilot Models', 'GitHub Copilot Models'],
            'AI_ORCH.V.provider.AnthropicClaude' => ['Anthropic Claude', 'Anthropic Claude', 'Anthropic Claude', 'Anthropic Claude'],
            'AI_ORCH.V.provider.LocalOllama' => ['Ollama (server locale)', 'Ollama (local server)', 'Ollama (lokaler Server)', 'Ollama (serveur local)'],
            'AI_ORCH.V.provider.LocalVllm' => ['vLLM (server locale)', 'vLLM (local server)', 'vLLM (lokaler Server)', 'vLLM (serveur local)'],
            'AI_ORCH.V.mode.CloudAllowed' => ['Cloud consentito', 'Cloud allowed', 'Cloud erlaubt', 'Cloud autorisé'],
            'AI_ORCH.V.mode.EuChRegionOnly' => ['Solo regione UE/CH', 'EU/CH region only', 'Nur Region EU/CH', 'Région UE/CH uniquement'],
            'AI_ORCH.V.mode.StrictLocalOnPremiseOnly' => ['Solo locale (on-premise)', 'Strictly local (on-premise)', 'Ausschliesslich lokal (On-Premise)', 'Strictement local (sur site)'],
            'AI_ORCH.V.status.Success' => ['Riuscita', 'Success', 'Erfolgreich', 'Réussie'],
            'AI_ORCH.V.status.DegradedLocal' => ['Passata al modello locale', 'Degraded to local model', 'Auf lokales Modell umgestellt', 'Basculée sur le modèle local'],
            'AI_ORCH.V.status.FallbackSuccess' => ['Riuscita con il fallback', 'Succeeded on the fallback', 'Über den Fallback erfolgreich', 'Réussie via le secours'],
            'AI_ORCH.V.status.BlockedBudget' => ['Bloccata dal budget', 'Blocked by the budget', 'Durch das Budget blockiert', 'Bloquée par le budget'],
            'AI_ORCH.V.status.BlockedResidency' => ['Bloccata dalla residenza dei dati', 'Blocked by data residency', 'Durch die Datenresidenz blockiert', 'Bloquée par la résidence des données'],
            'AI_ORCH.V.status.Failed' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sovereignty(): array
    {
        return [
            'AI_ORCH.UI.sovereignty.title' => ['Sovranità dei dati e budget', 'Data sovereignty and budget', 'Datensouveränität und Budget', 'Souveraineté des données et budget'],
            'AI_ORCH.UI.sovereignty.subtitle' => ['La modalità scelta vale per tutte le funzioni: nessun dato lascia il perimetro che hai deciso.', 'The chosen mode applies to every function: no data leaves the perimeter you decided.', 'Der gewählte Modus gilt für alle Funktionen: Keine Daten verlassen den von Ihnen festgelegten Bereich.', 'Le mode choisi s’applique à toutes les fonctions : aucune donnée ne quitte le périmètre que vous avez décidé.'],
            'AI_ORCH.UI.sovereignty.nlpd' => ['nLPD art. 16 (Svizzera)', 'nLPD art. 16 (Switzerland)', 'nDSG Art. 16 (Schweiz)', 'nLPD art. 16 (Suisse)'],
            'AI_ORCH.UI.sovereignty.gdpr' => ['GDPR capo V (UE)', 'GDPR chapter V (EU)', 'DSGVO Kapitel V (EU)', 'RGPD chapitre V (UE)'],
            'AI_ORCH.UI.sovereignty.level.CloudAllowed' => ['Trasferimento all’estero da valutare', 'Cross-border transfer to be assessed', 'Grenzüberschreitende Übermittlung zu prüfen', 'Transfert transfrontalier à évaluer'],
            'AI_ORCH.UI.sovereignty.level.EuChRegionOnly' => ['Dati trattati in UE/Svizzera', 'Data processed in the EU/Switzerland', 'Daten werden in der EU/Schweiz verarbeitet', 'Données traitées dans l’UE/en Suisse'],
            'AI_ORCH.UI.sovereignty.level.StrictLocalOnPremiseOnly' => ['Nessun dato esce dalla tua rete', 'No data leaves your network', 'Keine Daten verlassen Ihr Netzwerk', 'Aucune donnée ne quitte votre réseau'],
            'AI_ORCH.UI.sovereignty.modeLabel' => ['Residenza dei dati', 'Data residency', 'Datenresidenz', 'Résidence des données'],
            'AI_ORCH.UI.sovereignty.help.CloudAllowed' => ['Tutti i provider sono consentiti. L’anonimizzazione PII protegge i dati prima di ogni chiamata cloud.', 'Every provider is allowed. PII scrubbing protects the data before each cloud call.', 'Alle Anbieter sind erlaubt. Die PII-Anonymisierung schützt die Daten vor jedem Cloud-Aufruf.', 'Tous les fournisseurs sont autorisés. L’anonymisation des PII protège les données avant chaque appel cloud.'],
            'AI_ORCH.UI.sovereignty.help.EuChRegionOnly' => ['I provider cloud sono consentiti solo con un endpoint regionale UE/CH esplicito; i server locali sempre.', 'Cloud providers are allowed only with an explicit EU/CH regional endpoint; local servers always.', 'Cloud-Anbieter sind nur mit einem expliziten regionalen EU/CH-Endpunkt erlaubt; lokale Server immer.', 'Les fournisseurs cloud ne sont autorisés qu’avec un point de terminaison régional UE/CH explicite ; les serveurs locaux toujours.'],
            'AI_ORCH.UI.sovereignty.help.StrictLocalOnPremiseOnly' => ['Solo Ollama e vLLM sul tuo hardware. Ogni provider cloud è bloccato al salvataggio e a ogni chiamata.', 'Only Ollama and vLLM on your own hardware. Every cloud provider is blocked on save and on every call.', 'Nur Ollama und vLLM auf Ihrer eigenen Hardware. Jeder Cloud-Anbieter wird beim Speichern und bei jedem Aufruf blockiert.', 'Uniquement Ollama et vLLM sur votre propre matériel. Tout fournisseur cloud est bloqué à l’enregistrement et à chaque appel.'],
            'AI_ORCH.UI.sovereignty.conflicts' => ['Modalità non applicabile: queste funzioni usano ancora un provider non consentito', 'Mode cannot be applied: these functions still use a provider it does not allow', 'Modus nicht anwendbar: Diese Funktionen nutzen noch einen nicht erlaubten Anbieter', 'Mode inapplicable : ces fonctions utilisent encore un fournisseur qu’il n’autorise pas'],
            'AI_ORCH.UI.sovereignty.apply' => ['Applica a tutte le funzioni', 'Apply to every function', 'Auf alle Funktionen anwenden', 'Appliquer à toutes les fonctions'],
            'AI_ORCH.UI.budget.title' => ['Budget mensile AI', 'Monthly AI budget', 'Monatliches KI-Budget', 'Budget mensuel IA'],
            'AI_ORCH.UI.budget.noCap' => ['Nessun limite', 'No limit', 'Kein Limit', 'Aucune limite'],
            'AI_ORCH.UI.budget.degrade' => ['Passa al modello locale al raggiungimento del limite', 'Switch to the local model when the cap is reached', 'Bei Erreichen des Limits auf das lokale Modell wechseln', 'Basculer sur le modèle local à l’atteinte du plafond'],
            'AI_ORCH.UI.budget.degradeHelp' => ['Senza un server Ollama o vLLM configurato le richieste cloud vengono bloccate (HTTP 402) fino al mese successivo.', 'Without a configured Ollama or vLLM server, cloud requests are blocked (HTTP 402) until next month.', 'Ohne konfigurierten Ollama- oder vLLM-Server werden Cloud-Anfragen bis zum nächsten Monat blockiert (HTTP 402).', 'Sans serveur Ollama ou vLLM configuré, les requêtes cloud sont bloquées (HTTP 402) jusqu’au mois suivant.'],
            'AI_ORCH.UI.budget.spent' => ['Speso questo mese: {spent} su {cap}', 'Spent this month: {spent} of {cap}', 'Diesen Monat ausgegeben: {spent} von {cap}', 'Dépensé ce mois-ci : {spent} sur {cap}'],
            'AI_ORCH.UI.budget.exceeded' => ['Limite raggiunto: le richieste cloud sono deviate o bloccate.', 'Cap reached: cloud requests are redirected or blocked.', 'Limit erreicht: Cloud-Anfragen werden umgeleitet oder blockiert.', 'Plafond atteint : les requêtes cloud sont redirigées ou bloquées.'],
            'AI_ORCH.UI.budget.save' => ['Salva il budget', 'Save the budget', 'Budget speichern', 'Enregistrer le budget'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function matrix(): array
    {
        return [
            'AI_ORCH.UI.matrix.title' => ['Router delle funzioni AI', 'AI function router', 'Router der KI-Funktionen', 'Routeur des fonctions IA'],
            'AI_ORCH.UI.matrix.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'AI_ORCH.UI.matrix.inactive' => ['Non attiva', 'Inactive', 'Inaktiv', 'Inactive'],
            'AI_ORCH.UI.matrix.notConfigured' => ['Da configurare', 'Not configured', 'Nicht konfiguriert', 'Non configurée'],
            'AI_ORCH.UI.capability.help.ChatCopilot' => ['Risposte del Copilot e assistente conversazionale.', 'Copilot answers and the conversational assistant.', 'Copilot-Antworten und Gesprächsassistent.', 'Réponses du Copilot et assistant conversationnel.'],
            'AI_ORCH.UI.capability.help.DocumentVisionOcr' => ['Lettura di fatture e documenti da immagini e PDF. I pixel non si possono anonimizzare: per dati sensibili scegli un modello locale.', 'Reading invoices and documents from images and PDFs. Pixels cannot be anonymised: choose a local model for sensitive data.', 'Auslesen von Rechnungen und Dokumenten aus Bildern und PDFs. Pixel lassen sich nicht anonymisieren: Wählen Sie für sensible Daten ein lokales Modell.', 'Lecture de factures et de documents à partir d’images et de PDF. Les pixels ne peuvent pas être anonymisés : choisissez un modèle local pour les données sensibles.'],
            'AI_ORCH.UI.capability.help.TextEmbeddingsRag' => ['Vettori per la ricerca nella conoscenza aziendale. Claude non offre embedding.', 'Vectors for the search in the company knowledge. Claude offers no embeddings.', 'Vektoren für die Suche im Unternehmenswissen. Claude bietet keine Embeddings an.', 'Vecteurs pour la recherche dans les connaissances de l’entreprise. Claude ne propose pas d’embeddings.'],
            'AI_ORCH.UI.capability.help.CodeAndFormulaGeneration' => ['Formule, regole e template generati dal modello.', 'Formulas, rules and templates generated by the model.', 'Vom Modell erzeugte Formeln, Regeln und Vorlagen.', 'Formules, règles et modèles générés par le modèle.'],
            'AI_ORCH.UI.capability.help.AnomalyClassification' => ['Classificazione di anomalie e segnali antifrode.', 'Classification of anomalies and anti-fraud signals.', 'Klassifizierung von Anomalien und Betrugssignalen.', 'Classification des anomalies et des signaux antifraude.'],
            'AI_ORCH.UI.route.primary' => ['Percorso principale', 'Primary route', 'Primäre Route', 'Route principale'],
            'AI_ORCH.UI.route.fallback' => ['Percorso di fallback', 'Fallback route', 'Fallback-Route', 'Route de secours'],
            'AI_ORCH.UI.route.noFallback' => ['Nessun fallback', 'No fallback', 'Kein Fallback', 'Pas de secours'],
            'AI_ORCH.UI.field.provider' => ['Provider', 'Provider', 'Anbieter', 'Fournisseur'],
            'AI_ORCH.UI.field.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'AI_ORCH.UI.field.endpoint' => ['URL dell’endpoint (opzionale per il cloud)', 'Endpoint URL (optional for the cloud)', 'Endpunkt-URL (für die Cloud optional)', 'URL du point de terminaison (facultative pour le cloud)'],
            'AI_ORCH.UI.field.apiKey' => ['Chiave API', 'API key', 'API-Schlüssel', 'Clé API'],
            'AI_ORCH.UI.field.apiKeyPlaceholder' => ['Inserisci per sostituire la chiave', 'Enter to replace the key', 'Zum Ersetzen des Schlüssels eingeben', 'Saisir pour remplacer la clé'],
            'AI_ORCH.UI.field.apiKeyStored' => ['Chiave salvata (cifrata) {last4}', 'Key stored (encrypted) {last4}', 'Schlüssel gespeichert (verschlüsselt) {last4}', 'Clé enregistrée (chiffrée) {last4}'],
            'AI_ORCH.UI.field.removeKey' => ['Rimuovi la chiave', 'Remove the key', 'Schlüssel entfernen', 'Supprimer la clé'],
            'AI_ORCH.UI.field.active' => ['Funzione attiva', 'Function active', 'Funktion aktiv', 'Fonction active'],
            'AI_ORCH.UI.test.button' => ['Prova la connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'AI_ORCH.UI.test.ok' => ['Connessione riuscita in {latency} ms: il modello {model} è disponibile.', 'Connection succeeded in {latency} ms: the model {model} is available.', 'Verbindung in {latency} ms erfolgreich: Das Modell {model} ist verfügbar.', 'Connexion réussie en {latency} ms : le modèle {model} est disponible.'],
            'AI_ORCH.UI.test.failed' => ['Connessione non riuscita ({latency} ms)', 'Connection failed ({latency} ms)', 'Verbindung fehlgeschlagen ({latency} ms)', 'Échec de la connexion ({latency} ms)'],
            'AI_ORCH.UI.test.refused' => ['Test non eseguito', 'Test not run', 'Test nicht ausgeführt', 'Test non exécuté'],
            'AI_ORCH.UI.pii.toggle' => ['Anonimizza i dati personali prima delle chiamate cloud', 'Scrub personal data before cloud calls', 'Personenbezogene Daten vor Cloud-Aufrufen anonymisieren', 'Anonymiser les données personnelles avant les appels cloud'],
            'AI_ORCH.UI.pii.help' => ['Gli identificativi diventano segnaposto reversibili: il modello non li vede e la risposta torna con i valori originali.', 'Identifiers become reversible placeholders: the model never sees them and the answer comes back with the original values.', 'Kennungen werden zu umkehrbaren Platzhaltern: Das Modell sieht sie nie, und die Antwort kommt mit den Originalwerten zurück.', 'Les identifiants deviennent des marqueurs réversibles : le modèle ne les voit jamais et la réponse revient avec les valeurs d’origine.'],
            'AI_ORCH.UI.pii.off' => ['Anonimizzazione disattivata: i dati personali possono raggiungere il provider cloud', 'Scrubbing off: personal data may reach the cloud provider', 'Anonymisierung aus: Personenbezogene Daten können den Cloud-Anbieter erreichen', 'Anonymisation désactivée : les données personnelles peuvent atteindre le fournisseur cloud'],
            'AI_ORCH.UI.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'AI_ORCH.UI.issue.title' => ['Prima di salvare', 'Before saving', 'Vor dem Speichern', 'Avant d’enregistrer'],
            'AI_ORCH.UI.issue.model' => ['Indica il modello.', 'Enter the model.', 'Geben Sie das Modell an.', 'Indiquez le modèle.'],
            'AI_ORCH.UI.issue.primaryResidency' => ['Il provider principale non è consentito dalla modalità di residenza.', 'The primary provider is not allowed by the residency mode.', 'Der primäre Anbieter ist im Residenz-Modus nicht erlaubt.', 'Le fournisseur principal n’est pas autorisé par le mode de résidence.'],
            'AI_ORCH.UI.issue.primaryRegionalEndpoint' => ['Il provider principale richiede un endpoint regionale UE/CH.', 'The primary provider needs an EU/CH regional endpoint.', 'Der primäre Anbieter benötigt einen regionalen EU/CH-Endpunkt.', 'Le fournisseur principal nécessite un point de terminaison régional UE/CH.'],
            'AI_ORCH.UI.issue.primaryKey' => ['Il provider principale richiede una chiave API.', 'The primary provider needs an API key.', 'Der primäre Anbieter benötigt einen API-Schlüssel.', 'Le fournisseur principal nécessite une clé API.'],
            'AI_ORCH.UI.issue.fallbackResidency' => ['Il provider di fallback non è consentito dalla modalità di residenza.', 'The fallback provider is not allowed by the residency mode.', 'Der Fallback-Anbieter ist im Residenz-Modus nicht erlaubt.', 'Le fournisseur de secours n’est pas autorisé par le mode de résidence.'],
            'AI_ORCH.UI.issue.fallbackRegionalEndpoint' => ['Il provider di fallback richiede un endpoint regionale UE/CH.', 'The fallback provider needs an EU/CH regional endpoint.', 'Der Fallback-Anbieter benötigt einen regionalen EU/CH-Endpunkt.', 'Le fournisseur de secours nécessite un point de terminaison régional UE/CH.'],
            'AI_ORCH.UI.issue.fallbackKey' => ['Il provider di fallback richiede una chiave API.', 'The fallback provider needs an API key.', 'Der Fallback-Anbieter benötigt einen API-Schlüssel.', 'Le fournisseur de secours nécessite une clé API.'],
            'AI_ORCH.ERR.unreachable' => ['Server non raggiungibile: controlla l’indirizzo, la rete e il firewall.', 'Server unreachable: check the address, the network and the firewall.', 'Server nicht erreichbar: Prüfen Sie Adresse, Netzwerk und Firewall.', 'Serveur injoignable : vérifiez l’adresse, le réseau et le pare-feu.'],
            'AI_ORCH.ERR.timeout' => ['Il server non ha risposto in tempo.', 'The server did not answer in time.', 'Der Server hat nicht rechtzeitig geantwortet.', 'Le serveur n’a pas répondu à temps.'],
            'AI_ORCH.ERR.unauthorized' => ['Credenziali rifiutate: controlla la chiave API.', 'Credentials rejected: check the API key.', 'Zugangsdaten abgelehnt: Prüfen Sie den API-Schlüssel.', 'Identifiants refusés : vérifiez la clé API.'],
            'AI_ORCH.ERR.model_not_found' => ['Il server risponde ma il modello indicato non esiste.', 'The server answers but the model you entered does not exist.', 'Der Server antwortet, aber das angegebene Modell existiert nicht.', 'Le serveur répond mais le modèle indiqué n’existe pas.'],
            'AI_ORCH.ERR.http_error' => ['Il server ha risposto con un errore.', 'The server answered with an error.', 'Der Server hat mit einem Fehler geantwortet.', 'Le serveur a répondu par une erreur.'],
            'AI_ORCH.ERR.api_key_required' => ['Inserisci una chiave API per provare il provider.', 'Enter an API key to test the provider.', 'Geben Sie einen API-Schlüssel ein, um den Anbieter zu testen.', 'Saisissez une clé API pour tester le fournisseur.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function telemetry(): array
    {
        return [
            'AI_ORCH.UI.telemetry.title' => ['Consumi, costi e privacy', 'Consumption, cost and privacy', 'Verbrauch, Kosten und Datenschutz', 'Consommation, coûts et confidentialité'],
            'AI_ORCH.UI.telemetry.totalTokens' => ['Token totali', 'Total tokens', 'Token gesamt', 'Jetons totaux'],
            'AI_ORCH.UI.telemetry.tokenSplit' => ['{input} in ingresso · {output} in uscita', '{input} input · {output} output', '{input} Eingabe · {output} Ausgabe', '{input} en entrée · {output} en sortie'],
            'AI_ORCH.UI.telemetry.spend' => ['Spesa stimata del mese', 'Estimated spend this month', 'Geschätzte Ausgaben des Monats', 'Dépense estimée du mois'],
            'AI_ORCH.UI.telemetry.spendCap' => ['Limite: {cap}', 'Cap: {cap}', 'Limit: {cap}', 'Plafond : {cap}'],
            'AI_ORCH.UI.telemetry.latency' => ['Latenza media', 'Average latency', 'Durchschnittliche Latenz', 'Latence moyenne'],
            'AI_ORCH.UI.telemetry.pii' => ['Entità PII anonimizzate', 'PII entities scrubbed', 'Anonymisierte PII-Entitäten', 'Entités PII anonymisées'],
            'AI_ORCH.UI.telemetry.cacheRate' => ['Risposte dalla cache', 'Cache hit rate', 'Cache-Trefferquote', 'Taux de réponses en cache'],
            'AI_ORCH.UI.telemetry.byCapability' => ['Per funzione', 'By function', 'Nach Funktion', 'Par fonction'],
            'AI_ORCH.UI.telemetry.byProvider' => ['Per provider', 'By provider', 'Nach Anbieter', 'Par fournisseur'],
            'AI_ORCH.UI.telemetry.daily' => ['Andamento giornaliero dei token', 'Daily token trend', 'Täglicher Token-Verlauf', 'Évolution quotidienne des jetons'],
            'AI_ORCH.UI.telemetry.empty' => ['Nessuna richiesta AI nel periodo.', 'No AI request in the period.', 'Keine KI-Anfrage im Zeitraum.', 'Aucune requête IA sur la période.'],
            'AI_ORCH.UI.telemetry.column.name' => ['Voce', 'Item', 'Eintrag', 'Élément'],
            'AI_ORCH.UI.telemetry.column.invocations' => ['Richieste', 'Requests', 'Anfragen', 'Requêtes'],
            'AI_ORCH.UI.telemetry.column.tokens' => ['Token', 'Tokens', 'Token', 'Jetons'],
            'AI_ORCH.UI.telemetry.column.cost' => ['Costo stimato', 'Estimated cost', 'Geschätzte Kosten', 'Coût estimé'],
            'AI_ORCH.UI.telemetry.column.pii' => ['PII anonimizzate', 'PII scrubbed', 'PII anonymisiert', 'PII anonymisées'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function feedback(): array
    {
        return [
            'AI_ORCH.UI.toast.policySaved' => ['Politica di instradamento salvata.', 'Routing policy saved.', 'Routing-Richtlinie gespeichert.', 'Politique de routage enregistrée.'],
            'AI_ORCH.UI.toast.policyFailed' => ['Impossibile salvare la politica di instradamento.', 'The routing policy could not be saved.', 'Die Routing-Richtlinie konnte nicht gespeichert werden.', 'Impossible d’enregistrer la politique de routage.'],
            'AI_ORCH.UI.toast.residencySaved' => ['Modalità di residenza dei dati salvata.', 'Data residency mode saved.', 'Datenresidenz-Modus gespeichert.', 'Mode de résidence des données enregistré.'],
            'AI_ORCH.UI.toast.residencyFailed' => ['Impossibile applicare la modalità di residenza dei dati.', 'The data residency mode could not be applied.', 'Der Datenresidenz-Modus konnte nicht angewendet werden.', 'Impossible d’appliquer le mode de résidence des données.'],
            'AI_ORCH.UI.toast.budgetSaved' => ['Budget mensile salvato.', 'Monthly budget saved.', 'Monatsbudget gespeichert.', 'Budget mensuel enregistré.'],
            'AI_ORCH.UI.toast.budgetFailed' => ['Impossibile salvare il budget.', 'The budget could not be saved.', 'Das Budget konnte nicht gespeichert werden.', 'Impossible d’enregistrer le budget.'],
            'AI_ORCH.UI.toast.loadFailed' => ['Impossibile caricare le politiche AI.', 'The AI policies could not be loaded.', 'Die KI-Richtlinien konnten nicht geladen werden.', 'Impossible de charger les politiques IA.'],
            'AI_ORCH.UI.toast.telemetryFailed' => ['Impossibile caricare consumi e costi.', 'Consumption and cost could not be loaded.', 'Verbrauch und Kosten konnten nicht geladen werden.', 'Impossible de charger la consommation et les coûts.'],
        ];
    }
}
