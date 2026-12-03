<?php

declare(strict_types=1);

/**
 * Texts of the AI orchestrator API (Mod 119 / Issue #365). The labels of the console live in the translation store (group AI_ORCH).
 *
 * @return array<string, array<string, string>>
 */
return [
    'messages' => [
        'listed' => 'AI routing policies loaded.',
        'policy_saved' => 'AI routing policy saved.',
        'connectivity_tested' => 'Connection test completed.',
        'residency_saved' => 'Data residency mode saved.',
        'budget_saved' => 'Monthly AI budget saved.',
        'consumption' => 'AI consumption and cost loaded.',
        'dispatched' => 'AI request completed.',
        'rag_indexed' => 'Record indexed for the knowledge search.',
        'rag_searched' => 'Knowledge search completed.',
    ],
    'errors' => [
        'tenant_not_found' => 'The company does not exist.',
        'routing_policy_missing' => 'No active AI routing policy is configured for :capability.',
        'residency_blocked' => 'The data residency mode :mode does not allow the provider :provider.',
        'residency_conflicts' => 'The mode :mode cannot be applied: these capabilities still use a provider it does not allow: :capabilities.',
        'budget_exceeded' => 'The monthly AI budget is spent (:spent of :cap :currency) and no local model can take over.',
        'budget_cap_invalid' => 'The monthly budget must be a positive amount with at most two decimals.',
        'provider_unavailable' => 'The AI provider :provider is temporarily unavailable.',
        'provider_auth_failed' => 'The AI provider :provider rejected the credentials.',
        'model_not_found' => 'The AI provider :provider does not know the configured model.',
        'provider_error' => 'The AI provider :provider returned an error.',
        'provider_bad_response' => 'The AI provider :provider returned an unexpected answer.',
        'provider_not_supported' => 'The AI provider :provider is not supported.',
        'capability_not_supported' => 'The provider :provider cannot serve the capability :capability.',
        'api_key_required' => 'The provider :provider needs an API key.',
        'endpoint_invalid' => 'The endpoint URL is not valid: use http(s), no credentials in the URL, and https for a cloud provider.',
        'fallback_same_as_primary' => 'The fallback must differ from the primary provider, model or endpoint.',
        'prompt_required' => 'A prompt is required.',
        'vision_input_required' => 'At least one image is required for document vision.',
        'embedding_input_required' => 'At least one text is required for embeddings.',
        'embedding_empty' => 'The provider returned an empty embedding.',
        'embedding_dimension_exceeded' => 'The embedding has :dimension dimensions, more than the :maximum of the index.',
        'rag_entity_invalid' => 'The record type or id is not valid.',
        'rag_permission_invalid' => 'The required permission is not a valid permission name.',
        'rag_too_many_chunks' => 'The text is too long: it would need more than :maximum chunks.',
    ],
];
